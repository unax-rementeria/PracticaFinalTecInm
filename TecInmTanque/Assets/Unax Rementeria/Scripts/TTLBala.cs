using System.Collections;
using UnityEngine;

public class TTLBala : MonoBehaviour
{
    public Rigidbody rb;
    public float Fuerza;
    void Start()
    {
        this.transform.SetParent(null);
        rb = this.GetComponent<Rigidbody>();
        rb.AddForce(transform.right * Fuerza);
        StartCoroutine(TTL());
    }    

    IEnumerator TTL()
    {
        yield return new WaitForSecondsRealtime(3);
        Destroy(this.gameObject);
    }
}
