using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class spawner : MonoBehaviour
{

    public GameObject powerupPrefab;
    public GameObject obstaclePrefab;
    public GameObject wallPrefab;
    GameObject temp;

    public float spawnCycle = .5f;

    public thegamemanager manager;
    float elapsedTime = 0;
    bool spawnPowerup = true;

    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        elapsedTime += Time.deltaTime;
        int randomValue = Random.Range(1, 5);
        int randomSpawnPower = Random.Range(-2, 12);
        Debug.Log("RAND VAL" + randomValue);
        Debug.Log("RAND VAL POWER" + randomSpawnPower);

        if (elapsedTime > spawnCycle)
        {

            

            if(spawnPowerup == true)
            {

                temp = Instantiate(powerupPrefab) as GameObject;
                elapsedTime = 0;
                spawnPowerup = false;
            }
            else
            {
                if(randomValue <= 2)
                {

                    temp = Instantiate(obstaclePrefab) as GameObject;

                }
                else
                {

                    temp = Instantiate(wallPrefab) as GameObject;

                }
                    

                elapsedTime = 0;
            }

            Vector3 position = temp.transform.position;
            position.x = Random.Range(-3f, 3f);

            temp.transform.position = position;
            collidable col = temp.GetComponent<collidable>();

            col.manager = manager;

            
            if(randomSpawnPower <= 4)
            {

                spawnPowerup = !spawnPowerup;

            }
            
        }
    }
}
