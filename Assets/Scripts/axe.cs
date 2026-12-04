using System;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;

public class Axe : MonoBehaviour
{
    public bool startTrack = false;
    public static int x = 0;
    private int y = 0;
    public bool isHeld = false;
    public Button axeItem;
    public RectTransform axeRect;

    public Image inv;

    public GameObject axeObject;

    public bool axeAnimation = false;

    public int axeAngle = 0;
    public static bool axeInUse = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        isHeld = false;
        if (Inventory.GInventory1.sprite == Inventory.GHighlight && x == 1 && y == 1)
        {
            isHeld = true;
        }
        if (Inventory.GInventory2.sprite == Inventory.GHighlight && x == 2 && y == 1)
        {
            isHeld = true;
        }
        if (Inventory.GInventory3.sprite == Inventory.GHighlight && x == 3 && y == 1)
        {
            isHeld = true;
        }
        if (Inventory.GInventory4.sprite == Inventory.GHighlight && x == 4 && y == 1)
        {
            isHeld = true;
        }
        if (Inventory.GInventory5.sprite == Inventory.GHighlight && x == 5 && y == 1)
        {
            isHeld = true;
        }
        if (Inventory.GInventory6.sprite == Inventory.GHighlight && x == 6 && y == 1)
        {
            isHeld = true;
        }
        if (Inventory.GInventory7.sprite == Inventory.GHighlight && x == 7 && y == 1)
        {
            isHeld = true;
        }
        if (Inventory.GInventory8.sprite == Inventory.GHighlight && x == 8 && y == 1)
        {
            isHeld = true;
        }
        if (Inventory.GInventory9.sprite == Inventory.GHighlight && x == 9 && y == 1)
        {
            isHeld = true;
        }
        if (Inventory.GInventory10.sprite == Inventory.GHighlight && x == 10 && y == 1)
        {
            isHeld = true;
        }

        if (isHeld == true)
        {
            axeObject.SetActive(true);
            if (Mouse.current.leftButton.wasPressedThisFrame && axeAnimation == false)
            {
                axeAnimation = true;
            }
        }

