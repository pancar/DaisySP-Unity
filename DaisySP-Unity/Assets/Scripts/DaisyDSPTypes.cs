namespace DaisyDSP
{
    public enum WaveformType
    {
        Sin,
        Tri,
        Saw,
        Ramp,
        Square,
        PolyblepTri,
        PolyblepSaw,
        PolyblepSquare,
        Last,
    }

    public enum SVFMode : byte
    {
        LowPass = 0,
        HighPass = 1,
        BandPass = 2,
        Notch = 3,
        Peak = 4
    }

    [System.Serializable]
    public struct SVFParams
    {
        public SVFMode _svfMode;
        public float _freq;
        public float _res;
        public float _drive;
    }
}