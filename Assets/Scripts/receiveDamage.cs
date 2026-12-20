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
    [Tooltip("0 para cambio instantáneo; >0 para suavizado.")]
    public float smoothBarSpeed = 12f;

    [Header("Estadísticas y Ataque")]
    public int maxHealth = 100;
    public int health = 100;
    public int damagePerHit = 25;
    public int damageToPlayer = 10;
    public float alcanceAtaqueReal = 1.6f;
    public float cooldownAtaque = 0.8f;
    public string projectileTag = "Projectile";

    [Header("Referencias")]
    public Transform playerTransform;
    public PlayerManager playerManager;
    public NavMeshAgent agent;
    public MonoBehaviour enemyNavigation; // Opcional; si tiene Die() se invoca por seguro

    [Header("Animación y Muerte")]
    public Animator animator;
    public string isMovingParam = "IsMoving";
    public string dieTriggerParam = "Die";
    public float tiempoDesaparecer = 2.5f;

    [Header("Sonido al morir")]
    public AudioSource deathAudioSource;
    public AudioClip deathClip;

    [Header("Partículas al morir")]
    public ParticleSystem deathParticlesPrefab;
    public Vector3 particleOffset = new Vector3(0f, 1f, 0f);
    public float particleDestroyDelay = 3f;

    [Header("Drop Extra (Opcional - evitar duplicar emblema)")]
    public bool usarDropExtra = false;
    public GameObject dropPrefab;
    public Vector3 dropOffset = new Vector3(0f, 0.5f, 0f);

    private bool isDead = false;
    private float nextAttackTime = 0f;
    private float targetFill = 1f;
    private bool hasIsMovingParam = false;
    private bool hasDieTriggerParam = false;

    void Awake()
    {
        if (agent == null)
            agent = GetComponent<NavMeshAgent>();

        if (animator == null)
            animator = GetComponentInChildren<Animator>();

        if (playerManager == null)
            playerManager = FindFirstObjectByType<PlayerManager>();

        if (playerTransform == null && playerManager != null)
            playerTransform = playerManager.transform;

        if (maxHealth <= 0)
            maxHealth = Mathf.Max(1, health);

        health = Mathf.Clamp(health, 0, maxHealth);
        CacheAnimatorParameters();
        ForzarConfiguracionBarra();
        ActualizarUI(instantaneo: true);
    }

    void Update()
    {
        ActualizarBarraSuave();

        if (isDead)
            return;

        ActualizarAnimacionMovimiento();

        if (playerTransform == null || playerManager == null)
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
        if (isDead || !collision.gameObject.CompareTag(projectileTag))
            return;

        Destroy(collision.gameObject);
        AplicarDanio(damagePerHit);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (isDead || !other.CompareTag(projectileTag))
            return;

        Destroy(other.gameObject);
        AplicarDanio(damagePerHit);
    }

    public void AplicarDanio(int cantidad)
    {
        if (isDead)
            return;

        health = Mathf.Max(0, health - Mathf.Max(0, cantidad));
        ActualizarUI(instantaneo: false);

        if (health <= 0)
        {
            Die();
        }
    }

    private void CacheAnimatorParameters()
    {
        hasIsMovingParam = false;
        hasDieTriggerParam = false;

        if (animator == null || animator.runtimeAnimatorController == null)
            return;

        foreach (AnimatorControllerParameter param in animator.parameters)
        {
            if (param.name == isMovingParam && param.type == AnimatorControllerParameterType.Bool)
                hasIsMovingParam = true;
            else if (param.name == dieTriggerParam && param.type == AnimatorControllerParameterType.Trigger)
                hasDieTriggerParam = true;
        }
    }

    private void ForzarConfiguracionBarra()
    {
        if (healthBarFill == null)
            return;

        if (healthBarFill.type != Image.Type.Filled)
        {
            healthBarFill.type = Image.Type.Filled;
            healthBarFill.fillMethod = Image.FillMethod.Horizontal;
            healthBarFill.fillOrigin = (int)Image.OriginHorizontal.Left;
        }
    }

    private void ActualizarAnimacionMovimiento()
    {
        if (animator == null || !hasIsMovingParam)
            return;

        bool seMueve = false;
        if (agent != null && agent.enabled && agent.isOnNavMesh)
        {
            seMueve = agent.velocity.sqrMagnitude > 0.04f;
        }

        animator.SetBool(isMovingParam, seMueve);
    }

    private void ActualizarUI(bool instantaneo)
    {
        if (healthText != null)
            healthText.text = health.ToString();

        float denom = maxHealth > 0 ? maxHealth : 100f;
        targetFill = Mathf.Clamp01(health / denom);

        if (healthBarFill == null)
            return;

        if (instantaneo || smoothBarSpeed <= 0f)
        {
            healthBarFill.fillAmount = targetFill;
            healthBarFill.color = Color.Lerp(lowHealthColor, fullHealthColor, targetFill);
        }
    }

    private void ActualizarBarraSuave()
    {
        if (healthBarFill == null || smoothBarSpeed <= 0f)
            return;

        if (!Mathf.Approximately(healthBarFill.fillAmount, targetFill))
        {
            healthBarFill.fillAmount = Mathf.MoveTowards(
                healthBarFill.fillAmount,
                targetFill,
                smoothBarSpeed * Time.deltaTime
            );
            healthBarFill.color = Color.Lerp(lowHealthColor, fullHealthColor, healthBarFill.fillAmount);
        }
    }

    private void Die()
    {
        if (isDead)
            return;

        isDead = true;
        ActualizarUI(instantaneo: true);

        // 1. Desactiva colliders para evitar impactos extra durante la muerte
        foreach (Collider col in GetComponentsInChildren<Collider>())
        {
            col.enabled = false;
        }

        // 2. Detiene el NavMeshAgent de forma segura
        if (agent != null)
        {
            if (agent.enabled && agent.isOnNavMesh)
            {
                agent.isStopped = true;
                agent.ResetPath();
            }
            agent.enabled = false;
        }

        // 3. Oculta HUD flotante del enemigo
        if (healthBarFill != null && healthBarFill.transform.parent != null)
            healthBarFill.transform.parent.gameObject.SetActive(false);
        if (healthText != null)
            healthText.gameObject.SetActive(false);

        // 4. Audio de muerte
        if (deathClip != null)
        {
            if (deathAudioSource != null && deathAudioSource.enabled)
                deathAudioSource.PlayOneShot(deathClip);
            else
                AudioSource.PlayClipAtPoint(deathClip, transform.position);
        }

        // 5. Partículas de muerte
        if (deathParticlesPrefab != null)
        {
            ParticleSystem particles = Instantiate(
                deathParticlesPrefab,
                transform.position + particleOffset,
                Quaternion.identity
            );
            particles.gameObject.SetActive(true);
            particles.Play(true);
            Destroy(particles.gameObject, particleDestroyDelay);
        }

        // 6. Animación de muerte
        if (animator != null)
        {
            animator.enabled = true;
            if (hasIsMovingParam)
                animator.SetBool(isMovingParam, false);
            if (hasDieTriggerParam)
            {
                animator.ResetTrigger(dieTriggerParam);
                animator.SetTrigger(dieTriggerParam);
            }
        }

        // 7. Aviso a navegación si existe
        if (enemyNavigation != null && enemyNavigation.enabled)
        {
            enemyNavigation.SendMessage("Die", SendMessageOptions.DontRequireReceiver);
        }

        // 8. Drop extra solo si lo habilitás explícitamente
        if (usarDropExtra && dropPrefab != null)
        {
            GameObject drop = Instantiate(dropPrefab, transform.position + dropOffset, Quaternion.identity);
            Rigidbody rb = drop.GetComponent<Rigidbody>();
            if (rb != null)
            {
                Vector3 impulso = new Vector3(Random.Range(-1.5f, 1.5f), 4f, Random.Range(-1.5f, 1.5f));
                rb.AddForce(impulso, ForceMode.Impulse);
            }
        }

        // 9. Registra kill y drop de emblema (25%) en PlayerManager
        PlayerManager pm = playerManager != null ? playerManager : FindFirstObjectByType<PlayerManager>();
        if (pm != null)
        {
            pm.RegistrarKill(transform.position, true);
        }

        Destroy(gameObject, tiempoDesaparecer);
    }
}