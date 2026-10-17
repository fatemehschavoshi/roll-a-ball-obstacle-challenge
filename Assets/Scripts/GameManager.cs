using UnityEngine;
using System;

public class GameManager : MonoBehaviour
{
    public static GameManager I { get; private set; }

    [Header("Main Collectibles (Gate A)")]
    public int mainRequired = 5;
    public int mainCollected = 0;

    [Header("Score")]
    public int score = 0;

    [Header("Respawn")]
    public Vector3 spawnPoint;
    public Quaternion spawnRot = Quaternion.identity;

    public event Action<int, int> OnMainProgress;
    public event Action<int> OnScoreChanged;
    public event Action OnAllMainCollected;
    public event Action OnCheckpoint;

    public event Action OnWin;

    void Awake()
    {
        if (I != null && I != this) { Destroy(gameObject); return; }
        I = this;
        DontDestroyOnLoad(gameObject);
    }

    void Start()
    {
        var p = GameObject.FindGameObjectWithTag("Player");
        if (p) { spawnPoint = p.transform.position; spawnRot = p.transform.rotation; }

        OnMainProgress?.Invoke(mainCollected, mainRequired);
        OnScoreChanged?.Invoke(score);
    }

    public void AddMain(int points = 0)
    {
        mainCollected++;
        if (points != 0) score += points;

        OnMainProgress?.Invoke(mainCollected, mainRequired);
        OnScoreChanged?.Invoke(score);

        if (mainCollected >= mainRequired) OnAllMainCollected?.Invoke();
    }

    public void AddBonus(int points)
    {
        score += points;
        OnScoreChanged?.Invoke(score);
    }

    public void SetCheckpoint(Vector3 pos, Quaternion rot)
    {
        spawnPoint = pos; spawnRot = rot;
        OnCheckpoint?.Invoke();
    }
    public void Win()
    {
        OnWin?.Invoke();
        Time.timeScale = 0f;
        Debug.Log("WIN!");
    }

}
