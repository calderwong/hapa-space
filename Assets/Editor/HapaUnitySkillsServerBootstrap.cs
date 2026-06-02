using UnityEditor;
using UnitySkills;

[InitializeOnLoad]
public static class HapaUnitySkillsServerBootstrap
{
    private const int PreferredUnitySkillsPort = 8090;

    static HapaUnitySkillsServerBootstrap()
    {
        EditorApplication.delayCall += StartUnitySkillsServer;
    }

    private static void StartUnitySkillsServer()
    {
        SkillsHttpServer.AutoStart = true;
        SkillsHttpServer.PreferredPort = PreferredUnitySkillsPort;

        if (!SkillsHttpServer.IsRunning)
        {
            SkillsHttpServer.Start(PreferredUnitySkillsPort, fallbackToAuto: true);
        }
    }
}
