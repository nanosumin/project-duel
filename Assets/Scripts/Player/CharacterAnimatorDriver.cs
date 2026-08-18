using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class CharacterAnimatorDriver : MonoBehaviour
{
    [SerializeField] private Animator animator;
    [SerializeField] private float speedDamping = 0.1f;

    private CharacterController controller;
    private int speedHash;
    private int motionSpeedHash;
    private int groundedHash;
    private int freeFallHash;

    void Awake()
    {
        controller = GetComponent<CharacterController>();

        if (animator == null)
        {
            animator = GetComponentInChildren<Animator>();
        }

        speedHash = Animator.StringToHash("Speed");
        motionSpeedHash = Animator.StringToHash("MotionSpeed");
        groundedHash = Animator.StringToHash("Grounded");
        freeFallHash = Animator.StringToHash("FreeFall");
    }

    void Update()
    {
        if (animator == null || animator.runtimeAnimatorController == null)
        {
            return;
        }

        Vector3 horizontalVelocity = controller.velocity;
        horizontalVelocity.y = 0f;

        SetFloatIfPresent(speedHash, horizontalVelocity.magnitude);
        SetFloatIfPresent(motionSpeedHash, 1f);
        SetBoolIfPresent(groundedHash, controller.isGrounded);
        SetBoolIfPresent(freeFallHash, !controller.isGrounded && controller.velocity.y < -2f);
    }

    private void SetFloatIfPresent(int hash, float value)
    {
        if (HasParameter(hash, AnimatorControllerParameterType.Float))
        {
            animator.SetFloat(hash, value, speedDamping, Time.deltaTime);
        }
    }

    private void SetBoolIfPresent(int hash, bool value)
    {
        if (HasParameter(hash, AnimatorControllerParameterType.Bool))
        {
            animator.SetBool(hash, value);
        }
    }

    private bool HasParameter(int hash, AnimatorControllerParameterType type)
    {
        foreach (AnimatorControllerParameter parameter in animator.parameters)
        {
            if (parameter.nameHash == hash && parameter.type == type)
            {
                return true;
            }
        }

        return false;
    }
}
