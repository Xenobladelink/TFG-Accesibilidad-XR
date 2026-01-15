using UnityEngine;

public class AudioEmitter : MonoBehaviour
{
    private GameManager gameManager;

    private AudioSource source;
    bool wasPlaying = false;

    void Awake()
    {
        gameManager = FindAnyObjectByType<GameManager>();
        source = GetComponent<AudioSource>();
    }

    void Update()
    {
        if (gameManager.visorAudioIsOn())
        {
            if (source.isPlaying && !wasPlaying)
            {
                FlechaAudio3D.Instance.Register(this);
            }

            if (!source.isPlaying && wasPlaying)
            {
                FlechaAudio3D.Instance.Unregister(this);
            }

            wasPlaying = source.isPlaying;
        } else
        {
            if (wasPlaying)
            {
                FlechaAudio3D.Instance.Unregister(this);
                wasPlaying = false;
            }
        }
    }
}