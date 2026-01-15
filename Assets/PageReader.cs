using UnityEngine;
using Vuforia;

public class PageReader : MonoBehaviour
{
    private AudioSource audioSource;
    private ObserverBehaviour observer;

    void Awake()
    {
        audioSource = GetComponent<AudioSource>();
        observer = GetComponent<ObserverBehaviour>();

        if (audioSource != null)
            audioSource.playOnAwake = false;
    }

    void OnEnable()
    {
        if (observer != null)
            observer.OnTargetStatusChanged += OnStatusChanged;
    }

    void OnDisable()
    {
        if (observer != null)
            observer.OnTargetStatusChanged -= OnStatusChanged;
    }

    void OnStatusChanged(ObserverBehaviour behaviour, TargetStatus status)
    {
        if (status.Status == Status.TRACKED ||
            status.Status == Status.EXTENDED_TRACKED)
        {
            StoryManager.Instance.PlayStory(gameObject, audioSource);
        }
        else
        {
            StoryManager.Instance.StopStory();
        }
    }
}
