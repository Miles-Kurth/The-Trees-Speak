using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using System.Collections;
public class Item2 : MonoBehaviour
{
    public Button AppleButton;
    public RectTransform AppleRect;
    public Image Inv;
    public bool isHeld = false;
    private bool startTrack = false;
    private bool hasClicked = false;

    public static int x = 0;
    private int y = 0;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        AppleButton.image.enabled = false;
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
            if (Mouse.current.leftButton.wasPressedThisFrame)
            {
                Hunger.hunger += 1000;
            }
        }
        if (AppleRect.anchoredPosition.y == -145)
        {
            AppleButton.image.enabled = true;
        }
        else if (Inv.enabled == false)
        {
            AppleButton.image.enabled = false;
        }
        if (startTrack == true)
        {
            float mouseX = Mouse.current.position.ReadValue().x;
            float mouseY = Mouse.current.position.ReadValue().y;
            AppleRect.anchoredPosition = new Vector2((float)(mouseX * 0.417)-400, (float)(mouseY * 0.417)-225);
        }

        if (hasClicked == true && startTrack == false)
        {
            if (AppleRect.anchoredPosition.y < -15)
            {


                if (AppleRect.anchoredPosition.x < -160)
                {
                    x = 1;
                }
                else if (AppleRect.anchoredPosition.x < -120)
                {
                    x = 2;
                }
                else if (AppleRect.anchoredPosition.x < -80)
                {
                    x = 3;
                }
                else if (AppleRect.anchoredPosition.x < -40)
                {
                    x = 4;
                }
                else if (AppleRect.anchoredPosition.x < 0)
                {
                    x = 5;
                }
                else if (AppleRect.anchoredPosition.x < 40)
                {
                    x = 6;
                }
                else if (AppleRect.anchoredPosition.x < 80)
                {
                    x = 7;
                }
                else if (AppleRect.anchoredPosition.x < 120)
                {
                    x = 8;
                }
                else if (AppleRect.anchoredPosition.x < 160)
                {
                    x = 9;
                }
                else if (AppleRect.anchoredPosition.x > 159)
                {
                    x = 10;
                }

                if (AppleRect.anchoredPosition.y < -125)
                {
                    y = 1;
                }
                else if (AppleRect.anchoredPosition.y < -85)
                {
                    y = 2;
                }
                else if (AppleRect.anchoredPosition.y < -45)
                {
                    y = 3;
                }
                else if (AppleRect.anchoredPosition.y > -46)
                {
                    y = 4;
                }

                if (x == 1 && y == 1 && !InvController.inventory1)
                {
                    InvController.inventory1 = true;
                    AppleRect.anchoredPosition = new Vector2(-180, -145);
                }
                else if (x == 2 && y == 1 && !InvController.inventory2)
                {
                    InvController.inventory2 = true;
                    AppleRect.anchoredPosition = new Vector2(-140, -145);
                }
                else if (x == 3 && y == 1  && !InvController.inventory3)
                {
                    InvController.inventory3 = true;
                    AppleRect.anchoredPosition = new Vector2(-100, -145);
                }
                else if (x == 4 && y == 1  && !InvController.inventory4)
                {
                    InvController.inventory4 = true;
                    AppleRect.anchoredPosition = new Vector2(-60, -145);
                }
                else if (x == 5 && y == 1   && !InvController.inventory5)
                {
                    InvController.inventory5 = true;
                    AppleRect.anchoredPosition = new Vector2(-20, -145);
                }
                else if (x == 6 && y == 1    && !InvController.inventory6)
                {
                    InvController.inventory6 = true;
                    AppleRect.anchoredPosition = new Vector2(20, -145);
                }
                else if (x == 7 && y == 1    && !InvController.inventory7)
                {
                    InvController.inventory7 = true;
                    AppleRect.anchoredPosition = new Vector2(60, -145);
                }
                else if (x == 8 && y == 1     && !InvController.inventory8)
                {
                    InvController.inventory8 = true;
                    AppleRect.anchoredPosition = new Vector2(100, -145);
                }
                else if (x == 9 && y == 1      && !InvController.inventory9)
                {
                    InvController.inventory9 = true;
                    AppleRect.anchoredPosition = new Vector2(140, -145);
                }
                else if (x == 10 && y == 1    && !InvController.inventory10)
                {
                    InvController.inventory10 = true;
                    AppleRect.anchoredPosition = new Vector2(180, -145);
                }

                if (x == 1 && y == 2  && !InvController.inventory11)
                {
                    InvController.inventory11 = true;
                    AppleRect.anchoredPosition = new Vector2(-180, -105);
                }
                else if (x == 2 && y == 2   && !InvController.inventory12)
                {
                    InvController.inventory12 = true;
                    AppleRect.anchoredPosition = new Vector2(-140, -105);
                }
                else if (x == 3 && y == 2    && !InvController.inventory13)
                {
                    InvController.inventory13 = true;
                    AppleRect.anchoredPosition = new Vector2(-100, -105);
                }
                else if (x == 4 && y == 2    && !InvController.inventory14)
                {
                    InvController.inventory14 = true;
                    AppleRect.anchoredPosition = new Vector2(-60, -105);
                }
                else if (x == 5 && y == 2     && !InvController.inventory15)
                {
                    InvController.inventory15 = true;
                    AppleRect.anchoredPosition = new Vector2(-20, -105);
                }
                else if (x == 6 && y == 2      && !InvController.inventory16)
                {
                    InvController.inventory16 = true;
                    AppleRect.anchoredPosition = new Vector2(20, -105);
                }
                else if (x == 7 && y == 2    && !InvController.inventory17)
                {
                    InvController.inventory17 = true;
                    AppleRect.anchoredPosition = new Vector2(60, -105);
                }
                else if (x == 8 && y == 2      && !InvController.inventory18)
                {
                    InvController.inventory18 = true;
                    AppleRect.anchoredPosition = new Vector2(100, -105);
                }
                else if (x == 9 && y == 2      && !InvController.inventory19)
                {
                    InvController.inventory19 = true;
                    AppleRect.anchoredPosition = new Vector2(140, -105);
                }
                else if (x == 10 && y == 2    && !InvController.inventory20)
                {
                    InvController.inventory20 = true;
                    AppleRect.anchoredPosition = new Vector2(180, -105);
                }

                if (x == 1 && y == 3   && !InvController.inventory21)
                {
                    InvController.inventory21 = true;
                    AppleRect.anchoredPosition = new Vector2(-180, -65);
                }
                else if (x == 2 && y == 3    && !InvController.inventory22)
                {
                    InvController.inventory22 = true;
                    AppleRect.anchoredPosition = new Vector2(-140, -65);
                }
                else if (x == 3 && y == 3    && !InvController.inventory23)
                {
                    InvController.inventory23 = true;
                    AppleRect.anchoredPosition = new Vector2(-100, -65);
                }
                else if (x == 4 && y == 3     && !InvController.inventory24)
                {
                    InvController.inventory24 = true;
                    AppleRect.anchoredPosition = new Vector2(-60, -65);
                }
                else if (x == 5 && y == 3     && !InvController.inventory25)
                {
                    InvController.inventory25 = true;
                    AppleRect.anchoredPosition = new Vector2(-20, -65);
                }
                else if (x == 6 && y == 3      && !InvController.inventory26)
                {
                    InvController.inventory26 = true;
                    AppleRect.anchoredPosition = new Vector2(20, -65);
                }
                else if (x == 7 && y == 3      && !InvController.inventory27)
                {
                    InvController.inventory27 = true;
                    AppleRect.anchoredPosition = new Vector2(60, -65);
                }
                else if (x == 8 && y == 3    && !InvController.inventory28)
                {
                    InvController.inventory28 = true;
                    AppleRect.anchoredPosition = new Vector2(100, -65);
                }
                else if (x == 9 && y == 3     && !InvController.inventory29)
                {
                    InvController.inventory29 = true;
                    AppleRect.anchoredPosition = new Vector2(140, -65);
                }
                else if (x == 10 && y == 3      && !InvController.inventory30)
                {
                    InvController.inventory30 = true;
                    AppleRect.anchoredPosition = new Vector2(180, -65);
                }

                if (x == 1 && y == 4 && !InvController.inventory31)
                {
                    InvController.inventory31 = true;
                    AppleRect.anchoredPosition = new Vector2(-180, -25);
                }
                else if (x == 2 && y == 4 && !InvController.inventory32)
                {
                    InvController.inventory32 = true;
                    AppleRect.anchoredPosition = new Vector2(-140, -25);
                }
                else if (x == 3 && y == 4 && !InvController.inventory33)
                {
                    InvController.inventory33 = true;
                    AppleRect.anchoredPosition = new Vector2(-100, -25);
                }
                else if (x == 4 && y == 4 && !InvController.inventory34)
                {
                    InvController.inventory34 = true;
                    AppleRect.anchoredPosition = new Vector2(-60, -25);
                }
                else if (x == 5 && y == 4 && !InvController.inventory35)
                {
                    InvController.inventory35 = true;
                    AppleRect.anchoredPosition = new Vector2(-20, -25);
                }
                else if (x == 6 && y == 4 && !InvController.inventory36)
                {
                    InvController.inventory36 = true;
                    AppleRect.anchoredPosition = new Vector2(20, -25);
                }
                else if (x == 7 && y == 4 && !InvController.inventory37)
                {
                    InvController.inventory37 = true;
                    AppleRect.anchoredPosition = new Vector2(60, -25);
                }
                else if (x == 8 && y == 4 && !InvController.inventory38)
                {
                    InvController.inventory38 = true;
                    AppleRect.anchoredPosition = new Vector2(100, -25);
                }
                else if (x == 9 && y == 4 && !InvController.inventory39)
                {
                    InvController.inventory39 = true;
                    AppleRect.anchoredPosition = new Vector2(140, -25);
                }
                else if (x == 10 && y == 4 && !InvController.inventory40)
                {
                    InvController.inventory40 = true;
                    AppleRect.anchoredPosition = new Vector2(180, -25);
                }
            }
            else if (AppleRect.anchoredPosition.y > -14)
            {
                if (AppleRect.anchoredPosition.x < -20)
                {
                    x = 1;
                }
                else if (AppleRect.anchoredPosition.x < 20)
                {
                    x = 2;
                }
                else if (AppleRect.anchoredPosition.x > 19)
                {
                    x = 3;
                }
                if (AppleRect.anchoredPosition.y < 70)
                {
                    y = 1;
                }
                else if (AppleRect.anchoredPosition.y < 110)
                {
                    y = 2;
                }
                else if (AppleRect.anchoredPosition.y > 109)
                {
                    y = 3;
                }

                if (x == 1 && y == 1)
                {
                    AppleRect.anchoredPosition = new Vector2(-40, 50);
                }

                else if (x == 2 && y == 1)
                {
                    AppleRect.anchoredPosition = new Vector2(0, 50);
                }

                else if (x == 3 && y == 1)
                {
                    AppleRect.anchoredPosition = new Vector2(40, 50);
                }
                if (x == 1 && y == 2)
                {
                    AppleRect.anchoredPosition = new Vector2(-40, 90);
                }

                else if (x == 2 && y == 2)
                {
                    AppleRect.anchoredPosition = new Vector2(0, 90);
                }

                else if (x == 3 && y == 2)
                {
                    AppleRect.anchoredPosition = new Vector2(40, 90);
                }
                if (x == 1 && y == 3)
                {
                    AppleRect.anchoredPosition = new Vector2(-40, 130);
                }

                else if (x == 2 && y == 3)
                {
                    AppleRect.anchoredPosition = new Vector2(0, 130);
                }

                else if (x == 3 && y == 3)
                {
                    AppleRect.anchoredPosition = new Vector2(40, 130);
                    
                }
            }
        }
    }

    public void Apple()
    {
        if (startTrack == true)
        {
            startTrack = false;
            if (x == 1 && y == 1)
            {
                InvController.inventory1 = false;
            }
            else if (x == 2 && y == 1)
            {
                InvController.inventory2 = false;
            }
            else if (x == 3 && y == 1)
            {
                InvController.inventory3 = false;
            }
            else if (x == 4 && y == 1)
            {
                InvController.inventory4 = false;
            }
            else if (x == 5 && y == 1)
            {
                InvController.inventory5 = false;
            }
            else if (x == 6 && y == 1)
            {
                InvController.inventory6 = false;
            }
            else if (x == 7 && y == 1)
            {
                InvController.inventory7 = false;
            }
            else if (x == 8 && y == 1)
            {
                InvController.inventory8 = false;
            }
            else if (x == 9 && y == 1)
            {
                InvController.inventory9 = false;
            }
            else if (x == 10 && y == 1)
            {
                InvController.inventory10 = false;
            }
            else if (x == 1 && y == 2)
            {
                InvController.inventory11 = false;
            }
            else if (x == 2 && y == 2)
            {
                InvController.inventory12 = false;
            }
            else if (x == 3 && y == 2)
            {
                InvController.inventory13 = false;
            }
            else if (x == 4 && y == 2)
            {
                InvController.inventory14 = false;
            }
            else if (x == 5 && y == 2)
            {
                InvController.inventory15 = false;
            }
            else if (x == 6 && y == 2)
            {
                InvController.inventory16 = false;
            }
            else if (x == 7 && y == 2)
            {
                InvController.inventory17 = false;
            }
            else if (x == 8 && y == 2)
            {
                InvController.inventory18 = false;
            }
            else if (x == 9 && y == 2)
            {
                InvController.inventory19 = false;
            }
            else if (x == 10 && y == 2)
            {
                InvController.inventory20 = false;
            }
            else if (x == 1 && y == 3)
            {
                InvController.inventory21 = false;
            }
            else if (x == 2 && y == 3)
            {
                InvController.inventory22 = false;
            }
            else if (x == 3 && y == 3)
            {
                InvController.inventory23 = false;
            }
            else if (x == 4 && y == 3)
            {
                InvController.inventory24 = false;
            }
            else if (x == 5 && y == 3)
            {
                InvController.inventory25 = false;
            }
            else if (x == 6 && y == 3)
            {
                InvController.inventory26 = false;
            }
            else if (x == 7 && y == 3)
            {
                InvController.inventory27 = false;
            }
            else if (x == 8 && y == 3)
            {
                InvController.inventory28 = false;
            }
            else if (x == 9 && y == 3)
            {
                InvController.inventory29 = false;
            }
            else if (x == 10 && y == 3)
            {
                InvController.inventory30 = false;
            }
            else if (x == 1 && y == 4)
            {
                InvController.inventory31 = false;
            }
            else if (x == 2 && y == 4)
            {
                InvController.inventory32 = false;
            }
            else if (x == 3 && y == 4)
            {
                InvController.inventory33 = false;
            }
            else if (x == 4 && y == 4)
            {
                InvController.inventory34 = false;
            }
            else if (x == 5 && y == 4)
            {
                InvController.inventory35 = false;
            }
            else if (x == 6 && y == 4)
            {
                InvController.inventory36 = false;
            }
            else if (x == 7 && y == 4)
            {
                InvController.inventory37 = false;
            }
            else if (x == 8 && y == 4)
            {
                InvController.inventory38 = false;
            }
            else if (x == 9 && y == 4)
            {
                InvController.inventory39 = false;
            }
            else if (x == 10 && y == 4)
            {
                InvController.inventory40 = false;
            }
        }
        else
        {
            startTrack = true;
            hasClicked = true;
        }
    }
}
