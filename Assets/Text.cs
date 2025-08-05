using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;


public class Text : MonoBehaviour
{
    
    public GameObject Cubito;
    public TextMeshProUGUI textMeshPro;
    public float altura;

    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        altura = Cubito.transform.position.y;
     if (Cubito != null && textMeshPro != null)
        {
            textMeshPro.text = "La altura del cubo es de " + altura.ToString("F2");
        }
    }
}   
 
