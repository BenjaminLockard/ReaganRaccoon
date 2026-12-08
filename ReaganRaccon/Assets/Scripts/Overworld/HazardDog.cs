using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HazardDog : MonoBehaviour
{
    [Header("Patrol")]
    public GameObject[] patrolPoints;
    private int currentPPIndex = 0;

    [Header("Movement")]
    public float speed = 3f;
    public float acceleration = 20f;
    public float deceleration = 25f;
    public float aggroRange;
    public float chaseRange;

    public enum EnemyState { Patrolling, Chasing }
    public EnemyState currentState = EnemyState.Patrolling;
    [Header("Animation")]
    private Animator animator;
    private Vector2 lastMoveDirection = Vector2.down;
    private Vector2 moveInput;

    public GameObject target;
    private GameObject player;
    private ReaganControls playerControls;

    private Rigidbody2D rb;

    // Current movement velocity.
    private Vector2 currentVelocity;
    private Vector2 desiredVelocity;
   private void Awake()
    {
        animator = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
    }
    public AudioClip aggroSound;
    public AudioSource audioSource;


    // --------------------------------------------------
    // PLAYER RANGE
    // --------------------------------------------------

    bool PlayerInRange()
    {
        if (player == null)
        {
            Debug.LogError("Player DNE");
            return false;
        }

        if (currentState == EnemyState.Chasing) {
            return Vector2.Distance(
            transform.position,
            player.transform.position
            ) <= chaseRange;
        } else
        {
            return Vector2.Distance(
            transform.position,
            player.transform.position
            ) <= aggroRange;
        }
    }


    // --------------------------------------------------
    // STATE
    // --------------------------------------------------

    void UpdateState()
    {
        if ((PlayerInRange() && currentState == EnemyState.Patrolling) && !playerControls.iFrames && !playerControls.kibble)
        {
            currentState = EnemyState.Chasing;
            audioSource.PlayOneShot(aggroSound, 0.6f);
        }
        else if ((!PlayerInRange() && currentState == EnemyState.Chasing) || playerControls.iFrames || playerControls.kibble)
        {
            currentState = EnemyState.Patrolling;
        }
    }


    // --------------------------------------------------
    // MOVEMENT
    // --------------------------------------------------

    void MoveTowardTarget()
    {
        Vector2 direction =
            target.transform.position - transform.position;

        if (direction.sqrMagnitude > 0.01f)
        {
            direction.Normalize();

           desiredVelocity = direction * speed;

            // Accelerate toward the desired velocity.
            currentVelocity = Vector2.MoveTowards(
                currentVelocity,
                desiredVelocity,
                acceleration * Time.deltaTime
            );
        }
        else
        {
            // If we have reached the target, decelerate.
            currentVelocity = Vector2.MoveTowards(
                currentVelocity,
                Vector2.zero,
                deceleration * Time.deltaTime
            );
        }

        rb.linearVelocity = currentVelocity;
        
    }
    // ANIMATION
    private void UpdateAnimation()
    {
        Debug.Log(desiredVelocity.x);
        Debug.Log(desiredVelocity.y);
        if (animator == null)
            return;

        bool isMoving =
            desiredVelocity.sqrMagnitude > 0.01f;

        animator.SetBool("isMoving", isMoving);

        animator.SetFloat("InputX", rb.velocity.x);
        animator.SetFloat("InputY", rb.velocity.y);

        // Remember the last nonzero movement direction.
        if (desiredVelocity.sqrMagnitude > 0.01f)
        {
            lastMoveDirection = desiredVelocity.normalized;
        }

    }


    // --------------------------------------------------
    // PATROL
    // --------------------------------------------------

    void Patrol()
    {
        if (Vector2.Distance(
                transform.position,
                target.transform.position
            ) <= 0.5f)
        {
            currentPPIndex =
                (currentPPIndex + 1) % patrolPoints.Length;
        }

        target = patrolPoints[currentPPIndex];

        MoveTowardTarget();
    }


    // --------------------------------------------------
    // CHASE
    // --------------------------------------------------

    void Chase()
    {
        target = player;

        MoveTowardTarget();
    }


    // --------------------------------------------------
    // GIZMOS
    // --------------------------------------------------

    private void OnDrawGizmos()
    {
        if (patrolPoints != null)
        {
            Gizmos.color = Color.green;

            foreach (GameObject point in patrolPoints)
            {
                Gizmos.DrawWireSphere(
                    point.transform.position,
                    0.5f
                );
            }
        }
    }


    // --------------------------------------------------
    // START
    // --------------------------------------------------

    void Start()
    {
        if (audioSource == null)
        {
            audioSource = GetComponent<AudioSource>();
        }

        player = GameObject.FindWithTag("Reagan");
        playerControls = player.GetComponent<ReaganControls>();

        rb = GetComponent<Rigidbody2D>();

        if (patrolPoints == null || patrolPoints.Length == 0)
        {
            Debug.LogError("Patrol Points DNE");
            return;
        }

        target = patrolPoints[currentPPIndex];
    }


    // --------------------------------------------------
    // UPDATE
    // --------------------------------------------------

    void Update()
    {
        UpdateState();

        switch (currentState)
        {
            case EnemyState.Patrolling:
                Patrol();
                break;

            case EnemyState.Chasing:
                Chase();
                break;
        }

        if (target != null)
        {
            Debug.DrawLine(
                transform.position,
                target.transform.position,
                Color.red
            );
        }
    }
}