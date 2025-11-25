using System.Collections.Generic;
using UnityEngine;

namespace CalculatorSystem.Data
{
    [CreateAssetMenu(fileName = "PowerImpulseFormula", menuName = "SO/New PowerImpulseFormula")]
    public class GetPowerImpulse : FormulaViewDataSO
    {
        public override double GetValue(List<float> value) => Calculator.GetPowerImpulse(value[0], value[1]);
    }
}
