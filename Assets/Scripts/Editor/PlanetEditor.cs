using UnityEngine;
using UnityEditor;

[CustomEditor(typeof(Planet))]
public class PlanetEditor : Editor
{
    Planet planet;
    public override void OnInspectorGUI()
    {
        base.OnInspectorGUI();

    }
    void DrawSettignsEditor(Object settings)
    {
        Editor editor = CreateEditor(settings);
        editor.OnInspectorGUI();

    }
    private void OnEnable()
    {
        planet = (Planet)target;
    }
  
}
