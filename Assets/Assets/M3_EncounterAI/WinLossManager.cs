using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class WinLossManager : MonoBehaviour
{
    public FloatVariableSO playerHealth;
    public GameEventSO onHealthChanged;
    public float startingHealth = 100f;
    public Button WinButton;
    public Button LossButton;

    bool encounterOver;

    void OnEnable()
    {
        onHealthChanged.RegisterListener(CheckHealth);
    }

    void OnDisable()
    {
        onHealthChanged.UnregisterListener(CheckHealth);
    }

    void Start()
    {
        // ScriptableObject values carry over between plays, so reset them
        playerHealth.value = startingHealth;
        onHealthChanged.Raise();

        WinButton.gameObject.SetActive(false);
        LossButton.gameObject.SetActive(false);
    }

    // Loss: driven by the OnHealthChanged event
    void CheckHealth()
    {
        if (encounterOver) return;

        if (playerHealth.value <= 0f)
        {
            Debug.Log("Loss");
            EndEncounter(LossButton);
        }
    }

    // Win: called once by WinZoneTrigger
    public void OnWinZoneEntered()
    {
        if (encounterOver) return;

        Debug.Log("Win");
        EndEncounter(WinButton);
    }

    void EndEncounter(Button endButton)
    {
        encounterOver = true;
        endButton.gameObject.SetActive(true);
        Time.timeScale = 0f;
    }

    // Hook up to both buttons' OnClick()
    public void RestartScene()
    {
        SceneManager.LoadScene(0);
        Time.timeScale = 1f;
    }
}
