using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Audio;

public class AudioOptions : MonoBehaviour
{
    [Header("Refs")]
    public AudioMixer mixer;
    public Slider musicSlider;
    public Slider sfxSlider;

    [Header("Defaults (0..1)")]
    [Range(0f, 1f)] public float defaultMusic = 0.65f;
    [Range(0f, 1f)] public float defaultSfx = 0.85f;

    const string MUSIC_PARAM = "MusicVol";
    const string SFX_PARAM = "SFXVol";
    const string PP_MUSIC = "pp_music";
    const string PP_SFX = "pp_sfx";

    void Awake()
    {
        if (!mixer && AudioManager.I) mixer = AudioManager.I.mixer;

        if (!musicSlider)
        {
            var go = GameObject.Find("MusicSlider");
            if (!go) go = GameObject.Find("Music Slider");
            if (go) musicSlider = go.GetComponent<Slider>() ?? go.GetComponentInChildren<Slider>(true);
        }
        if (!sfxSlider)
        {
            var go = GameObject.Find("SFXSlider");
            if (!go) go = GameObject.Find("Sfx Slider");
            if (go) sfxSlider = go.GetComponent<Slider>() ?? go.GetComponentInChildren<Slider>(true);
        }
    }

    void Start()
    {
        if (!mixer) { Debug.LogError("[AudioOptions] Mixer is NULL. Assign AM_Master."); return; }

        // Init values
        float m = PlayerPrefs.GetFloat(PP_MUSIC, defaultMusic);
        float s = PlayerPrefs.GetFloat(PP_SFX, defaultSfx);

        if (musicSlider)
        {
            musicSlider.minValue = 0f; musicSlider.maxValue = 1f;
            musicSlider.SetValueWithoutNotify(m);
            musicSlider.onValueChanged.AddListener(ApplyMusic);
        }
        if (sfxSlider)
        {
            sfxSlider.minValue = 0f; sfxSlider.maxValue = 1f;
            sfxSlider.SetValueWithoutNotify(s);
            sfxSlider.onValueChanged.AddListener(ApplySfx);
        }

        ApplyMusic(m);
        ApplySfx(s);


        if (mixer.GetFloat(MUSIC_PARAM, out var mv) && mixer.GetFloat(SFX_PARAM, out var sv))
            Debug.Log($"[AudioOptions] Boot → Music={mv:F1} dB, SFX={sv:F1} dB");
    }

    void OnDestroy()
    {
        if (musicSlider) musicSlider.onValueChanged.RemoveListener(ApplyMusic);
        if (sfxSlider) sfxSlider.onValueChanged.RemoveListener(ApplySfx);
    }

    static float Lin01ToDb(float v) => (v <= 0.0001f) ? -80f : Mathf.Log10(v) * 20f;

    void ApplyMusic(float v)
    {
        v = Mathf.Clamp01(v);
        mixer.SetFloat(MUSIC_PARAM, Lin01ToDb(v));
        PlayerPrefs.SetFloat(PP_MUSIC, v);
    }

    void ApplySfx(float v)
    {
        v = Mathf.Clamp01(v);
        mixer.SetFloat(SFX_PARAM, Lin01ToDb(v));
        PlayerPrefs.SetFloat(PP_SFX, v);
    }
}
