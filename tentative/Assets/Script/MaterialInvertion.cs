using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MaterialInvertion : MonoBehaviour
{
    [SerializeField] Material mat = default;
    public GameObject gameObject;
    int colorNumber = 0;
    // Start is called before the first frame update
    void Start()
    {
        gameObject = GetComponent<GameObject>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void invertion()
    {
        colorNumber += 50;
        mat.color = new Color(colorNumber, 0, colorNumber);
        this.GetComponent<MeshRenderer>().material = mat;
    }
}
