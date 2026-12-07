using UnityEngine;

public class line : MonoBehaviour
{
    [SerializeField] LineRenderer lineRenderer;

    public Vector3 supportVector = new Vector3(0f,0f,0f);
    public Vector3 directionVector = new Vector3(1f,0f,0f);
    public float parameter;
    // Start is called once befo
    // public floatre the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
            directionVector.Normalize();
            lineRenderer.SetPosition(0,supportVector -20 * directionVector);
            lineRenderer.SetPosition(1,supportVector +20 * directionVector);
    }
    public Vector3 interSectionPoint(line otherLine)
    {

        //float determinat = matrix.

        //if (determinat == 0)
        //{
        Debug.Log("Lines are parralel");


        float a = otherLine.supportVector.x - supportVector.x;
        float b = otherLine.supportVector.y - supportVector.y;

        float c = otherLine.directionVector.x;
        float d = otherLine.directionVector.x;
        matrix2x2 matrix = new matrix2x2(directionVector.x, -otherLine.directionVector.x,directionVector.y,-otherLine.directionVector.y);
        matrix2x2 left = new matrix2x2(a, -otherLine.directionVector.x,b,-otherLine.directionVector.y);
        //dit moet nog afgemaakt worden.
        //}
        float s = (a * -otherLine.directionVector.y - -otherLine.directionVector.x * b) /
              (directionVector.x * -otherLine.directionVector.y - -otherLine.directionVector.x * directionVector.y);
        return supportVector + s * directionVector;
    }
}