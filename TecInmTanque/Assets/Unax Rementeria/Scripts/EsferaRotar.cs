using UnityEngine;

public class EsferaRotar : MonoBehaviour
{
    public int VelocidadRotacion;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKey(KeyCode.LeftArrow))
        {
            this.gameObject.transform.Rotate(Vector3.down * VelocidadRotacion * Time.deltaTime);
        }
        if (Input.GetKey(KeyCode.RightArrow))
        {
            this.gameObject.transform.Rotate(Vector3.up * VelocidadRotacion * Time.deltaTime);
        }
    }
}
