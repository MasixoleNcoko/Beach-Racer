using UnityEngine;

public class FollowPlayer2 : MonoBehaviour
{
    // Variables
    public GameObject player2;
    private Vector3 offset = new Vector3(0, 5, -7);

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void LateUpdate()
    {
        // Camera tracks player (vehicle)
        transform.position = player2.transform.position + offset;
    }
}
