using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class PitchShiftedAudio : MonoBehaviour
{
    AudioSource audioSource;
    float defaultPitch;
    [SerializeField] Vector2 pitchRange;
    [SerializeField] bool destroyAfterPlay = false;

    void Awake()
    {
        audioSource = GetComponent<AudioSource>();
        defaultPitch = audioSource.pitch;
    }

    void Start()
    {
        if(audioSource.playOnAwake) Play();
    }

    public void Play()
    {
        audioSource.pitch = defaultPitch * Random.Range(pitchRange.x, pitchRange.y);
        audioSource.Play();
        if(destroyAfterPlay)
        {
            Invoke(nameof(Destroy), audioSource.clip.length);
        }
    }

    private void Destroy()
    {
        Destroy(gameObject);
    }
    
}
