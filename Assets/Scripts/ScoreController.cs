using System;
using UnityEngine;
using UnityEngine.UI;

public class ScoreController : MonoBehaviour
{
    [Header("UI Elements")]
    [SerializeField] private Text ScoreText;
    
    private static ScoreController _instance;
    public static ScoreController Instance
    {
        get
        {
            if (_instance == null) _instance = FindFirstObjectByType<ScoreController>();
            return _instance;
        }
        set => _instance = value;
    }

    private int _score = 0;
    public int Score => _score;

    private void Awake()
    {
        Instance = this;
        UpdateScoreUI();
    }

    private void OnEnable()
    {
        AttachListeners();
    }

    private void OnDisable()
    {
        DettachListeners();
    }

    private void AttachListeners()
    {
        GameEvents.EnemyKilled += EnemyKilled;
    }

    private void DettachListeners()
    {
        GameEvents.EnemyKilled -= EnemyKilled;
    }
    
    private void EnemyKilled(IEnemy enemy, bool killedByWeakness)
    {
        AddScore(killedByWeakness ? 50 : 25);
    }

    public void AddScore(int score)
    {
        _score += score;
        UpdateScoreUI();
    }

    private void UpdateScoreUI()
    {
        if (ScoreText != null) ScoreText.text = _score + "";
    }
}
