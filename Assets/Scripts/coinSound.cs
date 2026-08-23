using UnityEngine;

public class coinSound : MonoBehaviour
{
    public AudioSource coinAudio;
    public void PlayCoinSound()
    {
        coinAudio.Play();
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
   
}
