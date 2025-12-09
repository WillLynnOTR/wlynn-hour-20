using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class textureScroller : MonoBehaviour
{

    public float speed = 0.5f;
    public float offset = 0;
    public Renderer renderer;

    // Start is called before the first frame update
    void Start()
    {
        renderer = GetComponent<Renderer>();
    }

    // Update is called once per frame
    void Update()
    {

        offset += Time.deltaTime * speed;

        if(offset > 1)
        {

            offset -= 1;

        }
        renderer.material.mainTextureOffset = new Vector2(0, offset);

    }
}
