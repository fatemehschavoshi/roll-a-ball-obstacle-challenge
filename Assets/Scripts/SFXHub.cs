using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class SFXHub : MonoBehaviour
{
    public static SFXHub I;
    AudioSource src;

    void Awake()
    {
        I = this;
        src = GetComponent<AudioSource>();
        if (AudioManager.I && AudioManager.I.sfxGroup && src)
            src.outputAudioMixerGroup = AudioManager.I.sfxGroup;
    }

    public void Play(AudioClip clip, float vol = 1f)
    {
        if (!clip) return;

        if (AudioManager.I)
        {
            AudioManager.I.PlaySFX(clip, vol);
            return;
        }

        if (src) src.PlayOneShot(clip, vol);
        else AudioSource.PlayClipAtPoint(clip, Camera.main ? Camera.main.transform.position : Vector3.zero, vol);
    }
}
