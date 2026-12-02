using System;
using System.Collections.Generic;

namespace Whatever.GameSystems
{
    [Serializable]
    public class SignatureData
    {
        public DateTime Date;
        public List<List<SignaturePoint>> Strokes = new List<List<SignaturePoint>>();
    }
}
