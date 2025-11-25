using UnityEngine;
using System.Collections.Generic;

namespace CalculatorSystem.Data
{
    [CreateAssetMenu(fileName = "FormulaContainerSO", menuName = "SO/New FormulaContainerSO")]
    public class FormulaContainerSO : ScriptableObject
    {
        [field: SerializeField] public  List<FormulaViewDataSO> Formulas { get; private set; }
    }
}