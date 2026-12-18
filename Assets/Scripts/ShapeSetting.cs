using UnityEngine;

[CreateAssetMenu()]
public class ShapeSetting : ScriptableObject
{
   public float planetRadius = 2f;
   public NoiseLayer[] noiseLayers;

   [System.Serializable]
   public class NoiseLayer
   {
      public NoiseSettings noiseSettings;
      public bool useFirstLayerAsMask;
      public bool enabled = true;

   }
   
}
