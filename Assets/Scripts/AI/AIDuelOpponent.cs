using UnityEngine;

[RequireComponent(typeof(DuelCombatant))]
[RequireComponent(typeof(CharacterController))]
public class AIDuelOpponent : MonoBehaviour
{
    [Header("Target")]
    [SerializeField] private Transform target;

    [Header("Movement")]
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float strafeRange = 7f;
    [SerializeField] private float directionChangeInterval = 0.7f;
    [SerializeField] private float gravity = 20f;

    [Header("Prediction")]
    [SerializeField] private float maxLeadDistance = 5f;
    [SerializeField, Range(0f, 1f)] private float aimAtCurrentPositionChance = 0.25f;
    [SerializeField] private float commitDelayMin = 1f;
    [SerializeField] private float commitDelayMax = 4f;

    private DuelCombatant combatant;
    private CharacterController controller;
    private Vector3 spawnPosition;
    private float strafeDirection = 1f;
    private float nextDirectionChangeTime;
    private float commitTime;
    private float verticalVelocity;
    private DuelPhase lastPhase = DuelPhase.Intro;

    void Awake()
    {
        combatant = GetComponent<DuelCombatant>();
        controller = GetComponent<CharacterController>();
        spawnPosition = transform.position;
    }

    void Update()
    {
        DuelManager duel = DuelManager.Instance;
        if (duel == null)
        {
            return;
        }

        if (duel.Phase != lastPhase)
        {
            HandlePhaseEntered(duel.Phase, duel);
            lastPhase = duel.Phase;
        }

        FaceTarget();

        if (duel.Phase == DuelPhase.Predict)
        {
            TryCommit(duel);
        }

        if (duel.AllowsMovement && !combatant.Health.IsDead)
        {
            Strafe();
        }
        else
        {
            ApplyGravityOnly();
        }
    }

    private void HandlePhaseEntered(DuelPhase phase, DuelManager duel)
    {
        if (phase == DuelPhase.Predict)
        {
            commitTime = Time.unscaledTime + Random.Range(commitDelayMin, Mathf.Min(commitDelayMax, duel.PredictDuration * 0.9f));
        }
    }

    private void TryCommit(DuelManager duel)
    {
        if (combatant.HasCommitted || target == null || Time.unscaledTime < commitTime)
        {
            return;
        }

        Vector3 predictedPosition = PredictTargetPosition();
        Transform aim = combatant.AimSource != null ? combatant.AimSource : transform;
        Vector3 direction = predictedPosition - aim.position;

        if (direction.sqrMagnitude < 0.001f)
        {
            direction = transform.forward;
        }

        combatant.CommitShot(aim.position, direction);
    }

    private Vector3 PredictTargetPosition()
    {
        Vector3 basePosition = target.position;

        if (Random.value < aimAtCurrentPositionChance)
        {
            return basePosition;
        }

        Vector2 randomLead = Random.insideUnitCircle * maxLeadDistance;
        return basePosition + new Vector3(randomLead.x, 0f, randomLead.y);
    }

    private void FaceTarget()
    {
        if (target == null)
        {
            return;
        }

        Vector3 toTarget = target.position - transform.position;
        toTarget.y = 0f;

        if (toTarget.sqrMagnitude > 0.001f)
        {
            transform.rotation = Quaternion.LookRotation(toTarget);
        }
    }

    private void Strafe()
    {
        if (Time.time >= nextDirectionChangeTime)
        {
            strafeDirection = Random.value < 0.5f ? -1f : 1f;
            nextDirectionChangeTime = Time.time + directionChangeInterval;
        }

        Vector3 offsetFromSpawn = transform.position - spawnPosition;
        if (Mathf.Abs(offsetFromSpawn.x) > strafeRange)
        {
            strafeDirection = -Mathf.Sign(offsetFromSpawn.x) * Mathf.Sign(transform.right.x);
        }

        Vector3 move = transform.right * strafeDirection * moveSpeed;
        ApplyGravity();
        controller.Move(new Vector3(move.x, verticalVelocity, move.z) * Time.deltaTime);
    }

    private void ApplyGravityOnly()
    {
        ApplyGravity();
        controller.Move(new Vector3(0f, verticalVelocity, 0f) * Time.deltaTime);
    }

    private void ApplyGravity()
    {
        if (controller.isGrounded)
        {
            verticalVelocity = -1f;
        }
        else
        {
            verticalVelocity -= gravity * Time.deltaTime;
        }
    }
}
