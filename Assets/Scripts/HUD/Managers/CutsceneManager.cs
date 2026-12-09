using Unity.Cinemachine;
using UnityEngine;
using System.Collections;
using Unity.VisualScripting;
public class CutsceneManager : MonoBehaviour
{
    public GameObject realBoss;
    public GameObject Background;
    private SpriteRenderer BackgroundSwap;
    public Sprite Background2;
    public ParticleSystem rocks;
    public CinemachineImpulseSource cameraShake;
    private Animator BossAnim;
    public Vector3 BreakShake;
    [SerializeField] private AudioSource BarsHit;
    [SerializeField] private AudioSource BarsBroken;

    void Start()
    {
        BossAnim = gameObject.GetComponent<Animator>();
        cameraShake = gameObject.GetComponent<CinemachineImpulseSource>();
        BackgroundSwap = Background.GetComponent<SpriteRenderer>();
    }

    public void WaveEnd(int waveNumber)
    {

        if (waveNumber <= 3)
        {
            BossAnim.SetTrigger("WaveEnd");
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
        BarsHit.Play();
    }

    public void BarsBreak()
    {
        BackgroundSwap.sprite = Background2;
        BackgroundSwap.sortingOrder = -6;
        cameraShake.GenerateImpulseWithVelocity(BreakShake);
        BarsBroken.Play();
    }

    public void BossStart()
    {
        Destroy(gameObject);
    }
}
