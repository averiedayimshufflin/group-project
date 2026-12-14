using UnityEditor;

public class ForceReserializeTool
{
    [MenuItem("Tools/Force Reserialize All Assets")]
    public static void ReserializeAll()
    {
        AssetDatabase.ForceReserializeAssets();
        AssetDatabase.SaveAssets();
        UnityEngine.Debug.Log("All assets and scenes have been upgraded and saved to disk.");
    }
}