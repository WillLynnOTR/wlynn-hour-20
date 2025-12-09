using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class collidable : MonoBehaviour
{
    public thegamemanager manager;
    public float moveSpeed = 20f;
    public float timeAmount = 1.5f;
    public bool isHurtObj = false;
    public bool randomSpeedOn = false;
    // Start is called before the first frame update
    void Start()
    {
        if (randomSpeedOn  == true)
        {

            moveSpeed = Random.Range(1.5f, 4);

        }
    }

    // Update is called once per frame
    void Update()
    {
        
        transform.Translate(0, 0, -moveSpeed * Time.deltaTime);


    }


    private void OnTriggerEnter(Collider other)
    {
        
        if(other.tag == "Player")
        {

            if (isHurtObj == true)
            {

                manager.HP -= 1;

            }

            else
            {

                manager.HP += 1;

            }

                manager.AdjustTime(timeAmount);
            Destroy(gameObject);

        }

    }
}
