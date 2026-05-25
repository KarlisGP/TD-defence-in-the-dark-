using UnityEngine;
using System.Collections.Generic;

public abstract class EnemyBase : MonoBehaviour
{
    [Header("Health Settings")] public float health = 3f;
    public int goldReward = 10;

    [Header("Movement Settings")] public float baseSpeed = 2f;
    protected float currentSpeed;

    [Range(0f, 1f)] public float lightSpeedMultiplier = 0.5f;
    private float frostSpeedMultiplier = 1.0f;
    private float frostTimer = 0f; // How much longer the slow lasts

    [Header("Visibility")] public bool isVisible = false;
    private int lightsTouchingMe = 0;

    [Header("A* Pathfinding")] private List<PathNode> path;
    private int targetNodeIndex;
    private Pathfinding pathfinder;
    private Transform goal;

    protected virtual void Start()
    {
        pathfinder = Object.FindAnyObjectByType<Pathfinding>();
        GameObject goalObj = GameObject.Find("The goal");
        if (goalObj != null) goal = goalObj.transform;

        CheckForInitialLight();
        Invoke("RecalculatePath", 0.05f);
    }

    protected virtual void Update()
    {
        HandleSlowTimers();
        CalculateCurrentSpeed();
        FollowAStarPath();
    }

    private void HandleSlowTimers()
    {
        if (frostTimer > 0)
        {
            frostTimer -= Time.deltaTime;
            if (frostTimer <= 0)
            {
                frostSpeedMultiplier = 1.0f; // Thaw out
            }
        }
    }

    // Called by the Ice Tower Pulse
    public void ApplyPulseFrost(float multiplier, float duration)
    {
        frostSpeedMultiplier = multiplier;
        frostTimer = duration; // Reset the thaw timer
    }

    private void CalculateCurrentSpeed()
    {
        float visibilityFactor = isVisible ? lightSpeedMultiplier : 1f;
        currentSpeed = baseSpeed * visibilityFactor * frostSpeedMultiplier;
    }

    public virtual void TakeDamage(float damage)
    {
        health -= damage;
        if (health <= 0) Die();
    }

    protected virtual void Die()
    {

        Destroy(gameObject);
    }

    public void RecalculatePath()
    {
        if (pathfinder == null) return;

        // 1. Find every object tagged "Goal"
        GameObject[] allGoals = GameObject.FindGameObjectsWithTag("Goal");

        if (allGoals.Length == 0)
        {
            Debug.LogWarning("No goals found! Please tag your goal objects with 'Goal'.");
            return;
        }

        List<PathNode> shortestPath = null;
        int shortestPathCount = int.MaxValue;

        // 2. Loop through every goal to find the best one
        foreach (GameObject goalObj in allGoals)
        {
            List<PathNode> testPath = pathfinder.FindPath(transform.position, goalObj.transform.position);

            // Only consider this goal if a valid path exists
            if (testPath != null && testPath.Count > 0)
            {
                if (testPath.Count < shortestPathCount)
                {
                    shortestPathCount = testPath.Count;
                    shortestPath = testPath;
                }
            }
        }

        // 3. If we found at least one reachable goal, follow that path
        if (shortestPath != null)
        {
            path = shortestPath;
            targetNodeIndex = 0;
        }
        else
        {
            // If no goal is reachable (e.g. towers block everything), path stays null
            path = null;
            Debug.Log("No reachable goals found for " + gameObject.name);
        }
    }

    private void FollowAStarPath()
    {
        if (path == null || targetNodeIndex >= path.Count) return;

        Vector3 targetPos = path[targetNodeIndex].worldPosition;
    
        // Move
        transform.position = Vector2.MoveTowards(transform.position, targetPos, currentSpeed * Time.deltaTime);

        // FIX: Increase threshold. 0.3f gives enough room so they don't get stuck on corners
        if (Vector2.Distance(transform.position, targetPos) < 0.7f)
        {
            targetNodeIndex++;
        }


        if (targetNodeIndex >= path.Count)
        {
            ReachGoal();
        }
    }
    protected virtual void ReachGoal()
    {
        if (GameManager.instance != null) GameManager.instance.TakeDamage(1);
        Destroy(gameObject);
    }

    private void CheckForInitialLight()
    {
        Collider2D hit = Physics2D.OverlapPoint(transform.position);
        if (hit != null && hit.CompareTag("MouseLight"))
        {
            lightsTouchingMe = 1;
            isVisible = true;
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("MouseLight"))
        {
            lightsTouchingMe++;
            isVisible = true;
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("MouseLight"))
        {
            lightsTouchingMe++;
            isVisible = true;
        }

        {
            if (other.CompareTag("MouseLight"))
            {
                lightsTouchingMe--;
                if (lightsTouchingMe <= 0)
                {
                    lightsTouchingMe = 0;
                    isVisible = false;
                }
            }
        }

    }
} 