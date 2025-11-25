using System.Collections.Generic;
using UnityEngine;

namespace CalculatorSystem.Data
{
    [CreateAssetMenu(fileName = "ImpulseFormula", menuName = "SO/New ImpulseFormula")]
    public class GetImpulse : FormulaViewDataSO
    {
        public override double GetValue(List<float> value) => Calculator.GetImpulse(value[0], value[1]);
    }
}
