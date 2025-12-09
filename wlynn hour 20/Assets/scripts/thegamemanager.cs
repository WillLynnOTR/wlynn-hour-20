using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class thegamemanager : MonoBehaviour
{
    public int HP = 5;
    public TMP_Text textBox;
    public textureScroller ground;
    public float gameTime = 10;
    public float totalTimeElapsed = 1;

    public bool isGameOver = false;

    // Start is called before the first frame update
    void Start()
    {
        isGameOver = false;
    }

    // Update is called once per frame
    void Update()
    {
        string textContent = "HP: " + HP;
        textBox.text = textContent;

        if(HP == 0)
        {

            isGameOver = true;
        }


        if (isGameOver == true)
        {

            return;

        }
        totalTimeElapsed += Time.deltaTime;

        if(gameTime <= 0)
        {
            isGameOver = true;
        }

       
    }


    public void slowWorldDown()
    {

        CancelInvoke();
        Time.timeScale = 0.5f;
        gameTime -= 5f;
        Invoke("SpeedWorldUp", 1);

    }

    public void speedWorldUp()
    {

        Time.timeScale = 1f;

    }






    public void AdjustTime(float amount)
    {
        gameTime += amount;
        if(amount < 0)
        {
;
            slowWorldDown();
            
        }

    }
    public void OnGUI()
    {
        if (!isGameOver)
        {



            Rect boxRect = new Rect(Screen.width / 2 - 50, Screen.height - 100, 100, 50);
            Rect labelRect = new Rect(Screen.width / 2 - 10, Screen.height - 80, 20, 40);
            GUI.Label(labelRect, ((int)totalTimeElapsed).ToString());



        }
        
        else
        {
            
            Rect boxRect = new Rect(Screen.width / 2 - 60, Screen.height / 2 - 100, 120, 50);
            GUI.Box(boxRect, "Game Over");
            Rect labelRect = new Rect(Screen.width / 2 - 55, Screen.height / 2 - 80, 90, 40);

            GUI.Label(labelRect, "Total time: " + (int)totalTimeElapsed);


            Time.timeScale = 0f;
            

        }
        
    }





}
