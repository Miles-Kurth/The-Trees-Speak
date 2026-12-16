using UnityEngine;

public class WoodObject : MonoBehaviour
{
    public GameObject player;

    public bool touched;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (touched)
        {
            Destroy(gameObject);
        }
    }
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject == player)
        {
            touched = true;
        }
    }
}
