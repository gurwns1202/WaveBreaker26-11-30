using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private float speed = 5.0f;
    private Rigidbody2D _rigidbody2D;
    private Vector2 _input = Vector2.zero;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _rigidbody2D = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        _rigidbody2D.linearVelocity = _input * speed;
    }

    public void OnMove(InputAction.CallbackContext callback)
    {
        _input = callback.ReadValue<Vector2>();
    }
}
