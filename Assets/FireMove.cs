/*using UnityEngine;
using UnityEngine.UI;

public class FireMove : MonoBehaviour
{
    public float speed = 5f;
    public Transform target;
    public Slider HPslider;
    public GameObject GameOver;
    public Transform Skeleton;
    private Vector3 FixedTarget;
    private float DestroyTimer = 2f;
    public GameObject Fire;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        FixedTarget = target.position;
    }

    // Update is called once per frame
    void Update()
    {
        if (DestroyTimer >= 2)
        {
            FixedTarget = target.position;
        }
        transform.position = Vector3.MoveTowards(transform.position, FixedTarget, speed * Time.deltaTime);
        DestroyTimer -= Time.deltaTime;
        if (DestroyTimer <= 0)
        {
            transform.position = Skeleton.position;
            DestroyTimer = 2;
            Fire.SetActive(false);
        }
    }
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            FixedTarget = target.position;
            Debug.Log("Столкновение с игроком");
            Health.health -= 10;
            Debug.Log(Health.health);
            HPslider.value = Health.health;
            //Destroy(gameObject);
            transform.position = Skeleton.position;
            if (Health.health <= 0f)
            {
                GameOver.SetActive(true);
            }
        }
    }
}*/
using UnityEngine;
using UnityEngine.UI;

public class FireMove : MonoBehaviour
{
    public float speed = 5f;
    public Transform target; // Игрок
    public Slider HPslider;
    public GameObject GameOver;

    // Время жизни снаряда в полете, если он ни во что не врезался
    private float lifeTime = 2f;
    private Vector3 fixedTarget;

    // OnEnable вызывается каждый раз, когда скелет делает FireBall.SetActive(true)
    void OnEnable()
    {
        fixedTarget = target.position;
        lifeTime = 2f; // Сбрасываем таймер жизни при каждом новом выстреле
    }

    void Update()
    {
        // Двигаем снаряд к цели
        transform.position = Vector3.MoveTowards(transform.position, fixedTarget, speed * Time.deltaTime);

        // Уменьшаем время жизни
        lifeTime -= Time.deltaTime;

        // Если снаряд летел 2 секунды и ни во что не врезался, выключаем его
        if (lifeTime <= 0f)
        {
            gameObject.SetActive(false);
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log("Столкновение с игроком");

            // Наносим урон
            Health.health -= 10;
            Debug.Log("Health: " + Health.health);

            if (HPslider != null)
            {
                HPslider.value = Health.health;
            }

            if (Health.health <= 0f && GameOver != null)
            {
                GameOver.SetActive(true);
                Time.timeScale = 0f; // Часто нужно поставить паузу при Game Over
            }

            // ВАЖНО: Выключаем снаряд при попадании, чтобы он исчез и перестал двигаться
            gameObject.SetActive(false);
        }
    }
}