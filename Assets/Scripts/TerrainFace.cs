using System.Reflection.Emit;
using UnityEngine;
using UnityEngine.SocialPlatforms;

public class TerrainFace 
{
    ShapeGenerator shapeGenerator;
    Mesh mesh;
    int resolution;
    Vector3 localUp;
    Vector3 axisA;
    Vector3 axisB;

    public TerrainFace(ShapeGenerator shapeGenerator, Mesh mesh, int resolution, Vector3 localup)
    {
        this.shapeGenerator= shapeGenerator;
        this.mesh = mesh;
        this.resolution = resolution;
        this.localUp = localup; 

        axisA = new Vector3(localUp.y, localUp.z, localup.x);
        axisB = Vector3.Cross(localup, axisA);

    }

    public void ConstructMesh()
    {
        Vector3[] vertices = new Vector3[resolution * resolution];
        int[] triangles = new int[(resolution - 1) * (resolution - 1) * 6];

        int triIndex = 0;
        int index = 0;
        for(int y = 0; y < resolution; y++)
        {
            for(int x = 0; x < resolution; x++)
            {
                Vector2 percent = new Vector2(x,y)/(resolution - 1);
                Vector3 pointOnUnitCube = localUp + (percent.x - .5f)*2*axisA + (percent.y - .5f)*2*axisB;
                Vector3 pointOnUnitSphere = pointOnUnitCube.normalized;
                vertices[index] = shapeGenerator.CalculatePointOnPlanet(pointOnUnitSphere);
                

                if(x != resolution - 1 && y != resolution -1 )
                {
                    triangles[triIndex] = index;
                    triangles[triIndex +1] = index +resolution + 1;
                    triangles[triIndex + 2] = index + resolution;

                    triangles[triIndex +3] = index;
                    triangles[triIndex +4] = index +1 ;
                    triangles[triIndex + 5] = index + resolution +1;
                    triIndex +=6;


                }
                index++;

            }
        } 
        mesh.Clear();
        mesh.vertices = vertices;
        mesh.triangles = triangles;
        mesh.RecalculateNormals();
    }

}
