using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace CalculatorSystem
{
    public class ArgView : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI label;
        [SerializeField] private TMP_InputField inputField;

        public void Init(string argName)
        {
            label.text = $"{argName}";
            inputField.text = "0";
        }
        public float GetInputValue() => float.Parse(inputField.text);
    }
}
