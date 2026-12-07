using UnityEngine;
using System.Collections;

public class BossLunge : MonoBehaviour
{

    [SerializeField]private float moveSpeed;
    private Transform playerLoc;
    private Transform enemyLoc;
    [SerializeField] private Transform Targeting;

    [SerializeField] private float lungeDuration = 0.5f;
    [SerializeField] private float lungeCooldown = 5f;
    [SerializeField] private float lungeSpeed = 8f;
    [SerializeField] private float attackRange = 4f;
    [SerializeField] private AudioSource chomp;

    private bool isLunging;
    private bool playerInRange;
    private Vector2 lastPosition;
   
    private float lungeTimeRemaining;
    private float lungeTimer;
    private Vector3 lungeTarget;
    private bool canLunge = true;
    private SpriteRenderer sr;
    private Animator animator;

    [SerializeField]private GameObject lungeIndicatorArrow;
    private GameObject lungeArrow;
    private Coroutine IndicatorCoroutine;
   [SerializeField] private GameObject Boss;
    private bool isWarning;

    


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        animator = GetComponent<Animator>();
        sr = GetComponent<SpriteRenderer>();    
        playerLoc = GameObject.FindGameObjectWithTag("Player").transform;
        enemyLoc = GetComponent<Transform>();
        chomp = GetComponent<AudioSource>();
        



    }

    // Update is called once per frame
    void Update()
    {
        if (BossManager.lungeAttack)
        {
            animator.SetBool("Ranged",false);
            float distance = Vector2.Distance(playerLoc.position, enemyLoc.position);

            // Handle cooldown
            if (!canLunge)
            {
                



                lungeTimer += Time.deltaTime;

                if (lungeTimer >= lungeCooldown)
                {
                   
                    canLunge = true;
                    lungeTimer = 0f;

                  

                }
            }


            if (isWarning && lungeArrow != null)

            {
               

                lungeArrow.transform.up = playerLoc.position - transform.position;
            }


            // Handle lunge movement
            if (isLunging)
            {
                
                transform.position = Vector3.MoveTowards(transform.position, lungeTarget, lungeSpeed *
                Time.deltaTime);

                lungeTimeRemaining -= Time.deltaTime;
                
                if (lungeTimeRemaining <= 0f)
                {
                    
                    isLunging = false;
                    Debug.Log("Lunge Ended");
                }

                return;

            }

       


            // Chase player
            if (distance > attackRange)
            {
                float moveDeltaX = transform.position.x - lastPosition.x;
                if (moveDeltaX != 0)
                {
                    sr.flipX = moveDeltaX > 0;
                }

                lastPosition = transform.position;
                transform.position = Vector3.MoveTowards(transform.position, playerLoc.position, moveSpeed *
                Time.deltaTime);
            }
            // Lunge if in range and cooldown is finished
            else if (canLunge && !isWarning)
            {
                StartCoroutine(lungeArrowDelay());


                lungeTarget = playerLoc.position;
                isLunging = true;
                chomp.Play();
                canLunge = false;

                lungeTimeRemaining = lungeDuration;
                lungeTimer = 0f;
            }
        }
        
    }

    IEnumerator lungeArrowDelay ()
    {
        isWarning = true;

        lungeArrow = Instantiate(lungeIndicatorArrow, transform.position, Quaternion.identity);

        yield return new WaitForSeconds(1f);

        Destroy(lungeArrow);

        lungeTarget = playerLoc.position;

        isLunging = true;
        chomp.Play();
        canLunge = false;

        lungeTimeRemaining = lungeDuration;
        lungeTimer = 0f;

        isWarning = false;

    }
}

