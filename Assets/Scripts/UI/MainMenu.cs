using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using Unity.VisualScripting;

public class MainMenu : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI versionNumber;
    [SerializeField] private Canvas options;

    [Header("Wwise - Sonidos de UI")]
    [Tooltip("Suena al avanzar: Play, Options, Credits")]
    [SerializeField] private AK.Wwise.Event uiPositive;
    [Tooltip("Suena al volver: cerrar Options, Exit")]
    [SerializeField] private AK.Wwise.Event uiNegative;

    [Tooltip("Espera antes de cerrar el juego para que se escuche el sonido de Exit")]
    [SerializeField] private float exitDelay = 0.4f;

    private void Start()
    {
        versionNumber.text = GameVersion.GetVersionNumber();
    }

    public void StartGame()
    {
        PlayUISound(uiPositive);
        SceneManager.LoadScene(1);
    }

    public void OpenOptions()
    {
        PlayUISound(uiPositive);
        gameObject.SetActive(false);
        options.gameObject.SetActive(true);
    }

    public void CloseOptions()
    {
        PlayUISound(uiNegative);
        gameObject.SetActive(true);
        options.gameObject.SetActive(false);
    }

    public void GoToCredits()
    {
        PlayUISound(uiPositive);
        SceneManager.LoadScene("Credits");
    }

    public void ExitGame()
    {
        PlayUISound(uiNegative);
        StartCoroutine(QuitAfterDelay());
    }

    private IEnumerator QuitAfterDelay()
    {
        yield return new WaitForSecondsRealtime(exitDelay);

        Application.Quit();

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false; // Detiene el modo Play en Unity
#endif
    }

    // Postea el evento en el AudioManager (persiste entre escenas) para que el
    // sonido no se corte al cambiar de escena o al desactivar el menu.
    private void PlayUISound(AK.Wwise.Event uiEvent)
    {
        if (uiEvent == null || !uiEvent.IsValid()) return;

        GameObject emitter = AudioManager.Instance != null ? AudioManager.Instance.gameObject : gameObject;
        uiEvent.Post(emitter);
    }
}
