using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private float speed = 5.0f;
    [SerializeField] private int maxExp = 100;
    [SerializeField] private int currentExp = 0;
    [SerializeField] private int level = 1;
    private Damageable _damageable;
    private Rigidbody2D _rigidbody2D;
    private Animator _animator;
    
    private Vector2 _input = Vector2.zero;
    
    
    
    void Start()
    {
        _damageable = GetComponent<Damageable>();
        _rigidbody2D = GetComponent<Rigidbody2D>();
        _animator = GetComponent<Animator>();
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        if (IsGameOver())
        {
            _rigidbody2D.linearVelocity =  Vector2.zero;
            return;
        }

        _rigidbody2D.linearVelocity = _input * speed;
    }

    void Update()
    {
        if (IsGameOver())
            return;
        
        _animator.SetBool("isMoving", _input.sqrMagnitude > 0);
    }

    public void OnMove(InputAction.CallbackContext callback)
    {
        _input = callback.ReadValue<Vector2>();

        FlipDirection();
    }

    private void FlipDirection()
    {
        if (IsGameOver())
            return;
        
        if (_input.x < 0 && transform.localScale.x > 0)
        {
            transform.localScale = new Vector3(-1, 1, 1);
        }
        else if (_input.x > 0 && transform.localScale.x < 0)
        {
            transform.localScale = new Vector3(1, 1, 1);
        }
    }

    private bool IsGameOver()
    {
        return _damageable != null && _damageable.IsDead;
    }

    public void AddExp(int amount)
    {
        currentExp += amount;
        if (currentExp >= maxExp)
        {
            level++;
            currentExp = 0;
            maxExp *= 2;
        }
    }
}
