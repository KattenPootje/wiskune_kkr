using Unity.Mathematics;
using UnityEngine;

public class G_vector : MonoBehaviour
{
    public Vector3 vector;

    [SerializeField] Transform head;
    [SerializeField] LineRenderer lr;
    void Start()
    {
        lr. positionCount = 2;
    }

    void Update()
    {
        lr.SetPosition(1,new Vector3(vector.magnitude,0,0));
        head.localPosition = new Vector3(vector.magnitude,0,0);
        transform.rotation = Quaternion.Euler(0, 0, Mathf.Atan2(vector.y, vector.x) * Mathf.Rad2Deg);
    }
}