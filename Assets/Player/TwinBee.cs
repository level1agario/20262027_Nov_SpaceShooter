using JetBrains.Annotations;
using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering.Universal;

public class TwinBee : MonoBehaviour
{
    [Header("Shot")]
    [SerializeField] GameObject shotPrefab;
    [SerializeField] Transform shotPosition;

    [Header("InputActions")]
    [SerializeField] InputActionReference move;
    [Space()]
    [SerializeField] InputActionReference shot;
    [SerializeField] InputActionReference bomb;

    [SerializeField] private Camera gameplayCamera;

    private CapsuleCollider2D playerCollider;

    private void Awake()
    {
        playerCollider = GetComponent<CapsuleCollider2D>();
    }

    private void OnEnable()
    {
        move.action.Enable();
        shot.action.Enable();
        bomb.action.Enable();

        move.action.started += OnMove;
        move.action.performed += OnMove;
        move.action.canceled += OnMove;

        shot.action.started += OnShot;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    } 

    // Update is called once per frame
    void Update()
    {
        if (mustShot)
        {
            mustShot = false;
            Instantiate(shotPrefab, shotPosition.position, Quaternion.identity);
        }  
    }

    private void FixedUpdate()
    {
        Vector3 position = transform.position;
        Vector3 nextPosition =
            position + (Vector3)(rawMovement * 10f) * Time.fixedDeltaTime;

        float depth = gameplayCamera.WorldToViewportPoint(position).z;
        Vector3 bottomLeft = gameplayCamera.ViewportToWorldPoint(
            new Vector3(0f, 0f, depth));
        Vector3 topRight = gameplayCamera.ViewportToWorldPoint(
            new Vector3(1f, 1f, depth));

        Bounds bounds = playerCollider.bounds;
        Vector3 centerOffset = bounds.center - position;

        nextPosition.x = Mathf.Clamp(
            nextPosition.x,
            bottomLeft.x + bounds.extents.x - centerOffset.x,
            topRight.x - bounds.extents.x - centerOffset.x);

        nextPosition.y = Mathf.Clamp(
            nextPosition.y,
            bottomLeft.y + bounds.extents.y - centerOffset.y,
            topRight.y - bounds.extents.y - centerOffset.y);

        transform.position = nextPosition;
    }

    private void OnDisable()
    {
        move.action.Disable();
        shot.action.Disable();
        bomb.action.Disable();

        move.action.started -= OnMove;
        move.action.performed -= OnMove;
        move.action.canceled -= OnMove;

        shot.action.started -= OnShot;

    }

    Vector2 rawMovement;
    private void OnMove(InputAction.CallbackContext ctx)
    {
        rawMovement = ctx.ReadValue<Vector2>();
    }

    bool mustShot = false;
    private void OnShot(InputAction.CallbackContext context)
    {
        mustShot = true;
    }

}