using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    [Header("Eventos (se llaman una sola vez)")]
    public AK.Wwise.Event playMusic;
    public AK.Wwise.Event playAmbience;

    [Header("GameState")]
    public AK.Wwise.State gameStatePlaying;
    public AK.Wwise.State gameStateDead;

    void Awake()
    {
        // Si ya existe uno (vino de otra escena), este se destruye
        if (Instance != null) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    void Start()
    {
        playMusic.Post(gameObject);
        playAmbience.Post(gameObject);
    }

    // Para conectar después con la muerte del jugador
    public void OnPlayerDeath()   { gameStateDead.SetValue(); }
    public void OnPlayerRespawn() { gameStatePlaying.SetValue(); }
}