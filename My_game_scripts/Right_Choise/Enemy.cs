using UnityEngine;
using UnityEngine.AI;

public class Enemy : MonoBehaviour
{
    public NavMeshAgent agent;

    public Player player;
    public Menu menu;

    public Transform[] goals; // array to hold 3 different targets

    public int goal;
    public float time, distance, playerDistance, coinDistance;
    public bool hasArrived;



    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        agent.speed = 0.5f;
        goal = Random.Range(0,3);
        hasArrived = false;
    }

    public void go(Transform t) // this method is called to move the enemy to the target
    {
        distance = Vector3.Distance(transform.position, t.position);

        if(distance > 0.5f) // if the target has not been reached
        {
            // move toward the target
            agent.SetDestination(t.position);
            agent.speed = 2;
        }
        // hedefe ulaştıysa
        else
        {
            agent.speed = 0;
            goal = Random.Range(0, 3); // choose the next target randomly
            hasArrived = true;
        }
    }

    public void chooseGoal()
    {
        if (hasArrived) // if it has reached its target
        {
            time += Time.deltaTime; // accumulate time
            hasArrived = time > 3f ? false : true; // wait for 3 seconds
        }

        else // if it hasn't reached its target
            go(goals[goal]); // go to the next target
    }

    // Update is called once per frame
    void Update()
    {
        playerDistance = Vector3.Distance(transform.position, player.transform.position);

        if(playerDistance < 4f) // if close to the player
        {
            go(player.transform); // chase the player

            if(playerDistance < 2f) // if too close to the player
                menu.sliderHealth.value -= 10f * Time.deltaTime; // decrease the player's health
        }

        else // if not close to the player
        {
            chooseGoal(); // enemy wanders randomly between 3 different targets
        }

    }
}
