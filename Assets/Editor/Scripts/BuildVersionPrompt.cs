using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

public class BuildVersionPrompt : IPreprocessBuildWithReport
{
    public int callbackOrder => 0;

    public void OnPreprocessBuild(BuildReport report)
    {
        string currentVersion = PlayerSettings.bundleVersion;

        // If not set yet, initialize to 000
        if (string.IsNullOrEmpty(currentVersion))
            currentVersion = "1.0-000";

        // Extract build number
        string[] parts = currentVersion.Split('-');

        int num = 0;
        if (parts.Length > 1)
            int.TryParse(parts[1], out num);

        // Ask if we should bump
        bool increase = EditorUtility.DisplayDialog(
            "Increase Game Version?",
            $"Current version: {currentVersion}\n\nDo you want to increase the build version?",
            "Yes, Increment",
            "No, Keep It"
        );

        if (increase)
        {
            num++;

            // Format: 1.0-001, 1.0-002, etc.
            string newVersion = $"{parts[0]}-{num:000}";

            PlayerSettings.bundleVersion = newVersion;

            Debug.Log($"[BuildVersionPrompt] Version bumped to {newVersion}");
        }
    }
}
