using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using TMPro;
using System;
using System.Reflection;

public class Subtitulos : MonoBehaviour
{
    private GameManager gameManager;
    private AudioSource source;
    public string texto;
    public GameObject subtitulosPrefab;
    public Canvas canvas;
    private int palabrasAMostrar = 5;
    private bool wasPlaying;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        gameManager = FindAnyObjectByType<GameManager>();
        source = GetComponent<AudioSource>();
        wasPlaying = false;
    }

    // Update is called once per frame
    void Update()
    {
        if (gameManager.subtitulosIsOn())
        {
            if (source.isPlaying && !wasPlaying)
            {
                wasPlaying = true;
                StartCoroutine(generarTexto());
            }
        }
        if(!source.isPlaying && wasPlaying)
        {
            wasPlaying = false;
        }
    }

    private IEnumerator generarTexto()
    {
        int nPalabras = texto.Split(' ').Length;
        if(nPalabras > palabrasAMostrar)
        {
            string[] palabras = texto.Split(' ');
            for(int i = 0; i < Math.Ceiling((double)nPalabras/palabrasAMostrar); i++)
            {
                string textoAMostrar = "";
                for(int k = i*palabrasAMostrar; k < Mathf.Min(palabrasAMostrar,nPalabras-i*palabrasAMostrar)+i*palabrasAMostrar; k++)
                {
                    textoAMostrar = textoAMostrar + palabras[k] + " ";
                }
                GameObject subtitulo = Instantiate(subtitulosPrefab, canvas.transform);
                subtitulo.GetComponentInChildren<TMP_Text>().text = textoAMostrar;
                if (gameManager.contrasteIsOn())
                {
                    subtitulo.GetComponentInChildren<TMP_Text>().ForceMeshUpdate();
                    Vector2 size = new Vector2(
                        subtitulo.GetComponentInChildren<TMP_Text>().preferredWidth,
                        subtitulo.GetComponentInChildren<TMP_Text>().preferredHeight
                    );
                    subtitulo.GetComponent<Image>().rectTransform.sizeDelta = size + new Vector2(40,20);
                }
                else
                {
                    Color color = subtitulo.GetComponent<Image>().color;
                    color.a = 0f;
                    subtitulo.GetComponent<Image>().color = color;
                }
                yield return new WaitForSeconds(Mathf.Max(0.5f, palabrasAMostrar * 0.20f));
                Destroy(subtitulo);
            }
        }
        else
        {
            GameObject subtitulo = Instantiate(subtitulosPrefab, canvas.transform);
            subtitulo.GetComponentInChildren<TMP_Text>().text = texto;
            if (gameManager.contrasteIsOn())
            {
                subtitulo.GetComponentInChildren<TMP_Text>().ForceMeshUpdate();
                Vector2 size = new Vector2(
                    subtitulo.GetComponentInChildren<TMP_Text>().preferredWidth,
                    subtitulo.GetComponentInChildren<TMP_Text>().preferredHeight
                );
                subtitulo.GetComponent<Image>().rectTransform.sizeDelta = size + new Vector2(40,20);
            }
            else
            {
                Color color = subtitulo.GetComponent<Image>().color;
                color.a = 0f;
                subtitulo.GetComponent<Image>().color = color;
            }
            yield return new WaitForSeconds(Mathf.Max(0.5f, palabrasAMostrar * 0.20f));
            Destroy(subtitulo);
        }
    }
}
