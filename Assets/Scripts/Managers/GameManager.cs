using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Duel Phase (Phase 3+)")]
    [SerializeField] private bool isPredictingPhase;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }

    public bool IsPredictingPhase() => isPredictingPhase;

    public void SetPredictingPhase(bool predicting)
    {
        isPredictingPhase = predicting;
    }
}
