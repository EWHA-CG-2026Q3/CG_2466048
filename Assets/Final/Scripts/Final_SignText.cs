using UnityEngine;

[ExecuteAlways]
[RequireComponent(typeof(TextMesh), typeof(MeshRenderer))]
public class Final_SignText : MonoBehaviour
{
    public Shader shader;
    public Color color = new Color(1f, 0.9f, 0.65f);

    Material material;

    void OnEnable()
    {
        Font.textureRebuilt += OnRebuilt;
        Apply();
    }

    void OnDisable() { Font.textureRebuilt -= OnRebuilt; }

    void OnRebuilt(Font f)
    {
        if (f == GetComponent<TextMesh>().font) Apply();
    }

    void Apply()
    {
        var tm = GetComponent<TextMesh>();
        if (shader == null || tm.font == null) return;
        tm.font.RequestCharactersInTexture(tm.text, tm.fontSize, tm.fontStyle);
        if (material == null) material = new Material(shader) { hideFlags = HideFlags.DontSave };
        material.mainTexture = tm.font.material.mainTexture;
        material.color = color;
        GetComponent<MeshRenderer>().sharedMaterial = material;
    }
}
