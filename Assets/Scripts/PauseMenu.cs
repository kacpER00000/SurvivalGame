using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class PauseMenu : MonoBehaviour
{
    [SerializeField] private GameObject pausePanel;
    [SerializeField] private GameObject settingsPanel;
    [SerializeField] private Behaviour[] disabledWhilePaused;
    [SerializeField] private string menuScene = "menu";

    private InputAction pauseAction;

    public bool IsPaused {get; private set;}

    void Awake()
    {
        pauseAction = new InputAction("Pause", InputActionType.Button);
        pauseAction.AddBinding("<Keyboard>/escape");
        pauseAction.AddBinding("<Keyboard>/p");
        pauseAction.AddBinding("<Gamepad>/start");
        pausePanel.SetActive(false);
        settingsPanel.SetActive(false);
    }

    void OnEnable() => pauseAction.Enable();
    void OnDisable() => pauseAction.Disable();

    void Update()
    {
        if(!pauseAction.WasPressedThisFrame()){ return; }
        if(settingsPanel.activeSelf) { CloseSettings(); }
        else if(IsPaused) { Resume(); }
        else {Pause();}
    }

    public void Pause()
    {
        IsPaused = true;
        Time.timeScale = 0f;
        AudioListener.pause = true;
        SetGameplay(false);
        Cursor.lockState = CursorLockMode.None;
        pausePanel.SetActive(true);
    }

    public void Resume()
    {
        IsPaused = false;
        Time.timeScale = 1f;
        AudioListener.pause = false;
        SetGameplay(true);
        Cursor.lockState = CursorLockMode.Locked;
        pausePanel.SetActive(false);
        settingsPanel.SetActive(false);
    }

    public void OpenSettings()
    {
        pausePanel.SetActive(false);
        settingsPanel.SetActive(true);
    }

    public void CloseSettings()
    {
        pausePanel.SetActive(true);
        settingsPanel.SetActive(false);
    }

    public void BackToMenu()
    {
        Time.timeScale = 1f;
        AudioListener.pause = false;
        SceneManager.LoadScene(menuScene);
    }

    private void SetGameplay(bool on)
    {
        foreach(var b in disabledWhilePaused)
        {
            b.enabled = on;
        }
    }

}
