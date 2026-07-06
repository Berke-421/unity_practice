using UnityEngine;
using UnityEngine.AI;

public class Player : MonoBehaviour
{
    // component references
    public NavMeshAgent agent;
    public Animator animator;

    // target positions
    public Transform parkP, homeP, marketP;
    public Transform BackCamera, defaultCamera, cameraT;

    public Menu menu; // reference to the Menu script

    public int score;
    public float distanceHome;
    void Start()
    {
        if (agent == null)
            agent = GetComponent<NavMeshAgent>();

        if (animator == null)
            animator = GetComponent<Animator>();

        agent.speed = 1;
        score = 0;
    }


    public void go(Transform t) // this method is called to move to the target
    {
        float distance = Vector3.Distance(transform.position, t.position);

        if(distance < 0.5f)
        {
            animator.SetBool("walk", false);
            agent.speed = 0;
        }

        else
        {
            animator.SetBool("walk", true);
            agent.SetDestination(t.position);
        }
    }

    void Update()
    {

        distanceHome = Vector3.Distance(transform.position, homeP.position);

        if (distanceHome < 3f) // if close to home
        {
            menu.sliderHealth.value += 2f * Time.deltaTime; // health regenerates
            menu.sliderEnergy.value += 8f * Time.deltaTime; // energy regenerates faster
        }

        if(Input.GetKey(KeyCode.E) || Input.GetMouseButton(0)) // if E key or left mouse button is pressed to look back
        {
            Debug.Log("Arkaya bak");
            cameraT.position = BackCamera.position; // set camera position to look back
            cameraT.rotation = BackCamera.rotation; // set camera rotation to look back
        }

        else
        {
            cameraT.position = defaultCamera.position; // set camera position to default position
            cameraT.rotation = defaultCamera.rotation; // set camera rotation to default rotation
        }
    }
}
