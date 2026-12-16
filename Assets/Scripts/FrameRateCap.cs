using UnityEngine;

public class FrameRateCap : MonoBehaviour
{
    [SerializeField] private int targetFps = 60;

    void Awake()
    {
        QualitySettings.vSyncCount = 0; // Required so targetFrameRate isn't ignored
        Application.targetFrameRate = targetFps;
    }
}