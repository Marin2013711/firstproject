using UnityEngine;
using TMPro;

public class script : MonoBehaviour
{
    private coins Coin;
    public int mincoins = 3;
    public int maxcoins = 15;
    public int RandomCoins = 0;
    public GameObject Player;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Coin = Player.GetComponent<coins>();
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log("Столкновение");
            RandomCoins = Random.Range(mincoins, maxcoins);
            Coin.Coini =+ RandomCoins;
            Destroy(gameObject);
        }
    }
}
