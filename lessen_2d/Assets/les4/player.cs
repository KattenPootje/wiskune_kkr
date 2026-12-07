using UnityEngine;

public class tank : MonoBehaviour
{
    public float speed = 5f;
    public float rotateSpeed = 100f;
    public bullet Bullet;
    private float horizontalInput;
    private float verticalInput;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        horizontalInput = -Input.GetAxis("Horizontal");
        transform.Rotate(Vector3.forward, horizontalInput * Time.deltaTime * rotateSpeed);

        verticalInput = Input.GetAxis("Vertical");
        transform.Translate(Vector3.right * verticalInput * Time.deltaTime * speed);

        if (Input.GetKeyDown(KeyCode.Space))
        {
            bullet newBullet = Instantiate(Bullet, transform.position, transform.rotation);
        }
    }
}