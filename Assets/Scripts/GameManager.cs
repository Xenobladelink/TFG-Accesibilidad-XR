using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public GameObject menuCanvas;
    public InputActionReference menuButtonR;
    public InputActionReference menuButtonL;
    public InputActionReference lupaButton;
    private bool pausa;
    public Camera camara;
    private float fovActual = 60f;
    public float fovZoom = 25f;

    public Canvas canvas;
    public GameObject notificacionPrefab;
    public float maxNotifs = 4f;
    public float desplazamientoNotifs = -122.5f;
    private GameObject notificacionABorrar;
    public float tiempoNotificacion = 5f;
    HashSet<GameObject> notificaciones = new HashSet<GameObject>();

    private bool tTS;
    public Toggle tTSToggle; // Toggle para activar o desactivar el Text To Speech
    private const string TTS_KEY = "TTS"; // Clave para guardar el estado del TTS

    private bool visorAudio;
    public Toggle visorAudioToggle; // Toggle para activar o desactivar el visor de audio 3d
    private const string VISORAUDIO_KEY = "VISORAUDIO"; // Clave para guardar el estado del visor de audio 3d

    private bool audioNotif;
    public Toggle audioNotifToggle; // Toggle para activar o desactivar el Audio de notificaciones
    private const string AUDIONOTIF_KEY = "AUDIONOTIF"; // Clave para guardar el estado del Audio de notificaciones

    private bool subtitulos;
    public Toggle subtitulosToggle; // Toggle para activar o desactivar los Subtítulos
    private const string SUBTITULOS_KEY = "SUBTITULOS"; // Clave para guardar el estado de los Subtítulos

    private bool contraste;
    public Toggle contrasteToggle; // Toggle para activar o desactivar el alto contraste en subtítulos
    private const string CONTRASTE_KEY = "CONTRASTE"; // Clave para guardar el estado del alto contraste en subtítulos

    void Start()
    {
        menuCanvas.SetActive(false);
        pausa = false;
        menuButtonR.action.performed += AbrirCerrarMenu;
        menuButtonL.action.performed += AbrirCerrarMenu;
        lupaButton.action.started += OnZoomStart;
        lupaButton.action.canceled += OnZoomCancel;

        // Inicializar el estado del TTS
        if (PlayerPrefs.HasKey(TTS_KEY))
        {
            tTS = PlayerPrefs.GetInt(TTS_KEY) == 1;
        }
        else
        {
            tTS = false; // Por defecto, el Text To Speech está desactivado
            PlayerPrefs.SetInt(TTS_KEY, 0);
            PlayerPrefs.Save();
        }

        if (tTSToggle != null)
        {
            tTSToggle.isOn = tTS;
            tTSToggle.onValueChanged.AddListener(delegate { ToggleFromUI(ref tTS, tTSToggle, TTS_KEY, "Audiodescripción"); });
        }

        // Inicializar el estado del Visor de Audio 3D
        if (PlayerPrefs.HasKey(VISORAUDIO_KEY))
        {
            visorAudio = PlayerPrefs.GetInt(VISORAUDIO_KEY) == 1;
        }
        else
        {
            visorAudio = false; // Por defecto, el Visor de Audio 3D está desactivado
            PlayerPrefs.SetInt(VISORAUDIO_KEY, 0);
            PlayerPrefs.Save();
        }

        if (visorAudioToggle != null)
        {
            visorAudioToggle.isOn = visorAudio;
            visorAudioToggle.onValueChanged.AddListener(delegate { ToggleFromUI(ref visorAudio, visorAudioToggle, VISORAUDIO_KEY, "Visor de Audio"); });
        }

        // Inicializar el estado del Audio de Notificaciones
        if (PlayerPrefs.HasKey(AUDIONOTIF_KEY))
        {
            audioNotif = PlayerPrefs.GetInt(AUDIONOTIF_KEY) == 1;
        }
        else
        {
            audioNotif = false; // Por defecto, el Audio de Notificaciones está desactivado
            PlayerPrefs.SetInt(AUDIONOTIF_KEY, 0);
            PlayerPrefs.Save();
        }

        if (audioNotifToggle != null)
        {
            audioNotifToggle.isOn = audioNotif;
            audioNotifToggle.onValueChanged.AddListener(delegate { ToggleFromUI(ref audioNotif, audioNotifToggle, AUDIONOTIF_KEY, "audio en las notificaciones"); });
        }

        // Inicializar el estado de los subtítulos
        if (PlayerPrefs.HasKey(SUBTITULOS_KEY))
        {
            subtitulos = PlayerPrefs.GetInt(SUBTITULOS_KEY) == 1;
        }
        else
        {
            subtitulos = true; // Por defecto, los subtítulos están activados
            PlayerPrefs.SetInt(SUBTITULOS_KEY, 1);
            PlayerPrefs.Save();
        }

        if (subtitulosToggle != null)
        {
            subtitulosToggle.isOn = subtitulos;
            subtitulosToggle.onValueChanged.AddListener(delegate { ToggleFromUI(ref subtitulos, subtitulosToggle, SUBTITULOS_KEY, "Subtítulos"); });
        }

        // Inicializar el estado del contraste en subtítulos
        if (PlayerPrefs.HasKey(CONTRASTE_KEY))
        {
            contraste = PlayerPrefs.GetInt(CONTRASTE_KEY) == 1;
        }
        else
        {
            contraste = true; // Por defecto, el contraste en subtítulos está activado
            PlayerPrefs.SetInt(CONTRASTE_KEY, 1);
            PlayerPrefs.Save();
        }

        if (contrasteToggle != null)
        {
            contrasteToggle.isOn = contraste;
            contrasteToggle.onValueChanged.AddListener(delegate { ToggleFromUI(ref contraste, contrasteToggle, CONTRASTE_KEY, "Entretelas"); });
        }
    }

    void Update()
    {
        camara.fieldOfView = Mathf.Lerp(
            camara.fieldOfView,
            fovActual,
            Time.deltaTime * 8f
        );
    }

    private void ToggleFromUI(ref bool variable, Toggle toggle, string cte, string mensaje)
    {
        variable = toggle.isOn; // Actualizar la variable
        PlayerPrefs.SetInt(cte, variable ? 1 : 0); // Guardar el estado en PlayerPrefs
        PlayerPrefs.Save();
        if (variable)
        {
            StartCoroutine(crearNotificacion("Se ha activado la función de "+mensaje));
        }
        else
        {
            StartCoroutine(crearNotificacion("Se ha desactivado la función de "+mensaje));
        }
    }

    public void AbrirCerrarMenu(InputAction.CallbackContext callbackContext)
    {
        if (callbackContext.performed)
        {
            menuCanvas.SetActive(!pausa);
            pausa = !pausa;
        }
    }

    private void OnZoomStart(InputAction.CallbackContext callbackContext)
    {
        fovActual = fovZoom;
    }

    private void OnZoomCancel(InputAction.CallbackContext callbackContext)
    {
        fovActual = 60f;
    }

    public bool TTSIsOn()
    {
        return tTS;
    }

    public bool visorAudioIsOn()
    {
        return visorAudio;
    }

    public bool audioNotifIsOn()
    {
        return audioNotif;
    }

    public bool subtitulosIsOn()
    {
        return subtitulos;
    }

    public bool contrasteIsOn()
    {
        return contraste;
    }

    public void eliminarNotif(GameObject notificacion)
    {
        notificaciones.Remove(notificacion);
    }

    private System.Collections.IEnumerator crearNotificacion(string texto)
    {
        if(notificaciones.Count == maxNotifs)
        {
            foreach (var n in notificaciones)
            {
                if(n.GetComponent<RectTransform>().anchoredPosition.y == -89.5f + (maxNotifs - 1) * desplazamientoNotifs)
                // -89.5 es el desplazamiento en el eje y del prefab notificación y cada vez que se crea
                // una notificación se desplaza en el número indicado por desplazamientoNotifs
                {
                    notificacionABorrar = n;
                } else
                {
                    n.transform.position = new Vector3(
                        n.transform.position.x, 
                        n.transform.position.y + desplazamientoNotifs, 
                        n.transform.position.z
                        );
                }
            }
            notificaciones.Remove(notificacionABorrar);
            Destroy(notificacionABorrar);
        } else
        {
            foreach (var n in notificaciones)
            {
                n.transform.position = new Vector3(
                    n.transform.position.x, 
                    n.transform.position.y + desplazamientoNotifs, 
                    n.transform.position.z
                    );
            }
        }
        GameObject notificacion = Instantiate(notificacionPrefab, canvas.transform);
        notificaciones.Add(notificacion);
        Notificacion notif = notificacion.GetComponent<Notificacion>();
        notif.iniciarNotificacion(texto);
        yield return new WaitForSeconds(tiempoNotificacion);
        if (notificacion != null)
        {
            notificaciones.Remove(notificacion);
            Destroy(notificacion);
        }
    }
}

