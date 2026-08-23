using UnityEngine;

public class cameraController : MonoBehaviour
{
    public GameObject player;

    private Vector3 offset; //use to get three float numbers


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        offset = transform.position - player.transform.position;
    }

    // LateUpdate is called after update each frame
    void LateUpdate()
    {
        transform.position = player.transform.position + offset;
    }
}
