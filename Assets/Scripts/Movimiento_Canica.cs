using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement; 
using UnityEngine.Audio; 

public class Movimiento_Canica : MonoBehaviour
{
    [Header("Configuración Input")]
    public InputActionAsset inputActions;
    private InputAction _moveAction;

    [Header("Variables de Movimiento")]
    public float fuerzaMovimiento = 15f;
    public float fuerzaSalto = 25f;
    public float fuerzaBoost = 0f; 
    
    private Rigidbody _rb;
    private bool _carreraIniciada = false;
    private bool _puedoSaltarInfinito = false;

    [Header("Referencias de Audio")]
    public AudioSource sourceInicio;
    public AudioSource sourcePowerUp;
    public AudioSource sourceMeta;

    public AudioSource backgroundMusic; 

    [Header("Interfaz de Usuario")]
    public GameObject panelReinicio;

    private void Awake()
    {
    _rb = GetComponent<Rigidbody>();
        _rb.isKinematic = true;

        var playerMap = inputActions.FindActionMap("Player");
        _moveAction = playerMap.FindAction("Move"); 

      
        if (backgroundMusic != null) 
        {
            backgroundMusic.loop = true; 
            backgroundMusic.Play(); 
        }

        if(panelReinicio != null) panelReinicio.SetActive(false);
    }

    private void OnEnable() => inputActions.FindActionMap("Player").Enable();
    private void OnDisable() => inputActions.FindActionMap("Player").Disable();

    void Update()
    {
        
        if (!_carreraIniciada && Keyboard.current.anyKey.wasPressedThisFrame)
        {
            IniciarCarrera();
        }
     
        if (_puedoSaltarInfinito && Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            _rb.linearVelocity = new Vector3(_rb.linearVelocity.x, 0f, _rb.linearVelocity.z);
            _rb.AddForce(Vector3.up * fuerzaSalto, ForceMode.Impulse);
        }
    }

    void IniciarCarrera()
    {
        _carreraIniciada = true;
        _rb.isKinematic = false;
        
        if(sourceInicio != null) sourceInicio.Play();
        Debug.Log("La Carrera Empieza");
    }

    private void FixedUpdate()
    {
        if (_carreraIniciada)
        {
            Vector2 input = _moveAction.ReadValue<Vector2>();
            Vector3 direccion = new Vector3(input.x, 0, input.y);
            _rb.AddForce(direccion * fuerzaMovimiento);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("SpeedBoost"))
        {
            
            if(sourcePowerUp != null) sourcePowerUp.Play(); 
        }

        if (other.CompareTag("Meta"))
        {
            _puedoSaltarInfinito = true;
            if(sourceMeta != null) sourceMeta.Play(); 
            
            MostrarMenuReinicio();
            Debug.Log("Llegaste a la meta");
        }
    }

    void MostrarMenuReinicio()
    {
        if(panelReinicio != null)
        {
            panelReinicio.SetActive(true);
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
    }

    
    public void ReiniciarJuego()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}