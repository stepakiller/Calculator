using CalculatorSystem.Data;
using UnityEngine;

namespace CalculatorSystem
{
    public class ViewSpawner
    {
        private FormulaSlot _formulaPrefab;
        private RectTransform _root;
        private FormulaContainerSO _formulaContainer;
        private readonly LayoutService _layoutService;
        public ViewSpawner(FormulaSlot formulaPrefab, RectTransform root, FormulaContainerSO formulaContainer, LayoutService layoutService)
        {
            _formulaPrefab = formulaPrefab;
            _root = root;
            _formulaContainer = formulaContainer;
            _layoutService = layoutService;
        }

        public void Spawn()
        {
            Clear();
            foreach (var formula in _formulaContainer.Formulas)
            {
                var formulaSlot = Object.Instantiate(_formulaPrefab, _root);
                formulaSlot.Init(formula.Formula, formula.Args, _layoutService, () =>
                {
                    return formula.GetValue(formulaSlot.GetArgs());
                });
            }
        }

        private void Clear()
        {
            for (int i = 0; i < _root.childCount; i++)
            {
                Object.Destroy(_root.GetChild(i).gameObject);
            } 
        }
    }
}
