using Unity.VectorGraphics;
using UnityEngine;

public class Planet : MonoBehaviour
{
    [Range(2, 256)]
    public int resolution = 10;
    public bool autoUpdate = true;
    public ShapeSetting shapeSetting;
    public ColorSetting colorSetting;
    public ShapeGenerator shapeGenerator;

    [HideInInspector]public bool shapeSettingsFoldout;
    [HideInInspector]public bool colorSettingsFoldout;

    [SerializeField, HideInInspector]
    MeshFilter[] meshFilters;
    TerrainFace[] terrainFaces;



    void Initialize()
    {
        shapeGenerator = new ShapeGenerator(shapeSetting);
        if(meshFilters == null || meshFilters.Length == 0)
            meshFilters = new MeshFilter[6];

        terrainFaces = new TerrainFace[6];
        Vector3[] directions = {Vector3.up, Vector3.down, Vector3.left, Vector3.right, Vector3.forward, Vector3.back};

        for ( int i = 0; i < 6; i ++ )
        {
            if(meshFilters[i] == null)
            {
                GameObject meshObj = new GameObject("mesh");
                meshObj.transform.parent = transform;
                meshObj.AddComponent<MeshRenderer>().sharedMaterial = new Material(Shader.Find("Universal Render Pipeline/Lit"));
                meshFilters[i] = meshObj.AddComponent<MeshFilter>();
                meshFilters[i].sharedMesh = new Mesh();
            }
            terrainFaces[i] = new TerrainFace(shapeGenerator, meshFilters[i].sharedMesh, resolution, directions[i]);
        }
    }
    public void GeneratePlanet()
    {
        Initialize();
        GenerateMesh();
        GenerateColor();

    }

    public void OnColorSettingUpdated()
    {
        if(autoUpdate){
            Initialize();
            GenerateColor();
        }
    }

    public void OnShapeSettingUpdated()
    {   
        if(autoUpdate){
            Initialize();
            GenerateMesh();
        }
    }

    void GenerateMesh()
    {
        foreach(TerrainFace face in terrainFaces)
        {
            face.ConstructMesh();

        }
    }

    void GenerateColor()
    {
        foreach(MeshFilter m in meshFilters)
        {
            m.GetComponent<MeshRenderer>().sharedMaterial.color = colorSetting.planetColor;
        }
    }

   
}
