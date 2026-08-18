using System;
using System.Collections;
using UnityEngine;

public enum DuelPhase
{
    Intro,
    Predict,
    Move,
    Resolve,
    RoundResult,
    MatchResult
}

public class DuelManager : MonoBehaviour
{
    public static DuelManager Instance { get; private set; }

    [Header("Combatants")]
    [SerializeField] private DuelCombatant player;
    [SerializeField] private DuelCombatant opponent;

    [Header("Timing (real seconds)")]
    [SerializeField] private float introDuration = 1.5f;
    [SerializeField] private float predictDuration = 6f;
    [SerializeField] private float moveDuration = 2.5f;
    [SerializeField] private float resolveDuration = 1.2f;
    [SerializeField] private float roundResultDuration = 1.8f;
    [SerializeField] private float matchResultDuration = 4f;

    [Header("Slow Motion")]
    [SerializeField, Range(0.02f, 1f)] private float slowMotionScale = 0.1f;

    private Vector3 playerSpawnPosition;
    private Quaternion playerSpawnRotation;
    private Vector3 opponentSpawnPosition;
    private Quaternion opponentSpawnRotation;
    private float defaultFixedDeltaTime;

    public DuelPhase Phase { get; private set; }
    public float PhaseTimeRemaining { get; private set; }
    public int RoundNumber { get; private set; }
    public string StatusMessage { get; private set; } = "";

    public DuelCombatant Player => player;
    public DuelCombatant Opponent => opponent;
    public float MoveDuration => moveDuration;
    public float PredictDuration => predictDuration;
    public bool AllowsMovement => Phase == DuelPhase.Predict || Phase == DuelPhase.Move;
    public bool AllowsCommit => Phase == DuelPhase.Predict;

    public event Action<DuelPhase> PhaseChanged;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        defaultFixedDeltaTime = Time.fixedDeltaTime;
    }

    void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
            SetTimeScale(1f);
        }
    }

    void Start()
    {
        if (player == null || opponent == null)
        {
            Debug.LogError("DuelManager needs both a player and an opponent combatant.");
            enabled = false;
            return;
        }

        playerSpawnPosition = player.transform.position;
        playerSpawnRotation = player.transform.rotation;
        opponentSpawnPosition = opponent.transform.position;
        opponentSpawnRotation = opponent.transform.rotation;

        StartCoroutine(RunMatch());
    }

    private IEnumerator RunMatch()
    {
        while (true)
        {
            ResetMatch();

            while (!player.Health.IsDead && !opponent.Health.IsDead)
            {
                RoundNumber++;

                yield return RunTimedPhase(DuelPhase.Intro, introDuration, $"Round {RoundNumber}");
                yield return RunPredictPhase();
                yield return RunTimedPhase(DuelPhase.Move, moveDuration, "MOVE - dodge the prediction");
                yield return RunResolvePhase();

                if (player.Health.IsDead || opponent.Health.IsDead)
                {
                    break;
                }

                yield return RunTimedPhase(DuelPhase.RoundResult, roundResultDuration, StatusMessage);
            }

            yield return RunTimedPhase(DuelPhase.MatchResult, matchResultDuration, BuildMatchMessage());
        }
    }

    private IEnumerator RunPredictPhase()
    {
        SetPhase(DuelPhase.Predict, "PREDICT - where will they be?");
        SetTimeScale(slowMotionScale);

        PhaseTimeRemaining = predictDuration;

        while (PhaseTimeRemaining > 0f)
        {
            if (player.HasCommitted && opponent.HasCommitted)
            {
                break;
            }

            PhaseTimeRemaining -= Time.unscaledDeltaTime;
            yield return null;
        }

        PhaseTimeRemaining = 0f;

        if (!player.HasCommitted)
        {
            player.CommitFromAim();
        }

        if (!opponent.HasCommitted)
        {
            opponent.CommitFromAim();
        }

        SetTimeScale(1f);
    }

    private IEnumerator RunResolvePhase()
    {
        SetPhase(DuelPhase.Resolve, "FIRE");

        bool playerHit = player.ResolveShot(out _);
        bool opponentHit = opponent.ResolveShot(out _);

        StatusMessage = BuildRoundMessage(playerHit, opponentHit);

        player.ClearCommit();
        opponent.ClearCommit();

        yield return WaitUnscaled(resolveDuration);
    }

    private IEnumerator RunTimedPhase(DuelPhase phase, float duration, string message)
    {
        SetPhase(phase, message);
        yield return WaitUnscaled(duration);
    }

    private IEnumerator WaitUnscaled(float duration)
    {
        PhaseTimeRemaining = duration;

        while (PhaseTimeRemaining > 0f)
        {
            PhaseTimeRemaining -= Time.unscaledDeltaTime;
            yield return null;
        }

        PhaseTimeRemaining = 0f;
    }

    private string BuildRoundMessage(bool playerHit, bool opponentHit)
    {
        if (playerHit && opponentHit)
        {
            return "TRADE - both predictions landed";
        }

        if (playerHit)
        {
            return "HIT - you read them";
        }

        if (opponentHit)
        {
            return "YOU WERE HIT";
        }

        return "BOTH MISSED";
    }

    private string BuildMatchMessage()
    {
        if (player.Health.IsDead && opponent.Health.IsDead)
        {
            return "DRAW";
        }

        if (opponent.Health.IsDead)
        {
            return "YOU WIN";
        }

        return "YOU LOSE";
    }

    private void ResetMatch()
    {
        RoundNumber = 0;
        StatusMessage = "";

        player.ClearCommit();
        opponent.ClearCommit();
        player.Health.ResetHealth();
        opponent.Health.ResetHealth();

        Teleport(player.transform, playerSpawnPosition, playerSpawnRotation);
        Teleport(opponent.transform, opponentSpawnPosition, opponentSpawnRotation);
    }

    private static void Teleport(Transform target, Vector3 position, Quaternion rotation)
    {
        CharacterController controller = target.GetComponent<CharacterController>();

        if (controller != null)
        {
            controller.enabled = false;
        }

        target.SetPositionAndRotation(position, rotation);

        if (controller != null)
        {
            controller.enabled = true;
        }
    }

    private void SetPhase(DuelPhase phase, string message)
    {
        Phase = phase;
        StatusMessage = message;
        PhaseChanged?.Invoke(phase);
    }

    private void SetTimeScale(float scale)
    {
        Time.timeScale = scale;
        Time.fixedDeltaTime = defaultFixedDeltaTime * scale;
    }
}
