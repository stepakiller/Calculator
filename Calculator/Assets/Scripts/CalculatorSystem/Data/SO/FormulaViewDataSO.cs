using System;
using System.Collections.Generic;
using UnityEngine;

namespace CalculatorSystem.Data
{
    [CreateAssetMenu(fileName = "FormulaViewDataSO", menuName = "SO/New FormulaViewDataSO")]
    public abstract class FormulaViewDataSO : ScriptableObject
    {
        [field: SerializeField] public string Formula { get; private set; }
        [field: SerializeField] public List<Arg> Args { get; private set; }
        public abstract double GetValue(List<float> value);
    }
    [Serializable]
    public class Arg
    {
        [field: SerializeField] public string Name { get; private set; }
    }
}
