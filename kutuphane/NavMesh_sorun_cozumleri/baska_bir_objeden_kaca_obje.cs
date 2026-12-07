        if (Vector3.Distance(player.transform.position, transform.position) < 20f) // if the player is within 20 units of the enemy, start running away
        {
            Vector3 dir = (transform.position - player.transform.position).normalized; // calculate direction from player to enemy and normalize
            Vector3 runTarget = transform.position + dir * 10f; // escape target is 10 units away from current position in the escape direction

            agent.SetDestination(runTarget); // set the NavMeshAgent destination so the enemy moves away from the player
        }
