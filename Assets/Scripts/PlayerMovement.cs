using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public Rigidbody rb;
    public float velocity;

    // Update is called once per frame. "Fixed" is added right behind "Update" since this method
    // deals with the Player physics 
    void FixedUpdate()
    {
        // Adds a forward force if key "w" is pressed
        if (Input.GetKey("w"))
        {
            rb.AddForce(0, 0, velocity * Time.fixedDeltaTime);
        }

        // Adds a backward force if key "s" is pressed
        if (Input.GetKey("s"))
        {
            rb.AddForce(0, 0, -velocity * Time.fixedDeltaTime);
        }

        // Adds rightway force if key "d" is pressed
        if (Input.GetKey("d"))
        {
            rb.AddForce(velocity * Time.fixedDeltaTime, 0, 0);
        }

        // Adds a leftside sideways force if key "a" is pressed
        if (Input.GetKey("a"))
        {
            rb.AddForce(-velocity * Time.fixedDeltaTime, 0, 0);
        }
    }
}
