using UnityEngine;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(AudioSource))]
public class MusicManager : MonoBehaviour
{
    public static MusicManager Instance;
    public AudioClip menuClip, mapaClip, combateClip;
    private AudioSource src;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            src = GetComponent<AudioSource>();
            SceneManager.sceneLoaded += OnSceneLoaded;
        }
        else
        {
            Destroy(gameObject);
        }
    }
    void OnDestroy() => SceneManager.sceneLoaded -= OnSceneLoaded;

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        AudioClip next = null;
        switch (scene.buildIndex)
        {
            case 0: next = menuClip; break; // MainMenu
            case 1: next = mapaClip; break;
            case 2: next = combateClip; break;
        }

        if (next != null && src.clip != next)
        {
            src.clip = next;
            src.loop = true;
            src.Play();
        }
    }
}
