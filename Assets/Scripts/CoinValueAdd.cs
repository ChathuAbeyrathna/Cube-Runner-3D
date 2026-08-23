using UnityEngine;

public class CoinValueAdd : MonoBehaviour
{
    public GameObject scoreText;
    public GameObject soundManager;
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            scoreText.GetComponent<PlayerScore>().coinValue = scoreText.GetComponent<PlayerScore>().coinValue + 10;
            soundManager.GetComponent<coinSound>().PlayCoinSound();
            Destroy(gameObject);
        }
    }
}
