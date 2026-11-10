using System;
using System.Collections.Generic;
using UnityEngine;

namespace Chunity.Data
{
    [Serializable]
    public class VariableParam
    {
        public static readonly Dictionary<ParameterType, string> EnumTypeNames = new()
        {
            {ParameterType.BrainType, "Whatever.ObjectControl.BrainType, Assembly-CSharp" }
        };

        public ParameterType Type;
        public int IntValue;
        public float FloatValue;
        public bool BoolValue;
        public string StringValue;
        public Vector2 Vector2Value;
        public Vector3 Vector3Value;
        public MonoBehaviour Script;

        public VariableParam(ParameterType type)
        {
            Type = type;
        }

        public T ConvertEnum<T>() where T : Enum
        {
            return (T)Enum.ToObject(typeof(T), IntValue);
        }
    }
}

