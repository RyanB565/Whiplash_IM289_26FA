#if UNITY_EDITOR
using UnityEditor;
#endif

using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections.Generic;
using UnityEngine.UI;
using UnityEngine.InputSystem;

public class GameManager : MonoBehaviour
{
    [SerializeField] private Canvas deathcanvas;
    [SerializeField] private TextMeshProUGUI deathText;
    [SerializeField] private TextMeshProUGUI waveCountText;
    [SerializeField] private GameObject winScreen;

    public int powerUpCounter;
    private int powerUpSpawn = 20;
    public List<GameObject> powerUps;
    public GameObject MaxHealthBoost;
    public GameObject DamageBoost;
    public GameObject SpeedBoost;
    public InputAction PauseMenu;

    private PlayerController controller;
    private CapacitySystem capacitySystem;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        controller = FindFirstObjectByType<PlayerController>();
        capacitySystem = FindFirstObjectByType<CapacitySystem>();
        PauseMenu = InputSystem.actions.FindAction("Pause");
        PauseMenu.performed += PauseMenu_performed;

        powerUpCounter = 0;
        powerUps.Add(MaxHealthBoost);
        powerUps.Add(DamageBoost);
        powerUps.Add(DamageBoost);
        powerUps.Add(DamageBoost);
        powerUps.Add(SpeedBoost);
        powerUps.Add(SpeedBoost);
        powerUps.Add(SpeedBoost);

        deathcanvas.enabled = false;
        winScreen.SetActive(false);
        waveCountText.enabled = true;
    }

    private void PauseMenu_performed(InputAction.CallbackContext obj)
    {
        var p = FindObjectOfType<PauseMenu>(true);
        if (p == null)
        {
           
            return; 
        }
        else
        {
            p.gameObject.SetActive(true);
            Time.timeScale = 0;
        }
    }

    private void OnDestroy()
    {
        PauseMenu.performed -= PauseMenu_performed;

    }

    // Update is called once per frame
    void LateUpdate()
    {
        waveCountText.text = $"Current Wave: {capacitySystem.currentWave + 1}";
    }

    public void PlayerDeath()
    {
        controller.deathStop();
        Time.timeScale = 0f;
        deathcanvas.enabled = true;  
    }

    public void WinScreen ()
    {
        controller.deathStop();
        Time.timeScale = 0f;
        winScreen.SetActive(true);
    }

    public void ResumeGame()
    {
        var p = FindObjectOfType<PauseMenu>(true);
        Time.timeScale = 1f;
        p.gameObject.SetActive(false);
    }

    public void MainMenu()
    {
        int currentSceneIndex = SceneManager.GetActiveScene().buildIndex;
        if (currentSceneIndex < SceneManager.sceneCountInBuildSettings + 1)
        {
            SceneManager.LoadScene(currentSceneIndex - 1);
        }
    }

    #region Wave System Methods

    public void WaveChange(int currentWave)
    {
        if (currentWave == 2)
        {
            powerUpSpawn = 25;
        }

        if (currentWave == 3)
        {
            powerUpSpawn = 30;
        }

        if(currentWave == 4)
        {
            powerUpSpawn = 40;
        }
    }

    #endregion

    #region Death Methods
    public void EnemyDeath(Vector2 enemyPosition)
    {
        powerUpCounter += 1;

        if (powerUpCounter >= powerUpSpawn)
        {
            int RandomIndex = Random.Range(0, powerUps.Count);
            if (powerUps[RandomIndex] != null)
            {
                Instantiate(powerUps[RandomIndex], new Vector2(enemyPosition.x, enemyPosition.y), Quaternion.identity);
                powerUpCounter -= powerUpSpawn;

                if (powerUps[RandomIndex] == DamageBoost)
                {
                    powerUps.Remove(DamageBoost);
                }

                if (powerUps[RandomIndex] == SpeedBoost)
                {
                    powerUps.Remove(SpeedBoost);
                }
            }
        }
    }

    #endregion

    #region Scene Managers Methods

    private void ReloadScene()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        Time.timeScale = 1f;
    }

    public void Ending()
    {
        ReloadScene();
        Debug.Log("Playing game agian!");
    }

    public void QuitGame()
    {
    #if UNITY_EDITOR
        EditorApplication.isPlaying = false;
    #else
        Application.Quit();
    #endif
    }

    #endregion
}
