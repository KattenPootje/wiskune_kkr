using System;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Tilemaps;

public class NewMonoBehaviourScript : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [SerializeField] Tilemap myTileMap;
    BoundsInt bounds;
    int width, height;
    int x0, y0;
    
    void Start()
    {
        bounds = myTileMap.cellBounds;
        width = bounds.size.x;
        height = bounds.size.y;
        x0 = bounds.xMin;
        y0 = bounds.yMin;
    }

    // Update is called once per frame
    void Update()
    {
        Vector3 mousePosition = Input.mousePosition;

        Vector3 worldPosition = Camera.main.ScreenToWorldPoint(mousePosition);
        worldPosition.z = 0;

        Vector3Int cellPosition = myTileMap.WorldToCell(worldPosition);

        for(int i = 0; i< bounds.size.x; i++)
        {
            for(int j = 0; i< bounds.size.y; j++)
            {
                Vector3Int pos = new Vector3Int(i, j, 0);
                myTileMap.SetTileFlags(pos, TileFlags.None);
                myTileMap.SetColor(pos, Color.red);
            }
        }
    }
}
