using UnityEngine;

public class Tree : MonoBehaviour
{
    public GameObject axeObject;
    public GameObject treeObject;
    public GameObject woodObject;
    public static GameObject wood;
    public static GameObject woodClone1 = Instantiate(wood);
    public static GameObject woodClone2 = Instantiate(wood);
    public static GameObject woodClone3 = Instantiate(wood);
    public static GameObject woodClone4 = Instantiate(wood);
    public static GameObject woodClone5 = Instantiate(wood);
    public static GameObject woodClone6 = Instantiate(wood);

    public int health = 5;
    public bool canTakeDamage = true;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        wood = woodObject;
        woodClone1.transform.position = new Vector3(10000, 0, 0);
        woodClone2.transform.position = new Vector3(10000, 0, 0);
        woodClone3.transform.position = new Vector3(10000, 0, 0);
        woodClone4.transform.position = new Vector3(10000, 0, 0);
        woodClone5.transform.position = new Vector3(10000, 0, 0);
        woodClone6.transform.position = new Vector3(10000, 0, 0);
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