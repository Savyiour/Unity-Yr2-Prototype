using UnityEngine;

public class CoinCollection : MonoBehaviour
{
    public Transform coins;

    private int coinsCollected = 0;
    private int totalCoins;
    private bool hasWon = false;

    void Start()
    {
        Time.timeScale = 1f;
        totalCoins = coins.childCount;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.GetComponent<CoinSpin>() != null)
        {
            coinsCollected++;
            Destroy(other.gameObject);

            if (coinsCollected >= totalCoins)
            {
                hasWon = true;
                Time.timeScale = 0f;
            }
        }
    }

    void OnGUI()
    {
        GUIStyle style = new GUIStyle(GUI.skin.label);
        style.fontSize = 32;

        GUI.Label(new Rect(20, 20, 400, 50), "Coins: " + coinsCollected + " / " + totalCoins, style);

        if (hasWon)
        {
            GUI.Label(new Rect(Screen.width / 2 - 80, Screen.height / 2 - 25, 400, 50), "You Win!", style);
        }
    }
}
