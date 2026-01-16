using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(AnswerCalculator))]
public class UserValuesValidator : MonoBehaviour
{
    // === User Fields ===
    [SerializeField] private TMP_InputField totalCostField;
    [SerializeField] private TMP_InputField expectedUtilityField;
    [SerializeField] private TMP_InputField sellingPriceField;

    // === User Values ===
    private float userTotalCost;
    private float userExpectedUtility;
    private float userSellingPrice;

    // === Answer ===
    private AnswerCalculator answerCalculator;

    // === Feedback ===
    [SerializeField] private Color correctColor;
    [SerializeField] private Color incorrectColor;

    void Awake()
    {
        answerCalculator = GetComponent<AnswerCalculator>();
    }
    public void CheckAnswer()
    {
        float.TryParse(totalCostField.text, out userTotalCost);
        float.TryParse(expectedUtilityField.text, out userExpectedUtility);
        float.TryParse(sellingPriceField.text, out userSellingPrice);

        ShowFeedback();
    }
    
    // === Feedback Methods ===
    private void ShowFeedback()
    {
        bool isUserCostCorrect = ValidateUserCost();
        bool isUserUtilityCorrect = ValidateUserUtility();
        bool isUserPriceCorrect = ValidateUserPrice();

        SetInputFieldColor(totalCostField, isUserCostCorrect ? correctColor : incorrectColor);
        SetInputFieldColor(expectedUtilityField, isUserUtilityCorrect ? correctColor : incorrectColor);
        SetInputFieldColor(sellingPriceField, isUserPriceCorrect ? correctColor : incorrectColor);

        if(isUserCostCorrect && isUserUtilityCorrect && isUserPriceCorrect) DisableAllFields();

        Debug.Log($"User Total: {userTotalCost} | Expected: {answerCalculator.TotalCost}");
        Debug.Log($"User Utility: {userExpectedUtility} | Expected: {answerCalculator.ExpectedUtility}");
        Debug.Log($"User Price: {userSellingPrice} | Expected: {answerCalculator.SellingPrice}");
    }

    private void SetInputFieldColor(TMP_InputField field, Color color)
    {
        if (field.TryGetComponent<Image>(out var background)) background.color = color;
    }

    private void DisableAllFields()
    {
        totalCostField.interactable = false;
        totalCostField.readOnly = true;

        expectedUtilityField.interactable = false;
        expectedUtilityField.readOnly = true;
        sellingPriceField.interactable = false;
    }

    // === Validation Methods ===
    private bool ValidateUserCost()
    {
        float expectedCost = Mathf.Round(answerCalculator.TotalCost);
        float userCost = Mathf.Round(userTotalCost);

        return expectedCost == userCost;
    }

    private bool ValidateUserUtility()
    {
        float expectedUtility = Mathf.Round(answerCalculator.ExpectedUtility * 100f) / 100f;
        float userUtility = Mathf.Round(userExpectedUtility * 100f) / 100f;

        return Mathf.Approximately(expectedUtility, userUtility);
    }

    private bool ValidateUserPrice()
    {
        float expectedPrice = Mathf.Round(answerCalculator.SellingPrice);
        float userPrice = Mathf.Round(userSellingPrice);

        return expectedPrice == userPrice;
    }
}