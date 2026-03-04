using UnityEngine;

public class SoundManager : MonoBehaviour
{
    public static SoundManager Instance { get; private set; }
    public AudioSource gunShootingSound;
    public AudioClip alienWalking;
    public AudioClip alienChase;
    public AudioClip alienAttack;
    public AudioClip alienHurt;
    public AudioClip alienDeath;

    public AudioSource alienChannel;
    public AudioSource alienChannel2;

    public AudioSource playerChannel;
    public AudioClip gameOverMusic;
    public bool soundsMuted = false;
    
    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
        }
        else
        {
            Instance = this;
        }
    }
    
    private void Update()
    {
        if (soundsMuted)
        {
            if (alienChannel.isPlaying) alienChannel.Stop();
            if (alienChannel2.isPlaying) alienChannel2.Stop();
        }
    }
}
