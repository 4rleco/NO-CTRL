using UnityEngine;
using UnityEngine.UI;

public class Train : MonoBehaviour
{
    [SerializeField] private TrainActivator activator;
    [SerializeField] private Transform deactivator;


    [Header("Speed")]
    [SerializeField] private float speed = 5.0f;

    private BoxCollider2D bc;

    [Header("Alert Icon")]
    [SerializeField] private Image image;
    [SerializeField] private float alertDuration = 2.5f;

    [SerializeField] private AK.Wwise.Event hitEvent;
    [Tooltip("Suena cuando el tren se activa y pasa (Play_Train_Approach)")]
    [SerializeField] private AK.Wwise.Event approachEvent;
    [Tooltip("Fade out (ms) del sonido del tren si el jugador muere")]
    [SerializeField] private int approachFadeOutMs = 300;

    private float currentAlertDuration = 0.0f;

    private Vector3 inittialPos;

    private bool subscribedToDeath = false;

    private void Awake()
    {
        bc = GetComponentInChildren<BoxCollider2D>();

        activator.OnActivateTrain += OnActivateTrain;

        inittialPos = transform.position;

        enabled = false;

        image.enabled = false;
    }

    private void Update()
    {
        transform.position = new Vector3(transform.position.x - speed * Time.deltaTime, inittialPos.y, 0.0f);

        if (transform.position.x < deactivator.transform.position.x)
            ResetTrain();

        if (image.enabled)
        {
            Debug.Log("A");

            currentAlertDuration += Time.deltaTime;

            if (currentAlertDuration >= alertDuration)
                image.enabled = false;
        }
    }

    private void OnDestroy()
    {
        activator.OnActivateTrain -= OnActivateTrain;

        if (subscribedToDeath && PlayerEvents.current != null)
        {
            PlayerEvents.current.onPlayerDeath -= OnPlayerDeath;
        }

        currentAlertDuration = 0.0f;
    }

    private void OnActivateTrain(bool obj)
    {
        // Solo suena al pasar de quieto a en movimiento (no si ya estaba andando)
        if (obj && !enabled && approachEvent != null && approachEvent.IsValid())
            approachEvent.Post(gameObject);

        enabled = obj;

        image.enabled = true;

        Debug.Log("Activated");

        if (!subscribedToDeath && PlayerEvents.current != null)
        {
            PlayerEvents.current.onPlayerDeath += OnPlayerDeath;
            subscribedToDeath = true;
        }
    }

    private void OnPlayerDeath(PlayerActions player)
    {
        // El tren vuelve a su lugar: cortamos su sonido para que no siga sonando
        if (approachEvent != null && approachEvent.IsValid())
            approachEvent.Stop(gameObject, approachFadeOutMs);

        ResetTrain();
    }

    private void ResetTrain()
    {
        transform.position = inittialPos;

        enabled = false;
    }
    public void PlayHit() 
    {
        AkUnitySoundEngine.PostEvent(hitEvent.Id, gameObject);
    }
}