using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    
    private Rigidbody2D rb;
    private Vector2 movementInput;
    public float moveSpeed = 5f;

    public GameObject projectilePrefab;
 

    void Start()
    {
        // Get the Rigidbody2D component attached to the GameObject
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        // Get input from the "Horizontal" and "Vertical" axes
        float moveX = Input.GetAxisRaw("Horizontal");
      

        // Create a new Vector2 to store the movement direction
        movementInput = new Vector2(moveX, 0).normalized;

        if(Input.GetKeyDown(KeyCode.Space))
        {
            Launch();
        }
    }

    void FixedUpdate()
    {
        // Apply velocity to the Rigidbody2D
        // Multiplying the direction by moveSpeed determines how fast the player moves
        rb.velocity = movementInput * moveSpeed;
    }


    void Launch()
	{
		// Spawn in a bullet and set it equal to a projectileObject variable
		GameObject projectileObject = Instantiate(projectilePrefab, rb.position + Vector2.up * 0.5f, Quaternion.identity);

		// Load the script from the spawned bullet
		Projectile projectile = projectileObject.GetComponent<Projectile>();

		// Call the Launch method from the Projectile script
		projectile.Launch(Vector2.up, 500);



	}
}


