using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;
public class Inventory : MonoBehaviour
{
    public Control control;
    
    public Image Inv;

    public Image Heart1;
    public Image Heart2;
    public Image Heart3;
    public Image Heart4;
    public Image Heart5;
    public Image Heart6;
    public Image Heart7;
    public Image Heart8;
    public Image Heart9;
    public Image Heart10;

    public Image Hunger1;
    public Image Hunger2;
    public Image Hunger3;
    public Image Hunger4;
    public Image Hunger5;
    public Image Hunger6;
    public Image Hunger7;
    public Image Hunger8;
    public Image Hunger9;
    public Image Hunger10;

    public Image Stamina;
    public Image Unchange;
    public Image Inventory1;
    public Image Inventory2;
    public Image Inventory3;
    public Image Inventory4;
    public Image Inventory5;
    public Image Inventory6;
    public Image Inventory7;
    public Image Inventory8;
    public Image Inventory9;
    public Image Inventory10;
    public static Image GInventory1;
    public static Image GInventory2;
    public static Image GInventory3;
    public static Image GInventory4;
    public static Image GInventory5;
    public static Image GInventory6;
    public static Image GInventory7;
    public static Image GInventory8;
    public static Image GInventory9;
    public static Image GInventory10;
    public Image Inventory11;
    public Image Inventory12;
    public Image Inventory13;
    public Image Inventory14;
    public Image Inventory15;
    public Image Inventory16;
    public Image Inventory17;
    public Image Inventory18;
    public Image Inventory19;
    public Image Inventory20;
    public Image Inventory21;
    public Image Inventory22;
    public Image Inventory23;
    public Image Inventory24;
    public Image Inventory25;
    public Image Inventory26;
    public Image Inventory27;
    public Image Inventory28;
    public Image Inventory29;
    public Image Inventory30;
    public Image Inventory31;
    public Image Inventory32;
    public Image Inventory33;
    public Image Inventory34;
    public Image Inventory35;
    public Image Inventory36;
    public Image Inventory37;
    public Image Inventory38;
    public Image Inventory39;
    public Image Inventory40;

    public Image Crafting1;
    public Image Crafting2;
    public Image Crafting3;
    public Image Crafting4;
    public Image Crafting5;
    public Image Crafting6;
    public Image Crafting7;
    public Image Crafting8;
    public Image Crafting9;

    public Image Result;

    public Button Dev;

    public TextMeshProUGUI DevText;

    public Image DevMenu;

    public Image Wood;

    public Sprite Highlight;
    public Sprite Normal;
    public static Sprite GHighlight;
    public Button Resume;
    public bool escapeKeyReleased = true;

