using UnityEngine;

public class HealthPoint : MonoBehaviour
{
    [SerializeField] float maxHealth = 10f;
    [SerializeField] GameObject hitParticle;

    private float health;

    public void TakeDamage(float damage)
    {
        health = Mathf.Clamp(health - damage, 0f, maxHealth);

        if(hitParticle)
        {
            GameObject hitParticleInstance = Instantiate(hitParticle, transform.position, transform.rotation);
            if(hitParticleInstance)
            {
                Destroy(hitParticleInstance, 0.5f);
            }
        }

        if (health <= 0f)
            Dead();
    }

    void Dead()
    {
        Debug.Log($"{transform.name}: Dead");
        // To do: 사망 로직 구현, 플레이어와 몬스터의 로직이 다를 수 있으므로 델리게이트 호출로 할 수 있다.
    }
}
