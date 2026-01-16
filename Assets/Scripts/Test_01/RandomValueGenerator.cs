using TMPro;
using UnityEngine;

public class RandomValueGenerator : MonoBehaviour
{
    // === Text UI ===
    [SerializeField] private TextMeshProUGUI textUI;
    
    // === Format ===
    public enum InfoType { Quantity, Percentage }
    [SerializeField] private InfoType infoType;

    // === Range ===
    [SerializeField] private int minQuantity;
    [SerializeField] private int maxQuantity;
    private int randomQuantity = 0;

    // === Properties ===
    public int RandomQuantity => randomQuantity;

    void Awake()
    {
        randomQuantity = Random.Range(minQuantity, maxQuantity);
        textUI.text = randomQuantity.ToString("N0");

        FormatText();
    }

    private void FormatText()
    {
        if (infoType == InfoType.Quantity)
        {
            textUI.text = "$" + textUI.text;
        }
        else
        {
            textUI.text += "%";
        }
    }
}