        if (isHeld == false)
        {
            axeObject.SetActive(false);
        }
        if (axeRect.anchoredPosition.y <= -145 || inv.enabled == true)
        {
            axeItem.image.enabled = true;
        }
        else if (inv.enabled == false)
        {
            axeItem.image.enabled = false;
        }
        if (startTrack == true)
        {
            float mouseX = Mouse.current.position.ReadValue().x;
            float mouseY = Mouse.current.position.ReadValue().y;
            axeRect.anchoredPosition = new Vector2((float)(mouseX * 0.417)-400, (float)(mouseY * 0.417)-225);
        }
        if (startTrack == false)
        {
            if (axeRect.anchoredPosition.y < -15)
            {


                if (axeRect.anchoredPosition.x < -160)
                {
                    x = 1;
                }
                else if (axeRect.anchoredPosition.x < -120)
                {
                    x = 2;
                }
                else if (axeRect.anchoredPosition.x < -80)
                {
                    x = 3;
                }
                else if (axeRect.anchoredPosition.x < -40)
                {
                    x = 4;
                }
                else if (axeRect.anchoredPosition.x < 0)
                {
                    x = 5;
                }
                else if (axeRect.anchoredPosition.x < 40)
                {
                    x = 6;
                }
                else if (axeRect.anchoredPosition.x < 80)
                {
                    x = 7;
                }
                else if (axeRect.anchoredPosition.x < 120)
                {
                    x = 8;
                }
                else if (axeRect.anchoredPosition.x < 160)
                {
                    x = 9;
                }
                else if (axeRect.anchoredPosition.x > 159)
                {
                    x = 10;
                }

                if (axeRect.anchoredPosition.y < -125)
                {
                    y = 1;
                }
                else if (axeRect.anchoredPosition.y < -85)
                {
                    y = 2;
                }
                else if (axeRect.anchoredPosition.y < -45)
                {
                    y = 3;
                }
                else if (axeRect.anchoredPosition.y > -46)
                {
                    y = 4;
                }

                if (x == 1 && y == 1)
                {
                    axeRect.anchoredPosition = new Vector2(-180, -145);
                }
                else if (x == 2 && y == 1)
                {
                    axeRect.anchoredPosition = new Vector2(-140, -145);
                }
                else if (x == 3 && y == 1)
                {
                    axeRect.anchoredPosition = new Vector2(-100, -145);
                }
                else if (x == 4 && y == 1)
                {
                    axeRect.anchoredPosition = new Vector2(-60, -145);
                }
                else if (x == 5 && y == 1)
                {
                    axeRect.anchoredPosition = new Vector2(-20, -145);
                }
                else if (x == 6 && y == 1)
                {
                    axeRect.anchoredPosition = new Vector2(20, -145);
                }
                else if (x == 7 && y == 1)
                {
                    axeRect.anchoredPosition = new Vector2(60, -145);
                }
                else if (x == 8 && y == 1)
                {
                    axeRect.anchoredPosition = new Vector2(100, -145);
                }
                else if (x == 9 && y == 1)
                {
                    axeRect.anchoredPosition = new Vector2(140, -145);
                }
                else if (x == 10 && y == 1)
                {
                    axeRect.anchoredPosition = new Vector2(180, -145);
                }

                if (x == 1 && y == 2)
                {
                    axeRect.anchoredPosition = new Vector2(-180, -105);
                }
                else if (x == 2 && y == 2)
                {
                    axeRect.anchoredPosition = new Vector2(-140, -105);
                }
                else if (x == 3 && y == 2)
                {
                    axeRect.anchoredPosition = new Vector2(-100, -105);
                }
                else if (x == 4 && y == 2)
                {
                    axeRect.anchoredPosition = new Vector2(-60, -105);
                }
                else if (x == 5 && y == 2)
                {
                    axeRect.anchoredPosition = new Vector2(-20, -105);
                }
                else if (x == 6 && y == 2)
                {
                    axeRect.anchoredPosition = new Vector2(20, -105);
                }
                else if (x == 7 && y == 2)
                {
                    axeRect.anchoredPosition = new Vector2(60, -105);
                }
                else if (x == 8 && y == 2)
                {
                    axeRect.anchoredPosition = new Vector2(100, -105);
                }
                else if (x == 9 && y == 2)
                {
                    axeRect.anchoredPosition = new Vector2(140, -105);
                }
                else if (x == 10 && y == 2)
                {
                    axeRect.anchoredPosition = new Vector2(180, -105);
                }

                if (x == 1 && y == 3)
                {
                    axeRect.anchoredPosition = new Vector2(-180, -65);
                }
                else if (x == 2 && y == 3)
                {
                    axeRect.anchoredPosition = new Vector2(-140, -65);
                }
                else if (x == 3 && y == 3)
                {
                    axeRect.anchoredPosition = new Vector2(-100, -65);
                }
                else if (x == 4 && y == 3)
                {
                    axeRect.anchoredPosition = new Vector2(-60, -65);
                }
                else if (x == 5 && y == 3)
                {
                    axeRect.anchoredPosition = new Vector2(-20, -65);
                }
                else if (x == 6 && y == 3)
                {
                    axeRect.anchoredPosition = new Vector2(20, -65);
                }
                else if (x == 7 && y == 3)
                {
                    axeRect.anchoredPosition = new Vector2(60, -65);
                }
                else if (x == 8 && y == 3)
                {
                    axeRect.anchoredPosition = new Vector2(100, -65);
                }
                else if (x == 9 && y == 3)
                {
                    axeRect.anchoredPosition = new Vector2(140, -65);
                }
                else if (x == 10 && y == 3)
                {
                    axeRect.anchoredPosition = new Vector2(180, -65);
                }

                if (x == 1 && y == 4)
                {
                    axeRect.anchoredPosition = new Vector2(-180, -25);
                }
                else if (x == 2 && y == 4)
                {
                    axeRect.anchoredPosition = new Vector2(-140, -25);
                }
                else if (x == 3 && y == 4)
                {
                    axeRect.anchoredPosition = new Vector2(-100, -25);
                }
                else if (x == 4 && y == 4)
                {
                    axeRect.anchoredPosition = new Vector2(-60, -25);
                }
                else if (x == 5 && y == 4)
                {
                    axeRect.anchoredPosition = new Vector2(-20, -25);
                }
                else if (x == 6 && y == 4)
                {
                    axeRect.anchoredPosition = new Vector2(20, -25);
                }
                else if (x == 7 && y == 4)
                {
                    axeRect.anchoredPosition = new Vector2(60, -25);
                }
                else if (x == 8 && y == 4)
                {
                    axeRect.anchoredPosition = new Vector2(100, -25);
                }
                else if (x == 9 && y == 4)
                {
                    axeRect.anchoredPosition = new Vector2(140, -25);
                }
                else if (x == 10 && y == 4)
                {
                    axeRect.anchoredPosition = new Vector2(180, -25);
                }
            }
            else if (axeRect.anchoredPosition.y > -14)
            {
                if (axeRect.anchoredPosition.x < -20)
                {
                    x = 1;
                }
                else if (axeRect.anchoredPosition.x < 20)
                {
                    x = 2;
                }
                else if (axeRect.anchoredPosition.x > 19)
                {
                    x = 3;
                }
                if (axeRect.anchoredPosition.y < 70)
                {
                    y = 1;
                }
                else if (axeRect.anchoredPosition.y < 110)
                {
                    y = 2;
                }
                else if (axeRect.anchoredPosition.y > 109)
                {
                    y = 3;
                }

                if (x == 1 && y == 1)
                {
                    axeRect.anchoredPosition = new Vector2(-40, 50);
                }

                else if (x == 2 && y == 1)
                {
                    axeRect.anchoredPosition = new Vector2(0, 50);
                }

                else if (x == 3 && y == 1)
                {
                    axeRect.anchoredPosition = new Vector2(40, 50);
                }
                if (x == 1 && y == 2)
                {
                    axeRect.anchoredPosition = new Vector2(-40, 90);
                }

                else if (x == 2 && y == 2)
                {
                    axeRect.anchoredPosition = new Vector2(0, 90);
                }

                else if (x == 3 && y == 2)
                {
                    axeRect.anchoredPosition = new Vector2(40, 90);
                }
                if (x == 1 && y == 3)
                {
                    axeRect.anchoredPosition = new Vector2(-40, 130);
                }

                else if (x == 2 && y == 3)
                {
                    axeRect.anchoredPosition = new Vector2(0, 130);
                }

                else if (x == 3 && y == 3)
                {
                    axeRect.anchoredPosition = new Vector2(40, 130);
                    
                }
            }
        }
    }

    private void FixedUpdate()
    {
        if (axeAnimation == true)
        {
            axeInUse = true;
            if (axeAngle < 30)
            {
                if (axeAngle >= 15)
                {
                    axeObject.transform.Rotate(new Vector3(0, 0, 6));
                }
                else
                {
                    axeObject.transform.Rotate(new Vector3(0, 0, -6));
                }
                axeAngle+=1;
            }

            if (axeAngle >= 30)
            {
                axeAnimation = false;
                axeInUse = false;
                axeAngle = 0;
            }
        }
    }

    public void AxeFollowMouse()
    {
        if (startTrack == false)
        {
            startTrack = true;
        }
        else
        {
            startTrack = false;
        }
    }
}
