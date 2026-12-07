using Unity.Cinemachine;
using UnityEngine;
using System.Collections;
public class CutsceneManager : MonoBehaviour
{
    public GameObject realBoss;
    public GameObject Background;
    public ParticleSystem rocks;
    public CinemachineImpulseSource cameraShake;
    private Animator BossAnim;

    void Start()
    {
        BossAnim = gameObject.GetComponent<Animator>();
        cameraShake = gameObject.GetComponent<CinemachineImpulseSource>();
    }

    public void WaveEnd(int waveNumber)
    {

        if (waveNumber <= 3)
        {
            BossAnim.SetTrigger("BreakOut");
        }

        else if (waveNumber == 3)
        {
            BossAnim.SetTrigger("BreakOut");
        }
    }

    public void CameraShake()
    {
        cameraShake.GenerateImpulse();
        rocks.Play(true);
    }
}
