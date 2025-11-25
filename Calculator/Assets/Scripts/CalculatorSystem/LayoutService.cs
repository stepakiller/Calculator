using Unity.Android.Gradle.Manifest;
using UnityEngine;
using UnityEngine.UI;

namespace CalculatorSystem
{
    public class LayoutService
    {
        private readonly RectTransform _mainRoot;
        private LayoutService _instance;

        /*public LayoutService Instance
        {
            get
            {
                if(Instance == null) _instance = new();

                return _instance;
            }
        }*/

        public LayoutService(RectTransform mainRoot) => _mainRoot = mainRoot;

        public void UpdateMainLayout() => UpdateSingleLayout(_mainRoot);

        public void UpdateLayout(RectTransform rect)
        {
            UpdateMainLayout();
            UpdateSingleLayout(rect);
        }

        private void UpdateSingleLayout(RectTransform rect) => LayoutRebuilder.ForceRebuildLayoutImmediate(rect);
    }
}
