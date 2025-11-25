using System.Collections.Generic;
using UnityEngine;

namespace CalculatorSystem.Data
{
    [CreateAssetMenu(fileName = "FallHeightFormula", menuName = "SO/New FallHeightFormula")]
    public class FallHeightFormula : FormulaViewDataSO
    {
        public override double GetValue(List<float> value) => Calculator.GetFallHeight(value[0]);
    }
}
