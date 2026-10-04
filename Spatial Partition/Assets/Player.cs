using UnityEngine;

public enum LastSwitchType
{
    None,
    X,
    Y, 
    Z
}

public class Player : MonoBehaviour
{
    public float walkSpeed = 5.0f;
    private float jumpHeight = 300f;
    private Rigidbody rb;
    private PlayerGrid grid;
    private int mapWidth = 50;
    private int cellSize = 2;
    Vector3 oldPos;
    private bool turnHappened = false;
    private float timer = 0;
    private LastSwitchType lastSwitch = LastSwitchType.Y;

    void Start()
    {
        grid = new PlayerGrid((int)mapWidth, cellSize, this);
        oldPos = transform.position;
        rb = GetComponent<Rigidbody>();
    }

    void FixedUpdate()
    {
        if (Input.GetKey(KeyCode.W))
        {
            rb.AddForce(rb.transform.forward * Time.deltaTime * walkSpeed);
        }
        if (Input.GetKey(KeyCode.A))
        {
            rb.AddForce(rb.transform.right * -1 * Time.deltaTime * walkSpeed);
        }
        if (Input.GetKey(KeyCode.S))
        {
            rb.AddForce(rb.transform.forward * -1 * Time.deltaTime * walkSpeed);
        }
        if (Input.GetKey(KeyCode.D))
        {
            rb.AddForce(rb.transform.right * Time.deltaTime * walkSpeed);
        }
        grid.Move(this, oldPos);
        oldPos = transform.position;
    }

    private void Update()
    {
        if (turnHappened)
        {
            timer += Time.deltaTime;
            if (timer > 2f)
            {
                turnHappened = false;
                timer = 0;
            }
        }
        Debug.Log(grid.playerCellX);
        Debug.Log(grid.playerCellY);
        Debug.Log(grid.playerCellZ);
        /*if (Input.GetKeyDown(KeyCode.Space))
        {
            rb.AddForce(rb.transform.up * jumpHeight);
            Debug.Log("Jumped");
        }*/
        if (!turnHappened)
        {
            if (grid.playerCellX == 0 && (lastSwitch != LastSwitchType.X))
            {
                rb.transform.Rotate(0, 0, -90f, Space.Self);
                lastSwitch = LastSwitchType.X;
                turnHappened = true;
            }
            else if (grid.playerCellX == 24 && (lastSwitch != LastSwitchType.X))
            {
                rb.transform.Rotate(0, 0, 90f, Space.Self);
                lastSwitch = LastSwitchType.X;
                turnHappened = true;
            }
            else if (grid.playerCellY == 0 && (lastSwitch != LastSwitchType.Y))
            {
                rb.transform.Rotate(0, -90f, 0, Space.Self);
                lastSwitch = LastSwitchType.Z;
                turnHappened = true;
            }
            else if (grid.playerCellY == 24 && (lastSwitch != LastSwitchType.Y))
            {
                rb.transform.Rotate(0, 90f, 0, Space.Self);
                lastSwitch = LastSwitchType.Z;
                turnHappened = true;
            }
            else if (grid.playerCellZ == 0 && (lastSwitch != LastSwitchType.Z))
            {
                rb.transform.Rotate(90f, 0, 0, Space.Self);
                lastSwitch = LastSwitchType.Z;
                turnHappened = true;
            }
            else if (grid.playerCellZ == 24 && (lastSwitch != LastSwitchType.Z))
            {
                rb.transform.Rotate(-90f, 0, 0, Space.Self);
                lastSwitch = LastSwitchType.Z;
                turnHappened = true;
            }

        }
    }
}
