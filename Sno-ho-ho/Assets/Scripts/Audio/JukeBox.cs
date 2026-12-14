using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class JukeBox : MonoBehaviour
{
    public static JukeBox Instance { get; private set; }
    AudioSource audioSource;
    [SerializeField] List<AudioClip> songList;
    int index = 0;

    void Awake()
    {
        if(Instance != null)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        audioSource = GetComponent<AudioSource>();
    }

    void Start()
    {
        Play();
    }

    public void Play()
    {
        audioSource.clip = songList[index++];
        audioSource.Play();
        index %= songList.Count;

        Invoke(nameof(Play), audioSource.clip.length);
    }
}
