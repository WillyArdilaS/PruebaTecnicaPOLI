using UnityEngine;

public class AnswerCalculator : MonoBehaviour
{
    // === Initial Values ===
    [SerializeField] private GameObject rawMaterialField;
    [SerializeField] private GameObject laborField;
    [SerializeField] private GameObject CIFField;
    [SerializeField] private GameObject utilityField;

    private int rawMaterialValue;
    private int laborValue;
    private int CIFValue;
    private int utilityValue;

    // === Final Values ===
    private float totalCost = 0f;
    private float expectedUtility = 0f;
    private float sellingPrice = 0f;

    // === Properties ===
    public float TotalCost => totalCost;
    public float ExpectedUtility => expectedUtility;
    public float SellingPrice => sellingPrice;

    void Start()
    {
        rawMaterialValue = rawMaterialField.GetComponent<RandomValueGenerator>().RandomQuantity;
        laborValue = laborField.GetComponent<RandomValueGenerator>().RandomQuantity;
        CIFValue = CIFField.GetComponent<RandomValueGenerator>().RandomQuantity;
        utilityValue = utilityField.GetComponent<RandomValueGenerator>().RandomQuantity;

        CalculateAnswer();
    }

    private void CalculateAnswer()
    {
        totalCost = rawMaterialValue + laborValue + CIFValue;
        expectedUtility = (utilityValue * totalCost) / 100f;
        sellingPrice = totalCost + expectedUtility;
    }
}