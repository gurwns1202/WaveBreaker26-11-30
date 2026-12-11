using UnityEngine;


public class EnemyController : MonoBehaviour
{
    [SerializeField] private float _speed;
    [SerializeField] private Transform _target;
    [SerializeField] private Rigidbody2D _rigidbody;

    private Animator _animator;

    private void Awake()
    {
        _rigidbody = GetComponent<Rigidbody2D>();
        _animator = GetComponent<Animator>();
    }

    private void Start()
    {
        _target = GameManager.Instance.Player;
    }

    private void FixedUpdate()
    {
        if (GameManager.Instance.Player == null)
            return;
        Vector3 direction = (_target.position - transform.position).normalized;
        _rigidbody.linearVelocity = direction * _speed;
    }

    private void Update()
    {
        _animator.SetBool(Constants.IsMovingString, _rigidbody.linearVelocity.sqrMagnitude > 0);
        FlipDirection();
    }

    private void FlipDirection()
    {
        if ( _rigidbody.linearVelocity.x < 0 && transform.localScale.x > 0)
        {
            transform.localScale = new Vector3(-1, 1, 1);
        }
        else if ( _rigidbody.linearVelocity.x > 0 && transform.localScale.x < 0)
        {
            transform.localScale = new Vector3(1, 1, 1);
        }
    }
    
    
}


