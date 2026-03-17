using UnityEngine;

public class Disparo : MonoBehaviour
{
    public GameObject prefab;
    private Rigidbody rbPrefab;
    public Transform parent;
    public int Fuerza;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            Instantiate(prefab,parent);
            rbPrefab = prefab.GetComponent<Rigidbody>();
            rbPrefab.AddForce(transform.right * Fuerza);
        }
    }
}
