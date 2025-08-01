using System;
using _0_Scripts.ProductionSys;
using TMPro;
using UnityEngine;

namespace _0_Scripts.UI
{
    public class ProductionValue : MonoBehaviour
    {
        public TextMeshProUGUI productionValueText;
        public TextMeshProUGUI productionRateText;

        private void Start()
        {
            ProductionManager.Instance.OnProductionValueChanged+= UpdateText;
        }
        
        private void OnDestroy()
        {
            ProductionManager.Instance.OnProductionValueChanged-= UpdateText;
        }

        private void UpdateText(float productionValue, float productionRate)
        {
            // 更新生产值文本
            productionValueText.text = $"{productionValue:F1}";

            // 更新生产速率文本
            productionRateText.text = $"+{productionRate:F1}";
        }
    }
}
