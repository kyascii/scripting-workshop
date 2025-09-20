using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

namespace Workshop_1
{
    public class NavmeshAgentLane : MonoBehaviour
    {
        /// <summary>
        /// The queue of navmesh agents that exited the lane and must cycle back to the start area
        /// </summary>
        /// <remarks>
        /// <![CDATA[
        /// Queue is a First in, first out (FIFO) generic collection of navmesh agents
        /// Generic Collections that you may have more experience with would be List<T> and Dictionnary<T>
        /// ]]>
        /// </remarks>
        public Queue<NavMeshAgent> navMeshAgentQueue = new Queue<NavMeshAgent>();

        /// <summary>
        /// The navmesh agent prefab we will instantiate until we have enough
        /// </summary>
        public NavMeshAgent agentPrefab;

        /// <summary>
        /// Total number of agents to spawn
        /// </summary>
        /// <remarks>
        /// Note that the type is uint and not int. uint type values cannot be negative.
        /// We can't have a negative number here, that's why uint is used here!
        /// </remarks>
        public uint NavmeshAgentsToSpawn = 50;

        /// <summary>
        /// The cycle speed of spawning a new agent in the start area in seconds.
        /// </summary>
        public float NavmeshAgentSpawnSpeed = 0.1f;

        /// <summary>
        /// The minimum navmesh agent speed on the lane.
        /// </summary>
        public float NavmeshAgentMinSpeed = 2.0f;

        /// <summary>
        /// The maximum navmesh agent speed on the lane
        /// </summary>
        public float NavmeshAgentMaxSpeed = 10.0f;

        /// <summary>
        /// The start area collider where navmesh agents gets spawned and cycled back
        /// </summary>
        public BoxCollider StartAreaCollider;

        /// <summary>
        /// The end area collider where navmesh agents gets cycled
        /// </summary>
        public BoxCollider ExitAreaCollider;

        /// <summary>
        /// Process the spawning and cycling of the agents
        /// </summary>
        /// <remarks>
        /// We'll be using a coroutine that runs with its own clock
        /// </remarks>
        private void Start()
        {
            StartCoroutine(UpdateLane());
        }

        /// <summary>
        /// Using a coroutine as the update iterator since spawning will not be every frame, but every x seconds (NavmeshAgentSpawnSpeed).
        /// </summary>
        /// <returns></returns>
        private IEnumerator UpdateLane()
        {
            // You generally don't want to do that... Unless you want to create your own update cycle within (only!) a coroutine!
            // Basically, if you can't interupt a while(true) loop, like here with the coroutine yield statement,
            // the loop will never stop and the frame will freeze, which will crash the application!
            // (Don't) try it!
            while (true)
            {
                if (NavmeshAgentsToSpawn > 0) 
                {
                    SpawnAgent();
                }
                else
                {
                    CycleAgentQueue();
                }

                yield return new WaitForSeconds(NavmeshAgentSpawnSpeed);
            }
        }

        /// <summary>
        /// Spawns new navmesh agents onto the scene by instantiation of their prefab
        /// </summary>
        private void SpawnAgent()
        {
            if (NavmeshAgentsToSpawn == 0) return;

            NavMeshAgent spawnedAgent = Instantiate<NavMeshAgent>(agentPrefab);

            InitializeAgent(spawnedAgent);

            NavmeshAgentsToSpawn--;
        }

        /// <summary>
        /// Re-enable a navmesh agent from the navMeshAgentQueue onto the starting point, without instancing a new prefab.
        /// This is one of the form of the Object pool pattern!
        /// </summary>
        private void CycleAgentQueue()
        {
            if (navMeshAgentQueue.Count == 0) return;

            NavMeshAgent agent = navMeshAgentQueue.Dequeue();
            agent.gameObject.SetActive(true);

            InitializeAgent(agent);
        }

        /// <summary>
        /// Initialize a given navmesh agent onto the starting area, sets a new destination in the exit area, sets a random speed
        /// </summary>
        /// <param name="agent">Agent to initialize</param>
        private void InitializeAgent(NavMeshAgent agent)
        {
            Vector3 startPoint = GetRandomGroundPositionInBounds(StartAreaCollider.bounds);
            Vector3 endPoint = GetRandomGroundPositionInBounds(ExitAreaCollider.bounds);

            agent.transform.position = startPoint;
            agent.transform.rotation = StartAreaCollider.transform.rotation;

            // Randomizing the speed of the agent at spawn
            agent.speed = Random.Range(NavmeshAgentMinSpeed, NavmeshAgentMaxSpeed);

            agent.SetDestination(endPoint);
        }

        /// <summary>
        /// Get random XZ location within bounds, typically found on colliders. The Y position is set to the bounds min y.
        /// </summary>
        /// <param name="bounds">The bounds object we want a random location within</param>
        /// <returns></returns>
        private Vector3 GetRandomGroundPositionInBounds(Bounds bounds)
        {
            return new Vector3(Random.Range(bounds.min.x, bounds.max.x), bounds.min.y, Random.Range(bounds.min.z, bounds.max.z));
        }

        /// <summary>
        /// This setup assumes that the StartArea and ExitArea colliders are children of this gameobject, 
        /// allowing us to access OnTriggerEnter here rather than on the childrens.
        /// </summary>
        /// <param name="other">The collider we hit</param>
        private void OnTriggerEnter(Collider other)
        {
            NavMeshAgent agent = other.GetComponentInParent<NavMeshAgent>();

            if (agent != null) 
            { 
                // This isn't the greatest, but it is done to overcome limitations of the Rigidbody implementation.
                // Sadly, it isn't possible to know whether the start or end area triggered the OnTriggerEnter call when the rigidbody is on the parent,
                // without an additional script on both areas.
                // We are then looking whether the agent we touched is closest to the exit than the starting area.
                if(Vector3.Distance(agent.transform.position, ExitAreaCollider.transform.position) < Vector3.Distance(agent.transform.position, StartAreaCollider.transform.position))
                {
                    AddAgentToQueue(agent);
                }
            }
        }

        /// <summary>
        /// Queue agent that reached the exit area and deactivate it
        /// </summary>
        /// <param name="agentToAdd"></param>
        private void AddAgentToQueue(NavMeshAgent agentToAdd)
        {
            navMeshAgentQueue.Enqueue(agentToAdd);
            agentToAdd.gameObject.SetActive(false);
        }
    }
}