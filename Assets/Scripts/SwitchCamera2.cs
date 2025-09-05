using UnityEngine;

public class SwitchCamera2 : MonoBehaviour
{
    public GameObject player2;
    private Vector3 offset2 = new Vector3(4.3f, 2, 2);
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        transform.position = player2.transform.position + offset2;
    }
}
