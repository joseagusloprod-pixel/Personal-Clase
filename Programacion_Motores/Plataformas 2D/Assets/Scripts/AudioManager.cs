using UnityEngine;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(AudioSource))]
public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [Header("Music Clips")]
    [SerializeField] private AudioClip menuMusicClip;   // Asignar "Menu"
    [SerializeField] private AudioClip juegoMusicClip;  // Asignar "Juego"

    [Header("SFX Clips")]
    [SerializeField] private AudioClip jumpClip;        // Asignar "Jump"
    [SerializeField] private AudioClip hitClip;         // Asignar "Hit"
    [SerializeField] private AudioClip deadClip;        // Asignar "Dead"
    [SerializeField] private AudioClip recogibleClip;   // Asignar "Recogible"

    [Header("Volume Settings")]
    [Range(0f, 1f)][SerializeField] private float sfxVolume = 1f;
    [Range(0f, 1f)][SerializeField] private float musicVolume = 0.4f;

    private AudioSource sfxSource;
    private AudioSource musicSource;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        sfxSource = GetComponent<AudioSource>();
        sfxSource.playOnAwake = false;
        sfxSource.loop = false;
        sfxSource.spatialBlend = 0f;
        sfxSource.volume = sfxVolume;

        musicSource = gameObject.AddComponent<AudioSource>();
        musicSource.playOnAwake = false;
        musicSource.loop = true;
        musicSource.spatialBlend = 0f;
        musicSource.volume = musicVolume;

        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void Start()
    {
        PlayMusicForScene(SceneManager.GetActiveScene().name);
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
        }
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        PlayMusicForScene(scene.name);
    }

    private void PlayMusicForScene(string sceneName)
    {
        // Si el nombre de la escena empieza con "Level" o es "Game" o "Juego", reproduce música de juego
        if (sceneName.StartsWith("Level") || sceneName.Equals("Game") || sceneName.Equals("Juego"))
        {
            PlayMusic(juegoMusicClip);
        }
        else if (sceneName == "EndLevel" || sceneName == "GameOver")
        {
            // Opcional: Detener música o dejar en silencio en pantallas de fin
            musicSource.Stop();
            musicSource.clip = null;
        }
        else
        {
            // Menú principal y otras escenas
            PlayMusic(menuMusicClip);
        }
    }

    public void PlayMusic(AudioClip clip)
    {
        if (clip == null) return;
        if (musicSource.clip == clip && musicSource.isPlaying) return;

        musicSource.clip = clip;
        musicSource.volume = musicVolume;
        musicSource.Play();
    }

    private void PlaySFX(AudioClip clip)
    {
        if (clip != null)
        {
            sfxSource.PlayOneShot(clip, sfxVolume);
        }
    }

    // Métodos públicos para llamar desde tus otros scripts:
    public void PlayJump() => PlaySFX(jumpClip);
    public void PlayHit() => PlaySFX(hitClip);
    public void PlayDead() => PlaySFX(deadClip);
    public void PlayRecogible() => PlaySFX(recogibleClip);
}
