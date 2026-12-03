#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

public static class BuildRollABallMenu
{
    [MenuItem("Tools/Roll a Ball/Rebuild Visual Arena")]
    public static void Rebuild()
    {
        Debug.Log(BuildRollABall.All());
    }
}
#endif
