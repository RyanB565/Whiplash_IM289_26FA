using Unity.Cinemachine;
using UnityEngine;
using System.Collections;
public class CutsceneManager : MonoBehaviour
{
    public GameObject realBoss;
    public GameObject preBackground;
    public GameObject postBackground;
    public CinemachineImpulseSource cameraShake;
    [SerializeField] public Vector3 impulseVector;
    private Animator BossAnim;
    void Start()
    {
        BossAnim = GetComponent<Animator>();
    }

    public void WaveEnd(int waveNumber)
    {

        if (waveNumber == 0)
        {
            BossAnim.SetTrigger("WaveEnd");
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

    public void CameraShake()
    {
        cameraShake.GenerateImpulseWithVelocity(impulseVector);
    }
}
