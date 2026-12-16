using UnityEngine;

namespace CheeseGame.Art
{
    /// <summary>
    /// Sets the global lighting for the CheeseStyle shaders.
    /// Put this in any scene that uses exported prefabs (without the CheeseAssetSheet generator).
    /// </summary>
    [ExecuteAlways]
    public class CheeseStyleGlobals : MonoBehaviour
    {
        public CheeseStyleType style = CheeseStyleType.StorybookGouache;
        public bool setCameraBackground = true;

        void OnEnable() => ApplyStyle();
        void OnValidate() => ApplyStyle();

        void ApplyStyle()
        {
            var s = StylePresets.Create(style);
            Apply(s);
            if (setCameraBackground && Camera.main != null)
            {
                Camera.main.clearFlags = CameraClearFlags.SolidColor;
                Camera.main.backgroundColor = s.palette.background;
            }
        }

        public static void Apply(CheeseStyle s)
        {
            Vector3 travel = Quaternion.Euler(s.lightEuler) * Vector3.forward;
            Shader.SetGlobalVector("_CS_LightDir", new Vector4(-travel.x, -travel.y, -travel.z, 0f));
            Color lc = s.lightColor * s.lightIntensity;
            lc.a = 1f;
            Shader.SetGlobalColor("_CS_LightColor", lc);
            Color amb = s.ambientColor;
            amb.a = 1f;
            Shader.SetGlobalColor("_CS_AmbientColor", amb);
        }
    }
}
