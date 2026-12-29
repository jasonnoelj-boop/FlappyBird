using UnityEngine;

public class birdscript : MonoBehaviour
{
    public Rigidbody2D myRigidbody;
    public float flapStrength = 10f;
    public Logicscript logic;
    public bool birdisAlive = true;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        logic = GameObject.FindGameObjectWithTag("logic").GetComponent<Logicscript>();

    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space) && birdisAlive)
        {
            myRigidbody.linearVelocity = Vector2.up * 10;
        }

        if ((transform.position.y < -17 || transform.position.y > 17) && birdisAlive)
        {
            logic.gameOver();
            birdisAlive = false;
        }


    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        logic.gameOver();
        birdisAlive = false;
    }
}