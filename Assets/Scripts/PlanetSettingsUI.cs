
using System;
using System.Globalization;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PlanetSettingsUI : MonoBehaviour
{
    [Header("Main References")]
    [SerializeField] private Planet planet;
    [SerializeField] private Slider radiusSlider;
    [SerializeField] private Slider resolutionSlider;
    [SerializeField] private Button addNoiseLayerButton;

    [Header("Noise Layer References")]
    [SerializeField] private Transform noiseLayersContent;
    [SerializeField] private GameObject noiseLayerPrefab;

    [Header("Planet Slider Ranges")]
    [SerializeField] private float minRadius = 0.1f;
    [SerializeField] private float maxRadius = 10f;
    [SerializeField] private int minResolution = 2;
    [SerializeField] private int maxResolution = 256;

    [Header("Noise Slider Ranges")]
    [SerializeField] private float maxStrength = 10f;
    [SerializeField] private float maxRoughness = 10f;

    [Header("Behaviour")]
    [SerializeField] private bool regenerateOnChange = true;

    private ShapeSetting originalShapeSetting;
    private ShapeSetting runtimeShapeSetting;



    private void Start()
    {
        if (!ValidateReferences())
        {
            enabled = false;
            return;
        }

   
        originalShapeSetting = planet.shapeSetting;

        runtimeShapeSetting = Instantiate(originalShapeSetting);
        runtimeShapeSetting.name = originalShapeSetting.name + " (Runtime)";

        planet.shapeSetting = runtimeShapeSetting;

        if (runtimeShapeSetting.noiseLayers == null)
            runtimeShapeSetting.noiseLayers =
                new ShapeSetting.NoiseLayer[0];

        EnsureValidLayers();

        SetupMainUI();
        RebuildNoiseLayerUI();

        RegeneratePlanet(true);
    }


    private bool ValidateReferences()
    {
        if (planet == null ||
            planet.shapeSetting == null ||
            radiusSlider == null ||
            resolutionSlider == null ||
            addNoiseLayerButton == null ||
            noiseLayersContent == null ||
            noiseLayerPrefab == null)
        {
            Debug.LogError(
                "PlanetSettingsUI: Missing Inspector references!",
                this
            );

            return false;
        }

        return true;
    }


    private void EnsureValidLayers()
    {
        for (int i = 0;
             i < runtimeShapeSetting.noiseLayers.Length;
             i++)
        {
            if (runtimeShapeSetting.noiseLayers[i] == null)
            {
                runtimeShapeSetting.noiseLayers[i] =
                    new ShapeSetting.NoiseLayer();
            }

            if (runtimeShapeSetting.noiseLayers[i].noiseSettings == null)
            {
                runtimeShapeSetting.noiseLayers[i].noiseSettings =
                    new NoiseSettings();
            }
        }
    }



    private void SetupMainUI()
    {
        ConfigureSlider(
            radiusSlider,
            minRadius,
            maxRadius,
            runtimeShapeSetting.planetRadius
        );

        ConfigureSlider(
            resolutionSlider,
            minResolution,
            maxResolution,
            planet.resolution,
            true
        );

        radiusSlider.onValueChanged.AddListener(UpdateRadius);

        resolutionSlider.onValueChanged.AddListener(UpdateResolution);

        addNoiseLayerButton.onClick.AddListener(AddNoiseLayer);
    }


    private void UpdateRadius(float value)
    {
        runtimeShapeSetting.planetRadius = value;

        RegeneratePlanet();
    }


    private void UpdateResolution(float value)
    {
        planet.resolution = Mathf.RoundToInt(value);

        RegeneratePlanet();
    }




    public void AddNoiseLayer()
    {
        int oldLength = runtimeShapeSetting.noiseLayers.Length;

   
        Array.Resize(
            ref runtimeShapeSetting.noiseLayers,
            oldLength + 1
        );

      
        runtimeShapeSetting.noiseLayers[oldLength] =
            new ShapeSetting.NoiseLayer
            {
                noiseSettings = new NoiseSettings(),
                enabled = true,
                useFirstLayerAsMask = false
            };

        RebuildNoiseLayerUI();

        RegeneratePlanet();
    }




    private void RemoveNoiseLayer(int index)
    {
        ShapeSetting.NoiseLayer[] oldArray =
            runtimeShapeSetting.noiseLayers;

        if (index < 0 || index >= oldArray.Length)
            return;

        ShapeSetting.NoiseLayer[] newArray =
            new ShapeSetting.NoiseLayer[oldArray.Length - 1];

       
        Array.Copy(oldArray, 0, newArray, 0, index);

       
        Array.Copy(
            oldArray,
            index + 1,
            newArray,
            index,
            oldArray.Length - index - 1
        );

        runtimeShapeSetting.noiseLayers = newArray;

        RebuildNoiseLayerUI();

        RegeneratePlanet();
    }



    private void RebuildNoiseLayerUI()
    {
     
        for (int i = noiseLayersContent.childCount - 1;
             i >= 0;
             i--)
        {
            Destroy(noiseLayersContent.GetChild(i).gameObject);
        }

      
        for (int i = 0;
             i < runtimeShapeSetting.noiseLayers.Length;
             i++)
        {
            int layerIndex = i;

            GameObject layerObject = Instantiate(
                noiseLayerPrefab,
                noiseLayersContent,
                false
            );

            layerObject.name = "NoiseLayer_" + (i + 1);

            BindNoiseLayerUI(layerObject, layerIndex);
        }
    }




    private class LayerUI
    {
        public Slider strength;
        public Slider numLayers;
        public Slider baseRoughness;
        public Slider roughness;
        public Slider persistence;

        public Toggle enabledToggle;
        public Toggle maskToggle;

        public TMP_InputField minValue;
        public TMP_InputField centreX;
        public TMP_InputField centreY;
        public TMP_InputField centreZ;

        public Button removeButton;
    }



    private void BindNoiseLayerUI(GameObject root, int index)
    {
        ShapeSetting.NoiseLayer layer =
            runtimeShapeSetting.noiseLayers[index];

        NoiseSettings settings = layer.noiseSettings;

        LayerUI ui = new LayerUI();

        // Find controls by their GameObject names.
        ui.strength = FindControl<Slider>(root, "StrengthSlider");
        ui.numLayers = FindControl<Slider>(root, "NumLayersSlider");
        ui.baseRoughness = FindControl<Slider>(root, "BaseRoughnessSlider");
        ui.roughness = FindControl<Slider>(root, "RoughnessSlider");
        ui.persistence = FindControl<Slider>(root, "PersistenceSlider");

        ui.enabledToggle = FindControl<Toggle>(root, "EnabledToggle");
        ui.maskToggle = FindControl<Toggle>(
            root, "UseFirstLayerAsMaskToggle"
        );

        ui.minValue = FindControl<TMP_InputField>(root, "MinValueInput");
        ui.centreX = FindControl<TMP_InputField>(root, "CentreXInput");
        ui.centreY = FindControl<TMP_InputField>(root, "CentreYInput");
        ui.centreZ = FindControl<TMP_InputField>(root, "CentreZInput");

        ui.removeButton = FindControl<Button>(root, "RemoveButton");




        ConfigureSlider(ui.strength, 0, maxStrength, settings.strength);

        ConfigureSlider(
            ui.numLayers, 1, 8, settings.numLayers, true
        );

        ConfigureSlider(
            ui.baseRoughness, 0, maxRoughness, settings.baseRoughness
        );

        ConfigureSlider(
            ui.roughness, 0, maxRoughness, settings.roughness
        );

        ConfigureSlider(
            ui.persistence, 0, 1, settings.persistence
        );



        if (ui.strength != null)
        {
            ui.strength.onValueChanged.AddListener(
                value => UpdateNoise(index, s => s.strength = value)
            );
        }

        if (ui.numLayers != null)
        {
            ui.numLayers.onValueChanged.AddListener(
                value => UpdateNoise(
                    index,
                    s => s.numLayers = Mathf.RoundToInt(value)
                )
            );
        }

        if (ui.baseRoughness != null)
        {
            ui.baseRoughness.onValueChanged.AddListener(
                value => UpdateNoise(index, s => s.baseRoughness = value)
            );
        }

        if (ui.roughness != null)
        {
            ui.roughness.onValueChanged.AddListener(
                value => UpdateNoise(index, s => s.roughness = value)
            );
        }

        if (ui.persistence != null)
        {
            ui.persistence.onValueChanged.AddListener(
                value => UpdateNoise(index, s => s.persistence = value)
            );
        }


        if (ui.enabledToggle != null)
        {
            ui.enabledToggle.SetIsOnWithoutNotify(layer.enabled);

            ui.enabledToggle.onValueChanged.AddListener(
                value => UpdateLayer(index, l => l.enabled = value)
            );
        }




        Transform maskRow = FindChild(root, "MaskToggleRow");

        if (maskRow != null)
            maskRow.gameObject.SetActive(index == 0);

        if (ui.maskToggle != null && index == 0)
        {
            ui.maskToggle.SetIsOnWithoutNotify(
                layer.useFirstLayerAsMask
            );

            ui.maskToggle.onValueChanged.AddListener(
                value => UpdateLayer(
                    0,
                    l => l.useFirstLayerAsMask = value
                )
            );
        }



        BindFloatInput(
            ui.minValue,
            () => GetNoiseSettings(index).minValue,
            value => UpdateNoise(index, s => s.minValue = value)
        );

        BindFloatInput(
            ui.centreX,
            () => GetNoiseSettings(index).centre.x,
            value => UpdateNoise(index, s =>
            {
                Vector3 centre = s.centre;
                centre.x = value;
                s.centre = centre;
            })
        );

        BindFloatInput(
            ui.centreY,
            () => GetNoiseSettings(index).centre.y,
            value => UpdateNoise(index, s =>
            {
                Vector3 centre = s.centre;
                centre.y = value;
                s.centre = centre;
            })
        );

        BindFloatInput(
            ui.centreZ,
            () => GetNoiseSettings(index).centre.z,
            value => UpdateNoise(index, s =>
            {
                Vector3 centre = s.centre;
                centre.z = value;
                s.centre = centre;
            })
        );




        if (ui.removeButton != null)
        {
            ui.removeButton.onClick.AddListener(
                () => RemoveNoiseLayer(index)
            );
        }
    }




    private void UpdateNoise(
        int index,
        Action<NoiseSettings> change
    )
    {
        NoiseSettings settings = GetNoiseSettings(index);

        if (settings == null)
            return;

        change(settings);

        RegeneratePlanet();
    }


    private void UpdateLayer(
        int index,
        Action<ShapeSetting.NoiseLayer> change
    )
    {
        if (index < 0 ||
            index >= runtimeShapeSetting.noiseLayers.Length)
            return;

        change(runtimeShapeSetting.noiseLayers[index]);

        RegeneratePlanet();
    }


    private NoiseSettings GetNoiseSettings(int index)
    {
        if (runtimeShapeSetting == null ||
            index < 0 ||
            index >= runtimeShapeSetting.noiseLayers.Length)
            return null;

        return runtimeShapeSetting.noiseLayers[index].noiseSettings;
    }



    private void BindFloatInput(
        TMP_InputField input,
        Func<float> getter,
        Action<float> setter
    )
    {
        if (input == null)
            return;

        input.contentType = TMP_InputField.ContentType.DecimalNumber;

        input.SetTextWithoutNotify(FormatFloat(getter()));

        input.onEndEdit.AddListener(text =>
        {
            if (float.TryParse(
                text,
                NumberStyles.Float,
                CultureInfo.InvariantCulture,
                out float value
            ) &&
            !float.IsNaN(value) &&
            !float.IsInfinity(value))
            {
                setter(value);
            }

            // Restore the actual stored value.
            input.SetTextWithoutNotify(FormatFloat(getter()));
        });
    }


    private string FormatFloat(float value)
    {
        return value.ToString("0.###", CultureInfo.InvariantCulture);
    }




    private void ConfigureSlider(
        Slider slider,
        float min,
        float max,
        float value,
        bool wholeNumbers = false
    )
    {
        if (slider == null)
            return;

        slider.minValue = min;
        slider.maxValue = max;
        slider.wholeNumbers = wholeNumbers;

        slider.SetValueWithoutNotify(
            Mathf.Clamp(value, min, max)
        );
    }


    private T FindControl<T>(
        GameObject root,
        string objectName
    ) where T : Component
    {
        Transform[] children =
            root.GetComponentsInChildren<Transform>(true);

        foreach (Transform child in children)
        {
            if (child.name != objectName)
                continue;

            T component = child.GetComponent<T>();

            if (component == null)
                component = child.GetComponentInChildren<T>(true);

            if (component != null)
                return component;
        }

        Debug.LogError(
            $"NoiseLayerPrefab is missing {objectName} ({typeof(T).Name})!",
            root
        );

        return null;
    }


    private Transform FindChild(GameObject root, string objectName)
    {
        Transform[] children =
            root.GetComponentsInChildren<Transform>(true);

        foreach (Transform child in children)
        {
            if (child.name == objectName)
                return child;
        }

        return null;
    }



    private void RegeneratePlanet(bool force = false)
    {
        if (planet != null && (force || regenerateOnChange))
        {
            planet.GeneratePlanet();
        }
    }



    private void OnDestroy()
    {
        if (planet != null &&
            runtimeShapeSetting != null &&
            planet.shapeSetting == runtimeShapeSetting)
        {
            planet.shapeSetting = originalShapeSetting;
        }

        if (runtimeShapeSetting != null)
        {
            Destroy(runtimeShapeSetting);
        }
    }
}
