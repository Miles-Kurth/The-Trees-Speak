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
    public bool original = false;
    public bool justHeld = false;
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
                if (x == 1 && y == 1 && InvController.inventory1 && !original)
                {
                    x += 1;
                }
                else if (x == 2 && y == 1 && InvController.inventory2 && !original)
                {
                    x += 1;
                }
                else if (x == 3 && y == 1 && InvController.inventory3  && !original)
                {
                    x += 1;
                }
                else if (x == 4 && y == 1 && InvController.inventory4   && !original)
                {
                    x += 1;
                }
                else if (x == 5 && y == 1 && InvController.inventory5   && !original)
                {
                    x += 1;
                }
                else if (x == 6 && y == 1 && InvController.inventory6    && !original)
                {
                    x += 1;
                }
                else if (x == 7 && y == 1 && InvController.inventory7    && !original)
                {
                    x += 1;
                }
                else if (x == 8 && y == 1 && InvController.inventory8     && !original)
                {
                    x += 1;
                }
                else if (x == 9 && y == 1 && InvController.inventory9      && !original)
                {
                    x += 1;
                }
                else if (x == 10 && y == 1 && InvController.inventory10      && !original)
                {
                    x = 1;
                    y += 1;
                }
                else if (x == 1 && y == 2 && InvController.inventory11   && !original)
                {
                    x += 1;
                }
                else if (x == 2 && y == 2 && InvController.inventory12    && !original)
                {
                    x += 1;
                }
                else if (x == 3 && y == 2 && InvController.inventory13    && !original)
                {
                    x += 1;
                }
                else if (x == 4 && y == 2 && InvController.inventory14    && !original)
                {
                    x += 1;
                }
                else if (x == 5 && y == 2 && InvController.inventory15     && !original)
                {
                    x += 1;
                }
                else if (x == 6 && y == 2 && InvController.inventory16      && !original)
                {
                    x += 1;
                }
                else if (x == 7 && y == 2 && InvController.inventory17      && !original)
                {
                    x += 1;
                }
                else if (x == 8 && y == 2 && InvController.inventory18      && !original)
                {
                    x += 1;
                }
                else if (x == 9 && y == 2 && InvController.inventory19      && !original)
                {
                    x += 1;
                }
                else if (x == 10 && y == 2 && InvController.inventory20      && !original)
                {
                    x = 1;
                    y += 1;
                }
                else if (x == 1 && y == 3 && InvController.inventory21 && !original)
                {
                    x += 1;
                }
                else if (x == 2 && y == 3 && InvController.inventory22  && !original)
                {
                    x += 1;
                }
                else if (x == 3 && y == 3 && InvController.inventory23   && !original)
                {
                    x += 1;
                }
                else if (x == 4 && y == 3 && InvController.inventory24    && !original)
                {
                    x += 1;
                }
                else if (x == 5 && y == 3 && InvController.inventory25    && !original)
                {
                    x += 1;
                }
                else if (x == 6 && y == 3 && InvController.inventory26      && !original)
                {
                    x += 1;
                }
                else if (x == 7 && y == 3 && InvController.inventory27      && !original)
                {
                    x += 1;
                }
                else if (x == 8 && y == 3 && InvController.inventory28      && !original)
                {
                    x += 1;
                }
                else if (x == 9 && y == 3 && InvController.inventory29       && !original)
                {
                    x += 1;
                }
                else if (x == 10 && y == 3 && InvController.inventory30        && !original)
                {
                    x = 1;
                    y += 1;
                }
                else if (x == 1 && y == 4 && InvController.inventory31 && !original)
                {
                    x += 1;
                }
                else if (x == 2 && y == 4 && InvController.inventory32 && !original)
                {
                    x += 1;
                }
                else if (x == 3 && y == 4 && InvController.inventory33 && !original)
                {
                    x += 1;
                }
                else if (x == 4 && y == 4 && InvController.inventory34 && !original)
                {
                    x += 1;
                }
                else if (x == 5 && y == 4 && InvController.inventory35 && !original)
                {
                    x += 1;
                }
                else if (x == 6 && y == 4 && InvController.inventory36 && !original)
                {
                    x += 1;
                }
                else if (x == 7 && y == 4 && InvController.inventory37 && !original)
                {
                    x += 1;
                }
                else if (x == 8 && y == 4 && InvController.inventory38 && !original)
                {
                    x += 1;
                }
                else if (x == 9 && y == 4 && InvController.inventory39 && !original)
                {
                    x += 1;
                }
                else if (x == 10 && y == 4 && InvController.inventory40 && !original)
                {
                    x = 1;
                    y = 1;
                }
                if (x == 1 && y == 1 && !InvController.inventory1)
                {
                    original = true;
                    InvController.inventory1 = true;
                    axeRect.anchoredPosition = new Vector2(-180, -145);
                }
                else if (x == 2 && y == 1 && !InvController.inventory2)
                {
                    original = true;
                    InvController.inventory2 = true;
                    axeRect.anchoredPosition = new Vector2(-140, -145);
                }
                else if (x == 3 && y == 1  && !InvController.inventory3)
                {
                    original = true;
                    InvController.inventory3 = true;
                    axeRect.anchoredPosition = new Vector2(-100, -145);
                }
                else if (x == 4 && y == 1  && !InvController.inventory4)
                {
                    original = true;
                    InvController.inventory4 = true;
                    axeRect.anchoredPosition = new Vector2(-60, -145);
                }
                else if (x == 5 && y == 1   && !InvController.inventory5)
                {
                    original = true;
                    InvController.inventory5 = true;
                    axeRect.anchoredPosition = new Vector2(-20, -145);
                }
                else if (x == 6 && y == 1    && !InvController.inventory6)
                {
                    original = true;
                    InvController.inventory6 = true;
                    axeRect.anchoredPosition = new Vector2(20, -145);
                }
                else if (x == 7 && y == 1    && !InvController.inventory7)
                {
                    original = true;
                    InvController.inventory7 = true;
                    axeRect.anchoredPosition = new Vector2(60, -145);
                }
                else if (x == 8 && y == 1     && !InvController.inventory8)
                {
                    original = true;
                    InvController.inventory8 = true;
                    axeRect.anchoredPosition = new Vector2(100, -145);
                }
                else if (x == 9 && y == 1      && !InvController.inventory9)
                {
                    original = true;
                    InvController.inventory9 = true;
                    axeRect.anchoredPosition = new Vector2(140, -145);
                }
                else if (x == 10 && y == 1    && !InvController.inventory10)
                {
                    original = true;
                    InvController.inventory10 = true;
                    axeRect.anchoredPosition = new Vector2(180, -145);
                }

                if (x == 1 && y == 2  && !InvController.inventory11)
                {
                    original = true;
                    InvController.inventory11 = true;
                    axeRect.anchoredPosition = new Vector2(-180, -105);
                }
                else if (x == 2 && y == 2   && !InvController.inventory12)
                {
                    original = true;
                    InvController.inventory12 = true;
                    axeRect.anchoredPosition = new Vector2(-140, -105);
                }
                else if (x == 3 && y == 2    && !InvController.inventory13)
                {
                    original = true;
                    InvController.inventory13 = true;
                    axeRect.anchoredPosition = new Vector2(-100, -105);
                }
                else if (x == 4 && y == 2    && !InvController.inventory14)
                {
                    original = true;
                    InvController.inventory14 = true;
                    axeRect.anchoredPosition = new Vector2(-60, -105);
                }
                else if (x == 5 && y == 2     && !InvController.inventory15)
                {
                    original = true;
                    InvController.inventory15 = true;
                    axeRect.anchoredPosition = new Vector2(-20, -105);
                }
                else if (x == 6 && y == 2      && !InvController.inventory16)
                {
                    original = true;
                    InvController.inventory16 = true;
                    axeRect.anchoredPosition = new Vector2(20, -105);
                }
                else if (x == 7 && y == 2    && !InvController.inventory17)
                {
                    original = true;
                    InvController.inventory17 = true;
                    axeRect.anchoredPosition = new Vector2(60, -105);
                }
                else if (x == 8 && y == 2      && !InvController.inventory18)
                {
                    original = true;
                    InvController.inventory18 = true;
                    axeRect.anchoredPosition = new Vector2(100, -105);
                }
                else if (x == 9 && y == 2      && !InvController.inventory19)
                {
                    original = true;
                    InvController.inventory19 = true;
                    axeRect.anchoredPosition = new Vector2(140, -105);
                }
                else if (x == 10 && y == 2    && !InvController.inventory20)
                {
                    original = true;
                    InvController.inventory20 = true;
                    axeRect.anchoredPosition = new Vector2(180, -105);
                }
                if (x == 1 && y == 3   && !InvController.inventory21)
                {
                    original = true;
                    InvController.inventory21 = true;
                    axeRect.anchoredPosition = new Vector2(-180, -65);
                }
                else if (x == 2 && y == 3    && !InvController.inventory22)
                {
                    original = true;
                    InvController.inventory22 = true;
                    axeRect.anchoredPosition = new Vector2(-140, -65);
                }
                else if (x == 3 && y == 3    && !InvController.inventory23)
                {
                    original = true;
                    InvController.inventory23 = true;
                    axeRect.anchoredPosition = new Vector2(-100, -65);
                }
                else if (x == 4 && y == 3     && !InvController.inventory24)
                {
                    original = true;
                    InvController.inventory24 = true;
                    axeRect.anchoredPosition = new Vector2(-60, -65);
                }
                else if (x == 5 && y == 3     && !InvController.inventory25)
                {
                    original = true;
                    InvController.inventory25 = true;
                    axeRect.anchoredPosition = new Vector2(-20, -65);
                }
                else if (x == 6 && y == 3      && !InvController.inventory26)
                {
                    original = true;
                    InvController.inventory26 = true;
                    axeRect.anchoredPosition = new Vector2(20, -65);
                }
                else if (x == 7 && y == 3      && !InvController.inventory27)
                {
                    original = true;
                    InvController.inventory27 = true;
                    axeRect.anchoredPosition = new Vector2(60, -65);
                }
                else if (x == 8 && y == 3    && !InvController.inventory28)
                {
                    original = true;
                    InvController.inventory28 = true;
                    axeRect.anchoredPosition = new Vector2(100, -65);
                }
                else if (x == 9 && y == 3     && !InvController.inventory29)
                {
                    original = true;
                    InvController.inventory29 = true;
                    axeRect.anchoredPosition = new Vector2(140, -65);
                }
                else if (x == 10 && y == 3      && !InvController.inventory30)
                {
                    original = true;
                    InvController.inventory30 = true;
                    axeRect.anchoredPosition = new Vector2(180, -65);
                }

                if (x == 1 && y == 4 && !InvController.inventory31)
                {
                    original = true;
                    InvController.inventory31 = true;
                    axeRect.anchoredPosition = new Vector2(-180, -25);
                }
                else if (x == 2 && y == 4 && !InvController.inventory32)
                {
                    original = true;
                    InvController.inventory32 = true;
                    axeRect.anchoredPosition = new Vector2(-140, -25);
                }
                else if (x == 3 && y == 4 && !InvController.inventory33)
                {
                    original = true;
                    InvController.inventory33 = true;
                    axeRect.anchoredPosition = new Vector2(-100, -25);
                }
                else if (x == 4 && y == 4 && !InvController.inventory34)
                {
                    original = true;
                    InvController.inventory34 = true;
                    axeRect.anchoredPosition = new Vector2(-60, -25);
                }
                else if (x == 5 && y == 4 && !InvController.inventory35)
                {
                    original = true;
                    InvController.inventory35 = true;
                    axeRect.anchoredPosition = new Vector2(-20, -25);
                }
                else if (x == 6 && y == 4 && !InvController.inventory36)
                {
                    original = true;
                    InvController.inventory36 = true;
                    axeRect.anchoredPosition = new Vector2(20, -25);
                }
                else if (x == 7 && y == 4 && !InvController.inventory37)
                {
                    original = true;
                    InvController.inventory37 = true;
                    axeRect.anchoredPosition = new Vector2(60, -25);
                }
                else if (x == 8 && y == 4 && !InvController.inventory38)
                {
                    original = true;
                    InvController.inventory38 = true;
                    axeRect.anchoredPosition = new Vector2(100, -25);
                }
                else if (x == 9 && y == 4 && !InvController.inventory39)
                {
                    original = true;
                    InvController.inventory39 = true;
                    axeRect.anchoredPosition = new Vector2(140, -25);
                }
                else if (x == 10 && y == 4 && !InvController.inventory40)
                {
                    original = true;
                    InvController.inventory40 = true;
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
        if (startTrack == false && !InvController.holding)
        {
            justHeld = true;
            InvController.holding = true;
            startTrack = true;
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
            original = false;
        }
        else
        {
            startTrack = false;
            if (justHeld)
            {
                InvController.holding = false;
                justHeld = false;
            }
        }
    }
}
