
using UnityEngine;
using UnityEditor;

public class SpritePivotTool : EditorWindow
{
    private Texture2D selectedTexture;

    private enum PivotPosition
    {
        Center,
        TopLeft,
        TopCenter,
        TopRight,
        MiddleLeft,
        MiddleRight,
        BottomLeft,
        BottomCenter,
        BottomRight
    }

    private PivotPosition selectedPivot = PivotPosition.MiddleLeft;

    [MenuItem("Tools/Sprite Pivot Tool")]
    public static void OpenWindow()
    {
        GetWindow<SpritePivotTool>("Sprite Pivot Tool");
    }

    private void OnGUI()
    {
        GUILayout.Space(10);

        EditorGUILayout.LabelField(
            "Sprite Pivot Tool",
            EditorStyles.boldLabel
        );

        EditorGUILayout.HelpBox(
            "Select a Multiple Sprite PNG and apply a pivot " +
            "position to all sprites inside it.",
            MessageType.Info
        );

        GUILayout.Space(10);

        selectedTexture = (Texture2D)EditorGUILayout.ObjectField(
            "Sprite Texture",
            selectedTexture,
            typeof(Texture2D),
            false
        );

        GUILayout.Space(10);

        selectedPivot = (PivotPosition)EditorGUILayout.EnumPopup(
            "Pivot Position",
            selectedPivot
        );

        GUILayout.Space(15);

        GUI.enabled = selectedTexture != null;

        if (GUILayout.Button("Apply Pivot To All Sprites", GUILayout.Height(35)))
        {
            ApplyPivot();
        }

        GUI.enabled = true;
    }

    private void ApplyPivot()
    {
        string path = AssetDatabase.GetAssetPath(selectedTexture);

        TextureImporter importer =
            AssetImporter.GetAtPath(path) as TextureImporter;

        if (importer == null)
        {
            Debug.LogError("Could not find Texture Importer.");
            return;
        }

        if (importer.spriteImportMode != SpriteImportMode.Multiple)
        {
            EditorUtility.DisplayDialog(
                "Wrong Sprite Mode",
                "This texture must be set to Multiple in its Import Settings.",
                "OK"
            );
            return;
        }

        Vector2 pivot = GetPivotPosition();

        SpriteMetaData[] sprites = importer.spritesheet;

        for (int i = 0; i < sprites.Length; i++)
        {
            sprites[i].alignment = (int)SpriteAlignment.Custom;
            sprites[i].pivot = pivot;
        }

        importer.spritesheet = sprites;

        EditorUtility.SetDirty(importer);
        importer.SaveAndReimport();

        Debug.Log(
            "Successfully applied " + selectedPivot +
            " pivot to " + sprites.Length + " sprites!"
        );
    }

    private Vector2 GetPivotPosition()
    {
        switch (selectedPivot)
        {
            case PivotPosition.TopLeft:
                return new Vector2(0f, 1f);

            case PivotPosition.TopCenter:
                return new Vector2(0.5f, 1f);

            case PivotPosition.TopRight:
                return new Vector2(1f, 1f);

            case PivotPosition.MiddleLeft:
                return new Vector2(0f, 0.5f);

            case PivotPosition.MiddleRight:
                return new Vector2(1f, 0.5f);

            case PivotPosition.BottomLeft:
                return new Vector2(0f, 0f);

            case PivotPosition.BottomCenter:
                return new Vector2(0.5f, 0f);

            case PivotPosition.BottomRight:
                return new Vector2(1f, 0f);

            default:
                return new Vector2(0.5f, 0.5f);
        }
    }
}
