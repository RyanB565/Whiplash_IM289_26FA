using System;
using System.Collections;
using UnityEngine;

public class StatusEffectIndicator : MonoBehaviour
{
    [SerializeField] private GameObject indicatorEffect;
    public bool isFinished;
    [SerializeField] private AudioSource statuseEfectSfx;

    private Coroutine indicatorCoroutine;

    private Coroutine sfxCoroutine;

    private void Start()
    {
         
    }

    public void StartIndicatorEffect(float duration)
    {
        if (indicatorCoroutine != null)
        {
            StopCoroutine(indicatorCoroutine);
        }

        if (sfxCoroutine != null)
        { 
         StopCoroutine(sfxCoroutine);
        }

        isFinished = true;
        indicatorEffect.SetActive(true);
        indicatorEffect.transform.Find("RadialProgressBar").GetComponent<CircularProgressBar>().
            ActivateCountdown(duration);

        indicatorCoroutine = StartCoroutine(EndIndicatorEffect(duration));

        sfxCoroutine = StartCoroutine(sfxAfterDelay(1f));
    }

    IEnumerator sfxAfterDelay(float delay)
    {
       yield return new WaitForSeconds(delay);

        StatusSfx();
        sfxCoroutine = null;
    }

    IEnumerator EndIndicatorEffect(float delay)
    {
        yield return new WaitForSeconds(delay);

        isFinished = false;
        indicatorEffect.SetActive(false);
        indicatorCoroutine = null;

        
    }

    private void StatusSfx()
    {
        statuseEfectSfx.Play();
    }
}
