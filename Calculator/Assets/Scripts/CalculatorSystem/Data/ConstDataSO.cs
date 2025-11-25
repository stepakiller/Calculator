using UnityEngine;

namespace CalculatorSystem.Data
{
    [CreateAssetMenu(fileName = "ConstDataSO", menuName = "SO/ConstDataSO")]
    public class ConstDataSO : ScriptableObject
    {
        [field: SerializeField] public float g { get; private set; }
        [field: SerializeField] public float c { get; private set; } = 1e8f;
    }
}
