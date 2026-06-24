using UnityEngine;

public class BallThrower : MonoBehaviour
{

    [Header("Throw Force Settings")]
    public float forwardForce = 12.0f; // Throw Force Forward (Z axis)
    public float upForce = 8.0f; // Throw Force up (Y axis)

    [Header("Connections")]
    public BallSpawner spawner; // Link to the spawner to request a new ball

    private Rigidbody currentBall; // The current ball we want to throw rn
    private bool isBallReady = false; // Flag: has the ball arrived and is ready to be thrown?


    // Update is called once per frame
    void Update()
    {
        // GUARD CLAUSE: If the ball hasn't arrived yet or it doesn't exist at all, we completely ignore any clicks!
        if (!isBallReady || currentBall == null) return;
        
        // If the Space bar is pressed or left mouse button-clicked
        if (Input.GetKeyDown(KeyCode.Space) || Input.GetMouseButtonDown(0))
        {
            ThrowBall();
        }
    }

    // This method calls BallSpawner when the ball has reached the point
    public void SetNewBall(Rigidbody newBall)
    {
        currentBall = newBall;
        isBallReady = true; //We can throw it now
    }

    void ThrowBall()
    {

        // 1. Instantly block the possibility of re-throwing
        isBallReady = false;

        //Turning on Ball's physics
        currentBall.isKinematic = false;

        // transform.forward is the direction of the camera's gaze in world coordinates.
        // Vector3.up — we leave the global top so that the ball always flies up against the gravity of the earth
        // We consider the force vector: forward + up
        Vector3 throwVector = (transform.forward * forwardForce) + (Vector3.up * upForce);

        // Pushing the ball with Impulse
        currentBall.AddForce(throwVector, ForceMode.Impulse);

        // We remove the thrown ball from the stage after 5 seconds so as not to clog up the memory
        Destroy(currentBall.gameObject, 5f);

        // WE REMOVE the link to this ball from our hands so that it cannot be kicked in the air
        currentBall = null;


        // We tell the Spawner to roll out the next ball in 1 second (so as not to spawn instantly)
        if (spawner != null)
        {
            spawner.Invoke("SpawnNextBall", 1f);
        }

       
    }
 }
