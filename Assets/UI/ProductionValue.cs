using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class ProductionValue : MonoBehaviour
{
    private TextMeshProUGUI _textMeshPro;
    
    private void Awake()
    {
        _textMeshPro = GetComponent<TextMeshProUGUI>();
    }
    
    // Start is called before the first frame update
    void Start()
    {
        
    }

    public void UpdateText(float productionValue, float productionRate)
    {
        // _textMeshPro.text= $"生产值: {productionValue:F2} 生产速率: {productionRate:F2}/s";
        _textMeshPro.text=""+productionValue.ToString("F2")+"("+productionRate.ToString("F2")+"/s)";
    }
}
