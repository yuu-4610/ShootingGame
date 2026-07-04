using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TitleCamera : MonoBehaviour
{
    [SerializeField] Transform transform;
    // Start is called before the first frame update
    void Start()
    {
        this.gameObject.transform.position = transform.position;
        this.gameObject.transform.rotation = transform.rotation;
    }
}
