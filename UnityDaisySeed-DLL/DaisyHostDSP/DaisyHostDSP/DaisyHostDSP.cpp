#include "daisysp.h"
#include "FilterControl.h"
using namespace daisysp;

constexpr int VOICES = 8;

// OSC
static Oscillator osc[VOICES];
static uint8_t currentWaveform = Oscillator::WAVE_SIN;

static Adsr env[VOICES];

bool gates[VOICES];

//Filter
Svf svfFilter;
constexpr int SVF_MODE_MIN = 0;
constexpr int SVF_MODE_MAX = static_cast<int>(SvfMode::Peak);
static SvfMode currentSvfMode = SvfMode::LowPass;
static SVFParams currentSVFParams;

extern "C" {

	__declspec(dllexport)
		void InitSynth(float samplerate)
	{
		for (int i = 0; i < VOICES; i++)
		{
			osc[i].Init(samplerate);
			osc[i].SetWaveform(currentWaveform);
			osc[i].SetAmp(1.0f);

			env[i].Init(samplerate);
			env[i].SetAttackTime(0.01f);
			env[i].SetDecayTime(0.1f);
			env[i].SetSustainLevel(0.8f);
			env[i].SetReleaseTime(0.1f);

			gates[i] = false;

		}

		svfFilter.Init(samplerate);

	}

	__declspec(dllexport)
		void SetWaveform(int type)
	{
		if (type < 0 || type >= Oscillator::WAVE_LAST) return;
		currentWaveform = static_cast<uint8_t>(type);
		for (int i = 0; i < VOICES; i++)
			osc[i].SetWaveform(currentWaveform);
	}

	__declspec(dllexport)
		int GetWaveform()
	{
		return static_cast<int>(currentWaveform);
	}

	__declspec(dllexport)
		void SetADSR(float attack, float decay, float sustain, float release)
	{
		for (int i = 0; i < VOICES; i++) {
			env[i].SetAttackTime(attack);
			env[i].SetDecayTime(decay);
			env[i].SetSustainLevel(sustain);
			env[i].SetReleaseTime(release);
		}

	}

	static bool gateState = false;

	__declspec(dllexport)
		void NoteOn(int voice, float freq) {
		if (voice < 0 || voice >= VOICES) return;
		osc[voice].SetFreq(freq);
		gates[voice] = true;
	}

	__declspec(dllexport)
		void NoteOff(int voice) {
		if (voice < 0 || voice >= VOICES) return;
		gates[voice] = false;
	}

	__declspec(dllexport)
		void SetSVFParams(const SVFParams* params)
	{
		if (!params) return;

		currentSVFParams = *params;

		currentSvfMode = static_cast<SvfMode>(currentSVFParams.svfMode);

		svfFilter.SetFreq(currentSVFParams.freq);
		svfFilter.SetRes(currentSVFParams.res);
		svfFilter.SetDrive(currentSVFParams.drive);
	}

	float GetSvf(float in) {

		svfFilter.Process(in);
		float out = 0.0f;
		int mode = static_cast<int>(currentSvfMode);

		switch (currentSvfMode)
		{
		case SvfMode::LowPass:  out = svfFilter.Low();   break;
		case SvfMode::HighPass: out = svfFilter.High();  break;
		case SvfMode::BandPass: out = svfFilter.Band();  break;
		case SvfMode::Notch:    out = svfFilter.Notch(); break;
		case SvfMode::Peak:     out = svfFilter.Peak();  break;
		}
		return out;
	}

	__declspec(dllexport)
		float ProcessAll() {
		float mix = 0.0f;
		for (int i = 0; i < VOICES; i++)
			mix += osc[i].Process() * env[i].Process(gates[i]);

		mix /= VOICES;
		svfFilter.Process(mix);
		mix = GetSvf(mix);
		return mix;
	}

}
