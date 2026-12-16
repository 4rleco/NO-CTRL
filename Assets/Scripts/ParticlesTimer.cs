using UnityEngine;

public class ParticlesTimer : MonoBehaviour
{
    [SerializeField] private ParticleSystem _particleSystem;
    [SerializeField] private float timer = 1f;
    [SerializeField] private int particlesPerBurst ;

    [Header("Wwise")]
    [Tooltip("Suena cada vez que salen las chispas (Play_Robot_Sparks)")]
    [SerializeField] private AK.Wwise.Event sparksEvent;

    private float currentTime;
    private PlayerActions player;

    private void Awake()
    {
        player = GetComponentInParent<PlayerActions>();
    }

    private void Update()
    {
        currentTime += Time.deltaTime;
        if (currentTime >= timer)
        {
            _particleSystem.Emit(particlesPerBurst);
            PlaySparksSound();
            currentTime -= timer;
        }
    }

    private void PlaySparksSound()
    {
        if (sparksEvent == null || !sparksEvent.IsValid()) return;
        if (player != null && player.GetPlayerDied()) return; // sin chispas sonando con el robot muerto

        sparksEvent.Post(gameObject);
    }
}
