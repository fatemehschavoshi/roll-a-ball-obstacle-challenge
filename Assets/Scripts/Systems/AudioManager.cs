using UnityEngine;
using UnityEngine.Audio;

public class AudioManager : MonoBehaviour
{
    public static AudioManager I { get; private set; }

    [Header("Mixer & Groups")]
    public AudioMixer mixer;
    public AudioMixerGroup musicGroup;
    public AudioMixerGroup sfxGroup;

    [Header("Sources (auto if null)")]
    public AudioSource musicSource;
    public AudioSource sfxSource;

    void Awake()
    {
        if (I && I != this) { Destroy(gameObject); return; }
        I = this;
        DontDestroyOnLoad(gameObject);

        if (!musicSource)
        {
            musicSource = GetComponent<AudioSource>();
            if (!musicSource) musicSource = gameObject.AddComponent<AudioSource>();
            musicSource.playOnAwake = false;
            musicSource.loop = true;
        }
        if (!sfxSource)
        {
            var go = new GameObject("SFXSource");
            go.transform.SetParent(transform, false);
            sfxSource = go.AddComponent<AudioSource>();
            sfxSource.playOnAwake = false;
            sfxSource.loop = false;
            sfxSource.spatialBlend = 0f;
        }

        if (musicGroup) musicSource.outputAudioMixerGroup = musicGroup;
        if (sfxGroup) sfxSource.outputAudioMixerGroup = sfxGroup;
    }

    // ---------- BGM ----------
    public void PlayBGM(AudioClip clip, float volume = 1f, bool loop = true)
    {
        if (!clip || !musicSource) return;
        musicSource.clip = clip;
        musicSource.volume = volume;
        musicSource.loop = loop;
        musicSource.Play();
    }

    public void StopBGM() { if (musicSource && musicSource.isPlaying) musicSource.Stop(); }

    // ---------- SFX ----------
    public void PlaySFX(AudioClip clip, float volume = 1f)
    {
        if (!clip) return;
        if (sfxSource) sfxSource.PlayOneShot(clip, volume);
        else
        {
            var go = new GameObject("OneShotSFX");
            var src = go.AddComponent<AudioSource>();
            src.clip = clip;
            src.volume = volume;
            src.spatialBlend = 0f;
            if (sfxGroup) src.outputAudioMixerGroup = sfxGroup;
            src.Play();
            Destroy(go, clip.length + 0.1f);
        }

    }

    public void PlaySFX(AudioClip clip, Vector3 position, float volume = 1f, bool spatial3D = false)
    {
        if (!clip) return;

        if (sfxSource && !spatial3D)
        {
            sfxSource.transform.position = position;
            sfxSource.PlayOneShot(clip, volume);
            return;
        }

        var go = new GameObject("SFX_OneShot");
        go.transform.position = position;
        var src = go.AddComponent<AudioSource>();
        if (sfxGroup) src.outputAudioMixerGroup = sfxGroup;
        src.spatialBlend = spatial3D ? 1f : 0f;
        src.PlayOneShot(clip, volume);
        Destroy(go, clip.length + 0.05f);
    }
}
