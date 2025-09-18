using UnityEngine;

public class PaddleController : MonoBehaviour
{
    Rigidbody2D pad;
    public float displacement;
    public bool isPlayer1 = true; // true for Player 1 (arrows), false for Player 2 (WASD)

    void Start()
    {
        pad = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        if (isPlayer1)
        {
            // Player 1 controls (Arrow Keys) - Up/Down movement
            if (Input.GetKey(KeyCode.UpArrow))
            {
                if (pad.transform.position.y <= 9.5f)
                    pad.transform.position = new Vector2(pad.transform.position.x, pad.transform.position.y + displacement);
            }
            if (Input.GetKey(KeyCode.DownArrow))
            {
                if (pad.transform.position.y > -9.5f)
                    pad.transform.position = new Vector2(pad.transform.position.x, pad.transform.position.y - displacement);
            }
        }
        else
        {
            // Player 2 controls (WASD) - Up/Down movement
            if (Input.GetKey(KeyCode.W))
            {
                if (pad.transform.position.y <= 9.5f)
                    pad.transform.position = new Vector2(pad.transform.position.x, pad.transform.position.y + displacement);
            }
            if (Input.GetKey(KeyCode.S))
            {
                if (pad.transform.position.y > -9.5f)
                    pad.transform.position = new Vector2(pad.transform.position.x, pad.transform.position.y - displacement);
            }
        }
    }
}