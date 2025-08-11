using _0_Scripts.BaseClass;
using UnityEngine;
using System.Collections.Generic;

namespace _0_Scripts
{
    public class SoundManager : SingletonMono<SoundManager>
    {
        private List<AudioSource> _audioSources;
        public AudioClip buildSound;
        public AudioClip destroySound;

        public int maxAudioSources = 5;

        protected override void Awake()
        {
            base.Awake();
            _audioSources = new List<AudioSource>(maxAudioSources);
            for (int i = 0; i < maxAudioSources; i++)
            {
                AudioSource audioSource = gameObject.AddComponent<AudioSource>();
                audioSource.playOnAwake = false;
                _audioSources.Add(audioSource);
            }
        }
        
        public void PlaySound(AudioClip clip)
        {
            if (clip == null || Time.timeSinceLevelLoad <= 0.1f) return;

            AudioSource availableSource = GetAvailableAudioSource();
            if (availableSource != null)
            {
                availableSource.PlayOneShot(clip);
            }
        }
        
        public void PlayBuildSound()
        {
            PlaySound(buildSound);
        }
        
        public void PlayDestroySound()
        {
            PlaySound(destroySound);
        }
        
        private AudioSource GetAvailableAudioSource()
        {
            foreach (var audioSource in _audioSources)
            {
                if (!audioSource.isPlaying)
                {
                    return audioSource;
                }
            }
            return null;
        }
    }
}