using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Health))]
public class TargetDummy : MonoBehaviour
{
    [SerializeField] private Color idleColor = Color.white;
    [SerializeField] private Color hitColor = Color.red;
    [SerializeField] private Color deadColor = Color.gray;
    [SerializeField] private float hitFlashDuration = 0.15f;
    [SerializeField] private float respawnDelay = 2f;

    private Health health;
    private Renderer targetRenderer;
    private Coroutine flashRoutine;

    void Awake()
    {
        health = GetComponent<Health>();
        targetRenderer = GetComponentInChildren<Renderer>();
    }

    void OnEnable()
    {
        health.Damaged += HandleDamaged;
        health.Died += HandleDied;
        SetColor(idleColor);
    }

    void OnDisable()
    {
        health.Damaged -= HandleDamaged;
        health.Died -= HandleDied;
    }

    private void HandleDamaged(float amount, Vector3 hitPoint)
    {
        Debug.Log($"{name} hit for {amount}. Health: {health.CurrentHealth}/{health.MaxHealth}");

        if (health.IsDead)
        {
            return;
        }

        if (flashRoutine != null)
        {
            StopCoroutine(flashRoutine);
        }

        flashRoutine = StartCoroutine(FlashHit());
    }

    private void HandleDied()
    {
        Debug.Log($"{name} destroyed.");
        SetColor(deadColor);
        StartCoroutine(Respawn());
    }

    private IEnumerator FlashHit()
    {
        SetColor(hitColor);
        yield return new WaitForSeconds(hitFlashDuration);
        SetColor(idleColor);
        flashRoutine = null;
    }

    private IEnumerator Respawn()
    {
        yield return new WaitForSeconds(respawnDelay);
        health.ResetHealth();
        SetColor(idleColor);
    }

    private void SetColor(Color color)
    {
        if (targetRenderer != null)
        {
            targetRenderer.material.color = color;
        }
    }
}
