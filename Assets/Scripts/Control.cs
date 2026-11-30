using System;
using UnityEngine;
using UnityEngine.InputSystem;

[DefaultExecutionOrder(-100)]
public class Control : MonoBehaviour
{
    public QuitGame quitGame;
    
    public bool playerCanMove = true;
    public bool playerCanLook = true;

    public bool cursorCanMove = true;


    public bool escPressed = false;
    public bool gamePaused = false;
    public bool canPause = true;


    private void Start()
    {
        playerCanMove = true;
        playerCanLook = true;
    }

    // Update is called once per frame
    void Update()
    {
        if (Keyboard.current != null)
        {
            if (Keyboard.current.escapeKey.wasPressedThisFrame) escPressed = true;
            else escPressed = false;
        }
        
    }

    public void Pause()
    {
        gamePaused = true;
        Time.timeScale = 0;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        playerCanMove = false;
        playerCanLook = false;
    }
    
    public void Resume()
    {
        gamePaused = false;
        Time.timeScale = 1;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        playerCanMove = true;
        playerCanLook = true;
    }
    
    public void LockPlayer()
    {
        playerCanMove = false;
        playerCanLook = false;
    }
    
    public void UnlockPlayer()
    {
        playerCanMove = true;
        playerCanLook = true;
    }
    
}
