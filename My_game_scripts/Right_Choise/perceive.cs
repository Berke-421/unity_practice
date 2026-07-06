using UnityEngine;

public class perceive : MonoBehaviour
{
    // The purpose of this code is to measure the distance between the enemy and the coin
    // and deactivate the coin when the enemy approaches it.
    // If this code is attached to the coin, the coin disappears when the enemy gets close,
    // and because it disappears it can no longer measure distance and the player cannot collect it.
    public Enemy enemy;

    public GameObject coin;

    public float enemyDistance;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        enemy = GameObject.FindAnyObjectByType<Enemy>();
    }

    // Update is called once per frame
    void Update()
    {
        // Workaround used because the coin structure in the imported asset broke the mimic's feet:

        enemyDistance = Vector3.Distance(transform.position, enemy.transform.position);

        if (enemyDistance < 2.8f)
        {
            Debug.Log("yaklaştı");
            coin.SetActive(false);
        }

        else
            coin.SetActive(true);
    }
}
