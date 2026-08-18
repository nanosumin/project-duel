using UnityEngine;
using UnityEngine.InputSystem;

public class Weapon : MonoBehaviour
{
    [Header("Aim")]
    [SerializeField] private Transform aimSource;

    [Header("Ballistics")]
    [SerializeField] private float damage = 34f;
    [SerializeField] private float range = 100f;
    [SerializeField] private float fireCooldown = 0.4f;
    [SerializeField] private LayerMask hitMask = ~0;

    [Header("Debug")]
    [SerializeField] private bool drawShotRay = true;

    private PlayerMovement owner;
    private float nextFireTime;

    public event System.Action Fired;

    void Awake()
    {
        owner = GetComponentInParent<PlayerMovement>();

        if (aimSource == null && owner != null)
        {
            aimSource = owner.AimSource;
        }

        if (aimSource == null)
        {
            Camera mainCamera = Camera.main;
            if (mainCamera != null)
            {
                aimSource = mainCamera.transform;
            }
        }

        if (aimSource == null)
        {
            Debug.LogError("Weapon needs an aim source. Assign the player camera in the inspector.");
        }
    }

    void Update()
    {
        if (!CanFire())
        {
            return;
        }

        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            Fire();
        }
    }

    private bool CanFire()
    {
        if (aimSource == null || Mouse.current == null)
        {
            return false;
        }

        // Only shoot while the game view has mouse focus.
        if (Cursor.lockState != CursorLockMode.Locked)
        {
            return false;
        }

        if (owner != null && owner.CursorJustLocked)
        {
            return false;
        }

        return Time.time >= nextFireTime;
    }

    private void Fire()
    {
        nextFireTime = Time.time + fireCooldown;
        Fired?.Invoke();

        Ray ray = new Ray(aimSource.position, aimSource.forward);
        Vector3 endPoint = ray.origin + ray.direction * range;

        if (Physics.Raycast(ray, out RaycastHit hit, range, hitMask, QueryTriggerInteraction.Ignore))
        {
            endPoint = hit.point;

            IDamageable target = hit.collider.GetComponentInParent<IDamageable>();
            if (target != null)
            {
                target.TakeDamage(damage, hit.point);
            }
            else
            {
                Debug.Log($"Hit {hit.collider.name} (no health component)");
            }
        }

        if (drawShotRay)
        {
            Debug.DrawLine(ray.origin, endPoint, Color.yellow, 0.5f);
        }
    }
}
