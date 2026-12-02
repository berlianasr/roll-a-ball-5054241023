using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(Rigidbody))]
public class PlayerController : MonoBehaviour
{
    [SerializeField] private float moveForce = 8f;
    [SerializeField] private float sprintMultiplier = 1.6f;
    [SerializeField] private float dashImpulse = 6.5f;
    [SerializeField] private float dashCooldown = 3f;

    private Rigidbody body;
    private Vector3 moveDirection;
    private float dashCooldownRemaining;
    private bool dashQueued;

    public float DashCooldownRemaining => dashCooldownRemaining;

    private void Awake()
    {
        body = GetComponent<Rigidbody>();
    }

    private void Update()
    {
        Keyboard keyboard = Keyboard.current;
        if (keyboard == null) return;

        dashCooldownRemaining = Mathf.Max(0f, dashCooldownRemaining - Time.deltaTime);
        moveDirection = ReadMoveDirection(keyboard);

        if (keyboard.rKey.wasPressedThisFrame)
        {
            if (GameManager.Instance != null)
                GameManager.Instance.RestartGame();
            else
                SceneManager.LoadScene(SceneManager.GetActiveScene().name);
            return;
        }

        bool gameEnded = GameManager.Instance != null && GameManager.Instance.IsEnded;
        if (!gameEnded && keyboard.spaceKey.wasPressedThisFrame && dashCooldownRemaining <= 0f)
            dashQueued = true;
    }

    private void FixedUpdate()
    {
        if (GameManager.Instance != null && GameManager.Instance.IsEnded)
        {
            dashQueued = false;
            return;
        }

        Keyboard keyboard = Keyboard.current;
        if (keyboard == null) return;
        float sprint = keyboard.leftShiftKey.isPressed || keyboard.rightShiftKey.isPressed
            ? sprintMultiplier
            : 1f;

        body.AddForce(moveDirection * moveForce * sprint, ForceMode.Force);

        if (!dashQueued) return;
        dashQueued = false;
        TryDash();
    }

    public bool TryDash()
    {
        if (dashCooldownRemaining > 0f || (GameManager.Instance != null && GameManager.Instance.IsEnded))
            return false;
        Vector3 dashDirection = moveDirection.sqrMagnitude > 0.01f
            ? moveDirection
            : new Vector3(body.linearVelocity.x, 0f, body.linearVelocity.z).normalized;
        if (dashDirection.sqrMagnitude < 0.01f) dashDirection = transform.forward;
        body.AddForce(dashDirection.normalized * dashImpulse, ForceMode.Impulse);
        dashCooldownRemaining = dashCooldown;
        return true;
    }

    private static Vector3 ReadMoveDirection(Keyboard keyboard)
    {
        float horizontal = (keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed ? 1f : 0f)
            - (keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed ? 1f : 0f);
        float vertical = (keyboard.wKey.isPressed || keyboard.upArrowKey.isPressed ? 1f : 0f)
            - (keyboard.sKey.isPressed || keyboard.downArrowKey.isPressed ? 1f : 0f);
        return new Vector3(horizontal, 0f, vertical).normalized;
    }
}
