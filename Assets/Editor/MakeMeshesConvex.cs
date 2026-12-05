using UnityEngine;
using UnityEditor;
using Codice.CM.WorkspaceServer.Tree;
using Codice.Client.BaseCommands;
using log4net.Appender;
public class MakeMeshesConvex
{
    [MenuItem("Tools/Make All MeshColliders Convex")]
    private static void SetAllConvex()
    {
        MeshCollider[] colliders = Object.FindObjectsByType<MeshCollider>(
            FindObjectsInactive.Include,
            FindObjectsSortMode.None
        );

        int count = 0;
        foreach (MeshCollider col in colliders)
        {
            if (!col.convex)
            {
                Undo.RecordObject(col, "Make MeshCollider Convex");
                col.convex = true;
                count++;
            }
        }
        Debug.Log($"Updated {count} MeshColliders to be convex.");
    }
}
