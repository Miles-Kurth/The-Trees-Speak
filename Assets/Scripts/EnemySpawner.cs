using System;
using UnityEngine;
using UnityEngine.InputSystem;
using System.Threading;
using System.Threading.Tasks;


public class EnemySpawner : MonoBehaviour
{
    public Control control;
    public PlayerMovement playerScript;
    
    public GameObject enemy;
    // private Transform player;

    private bool _isRunning;
    
    void Update()
    {
        Vector3 playerPosition = playerScript.transform.position;
        Vector3 playerDirection = playerScript.camera.transform.forward;
        Vector3 inFrontOfPlayer =  playerPosition + (playerDirection * 2 + playerScript.camera.transform.up ) * 3;
        inFrontOfPlayer = playerScript.camera.transform.TransformPoint(0, 3, 9);
        
        if (Keyboard.current != null)
        {
            if (Mouse.current.rightButton.wasPressedThisFrame)
            {
                Debug.Log("Cube");
                _ = SpawnSingleEnemyAsync(inFrontOfPlayer, Quaternion.identity, CancellationToken.None);
            }
            
            if (Keyboard.current.numpad1Key.wasPressedThisFrame && !_isRunning)
            {
                
            }
        }
        
    }
    
    private async Awaitable SpawnSingleEnemyAsync(Vector3 position, Quaternion rotation, CancellationToken ct)
    {
        _isRunning = true;
        try
        {
            AsyncInstantiateOperation<GameObject> operation = InstantiateAsync(
                enemy,
                position,
                rotation,
                new InstantiateParameters { parent = transform, worldSpace = true },
                ct
            );

            GameObject[] results = await operation;
            GameObject EnemyInstance = results[0];
        }
        catch (Exception e)
        {
            Debug.LogException(e);
        }
        finally
        {
            _isRunning = false;
        }
        
    }
    
    private async Awaitable SpawnEnemiesAroundPointAsync(Vector3 position, Quaternion rotation, CancellationToken ct)
    {
        int i = 0;
        while (i < 10)
        {
            _isRunning = true;
            try
            {
                AsyncInstantiateOperation<GameObject> operation = InstantiateAsync(
                    enemy,
                    position,
                    rotation,
                    new InstantiateParameters { parent = transform, worldSpace = true },
                    ct
                );

                GameObject[] results = await operation;
                GameObject EnemyInstance = results[0];
                i++;
            }
            catch (Exception e)
            {
                Debug.LogException(e);
            }
            finally
            {
                _isRunning = false;
            }
        }
        
        
    }
    
    
    
}
