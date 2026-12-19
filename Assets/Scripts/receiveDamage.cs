using UnityEngine;
using UnityEngine.AI;
using UnityEngine.UI;
using TMPro;

public class receiveDamage : MonoBehaviour
{
    [Header("UI de Vida")]
    public TextMeshProUGUI healthText;
    public Image healthBarFill;
    public Color fullHealthColor = Color.green;
    public Color lowHealthColor = Color.red;

    [Header("Estadísticas y Ataque")]
    public int health = 100;
    public float alcanceAtaqueReal = 1.6f;
    public float cooldownAtaque = 0.8f;
    public EnemyNavigation enemyNavigation;

    [Header("Animación y Muerte")]
    public Animator animator;
    public float tiempoDesaparecer = 2.5f; // Segundos antes de que desaparezca el cuerpo

    [Header("Sonido al morir")]
    public AudioSource deathAudioSource;
    public AudioClip deathClip;

    [Header("Partículas al morir")]
    public ParticleSystem deathParticlesPrefab;
    public Vector3 particleOffset = new Vector3(0f, 1f, 0f);
    public float particleDestroyDelay = 3f;

    [Header("Objeto al morir (Drop)")]
    public GameObject dropPrefab;
    public Vector3 dropOffset = new Vector3(0f, 0.5f, 0f);

    private NavMeshAgent agent;
    private Transform playerTransform;
    private PlayerManager playerManager;
    private int damageToPlayer = 10;
    private float nextAttackTime = 0f;
    private int maxHealth;
    private bool isDead = false;

    void Start()
    {
        if (enemyNavigation == null)
            enemyNavigation = GetComponent<EnemyNavigation>();

        if (animator == null)
            animator = GetComponent<Animator>();

        agent = GetComponent<NavMeshAgent>();

        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
        {
            playerTransform = playerObj.transform;
            playerManager = playerObj.GetComponent<PlayerManager>();
        }

        //ConfigurarPorTag();

        //maxHealth = health;
        //ActualizarUI();
    }

    //void ConfigurarPorTag()
    //{
    //    float speed = 3.5f;
    //    float escala = 1f;

    //    if (CompareTag("Enemy"))
    //    {
    //        health = 100;
    //        speed = 3.5f;
    //        escala = 1f;
    //        damageToPlayer = 10;
    //    }
    //    else if (CompareTag("EnemyTank"))
    //    {
    //        health = 250;
    //        speed = 1.8f;
    //        escala = 1.4f;
    //        damageToPlayer = 20;
    //    }
    //    else if (CompareTag("EnemyFast"))
    //    {
    //        health = 50;
    //        speed = 6.5f;
    //        escala = 0.75f;
    //        damageToPlayer = 8;
    //    }

    //    transform.localScale = new Vector3(escala, escala, escala);

    //    if (agent != null)
    //    {
    //        agent.speed = speed;
    //        agent.stoppingDistance = Mathf.Max(0.5f, alcanceAtaqueReal - 0.5f);
    //    }
    //}

    void Update()
    {
        if (isDead || playerTransform == null || playerManager == null)
            return;

        Vector3 posEnemigo = new Vector3(transform.position.x, 0f, transform.position.z);
        Vector3 posJugador = new Vector3(playerTransform.position.x, 0f, playerTransform.position.z);
        float distancia = Vector3.Distance(posEnemigo, posJugador);

        if (distancia <= alcanceAtaqueReal && Time.time >= nextAttackTime)
        {
            nextAttackTime = Time.time + cooldownAtaque;
            playerManager.TakeDamage(damageToPlayer);
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (isDead || !collision.gameObject.CompareTag("Projectile"))
            return;

        Destroy(collision.gameObject);

        health = Mathf.Max(0, health - 25);
        ActualizarUI();

        if (health <= 0)
        {
            Die();
        }
    }

    void ActualizarUI()
    {
        if (healthText != null)
            healthText.text = health.ToString();

        if (healthBarFill != null && maxHealth > 0)
        {
            float healthRatio = (float)health / maxHealth;
            healthBarFill.fillAmount = healthRatio;
            healthBarFill.color = Color.Lerp(lowHealthColor, fullHealthColor, healthRatio);
        }
    }

    private void Die()
    {
        if (isDead) return;
        isDead = true;

        // 1. Quita TODOS los colliders (padre e hijos) para eliminar la hitbox al instante
        foreach (Collider col in GetComponentsInChildren<Collider>())
        {
            col.enabled = false;
        }

        // 2. Detiene el movimiento y colisión del NavMeshAgent
        if (agent != null)
        {
            agent.isStopped = true;
            agent.enabled = false;
        }

        // 3. Oculta la barra de vida flotante del enemigo al morir
        if (healthBarFill != null && healthBarFill.transform.parent != null)
            healthBarFill.transform.parent.gameObject.SetActive(false);
        if (healthText != null)
            healthText.gameObject.SetActive(false);

        // 4. Reproduce sonido de muerte sin cortarse cuando desaparezca el cuerpo
        if (deathClip != null)
        {
            AudioSource.PlayClipAtPoint(deathClip, transform.position);
        }

        // 5. Instancia y fuerza la reproducción de la explosión (incluso sus sub-partículas)
        if (deathParticlesPrefab != null)
        {
            ParticleSystem particles = Instantiate(deathParticlesPrefab, transform.position + particleOffset, Quaternion.identity);
            particles.gameObject.SetActive(true);
            particles.Play(true);
            Destroy(particles.gameObject, particleDestroyDelay);
        }

       // 6. Suelta el Drop (si ya tienes dropPrefab para monedas/otros)
        if (dropPrefab != null)
        {
            GameObject drop = Instantiate(dropPrefab, transform.position + dropOffset, Quaternion.identity);
            Rigidbody rb = drop.GetComponent<Rigidbody>();
            if (rb != null)
            {
                Vector3 impulso = new Vector3(Random.Range(-1.5f, 1.5f), 4f, Random.Range(-1.5f, 1.5f));
                rb.AddForce(impulso, ForceMode.Impulse);
            }
        }

        // Suma la kill y tira el emblema con 25% desde PlayerManager
        PlayerManager pm = playerManager != null ? playerManager : FindFirstObjectByType<PlayerManager>();
        if (pm != null)
        {
            pm.RegistrarKill(transform.position, true);
        }

        if (animator != null)
            animator.SetTrigger("Die");

        if (enemyNavigation != null)
            enemyNavigation.Die();

        // 7. Destruye el cuerpo completamente tras X segundos
        Destroy(gameObject, tiempoDesaparecer);
    }
}