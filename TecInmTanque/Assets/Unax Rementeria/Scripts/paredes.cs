using UnityEngine;
using UnityEngine.Rendering;

public class paredes : MonoBehaviour
{
    void OnCollisionEnter(Collision collision)
    {
        if(collision.gameObject.CompareTag("bala"))
        {
            this.gameObject.SetActive(false);
        }
    }
}
