using UnityEngine;

public class Bible : MonoBehaviour
{
    [SerializeField] private int damage = 10;
    private void OnTriggerEnter2D(Collider2D Other)
    {
        var damageable = Other.GetComponent<Damageable>();
        if (damageable != null && Other.CompareTag("Enemy"))
        {
            damageable.TakeDamage(damage);
        }
    }


}
