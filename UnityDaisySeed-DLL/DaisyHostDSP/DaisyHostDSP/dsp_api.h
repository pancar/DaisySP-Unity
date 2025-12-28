#pragma once

#ifdef _WIN32
#define DLL_EXPORT __declspec(dllexport)
#else
#define DLL_EXPORT
#endif

extern "C"
{
    DLL_EXPORT void Init(double sampleRate);
    DLL_EXPORT void Shutdown();

    DLL_EXPORT void Process(float* output, int numFrames);

    DLL_EXPORT void NoteOn(int midiNote, float velocity);
    DLL_EXPORT void NoteOff(int midiNote);

    DLL_EXPORT void SetParam(int paramId, float value);
}
