/*using UnityEngine;
using UnityEngine.AI;
using UnityEngine.UI;


public class skeleton : MonoBehaviour
{
    public Animator skeletonAnimator;
    public Transform player;
    private NavMeshAgent agent;
    private Vector3 randomDirection;
    private float changeDirectionTimer;
    private float minChange = 3f;
    private float maxChange = 8f;
    private float distance;
    public GameObject FireBall;
    private float TimerShot = 0f;
    public int health = 3;
    public GameObject Explosion;
    public Slider SliderSkeleton;
    private int age = 12;
    public GameObject slider;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        ChangeDirection();
    }

    // Update is called once per frame
    void Update()
    {
        Debug.Log("TimerShot " + TimerShot);
        Debug.Log("Возраст Марка " + age);
        if (TimerShot > 0)
        {
            //Time.deltaTime = Время одного кадра
            TimerShot -= Time.deltaTime;
            //Debug.Log(TimerShot);
        }
            distance = Vector3.Distance(transform.position, player.position);
        if (distance <= 10f && distance >= 2f)
        {
            agent.SetDestination(player.position);
            skeletonAnimator.SetBool("Walk", true);
        }
        else if (distance <= agent.stoppingDistance + 2 && TimerShot <= 0f)
        {
            Debug.Log("FireStrart");
            FireBall.SetActive(true);
            skeletonAnimator.SetTrigger("Attack");
            skeletonAnimator.SetBool("Walk", false);
            TimerShot = 10f;
        }
        else
        {
            changeDirectionTimer -= Time.deltaTime;
            if (changeDirectionTimer <= 0f)
            {
                ChangeDirection();
            }
            agent.SetDestination(transform.position + randomDirection);
        }
    }

    void ChangeDirection()
    {
        randomDirection = Random.insideUnitSphere * 10f;
        changeDirectionTimer = Random.Range(minChange, maxChange);
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Bulleet"))
        {
            Debug.Log("Столкновение патрона");
            health -= 1;
            SliderSkeleton.value = health;
            Debug.Log("HP Skeleton "+health);
        }
        if (health == 0)
        {
            Explosion.SetActive(true);
            Destroy(gameObject, 0.7f);
            Destroy(slider);
        }
    }
}*/
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.UI;

public class skeleton : MonoBehaviour
{
    public Animator skeletonAnimator;
    public Transform player;
    private NavMeshAgent agent;

    private Vector3 randomDirection;
    private float changeDirectionTimer;
    private float minChange = 3f;
    private float maxChange = 8f;

    private float distance;

    public GameObject FireBall;
    private float TimerShot = 0f;

    public int health = 3;
    public GameObject Explosion;
    public Slider SliderSkeleton;
    public GameObject slider; // Слайдер здоровья скелета на сцене

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        ChangeDirection();
        // Убедимся, что при старте снаряд выключен
        if (FireBall != null) FireBall.SetActive(false);
    }

    void Update()
    {
        // 1. Отсчет таймера перезарядки
        if (TimerShot > 0f)
        {
            TimerShot -= Time.deltaTime;
        }

        distance = Vector3.Distance(transform.position, player.position);

        // 2. Логика движения к игроку
        if (distance <= 10f && distance > agent.stoppingDistance + 1f)
        {
            agent.SetDestination(player.position);
            skeletonAnimator.SetBool("Walk", true);
            transform.LookAt(player);
        }
        // 3. Логика АТАКИ (стрельбы)
        else if (distance <= agent.stoppingDistance + 1f && TimerShot <= 0f)
        {
            transform.LookAt(player);
            Debug.Log("FireStart");

            // ВАЖНО: Сначала возвращаем снаряд к скелету, пока он невидим
            FireBall.transform.position = transform.position;

            // Включаем снаряд (это вызовет OnEnable в скрипте FireMove)
            FireBall.SetActive(true);

            skeletonAnimator.SetTrigger("Attack");
            skeletonAnimator.SetBool("Walk", false);

            // Устанавливаем задержку перед следующим выстрелом (например, 2 секунды)
            TimerShot = 2f;
        }
        // 4. Логика блуждания, если игрок далеко
        else
        {
            transform.LookAt(player);
            skeletonAnimator.SetBool("Walk", true);
            changeDirectionTimer -= Time.deltaTime;
            if (changeDirectionTimer <= 0f)
            {
                ChangeDirection();
            }
            agent.SetDestination(transform.position + randomDirection);
        }
    }

    void ChangeDirection()
    {
        randomDirection = Random.insideUnitSphere * 10f;
        randomDirection.y = 0; // Чтобы не летать в воздухе
        changeDirectionTimer = Random.Range(minChange, maxChange);
    }

    void OnTriggerEnter(Collider other)
    {
        // ВНИМАНИЕ: Проверьте, что тег в Unity называется именно "Bulleet" (с двумя e). 
        // Если это опечатка, исправьте на "Bullet" и в Unity, и здесь.
        if (other.CompareTag("Bulleet"))
        {
            Debug.Log("Столкновение патрона");
            health -= 1;
            if (SliderSkeleton != null) SliderSkeleton.value = health;
            Debug.Log("HP Skeleton: " + health);

            // Уничтожаем пулю, чтобы она не наносила урон много раз за один пролет
            Destroy(other.gameObject);
        }

        if (health <= 0)
        {
            if (Explosion != null) Explosion.SetActive(true);
            if (slider != null) Destroy(slider);

            skeletonAnimator.enabled = false; // Остановить анимации
            agent.enabled = false;            // Остановить движение
            Destroy(gameObject, 0.7f);
        }
    }
}