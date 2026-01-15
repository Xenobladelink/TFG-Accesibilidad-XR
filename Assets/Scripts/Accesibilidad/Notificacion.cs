using UnityEngine;
using System.Collections;
using TMPro;
using System.Runtime.InteropServices;
using System.Diagnostics;

public class Notificacion : MonoBehaviour
{
    private GameManager gameManager;

    void Awake()
    {
        gameManager = FindAnyObjectByType<GameManager>();
    }

    public void iniciarNotificacion(string textoNotificacion)
    {
        TMP_Text texto = GetComponentInChildren<TMP_Text>();
        texto.text = textoNotificacion;
        AudioSource audio = GetComponentInChildren<AudioSource>();
        audio.Play();
        if (gameManager.audioNotifIsOn())
        {
            StartCoroutine(hablarNotificacion());
        }
    }

    private IEnumerator hablarNotificacion()
    {
        TMP_Text texto = GetComponentInChildren<TMP_Text>();
        ttsrust_say(texto.text);
        yield return new WaitForSeconds(CalcularDuracion(texto.text));
    }

    private float CalcularDuracion(string texto)
    {
        // 0.35s por palabra
        int palabras = texto.Split(' ').Length;
        return Mathf.Max(0.5f, palabras * 0.35f);
    }

    #if !UNITY_EDITOR && (UNITY_IOS || UNITY_WEBGL)
        const string _dll = "__Internal";
    #else
        const string _dll = "ttsrust";
    #endif

    [DllImport(_dll)] static extern void ttsrust_say(string text);

}
