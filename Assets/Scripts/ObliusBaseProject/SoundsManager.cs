using UnityEngine;
using System.Collections;

public class SoundsManager : MonoBehaviour
{

    public AudioSource baseSource;


    public AudioClip[] gameSounds;
    public AudioClip[] comboSounds;

    public static SoundsManager instance;

    bool cannotExecuteSound;
    float timeToBePaused = 0.1f;


    public static bool audioEnabled = true;


    void Awake()
    {
        instance = this;
    }


    // Update is called once per frame
    void Update()
    {
        if (SoundsManager.audioEnabled == false)
        {
            AudioListener.volume = 0;
        }
        else
        {
            AudioListener.volume = 1;
        }
    }

    public void PlayHitSound()
    {
        Play(gameSounds[2]);
    }

    public void PlayGameOverSound()
    {
        Play(gameSounds[1]);
    }

    public void PlayMenuButtonSound()
    {
        Play(gameSounds[0]);
    }
    public void PlayComboSound (int i)
    {
       
        if (i > comboSounds.Length - 1)
        {
            Play(comboSounds[comboSounds.Length-1],0.7f);
                        return; }
        Play(comboSounds[i], 0.7f);
    }



    public void Play(AudioClip clip,float volume=1)
    {
        StartCoroutine(PlayAndDestroySource(clip,volume));
    }

    public AudioSource CreateTempSource(AudioSource audioSource)
    {
        AudioSource tempSource = GameObject.Instantiate(audioSource.gameObject).GetComponent<AudioSource>();
       
        return tempSource;
    }

    private IEnumerator PlayAndDestroySource(AudioClip clip,float volum)
    {
        AudioSource audioSource = GameObject.Instantiate(baseSource.gameObject).GetComponent<AudioSource>();

        audioSource.transform.SetParent(transform);
        audioSource.name = clip.name + "_AudioSource";
        audioSource.clip = clip;
        audioSource.volume = volum;
        audioSource.Play();

        while (audioSource.isPlaying)
        {
            yield return new WaitForEndOfFrame();
        }

        Destroy(audioSource.gameObject);
    }

}
