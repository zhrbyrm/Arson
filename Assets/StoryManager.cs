using UnityEngine;

public class StoryManager : MonoBehaviour
{
    public static StoryManager Instance;

    private AudioSource currentAudio;
    private GameObject currentTarget;
    private bool isPaused = false;

    void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    public void PlayStory(GameObject target, AudioSource audio)
    {
        if (currentTarget == target) return;

        StopStory();

        currentTarget = target;
        currentAudio = audio;
        isPaused = false;

        if (currentAudio != null)
            currentAudio.Play();
    }

    public void StopStory()
    {
        if (currentAudio != null)
            currentAudio.Stop();

        currentAudio = null;
        currentTarget = null;
        isPaused = false;
    }

   
    public void PauseStory()
    {
        if (currentAudio != null && currentAudio.isPlaying)
        {
            currentAudio.Pause();
            isPaused = true;
        }
    }

  
    public void ResumeStory()
    {
        if (currentAudio != null && isPaused)
        {
            currentAudio.UnPause();
            isPaused = false;
        }
    }

    public bool IsPaused()
    {
        return isPaused;
    }
}
