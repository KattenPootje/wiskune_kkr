using UnityEngine;

public class les4 : MonoBehaviour
{
    [SerializeField] Transform ball;
    Vector3 velocity = new Vector3(2, 3, 0);
    public matrix2x2 ReflectInXAxis;
    public matrix2x2 ReflectInYAxis;
    Vector2 minScreen, maxScreen;
    void Start()
    {
        ReflectInXAxis = new matrix2x2(1, 0, 0, -1);
        ReflectInYAxis = new matrix2x2(-1, 0, 0, 1);

        minScreen = Camera.main.ScreenToWorldPoint(Vector2.zero);
        maxScreen = Camera.main.ScreenToWorldPoint(new Vector2(Screen.width, Screen.height));
    }

    void Update()
    {
        transform.position += velocity * Time.deltaTime;

        if (ball.position.y > maxScreen.y || ball.position.y < minScreen.y)
        {
            velocity = ReflectInXAxis.Multiply(velocity);
        }
        if (ball.position.x > maxScreen.x || ball.position.x < minScreen.x)
        {
            velocity = ReflectInYAxis.Multiply(velocity);
        }
    }
}
