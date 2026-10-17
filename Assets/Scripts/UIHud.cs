using UnityEngine;
using TMPro;
using System.Collections;

public class UIHud : MonoBehaviour
{
    public static UIHud I { get; private set; }

    [Header("Labels")]
    public TextMeshProUGUI mainLabel;
    public TextMeshProUGUI scoreLabel;
    public TextMeshProUGUI toastLabel;

    [Header("Toast")]
    [Range(0.2f, 5f)] public float toastTime = 1.2f;

    Coroutine subscribeCo;
    Coroutine toastCo;

    void Awake()
    {
        I = this;
        if (toastLabel) toastLabel.text = "";
    }

    void OnEnable()
    {
        if (subscribeCo != null) StopCoroutine(subscribeCo);
        subscribeCo = StartCoroutine(SubscribeWhenReady());
    }

    void OnDisable()
    {
        if (subscribeCo != null) StopCoroutine(subscribeCo);
        if (GameManager.I != null)
        {
            GameManager.I.OnMainProgress -= UpdateMain;
            GameManager.I.OnScoreChanged -= UpdateScore;
            GameManager.I.OnAllMainCollected -= OnGateOpened;
            GameManager.I.OnCheckpoint -= OnCheckpoint;
        }
    }

    IEnumerator SubscribeWhenReady()
    {
        while (GameManager.I == null) yield return null;

        GameManager.I.OnMainProgress += UpdateMain;
        GameManager.I.OnScoreChanged += UpdateScore;
        GameManager.I.OnAllMainCollected += OnGateOpened;
        GameManager.I.OnCheckpoint += OnCheckpoint;

        UpdateMain(GameManager.I.mainCollected, GameManager.I.mainRequired);
        UpdateScore(GameManager.I.score);
        if (toastLabel) toastLabel.text = "";
    }

    void UpdateMain(int cur, int req)
    {
        if (mainLabel) mainLabel.text = $"Gold Orbs: {cur}/{req}";
    }

    void UpdateScore(int s)
    {
        if (scoreLabel) scoreLabel.text = $"Score: {s}";
    }

    void OnGateOpened() => ShowToast("Gate Opened!");
    void OnCheckpoint() => ShowToast("Checkpoint!");

    public void ShowToast(string msg)
    {
        if (!toastLabel) return;
        if (toastCo != null) StopCoroutine(toastCo);
        toastCo = StartCoroutine(CoToast(msg));
    }

    IEnumerator CoToast(string msg)
    {
        toastLabel.text = msg;
        yield return new WaitForSecondsRealtime(toastTime);
        if (toastLabel && toastLabel.text == msg) toastLabel.text = "";
    }
}
