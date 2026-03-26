using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[DefaultExecutionOrder(-11)]
public class AudioManager : Singleton<AudioManager>
{
    private Queue<AudioSource> m_AudioSourceQueue;
    //private AudioSource _audioSource;
    [SerializeField] private List<AudioClip> _cliplist;
    protected override void Awake()
    {
        base.Awake();

        m_AudioSourceQueue = new Queue<AudioSource>();
        foreach (AudioSource audioSource in GetComponentsInChildren<AudioSource>())
        {
            m_AudioSourceQueue.Enqueue(audioSource);
        }
    }

    public void Play(AudioClipType audioClipType)
    {
        if (!JSONDataManager.Instance.data.Sound) return;

        if (m_AudioSourceQueue.Count != 0)
        {
            AudioSource audioSource = m_AudioSourceQueue.Dequeue();
            m_AudioSourceQueue.Enqueue(audioSource);

            audioSource.clip = _cliplist[(int)audioClipType];
            audioSource.Play();
        }
    }
}
public enum AudioClipType
{
    ButtonClick,
    Hit,
    MoneyOrder,
}
