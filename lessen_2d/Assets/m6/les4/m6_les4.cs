using System;
using Unity.VisualScripting;

//using System.Numerics;
using UnityEngine;

public class m6_les4 : MonoBehaviour
{
    public Transform sun;
    public Transform earth;

    public float angularVelocityEarth = 0.25f;
    public float angleEarth = 0f;
    public float distaneEarth = 3;
    //float 


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        earth.position = sun.position + polarCoordinates(distaneEarth, angleEarth);
        angleEarth += angularVelocityEarth * Time.deltaTime;
    }
    private Vector3 polarCoordinates(float B, float angle)
    {
        float x = B * MathF.Sin(angle);
        float y = B * Mathf.Cos(angle);

        return new Vector3(x, y, 0f);
    }
}
