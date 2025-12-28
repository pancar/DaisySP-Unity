#ifdef __cplusplus
extern "C" {
#endif

#include "FilterControl.h" 

	__declspec(dllexport) void InitSynth(float samplerate);

	__declspec(dllexport) void SetWaveform(int type);
	__declspec(dllexport) int  GetWaveform();

	__declspec(dllexport) void SetADSR(float attack, float decay, float sustain, float release);

	__declspec(dllexport) void NoteOn(int voice, float freq);
	__declspec(dllexport) void NoteOff(int voice);

	__declspec(dllexport) void SetSVFParams(const SVFParams* params);

	__declspec(dllexport) float ProcessAll();

#ifdef __cplusplus
}
#endif
