using UnityEngine;

public class playerCollision : MonoBehaviour
{
    private void OnCollisionEnter(Collision collisionInfo)
    {
        if (collisionInfo.collider.tag == "Obstacle")
        {
            FindAnyObjectByType<gameManager>().GameOver();
            FindAnyObjectByType<PlayerMovement>().enabled = false;
        }
    }
}
