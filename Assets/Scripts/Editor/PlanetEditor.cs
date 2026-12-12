using UnityEngine;
using UnityEditor;

[CustomEditor(typeof(Planet))]
public class PlanetEditor : Editor
{
    Planet planet;
    Editor shapeEditor;
    Editor colorEditor;

    public override void OnInspectorGUI()
    {
        using(var check = new EditorGUI.ChangeCheckScope())
        {
            base.OnInspectorGUI();
            if(check.changed)
                planet.GeneratePlanet();
        }
        if(GUILayout.Button("Generate Planet"))
            planet.GeneratePlanet();
        DrawSettignsEditor(planet.shapeSetting, planet.OnShapeSettingUpdated,ref planet.shapeSettingsFoldout, ref shapeEditor);
        DrawSettignsEditor(planet.colorSetting, planet.OnColorSettingUpdated,ref planet.colorSettingsFoldout, ref colorEditor);

    }
    void DrawSettignsEditor(Object settings, System.Action onSettingsUpdated,ref bool foldout, ref Editor editor)
    {
        if(settings != null)
        
        {
            foldout = EditorGUILayout.InspectorTitlebar(foldout, settings);
            using(var check = new EditorGUI.ChangeCheckScope())
            {
                if(foldout) 
                {
                    CreateCachedEditor(settings, null, ref editor);
                    editor.OnInspectorGUI();
                    if(check.changed)
                    {
                        if(onSettingsUpdated != null)
                            onSettingsUpdated();
                    }
                }
            }
        }
    }
    private void OnEnable()
    {
        planet = (Planet)target;
    }
  
}
