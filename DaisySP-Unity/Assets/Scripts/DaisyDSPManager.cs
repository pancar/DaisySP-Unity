using System.Collections;
using UnityEngine;
using System.Runtime.InteropServices;

namespace DaisyDSP
{
    public class DaisyDSPManager : MonoBehaviour
    {
        public float[] notes = new float[4] { 261.63f, 311.13f, 391.99f, 466.16f };

        [Header("OSC Settings")] public WaveformType waveform = WaveformType.Sin;
        [Range(0f, 5f)] public float unison = 0.5f;
        public float attack = 0.01f, decay = 0.1f, sustain = 0.8f, release = 0.1f;

        [Header("Filter Settings")] public SVFParams svfParams;

        void Start()
        {
            InitSynth(AudioSettings.outputSampleRate);
            SetWaveform((int)waveform);
            SetADSR(attack, decay, sustain, release);
            StartCoroutine(PlayChordProgression(2f));
        }

        void UpdateSVF()
        {
            SVFParams svf = new SVFParams
            {
                _svfMode = svfParams._svfMode,
                _freq = svfParams._freq,
                _res = svfParams._res,
                _drive = svfParams._drive
            };
            SetSVFParams(ref svf);
        }
        void Update()
        {
            
            float value = (Mathf.Sin(Time.time) + 1f) * 0.5f;
            svfParams._freq = Mathf.Lerp(300f, 2000f, value);
            svfParams._res = value * 0.5f;

            // if (Keyboard.current.aKey.wasPressedThisFrame) NoteOn(0, notes[0]);
            // if (Keyboard.current.sKey.wasPressedThisFrame) NoteOn(1, notes[1]);
            // if (Keyboard.current.dKey.wasPressedThisFrame) NoteOn(2, notes[2]);
            // if (Keyboard.current.fKey.wasPressedThisFrame) NoteOn(3, notes[3]);
            //
            // if (Keyboard.current.aKey.wasReleasedThisFrame) NoteOff(0);
            // if (Keyboard.current.sKey.wasReleasedThisFrame) NoteOff(1);
            // if (Keyboard.current.dKey.wasReleasedThisFrame) NoteOff(2);
            // if (Keyboard.current.fKey.wasReleasedThisFrame) NoteOff(3);

            SetWaveform((int)waveform);
            SetADSR(attack, decay, sustain, release);
            UpdateSVF();
        }

        void OnAudioFilterRead(float[] data, int channels)
        {
            for (int i = 0; i < data.Length; i += channels)
            {
                float sample = ProcessAll();
                for (int c = 0; c < channels; c++)
                    data[i + c] = sample;
            }
        }

        [DllImport("DaisyHostDSP")]
        private static extern void InitSynth(float samplerate);

        [DllImport("DaisyHostDSP")]
        private static extern void SetWaveform(int type);

        [DllImport("DaisyHostDSP")]
        private static extern void SetADSR(float attack, float decay, float sustain, float release);

        [DllImport("DaisyHostDSP")]
        private static extern void NoteOn(int voice, float freq);

        [DllImport("DaisyHostDSP")]
        private static extern void NoteOff(int voice);

        [DllImport("DaisyHostDSP")]
        private static extern void SetSVFParams(ref SVFParams svfParams);

        [DllImport("DaisyHostDSP")]
        private static extern float ProcessAll();
        
        float[][] progression = new float[][]
        {
            // Cm7: C, Eb, G, Bb
            new float[] { 261.63f, 311.13f, 391.99f, 466.16f },
            // Abmaj7: Ab, C, Eb, G
            new float[] { 277.18f, 261.63f, 311.13f, 391.99f },
            // Bb7: Bb, D, F, Ab
            new float[] { 466.16f, 293.66f, 349.23f, 277.18f },
            // G7: G, B, D, F
            new float[] { 391.99f, 493.88f, 293.66f, 349.23f }
        };
        
        IEnumerator PlayChordProgression(float durationPerChord)
        {
            while (true)
            {
                foreach (var chordNotes in progression)
                {
                    for (int i = 0; i < chordNotes.Length; i++)
                    {
                        int voice = i;
                        NoteOn(voice, chordNotes[i]*0.5f);
                    }

                    // Unison chord (detune)
                    for (int i = 0; i < chordNotes.Length; i++)
                    {
                        int voice = i + 4; 
                        float detuneSign = (i % 2 == 0) ? 1f : -1f;
                        float detunedFreq = chordNotes[i] + unison*detuneSign;
                        NoteOn(voice, detunedFreq *0.5f);
                    }

                    yield return new WaitForSeconds(durationPerChord);

                    for (int i = 0; i < chordNotes.Length * 2; i++)
                    {
                        NoteOff(i);
                    }

                    yield return new WaitForSeconds(release);
                }
            }
            
        }
    }
    
    
}