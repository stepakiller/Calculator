using System.Collections.Generic;
using UnityEngine;

namespace CalculatorSystem.Data
{
    [CreateAssetMenu(fileName = "BindingEnergyFormula", menuName = "SO/New BindingEnergyFormula")]
    public class GetBindingEnergy : FormulaViewDataSO
    {
        public override double GetValue(List<float> value) => Calculator.GetBindingEnergy(value[0]);
    }
}
