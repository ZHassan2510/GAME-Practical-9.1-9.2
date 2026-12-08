using UnityEngine;
using UnityEngine.AI;
using Unity.VisualScripting;
using UnityEngine.SceneManagement;
using NUnit.Framework.Constraints;

public class GhostAi : MonoBehaviour
{

    private ParticleSystem shimmerParticles;

    private Color originalColor;

    public float wanderingRadius = 20f;
    private NavMeshAgent agent;

    public enum GhostState
    {
        Wander, Chase, ReturnToHouse
    }

    public GhostState currentState = GhostState.Wander;
    public Transform player;

    public Transform housePoint;

    public float sightRange = 15f;

    public float catchDistance = 2f;

    void Start()
    {
       agent = GetComponent<NavMeshAgent>();
        PickNewDestination();
        //gives ghost its first random destination when the game starts.

        shimmerParticles = GetComponentInChildren<ParticleSystem>();
        if(shimmerParticles != null )
        {
            originalColor = shimmerParticles.main.startColor.color;
            //set color to the current color of the ghosts particles, green.
        }
    }   

    void Update()
    {

        //current state ghost is in and runs method for that state.
        
        switch (currentState)
        {
            case GhostState.Wander:
                Wander();
                break;

            case GhostState.Chase:
                Chase();
                break;
            
            case GhostState.ReturnToHouse:
                ReturnToHouse();
                break;
        }  
        
        
        
        
        //obselete now cause of switch 
        //if (!agent.pathPending && agent.remainingDistance <-agent.stoppingDistance || agent.pathStatus != NavMeshPathStatus.PathComplete )
        //{
            //if not currently looking for a new path and if the ghost is not at its target.
            //the or is to make it so that it must be a full path for it to count as the ghost would get stuck 
           // PickNewDestination();
        //}
    }

    void PickNewDestination()
    {

        Vector3 randomDirection = Random.insideUnitSphere * wanderingRadius;
        //picks a random point inside an invisible sphere with radius 20
        
        //moves that sphere so its centred on ghosts current position.
        randomDirection += transform.position;

        //stores valid point on the navmesh that unity finds.
        NavMeshHit hit;

        if(NavMesh.SamplePosition(randomDirection, out hit, wanderingRadius, NavMesh.AllAreas))
        {
           //finds the closest valid spot on our navmesh to the random direction that unity decided on
           //
           //sample position takes a 3d point and finds the nearest valid point on our blue mesh#
           //pass to it our point, hit which is the nav mesh location that will be found, 
           //wandering radius , is the max search distance we decided on above, all areas is for any type of nav mesh areas like water etc.
            agent.SetDestination(hit.position);
            //sets the ghosts destination to this position and navmesh calcualtes a path too it.
        }
    }

    void Wander()
    {

        //same pick distination path finding and if the ghost can see the player change the state to chase

        if (!agent.pathPending && (agent.remainingDistance <= agent.stoppingDistance || agent.pathStatus != NavMeshPathStatus.PathComplete))
        {
            PickNewDestination();
        }

        if (CanSeePlayer())
        {
            currentState = GhostState.Chase;
        }
    }

    void Chase()
    {

        // sets ghost  position to the player

        //gets distance to player, if distance to player is less than or equal to the catch distance, game over.


        agent.SetDestination(player.position);

        float distanceToPlayer = Vector3.Distance(transform.position, player.position);

        if(distanceToPlayer <= catchDistance){

            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }

    void ReturnToHouse()
    {

        agent.SetDestination(housePoint.position);

        float distanceToHouse = Vector3.Distance(transform.position, housePoint.position);

        if(distanceToHouse <= 2f)
        { // when ghost is within 2 meters of house point it changes state back to wander
            currentState = GhostState.Wander;
            SetParticleColor(originalColor);
            //sets ghost particle back to green

            PickNewDestination();
        }
    }

    bool CanSeePlayer()
    {

        // checks if player is within the sight of the ghost, using raycasting using a laser from the ghost
        //shot in a direction to the players position if it hits the player its true

        float distanceToPlayer = Vector3.Distance(transform.position, player.position);
        if (distanceToPlayer <= sightRange)
        {

            Vector3 rayOrigin = transform.position + Vector3.up;
            Vector3 targetPos = player.position;
            Vector3 direction = (targetPos - rayOrigin).normalized;

           
            //then the new is child of in the if statment is so that even if its a child of the player it should work
            //0.6f is to start outside of ghost.
            RaycastHit hit;
            if(Physics.Raycast(rayOrigin , direction * 0.6f, out hit, sightRange))
            {
                if (hit.transform == player || hit.transform.IsChildOf(player))
                {
                    return true;
                }
                
            }
            else
            {
                return false;
            }

        }

        return false;
    }

    public void OnCherryEaten()
    {
        //public method for the cherry script to use when we eat the cherry

        if (currentState == GhostState.Wander || currentState == GhostState.Chase)
        {
            currentState = GhostState.ReturnToHouse;
        }

        SetParticleColor(Color.red);
        //changes ghost particles to red when i eat a cherry.
    }

   
    void SetParticleColor(Color newColor)
    {
        if(shimmerParticles != null)
        {
            var main = shimmerParticles.main;
            main.startColor = newColor;
            //to grab the main module then change the color of it.
        }
    }



}
