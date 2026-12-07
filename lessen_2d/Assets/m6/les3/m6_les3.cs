using System;
using Unity.VisualScripting;

//using System.Numerics;
using UnityEngine;

public class m6_les3 : MonoBehaviour
{
 [SerializeField] private Transform rocket;
    [SerializeField] G_vector[] vectors;

    Vector3 velocity;
    Vector3 acc;
    void Start()
    {
        velocity = new Vector3(1, 0, 0);
    }

    void Update()
    {
        float distance = Vector3.Distance(rocket.position, Vector3.zero);
        // oscar houd van mannen
        acc = -1 * rocket.position / (distance * distance);

        //rocket.rotation = quaternion.

        velocity += acc * Time.deltaTime;
        rocket.position += velocity * Time.deltaTime;
        rocket.right = velocity.normalized;

        vectors[0].transform.position = rocket.position;
        vectors[1].transform.position = rocket.position;

        vectors[0].vector = velocity;
        vectors[1].vector = acc;
    }
}
