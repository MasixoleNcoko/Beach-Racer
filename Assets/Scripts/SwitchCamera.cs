using UnityEngine;

public class SwitchCamera : MonoBehaviour
{
    public GameObject player;
    private Vector3 offset2 = new Vector3(-3.6f, 2.9f, 2);
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        transform.position = player.transform.position + offset2;
    }
}
