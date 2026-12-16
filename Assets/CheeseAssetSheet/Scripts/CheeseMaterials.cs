using System.Collections.Generic;
using UnityEngine;

namespace CheeseGame.Art
{
    /// <summary>Creates and caches the materials of one style.</summary>
    public class CheeseMaterials
    {
        readonly CheeseStyle style;
        readonly Shader toonShader, outlineShader, glassShader;
        readonly Dictionary<string, Material> cache = new Dictionary<string, Material>();
        Material outlineMat;

        public CheeseMaterials(CheeseStyle style, Shader toon, Shader outline, Shader glass)
        {
            this.style = style;
            toonShader = toon;
            outlineShader = outline;
            glassShader = glass;
        }

        public IEnumerable<Material> All
        {
            get
            {
                foreach (var m in cache.Values) yield return m;
                if (outlineMat != null) yield return outlineMat;
            }
        }

        /// <summary>Applies the style's saturation.</summary>
        public Color Grade(Color c)
        {
            if (Mathf.Approximately(style.saturation, 1f)) return c;
            Color.RGBToHSV(c, out float h, out float s, out float v);
            Color g = Color.HSVToRGB(h, Mathf.Clamp01(s * style.saturation), v);
            g.a = c.a;
            return g;
        }

        public Material Toon(Color color, float emission = 0f, float gloss = 0f)
        {
            string key = "Toon_" + ColorUtility.ToHtmlStringRGB(color) + "_e" + Mathf.RoundToInt(emission * 100f)
                         + "_g" + Mathf.RoundToInt(gloss * 100f);
            if (cache.TryGetValue(key, out var m) && m != null) return m;

            Color c = Grade(color);
            Color tint = style.shadowTint;
            Color shadow = new Color(c.r * tint.r, c.g * tint.g, c.b * tint.b, 1f) * style.shadowDarken;
            shadow.a = 1f;

            m = new Material(toonShader) { name = key };
            m.SetColor("_BaseColor", c);
            m.SetColor("_ShadowColor", shadow);
            m.SetFloat("_Bands", style.bands);
            m.SetFloat("_BandSoftness", Mathf.Max(0.001f, style.bandSoftness));
            m.SetFloat("_ShadingStrength", style.shadingStrength);
            m.SetColor("_RimColor", style.rimColor);
            m.SetFloat("_RimStrength", style.rimStrength);
            m.SetFloat("_RimPower", style.rimPower);
            m.SetFloat("_SpecStrength", style.specStrength > 0f ? style.specStrength + gloss : 0f);
            m.SetFloat("_SpecSize", gloss > 0f ? Mathf.Max(style.specSize * 1.5f, 48f) : style.specSize);
            m.SetFloat("_GrainStrength", style.grainStrength);
            m.SetFloat("_GrainScale", style.grainScale);
            m.SetFloat("_BlotchStrength", style.blotchStrength);
            m.SetFloat("_BlotchScale", style.blotchScale);
            Color e = c * (emission * style.emissionBoost);
            e.a = 1f;
            m.SetColor("_EmissionColor", e);
            cache[key] = m;
            return m;
        }

        public Material Outline
        {
            get
            {
                if (outlineMat != null) return outlineMat;
                outlineMat = new Material(outlineShader) { name = "Outline" };
                outlineMat.SetColor("_OutlineColor", style.outlineColor);
                outlineMat.SetFloat("_OutlineWidth", style.outlineWidth);
                outlineMat.SetVector("_ScreenOffset", new Vector4(style.outlineScreenOffset.x, style.outlineScreenOffset.y, 0f, 0f));
                return outlineMat;
            }
        }

        public Material Glass(Color tint, float alpha)
        {
            string key = "Glass_" + ColorUtility.ToHtmlStringRGB(tint) + "_a" + Mathf.RoundToInt(alpha * 100f);
            if (cache.TryGetValue(key, out var m) && m != null) return m;
            Color c = Grade(tint);
            m = new Material(glassShader) { name = key };
            m.SetColor("_GlassColor", new Color(c.r, c.g, c.b, alpha));
            m.SetColor("_FresnelColor", new Color(Mathf.Lerp(c.r, 1f, 0.5f), Mathf.Lerp(c.g, 1f, 0.5f), Mathf.Lerp(c.b, 1f, 0.5f), 0.7f));
            m.SetFloat("_HighlightStrength", style.specStrength > 0f ? 0.9f : 0.5f);
            m.renderQueue = 3000;
            cache[key] = m;
            return m;
        }
    }
}
