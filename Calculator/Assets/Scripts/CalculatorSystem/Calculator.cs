using System;
using CalculatorSystem.Data;
using UnityEngine;

namespace CalculatorSystem.Data
{
    public class Calculator
    {
        private static string _dataPath = "Const/ConstDataSO";
        private static ConstDataSO _constData;
        private static ConstDataSO ConstData
        {
            get
            {
                if (_constData == null) _constData = Resources.Load(_dataPath) as ConstDataSO;
                return _constData;
            }
        }
        public static double GetFallHeight(float time) => ConstData.g * Math.Pow(time, 2) * 0.5f;

        public static double GetWieght(float mass, float acceleration) => (ConstData.g + acceleration) * mass;

        public static double GetImpulse(float mass, float speed) => mass * speed;

        public static double GetPowerImpulse(float power, float time) => power * time;
        public static double GetBindingEnergy(float mass) => mass * ConstData.c;
    }
}
