using System.Collections.Generic;
using UnityEngine;

namespace CalculatorSystem.Data
{
    [CreateAssetMenu(fileName = "WieghtFormula", menuName = "SO/New WieghtFormula")]
    public class WieghtFormula : FormulaViewDataSO
    {
        public override double GetValue(List<float> value) => Calculator.GetWieght(value[0], value[1]);
    }
}
