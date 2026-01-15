using System.Runtime.InteropServices;
using UnityEngine;
using UI = UnityEngine.UI;
using UnityEngine.XR.Interaction.Toolkit;
using System.Collections;


sealed class TextToSpeech : MonoBehaviour
{
  private string _text = null;
  private GameManager gameManager;
  private string ultimoTexto = "";
  private string textoPendiente = "";
  private bool hablando = false;

  private void Start() {
    gameManager = FindAnyObjectByType<GameManager>();
  }

  public void OnHoverEnter(HoverEnterEventArgs args)
  {
    if (gameManager.TTSIsOn())
    {
      var aux = args.interactableObject.transform.GetComponent<Descripcion>();
      if (aux != null)
      {
        _text = aux.descripcion;
        if(_text != ultimoTexto && !hablando)
        {
          ultimoTexto = _text;
          StartCoroutine(Hablar(_text));
        }
        if (hablando)
        {
          textoPendiente = _text;
        }
      }
    }
  }

  public void OnHoverExit(HoverExitEventArgs args)
  {
    if (gameManager.TTSIsOn())
    {
      ultimoTexto = "";
    }
  }

  private IEnumerator Hablar(string texto)
  {
    hablando = true;
    ttsrust_say(texto);
    yield return new WaitForSeconds(CalcularDuracion(texto));
    if(textoPendiente != "" && textoPendiente != texto)
    {
      ttsrust_say(textoPendiente);
      textoPendiente = "";
      yield return new WaitForSeconds(CalcularDuracion(texto));
    }
    hablando = false;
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
