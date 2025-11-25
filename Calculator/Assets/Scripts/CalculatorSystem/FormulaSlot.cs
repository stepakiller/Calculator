using System;
using System.Collections.Generic;
using CalculatorSystem;
using CalculatorSystem.Data;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace CalculatorSystem
{
    [RequireComponent(typeof(RectTransform))]
    public class FormulaSlot : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI formulaText;
        [SerializeField] private RectTransform argsRoot;
        [SerializeField] private ArgView argPrefab;
        [SerializeField] private Button calculateBtn;
        [SerializeField] private TextMeshProUGUI resultText;

        private RectTransform _rectTransform;
        private List<ArgView> _args = new();
        private Func<double> _onCalculate;

        private LayoutService _layoutService;

        public void Init(string formulaName, List<Arg> args, LayoutService layoutService, Func<double> onCalculate)
        {
            _onCalculate = onCalculate;
            _layoutService = layoutService;
            formulaText.text = formulaName;
            _rectTransform = GetComponent<RectTransform>();

            foreach (var arg in args)
            {
                var argView = Instantiate(argPrefab, argsRoot);
                argView.Init(arg.Name);
                _args.Add(argView);
            }
            _layoutService.UpdateLayout(_rectTransform);

            calculateBtn.onClick.AddListener(OnCalculatePressed);
        }

        private void OnCalculatePressed()
        {
            double? value = _onCalculate?.Invoke();
            if(value.HasValue)
            {
                resultText.text = $"Result: {Math.Round(value.Value, 2)}";
                LayoutRebuilder.ForceRebuildLayoutImmediate(_rectTransform);
                _layoutService.UpdateLayout(_rectTransform);
            }
        }

        public List<float> GetArgs()
        {
            List<float> argList = new();
            foreach (var arg in _args)
            {
                argList.Add(arg.GetInputValue());
            }
            return argList;
        }
    }
}