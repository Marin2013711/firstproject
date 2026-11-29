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
}