using _0_Scripts.BaseClass;
using UnityEngine;
using System.Collections.Generic;

namespace _0_Scripts
{
    public class SoundManager : SingletonMono<SoundManager>
    {
        private List<AudioSource> _audioSources;  // 音效池
        public AudioClip buildSound;
        public AudioClip destroySound;

        public int maxAudioSources = 5;  // 最大音效源数量

        protected override void Awake()
        {
            base.Awake();

            // 初始化音效池
            _audioSources = new List<AudioSource>(maxAudioSources);

            // 创建指定数量的 AudioSource
            for (int i = 0; i < maxAudioSources; i++)
            {
                AudioSource audioSource = gameObject.AddComponent<AudioSource>();
                audioSource.playOnAwake = false;  // 不自动播放
                _audioSources.Add(audioSource);
            }
        }

        // 播放音效
        public void PlaySound(AudioClip clip)
        {
            if (clip == null || Time.timeSinceLevelLoad <= 0.1f) return;

            AudioSource availableSource = GetAvailableAudioSource();
            if (availableSource != null)
            {
                availableSource.PlayOneShot(clip);
            }
        }

        // 播放建造音效
        public void PlayBuildSound()
        {
            PlaySound(buildSound);
        }

        // 播放销毁音效
        public void PlayDestroySound()
        {
            PlaySound(destroySound);
        }

        // 获取一个空闲的 AudioSource
        private AudioSource GetAvailableAudioSource()
        {
            // 查找一个没有播放音效的 AudioSource
            foreach (var audioSource in _audioSources)
            {
                if (!audioSource.isPlaying)
                {
                    return audioSource;  // 找到空闲的 AudioSource
                }
            }
            return null;  // 如果没有空闲的 AudioSource，则返回 null
        }
    }
}