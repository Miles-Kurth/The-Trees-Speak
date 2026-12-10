using UnityEngine;

public class Tree : MonoBehaviour
{
    public GameObject axeObject;
    public GameObject treeObject;
    public GameObject woodObject;
    public GameObject woodClone1;
    public GameObject woodClone2;
    public GameObject woodClone3;
    public GameObject woodClone4;
    public GameObject woodClone5;
    public GameObject woodClone6;

    public int health = 5;
    public bool canTakeDamage = true;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        woodClone1 = Instantiate(woodObject);
        woodClone2 = Instantiate(woodObject);
        woodClone3 = Instantiate(woodObject);
        woodClone4 = Instantiate(woodObject);
        woodClone5 = Instantiate(woodObject);
        woodClone6 = Instantiate(woodObject);
    }

    // Update is called once per frame
    void Update()
    {
        if (Axe.axeInUse == false)
        {
            canTakeDamage = true;
        }

        if (health <= 0)
        {
            woodClone1.transform.position = treeObject.transform.position;
            woodClone2.transform.position = treeObject.transform.position;
            woodClone3.transform.position = treeObject.transform.position;
            woodClone4.transform.position = treeObject.transform.position;
            woodClone5.transform.position = treeObject.transform.position;
            woodClone6.transform.position = treeObject.transform.position;
            Destroy(treeObject);
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject == axeObject)
        {
            Debug.Log("tree hit");
            if (Axe.axeInUse && canTakeDamage)
            {
                health -= 1;
                canTakeDamage = false;
            }
        }
    }
}