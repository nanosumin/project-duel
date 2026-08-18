using UnityEngine;

[RequireComponent(typeof(Health))]
public class DuelCombatant : MonoBehaviour
{
    [Header("Identity")]
    [SerializeField] private string displayName = "Duelist";

    [Header("Shot")]
    [SerializeField] private Transform aimSource;
    [SerializeField] private float damage = 60f;
    [SerializeField] private float range = 100f;
    [SerializeField] private LayerMask hitMask = ~0;

    [Header("Marker")]
    [SerializeField] private bool showOwnMarker = true;
    [SerializeField] private Color markerColor = new Color(1f, 0.8f, 0.2f);

    private GameObject marker;

    public Health Health { get; private set; }
    public string DisplayName => displayName;
    public Transform AimSource => aimSource;
    public bool HasCommitted { get; private set; }
    public Vector3 CommitOrigin { get; private set; }
    public Vector3 CommitDirection { get; private set; }
    public Vector3 PredictedPoint { get; private set; }

    void Awake()
    {
        Health = GetComponent<Health>();

        if (aimSource == null)
        {
            Camera childCamera = GetComponentInChildren<Camera>();
            aimSource = childCamera != null ? childCamera.transform : transform;
        }
    }

    public void CommitFromAim()
    {
        CommitShot(aimSource.position, aimSource.forward);
    }

    public void CommitShot(Vector3 origin, Vector3 direction)
    {
        if (HasCommitted || Health.IsDead)
        {
            return;
        }

        CommitOrigin = origin;
        CommitDirection = direction.normalized;
        HasCommitted = true;
        PredictedPoint = FindPredictedPoint();

        if (showOwnMarker)
        {
            ShowMarker(PredictedPoint);
        }
    }

    public void ClearCommit()
    {
        HasCommitted = false;

        if (marker != null)
        {
            Destroy(marker);
            marker = null;
        }
    }

    public bool ResolveShot(out DuelCombatant victim)
    {
        victim = null;

        if (!HasCommitted)
        {
            return false;
        }

        DuelCombatant target = FindTargetAlongShot();
        if (target == null)
        {
            return false;
        }

        victim = target;
        target.Health.TakeDamage(damage, target.transform.position);
        return true;
    }

    private Vector3 FindPredictedPoint()
    {
        Ray ray = new Ray(CommitOrigin, CommitDirection);

        if (Physics.Raycast(ray, out RaycastHit hit, range, hitMask, QueryTriggerInteraction.Ignore))
        {
            return hit.point;
        }

        return CommitOrigin + CommitDirection * range;
    }

    private DuelCombatant FindTargetAlongShot()
    {
        RaycastHit[] hits = Physics.RaycastAll(CommitOrigin, CommitDirection, range, hitMask, QueryTriggerInteraction.Ignore);
        System.Array.Sort(hits, (a, b) => a.distance.CompareTo(b.distance));

        foreach (RaycastHit hit in hits)
        {
            DuelCombatant combatant = hit.collider.GetComponentInParent<DuelCombatant>();

            if (combatant == this)
            {
                continue;
            }

            // The first solid thing along the shot blocks it, whether or not it is a duelist.
            return combatant;
        }

        return null;
    }

    private void ShowMarker(Vector3 position)
    {
        if (marker == null)
        {
            marker = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            marker.name = $"{displayName} Prediction Marker";
            marker.transform.localScale = Vector3.one * 0.4f;
            Destroy(marker.GetComponent<Collider>());

            Renderer markerRenderer = marker.GetComponent<Renderer>();
            if (markerRenderer != null)
            {
                markerRenderer.material.color = markerColor;
            }
        }

        marker.transform.position = position;
    }
}