    public bool escapeKeyTrack = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        GInventory1 = Inventory1;
        GInventory2 = Inventory2;
        GInventory3 = Inventory3;
        GInventory4 = Inventory4;
        GInventory5 = Inventory5;
        GInventory6 = Inventory6;
        GInventory7 = Inventory7;
        GInventory8 = Inventory8;
        GInventory9 = Inventory9;
        GInventory10 = Inventory10;
        GHighlight = Highlight;
        Inv.enabled = false;
        Inventory11.enabled = false;
        Inventory12.enabled = false;
        Inventory13.enabled = false;
        Inventory14.enabled = false;
        Inventory15.enabled = false;
        Inventory16.enabled = false;
        Inventory17.enabled = false;
        Inventory18.enabled = false;
        Inventory19.enabled = false;
        Inventory20.enabled = false;
        Inventory21.enabled = false;
        Inventory22.enabled = false;
        Inventory23.enabled = false;
        Inventory24.enabled = false;
        Inventory25.enabled = false;
        Inventory26.enabled = false;
        Inventory27.enabled = false;
        Inventory28.enabled = false;
        Inventory29.enabled = false;
        Inventory30.enabled = false;
        Inventory31.enabled = false;
        Inventory32.enabled = false;
        Inventory33.enabled = false;
        Inventory34.enabled = false;
        Inventory35.enabled = false;
        Inventory36.enabled = false;
        Inventory37.enabled = false;
        Inventory38.enabled = false;
        Inventory39.enabled = false;
        Inventory40.enabled = false;
        Crafting1.enabled = false;
        Crafting2.enabled = false;
        Crafting3.enabled = false;
        Crafting4.enabled = false;
        Crafting5.enabled = false;
        Crafting6.enabled = false;
        Crafting7.enabled = false;
        Crafting8.enabled = false;
        Crafting9.enabled = false;
        Result.enabled = false;
        Dev.enabled = false;
        Dev.image.enabled = false;
        DevText.enabled = false;
        DevMenu.enabled = false;
        Wood.enabled = false;
    }

    // Update is called once per frame
    void Update()
    {
        if (!Inventory11.enabled && !Resume.image.enabled)
        {
            if (Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame)
            {
                // Inventory Opens
                control.Pause();
                Cursor.lockState = CursorLockMode.None;
                Cursor.visible = true;
                Heart1.enabled = false;
                Heart2.enabled = false;
                Heart3.enabled = false;
                Heart4.enabled = false;
                Heart5.enabled = false;
                Heart6.enabled = false;
                Heart7.enabled = false;
                Heart8.enabled = false;
                Heart9.enabled = false;
                Heart10.enabled = false;
                Hunger1.enabled = false;
                Hunger2.enabled = false;
                Hunger3.enabled = false;
                Hunger4.enabled = false;
                Hunger5.enabled = false;
                Hunger6.enabled = false;
                Hunger7.enabled = false;
                Hunger8.enabled = false;
                Hunger9.enabled = false;
                Hunger10.enabled = false;
                Stamina.enabled = false;
                Unchange.enabled = false;
                Inventory11.enabled = true;
                Inventory12.enabled = true;
                Inventory13.enabled = true;
                Inventory14.enabled = true;
                Inventory15.enabled = true;
                Inventory16.enabled = true;
                Inventory17.enabled = true;
                Inventory18.enabled = true;
                Inventory19.enabled = true;
                Inventory20.enabled = true;
                Inventory21.enabled = true;
                Inventory22.enabled = true;
                Inventory23.enabled = true;
                Inventory24.enabled = true;
                Inventory25.enabled = true;
                Inventory26.enabled = true;
                Inventory27.enabled = true;
                Inventory28.enabled = true;
                Inventory29.enabled = true;
                Inventory30.enabled = true;
                Inventory31.enabled = true;
                Inventory32.enabled = true;
                Inventory33.enabled = true;
                Inventory34.enabled = true;
                Inventory35.enabled = true;
                Inventory36.enabled = true;
                Inventory37.enabled = true;
                Inventory38.enabled = true;
                Inventory39.enabled = true;
                Inventory40.enabled = true;
                Crafting1.enabled = true;
                Crafting2.enabled = true;
                Crafting3.enabled = true;
                Crafting4.enabled = true;
                Crafting5.enabled = true;
                Crafting6.enabled = true;
                Crafting7.enabled = true;
                Crafting8.enabled = true;
                Crafting9.enabled = true;
                Result.enabled = true;
                Dev.enabled = true;
                Dev.image.enabled = true;
                DevText.enabled = true;
                DevMenu.enabled = true;
            }
        }
        // Inventory Closes
        else{
            if (Keyboard.current != null && (Keyboard.current.escapeKey.wasPressedThisFrame || Keyboard.current.eKey.wasPressedThisFrame))
            {
                if (Resume.image.enabled == false)
                {
                    control.Resume();
                    Cursor.lockState = CursorLockMode.Locked;
                    Cursor.visible = false;
                }
                escapeKeyTrack = true;
                escapeKeyReleased = false;
                Inv.enabled = false;
                Heart1.enabled = true;
                Heart2.enabled = true;
                Heart3.enabled = true;
                Heart4.enabled = true;
                Heart5.enabled = true;
                Heart6.enabled = true;
                Heart7.enabled = true;
                Heart8.enabled = true;
                Heart9.enabled = true;
                Heart10.enabled = true;
                Hunger1.enabled = true;
                Hunger2.enabled = true;
                Hunger3.enabled = true;
                Hunger4.enabled = true;
                Hunger5.enabled = true;
                Hunger6.enabled = true;
                Hunger7.enabled = true;
                Hunger8.enabled = true;
                Hunger9.enabled = true;
                Hunger10.enabled = true;
                Stamina.enabled = true;
                Unchange.enabled = true;
                Inventory11.enabled = false;
                Inventory12.enabled = false;
                Inventory13.enabled = false;
                Inventory14.enabled = false;
                Inventory15.enabled = false;
                Inventory16.enabled = false;
                Inventory17.enabled = false;
                Inventory18.enabled = false;
                Inventory19.enabled = false;
                Inventory20.enabled = false;
                Inventory21.enabled = false;
                Inventory22.enabled = false;
                Inventory23.enabled = false;
                Inventory24.enabled = false;
                Inventory25.enabled = false;
                Inventory26.enabled = false;
                Inventory27.enabled = false;
                Inventory28.enabled = false;
                Inventory29.enabled = false;
                Inventory30.enabled = false;
                Inventory31.enabled = false;
                Inventory32.enabled = false;
                Inventory33.enabled = false;
                Inventory34.enabled = false;
                Inventory35.enabled = false;
                Inventory36.enabled = false;
                Inventory37.enabled = false;
                Inventory38.enabled = false;
                Inventory39.enabled = false;
                Inventory40.enabled = false;
                Crafting1.enabled = false;
                Crafting2.enabled = false;
                Crafting3.enabled = false;
                Crafting4.enabled = false;
                Crafting5.enabled = false;
                Crafting6.enabled = false;
                Crafting7.enabled = false;
                Crafting8.enabled = false;
                Crafting9.enabled = false;
                Result.enabled = false;
                Dev.enabled = false;
                Dev.image.enabled = false;
                DevText.enabled = false;
                DevMenu.enabled = false;
                Wood.enabled = false;
                if (Wood.rectTransform.anchoredPosition.y == -220)
                {
                    Wood.enabled = true;
                }
            }

        }            
        

        if (Keyboard.current != null && Keyboard.current.digit1Key.wasPressedThisFrame)
        {
            Inventory1.sprite = Highlight;
            Inventory2.sprite = Normal;
            Inventory3.sprite = Normal;
            Inventory4.sprite = Normal;
            Inventory5.sprite = Normal;
            Inventory6.sprite = Normal;
            Inventory7.sprite = Normal;
            Inventory8.sprite = Normal;
            Inventory9.sprite = Normal;
            Inventory10.sprite = Normal;
        }
        if (Keyboard.current != null && Keyboard.current.digit2Key.wasPressedThisFrame)
        {
            Inventory1.sprite = Normal;
            Inventory2.sprite = Highlight;
            Inventory3.sprite = Normal;
            Inventory4.sprite = Normal;
            Inventory5.sprite = Normal;
            Inventory6.sprite = Normal;
            Inventory7.sprite = Normal;
            Inventory8.sprite = Normal;
            Inventory9.sprite = Normal;
            Inventory10.sprite = Normal;
        }
        if (Keyboard.current != null && Keyboard.current.digit3Key.wasPressedThisFrame)
        {
            Inventory1.sprite = Normal;
            Inventory2.sprite = Normal;
            Inventory3.sprite = Highlight;
            Inventory4.sprite = Normal;
            Inventory5.sprite = Normal;
            Inventory6.sprite = Normal;
            Inventory7.sprite = Normal;
            Inventory8.sprite = Normal;
            Inventory9.sprite = Normal;
            Inventory10.sprite = Normal;
        }
        if (Keyboard.current != null && Keyboard.current.digit4Key.wasPressedThisFrame)
        {
            Inventory1.sprite = Normal;
            Inventory2.sprite = Normal;
            Inventory3.sprite = Normal;
            Inventory4.sprite = Highlight;
            Inventory5.sprite = Normal;
            Inventory6.sprite = Normal;
            Inventory7.sprite = Normal;
            Inventory8.sprite = Normal;
            Inventory9.sprite = Normal;
            Inventory10.sprite = Normal;
        }
        if (Keyboard.current != null && Keyboard.current.digit5Key.wasPressedThisFrame)
        {
            Inventory1.sprite = Normal;
            Inventory2.sprite = Normal;
            Inventory3.sprite = Normal;
            Inventory4.sprite = Normal;
            Inventory5.sprite = Highlight;
            Inventory6.sprite = Normal;
            Inventory7.sprite = Normal;
            Inventory8.sprite = Normal;
            Inventory9.sprite = Normal;
            Inventory10.sprite = Normal;
        }
        if (Keyboard.current != null && Keyboard.current.digit6Key.wasPressedThisFrame)
        {
            Inventory1.sprite = Normal;
            Inventory2.sprite = Normal;
            Inventory3.sprite = Normal;
            Inventory4.sprite = Normal;
            Inventory5.sprite = Normal;
            Inventory6.sprite = Highlight;
            Inventory7.sprite = Normal;
            Inventory8.sprite = Normal;
            Inventory9.sprite = Normal;
            Inventory10.sprite = Normal;
        }
        if (Keyboard.current != null && Keyboard.current.digit7Key.wasPressedThisFrame)
        {
            Inventory1.sprite = Normal;
            Inventory2.sprite = Normal;
            Inventory3.sprite = Normal;
            Inventory4.sprite = Normal;
            Inventory5.sprite = Normal;
            Inventory6.sprite = Normal;
            Inventory7.sprite = Highlight;
            Inventory8.sprite = Normal;
            Inventory9.sprite = Normal;
            Inventory10.sprite = Normal;
        }
        if (Keyboard.current != null && Keyboard.current.digit8Key.wasPressedThisFrame)
        {
            Inventory1.sprite = Normal;
            Inventory2.sprite = Normal;
            Inventory3.sprite = Normal;
            Inventory4.sprite = Normal;
            Inventory5.sprite = Normal;
            Inventory6.sprite = Normal;
            Inventory7.sprite = Normal;
            Inventory8.sprite = Highlight;
            Inventory9.sprite = Normal;
            Inventory10.sprite = Normal;
        }
        if (Keyboard.current != null && Keyboard.current.digit9Key.wasPressedThisFrame)
        {
            Inventory1.sprite = Normal;
            Inventory2.sprite = Normal;
            Inventory3.sprite = Normal;
            Inventory4.sprite = Normal;
            Inventory5.sprite = Normal;
            Inventory6.sprite = Normal;
            Inventory7.sprite = Normal;
            Inventory8.sprite = Normal;
            Inventory9.sprite = Highlight;
            Inventory10.sprite = Normal;
        }
        if (Keyboard.current != null && Keyboard.current.digit0Key.wasPressedThisFrame)
        {
            Inventory1.sprite = Normal;
            Inventory2.sprite = Normal;
            Inventory3.sprite = Normal;
            Inventory4.sprite = Normal;
            Inventory5.sprite = Normal;
            Inventory6.sprite = Normal;
            Inventory7.sprite = Normal;
            Inventory8.sprite = Normal;
            Inventory9.sprite = Normal;
            Inventory10.sprite = Highlight;
        }

        if (escapeKeyTrack == true)
        {
            if (Keyboard.current != null && Keyboard.current.escapeKey.wasReleasedThisFrame)
            {
                escapeKeyTrack = false;
                escapeKeyReleased = true;
            }
        }
    }
}

