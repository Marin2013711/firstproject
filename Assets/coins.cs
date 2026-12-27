using UnityEngine;
using TMPro;

public class coins : MonoBehaviour
{
    public int Coini = 0;
    public TextMeshProUGUI CoinText;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        CoinText.text = Coini.ToString();
    }

    // Update is called once per frame
    void Update()
    {
        CoinText.text = Coini.ToString();
    }
}
