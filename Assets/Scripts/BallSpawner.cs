using UnityEngine;
using System.Collections; // For  coroutines

public class BallSpawner : MonoBehaviour
{
    [Header("Spawn Settings")]
    public GameObject ballPrefab; //our ball prefab reference
    public Transform spawnPoint; // Where it's coming from
    public Transform throwPoint; // Where it stays for a throw
    public float rollSpeed = 5.0f; //roll speed of the ball

    [Header("Connections")]
    public BallThrower ballThrower; // Link to our throw script

    // Our fuse against endless spawn
    private bool isSpawning = false;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // We roll out the first ball at the start of the game
        SpawnNextBall();
    }

    public void SpawnNextBall()
    {
        // If the spawner is ALREADY rolling out the ball, just ignore the command (anti—spam)
        if (isSpawning) return;

        isSpawning = true;//close the lock

        // 1. Create a copy of the prefab at the SpawnPoint
        GameObject newBall = Instantiate(ballPrefab, spawnPoint.position, Quaternion.identity);

        //// 2. Turn off the physics (so that it doesn't fall while rolling)
        Rigidbody rb = newBall.GetComponent<Rigidbody>();
        rb.isKinematic = true;

        // 3. We start the smooth movement coroutine
        StartCoroutine(MoveToThrowPoint(newBall, rb));
    }
    // Coroutine is a method that knows how to "wait"
    private IEnumerator MoveToThrowPoint(GameObject ball, Rigidbody rb)
    {
        //// As long as the distance between the ball and the point of the throw is more than a millimeter...
        while (Vector3.Distance(ball.transform.position, throwPoint.position) > 0.01f)
        {
            // Moving the ball one step forward
            ball.transform.position = Vector3.MoveTowards(ball.transform.position, throwPoint.position, rollSpeed * Time.deltaTime);
            // Waiting for the next Unity frame (without this, the game freezes!)
            yield return null;

        }
        //The ball has arrived,open the lock for new spawns
        isSpawning = false;

        // The ball has arrived! We inform the throwing script that the ball is ready to be thrown.
        if (ballThrower != null)
        {
            ballThrower.SetNewBall(rb);
        }
    }

    
}
