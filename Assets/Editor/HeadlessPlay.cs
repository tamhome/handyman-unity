// Editor entry points that open the Handyman scene and enter Play mode without
// manual clicks. Used by the airoa-org/sigverse-teleop launch scripts, so do not
// delete while those scripts reference it.
//
//   Run        -- play for a fixed time, then exit. Confirms the SIGVerse HSR
//                 connects to rosbridge headlessly:
//                   Unity -batchmode -projectPath . -executeMethod HeadlessPlay.Run -logFile -
//   RunForever -- enter Play and stay until the editor is closed (interactive teleop):
//                   Unity -projectPath . -executeMethod HeadlessPlay.RunForever
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class HeadlessPlay
{
    const string Scene = "Assets/Competition/Handyman/Handyman.unity";
    const double PlaySeconds = 45.0;
    const double HardTimeout = 120.0;
    static double t0;

    public static void Run()
    {
        Debug.Log("[HeadlessPlay] opening scene " + Scene);
        EditorSceneManager.OpenScene(Scene);
        t0 = EditorApplication.timeSinceStartup;
        EditorApplication.update += Tick;
        EditorApplication.EnterPlaymode();
        Debug.Log("[HeadlessPlay] EnterPlaymode requested");
    }

    // Enter Play and stay (until the editor is closed) -- for interactive teleop.
    public static void RunForever()
    {
        Debug.Log("[HeadlessPlay] opening scene " + Scene + " (run-forever)");
        EditorSceneManager.OpenScene(Scene);
        EditorApplication.EnterPlaymode();
        Debug.Log("[HeadlessPlay] EnterPlaymode requested (no auto-exit)");
    }

    static void Tick()
    {
        double dt = EditorApplication.timeSinceStartup - t0;
        if (EditorApplication.isPlaying && dt > PlaySeconds)
        {
            Debug.Log("[HeadlessPlay] play window elapsed, exiting");
            EditorApplication.Exit(0);
        }
        else if (dt > HardTimeout)
        {
            Debug.LogWarning("[HeadlessPlay] hard timeout, exiting");
            EditorApplication.Exit(0);
        }
    }
}
