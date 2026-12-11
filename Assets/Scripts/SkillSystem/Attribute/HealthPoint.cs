using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class HealthPoint : MonoBehaviour
{
    [Header("Health")]
    [SerializeField] float maxHealth = 10f;

    private float health = 0f;

    [Header("Effect")]
    [SerializeField] GameObject hitParticle;
    [SerializeField] AudioClip hitSound;

    private AudioSource audioSource;

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
        audioSource.loop = false;
        audioSource.playOnAwake = false;
        audioSource.spatialBlend = 1f;
        audioSource.rolloffMode = AudioRolloffMode.Linear;
    }

    private void Start()
    {
        health = maxHealth;
    }

    public void TakeDamage(float damage)
    {
        health = Mathf.Clamp(health - damage, 0f, maxHealth);

        SpawnHitParticle();
        SpawnHitSound();

        if (health <= 0f)
            Dead();
    }

    void SpawnHitParticle()
    {
        if (hitParticle)
        {
            GameObject hitParticleInstance = Instantiate(hitParticle, transform.position, transform.rotation);
            if (hitParticleInstance)
            {
                Destroy(hitParticleInstance, 0.5f);
            }
        }
    }

    void SpawnHitSound()
    {
        if(hitSound)
        {
            audioSource.clip = hitSound;
            audioSource.Play();
        }
    }

    void Dead()
    {
        // To do: 사망 로직 구현, 플레이어와 몬스터의 로직이 다를 수 있으므로 델리게이트 호출로 할 수 있다.
    }
}
