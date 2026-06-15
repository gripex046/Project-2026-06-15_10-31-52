using UnityEngine;
using TMPro;

public class Tile : MonoBehaviour
{
    public TextMeshProUGUI NumText;

    public int Number;

    public void SetNumber(int num)
    {
        Number = num;
        NumText.text = num.ToString();
    }
}
