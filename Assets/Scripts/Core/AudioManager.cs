using UnityEngine;

namespace SoldierGame.Core
{
    /// <summary>
    /// Sound hooks. Audio clips are optional in the prototype — every Play* method
    /// is a no-op if no clip is assigned, so gameplay code can call them freely and
    /// real SFX can be dropped in later without touching callers.
    /// </summary>
    public class AudioManager : MonoBehaviour
    {
        public static AudioManager Instance { get; private set; }

        [Header("Optional placeholder clips")]
        public AudioClip shoot;
        public AudioClip hit;
        public AudioClip explosion;
        public AudioClip gate;
        public AudioClip win;
        public AudioClip lose;
        public AudioClip uiClick;

        [Range(0f, 1f)] public float sfxVolume = 0.6f;

        private AudioSource _source;

        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;

            _source = gameObject.GetComponent<AudioSource>();
            if (_source == null) _source = gameObject.AddComponent<AudioSource>();
            _source.playOnAwake = false;
        }

        private void Play(AudioClip clip, float volumeScale = 1f)
        {
            if (clip == null || _source == null) return;
            _source.PlayOneShot(clip, sfxVolume * volumeScale);
        }

        public void PlayShoot()      => Play(shoot, 0.35f);
        public void PlayHit()        => Play(hit, 0.5f);
        public void PlayExplosion()  => Play(explosion);
        public void PlayGate()       => Play(gate);
        public void PlayWin()        => Play(win);
        public void PlayLose()       => Play(lose);
        public void PlayClick()      => Play(uiClick, 0.7f);
    }
}
