using Unity.Cinemachine;
using UnityEngine;

public class CutsceneManager : MonoBehaviour
{
    public GameObject backgroundBoss;
    public GameObject realBoss;
    public GameObject preBackground;
    public GameObject postBackground;
    public CinemachineImpulseSource cameraShake;
    
    void Start()
    {
        
    }

    public void WaveEnd(int waveNumber)
    {
        if (waveNumber == 0)
        {
            cameraShake.Invoke("GenerateImpulseWithVelocity", 0f);
        }

        if (waveNumber == 1)
        {

        }

        if (waveNumber == 2)
        {

        }

        if (waveNumber == 3)
        {

        }

        if (waveNumber == 4)
        {

        }
    }
}
