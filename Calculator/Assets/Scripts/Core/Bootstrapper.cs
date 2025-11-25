using CalculatorSystem;
using CalculatorSystem.Data;
using UnityEngine;
using UnityEngine.UI;

public class Bootstrapper : MonoBehaviour
{
    [SerializeField] private RectTransform formulaRoot;
    [SerializeField] private FormulaSlot formulaPrefab;
    [SerializeField] private FormulaContainerSO formulaContainer;
    private LayoutService _layoutService;
    private void Awake()
    {
        _layoutService = new(formulaRoot);
        new ViewSpawner(formulaPrefab, formulaRoot, formulaContainer, _layoutService).Spawn();
    }

    private void Start()
    {
        _layoutService.UpdateMainLayout();
    }
}
