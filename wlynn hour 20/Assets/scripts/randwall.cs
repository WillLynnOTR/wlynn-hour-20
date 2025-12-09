using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class randwall : MonoBehaviour
{
    public int randomSize = Random.Range(2, 4);
    // Start is called before the first frame update
    void Start()
    {
        randomSize = Random.Range(2, 4);
    }

    // Update is called once per frame
    void Update()
    {
        
        Vector3 curScale = transform.localScale;
        transform.localScale = new Vector3(randomSize, curScale.y, curScale.z);
    }
}
