using UnityEngine;

public class bullet : MonoBehaviour
{
    public float speed = 2f;
    void Start()
    {
        
    }

    void Update()
    {
        //Debug.Log("bullet");
        transform.position += transform.forward * speed * Time.deltaTime;
    }
}
