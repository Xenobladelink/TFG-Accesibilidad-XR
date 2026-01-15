using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FlechaAudio3D : MonoBehaviour
{
    private GameManager gameManager;

    public static FlechaAudio3D Instance;
    HashSet<AudioEmitter> activeEmitters = new HashSet<AudioEmitter>();

    public Canvas canvas;
    Vector3 posFlecha;
    public GameObject flechaPrefab;
    Hashtable flechas = new Hashtable();
    public Transform xrCamera;

    void Awake()
    {
        gameManager = FindAnyObjectByType<GameManager>();
        Instance = this;
    }

    // Update is called once per frame
    void Update()
    {
        if (gameManager.visorAudioIsOn())
        {
            foreach (var emitter in activeEmitters)
            {
                Vector3 dir = emitter.transform.position - xrCamera.position;
                Vector3 localDir = xrCamera.InverseTransformDirection(dir.normalized);
                if (flechas.ContainsKey(emitter))
                {
                    UpdateCursor(localDir,(GameObject)flechas[emitter]);
                } else
                {
                    GenerateCursor(localDir, emitter);
                }
            }
        }
    }

    public void Register(AudioEmitter emitter)
    {
        activeEmitters.Add(emitter);
    }

    public void Unregister(AudioEmitter emitter)
    {
        GameObject flecha = (GameObject)flechas[emitter];
        Destroy(flecha);
        flechas.Remove(emitter);
        activeEmitters.Remove(emitter);
    }

    private void GenerateCursor(Vector3 posAudio, AudioEmitter emitter)
    {
        GameObject flecha = Instantiate(flechaPrefab, canvas.transform);
        float angulo = Mathf.Atan2(posAudio.x, posAudio.z);
        RectTransform flechaRect = flecha.GetComponent<RectTransform>();
        Vector2 circlePos = new Vector2(Mathf.Sin(angulo), Mathf.Cos(angulo)) * 250f;
        flechaRect.anchoredPosition = circlePos;
        flechaRect.localRotation = Quaternion.Euler(0, 0, -angulo * Mathf.Rad2Deg);
        flechas.Add(emitter,flecha);
    }

    private void UpdateCursor(Vector3 posAudio, GameObject flecha)
    {
        float angulo = Mathf.Atan2(posAudio.x, posAudio.z);
        RectTransform flechaRect = flecha.GetComponent<RectTransform>();
        Vector2 circlePos = new Vector2(Mathf.Sin(angulo), Mathf.Cos(angulo)) * 250f;
        flechaRect.anchoredPosition = circlePos;
        flechaRect.localRotation = Quaternion.Euler(0, 0, -angulo * Mathf.Rad2Deg);
    }
}
