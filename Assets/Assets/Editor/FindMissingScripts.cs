using System.Linq;
using UnityEditor;
using UnityEngine;

public static class FindMissingScripts
{
    [MenuItem("Tools/Find Missing Scripts")]
    static void Find()
    {
        var found = Object.FindObjectsByType<GameObject>(FindObjectsInactive.Include, FindObjectsSortMode.None)
            .Where(go => GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(go) > 0)
            .ToArray();

        foreach (var go in found) Debug.Log($"Missing script: {go.name}", go);
        Debug.Log($"{found.Length} objects with missing scripts");
        Selection.objects = found;
    }

    [MenuItem("Tools/Remove Missing Scripts")]
    static void Remove()
    {
        int count = 0;
        foreach (var go in Object.FindObjectsByType<GameObject>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            count += GameObjectUtility.RemoveMonoBehavioursWithMissingScript(go);
        Debug.Log($"Removed {count} missing scripts");
    }
}