using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class OddCube : MonoBehaviour
{
    public GameObject Cubito; 
    public TextMesh textoAModificar;
    public Vector3 altura;
    Rigidbody rb;
    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void Update()
    {
      altura = Cubito.transform.position;
      if(Input.GetKeyDown(KeyCode.Space)&& altura.y <=2.5){
        rb.AddForce(Vector3.up * 2000);

      }
      
    }


}