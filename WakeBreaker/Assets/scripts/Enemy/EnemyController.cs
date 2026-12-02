using UnityEngine;
using UnityEngine.AI;

public class EnemyController : MonoBehaviour
{
    [SerializeField] private float _speed;
    [SerializeField] private Transform _target;
    [SerializeField] private Rigidbody2D _rigidbody;
    private void Awake()
    {
        _rigidbody = GetComponent<Rigidbody2D>();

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
    private void OnTriggerEnter2D(Collider2D other)
    {
        var Damageable = other.GetComponent<Damageable>();
        if (Damageable != null)
        {
            Damageable.TakeDamage(10);
        }
    }
}
