using System;
using UnityEngine;
using UnityEngine.InputSystem;

[DefaultExecutionOrder(-100)]
public class Control : MonoBehaviour
{
    public QuitGame quitGame;
    
    public bool playerLocked = false;
    public bool playerCanMove = true;
    public bool playerCanLook = true;
    public bool playerCanFloat = true;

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
            if (Keyboard.current.numpad9Key.wasPressedThisFrame) UnityEditor.EditorApplication.isPlaying = false;
            
            if (Keyboard.current.escapeKey.wasPressedThisFrame) escPressed = true;
            else escPressed = false;
        }
        
    }

    public void Pause()
    {
        gamePaused = true;
        LockPlayer();
        Time.timeScale = 0;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }
    
    public void Resume()
    {
        gamePaused = false;
        UnlockPlayer();
        Time.timeScale = 1;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }
    
    public void LockPlayer()
    {
        playerLocked = true;
        playerCanMove = false;
        playerCanLook = false;
    }
    
    public void UnlockPlayer()
    {
        playerLocked = false;
        playerCanMove = true;
        playerCanLook = true;
    }
    
    
}
