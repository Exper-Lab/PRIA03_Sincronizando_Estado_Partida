using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;
using Unity.Netcode;
using Unity.Multiplayer.Tools.NetworkSimulator.Runtime;

// Banco de pruebas explícito del editor. No forma parte de builds ni cambia assets de escena.
[InitializeOnLoad]
public class PRIA03NetworkLab : EditorWindow
{
    static string lastCommand = "", result = "Sin ensayo instrumentado";
    static double nextHit;
    static int remainingHits;
    static string Role => Environment.GetCommandLineArgs().Contains("--virtual-project-clone") ? "client" : "host";
    static string Prefix => "/private/tmp/pria03_lab_" + Role;
    static PRIA03NetworkLab() { EditorApplication.update += Tick; }
    [MenuItem("PRIA03/Banco de pruebas real")]
    static void Open() { GetWindow<PRIA03NetworkLab>("PRIA03 · Pruebas reales"); }
    void OnGUI()
    {
        EditorGUILayout.LabelField("Banco de pruebas del editor — " + Role, EditorStyles.boldLabel);
        EditorGUILayout.HelpBox("Instrumentación explícita: usa objetos reales y RPC/NetworkVariables. Acerca el Host al objetivo para los ensayos; no representa entrada manual.", MessageType.Info);
        EditorGUILayout.LabelField(result, EditorStyles.wordWrappedLabel);
        if (GUILayout.Button("Capturar estado observado")) Snapshot();
        if (GUILayout.Button("Latencia: 150 ms ±30, pérdida 2%")) ConfigureNetwork();
        if (GUILayout.Button("20 solicitudes en un frame (cooldown)")) Burst();
        if (GUILayout.Button("Fuera de alcance")) OutOfRange();
        if (GUILayout.Button("Impactos hasta cero y uno extra")) { remainingHits = 12; nextHit = 0; }
    }
    static PlayerStats[] Players() => UnityEngine.Object.FindObjectsByType<PlayerStats>(FindObjectsSortMode.None).Where(p => p.IsSpawned).OrderBy(p => p.OwnerClientId).ToArray();
    static void Tick()
    {
        if (!EditorApplication.isPlaying) return;
        try
        {
            if (File.Exists(Prefix + ".cmd"))
            {
                string cmd = File.ReadAllText(Prefix + ".cmd");
                if (cmd != lastCommand)
                {
                    lastCommand = cmd;
                    string action = cmd.Split('|')[0];
                    if (action == "snapshot") Snapshot();
                    if (action == "connect") { UnityEngine.Object.FindFirstObjectByType<SimpleNetUI>().SendMessage(Role == "host" ? "StartHost" : "StartClient"); Snapshot(); }
                    if (action == "latency") ConfigureNetwork();
                    if (action == "burst") Burst();
                    if (action == "range") OutOfRange();
                    if (action == "minimum") { remainingHits = 12; nextHit = 0; }
                    if (action == "window") Open();
                }
            }
            if (remainingHits > 0 && EditorApplication.timeSinceStartup >= nextHit)
            {
                Approach(); var ps = Players();
                if (ps.Length == 2 && NetworkManager.Singleton.IsHost)
                {
                    ps[0].GetComponent<Attack>().RequestAttack();
                    result = "Impacto secuencial; vida objetivo=" + ps[1].Health + "; restantes=" + (--remainingHits);
                    Debug.Log("[PRIA03 LAB] " + result); Snapshot();
                }
                else remainingHits = 0;
                nextHit = EditorApplication.timeSinceStartup + 0.75;
            }
            foreach (var w in Resources.FindObjectsOfTypeAll<PRIA03NetworkLab>()) w.Repaint();
        }
        catch (Exception ex) { result = "ERROR ensayo: " + ex.Message; Debug.LogException(ex); }
    }
    static void Approach()
    {
        var ps = Players(); if (ps.Length != 2 || !NetworkManager.Singleton.IsHost) throw new InvalidOperationException("Requiere Host y dos jugadores");
        var own = ps[0].GetComponent<CharacterMotorCC>();
        own.Teleport(ps[1].transform.position + Vector3.left * 1.1f);
        own.transform.forward = Vector3.right; Physics.SyncTransforms();
    }
    static void Burst()
    {
        Approach(); var ps = Players(); int before = ps[1].Health;
        for (int i = 0; i < 20; i++) ps[0].GetComponent<Attack>().RequestAttack();
        result = "Cooldown: 20 solicitudes/frame; vida " + before + " → " + ps[1].Health + ". Un impacto no duplica daño por colliders.";
        Debug.Log("[PRIA03 LAB] " + result); Snapshot();
    }
    static void OutOfRange()
    {
        var ps = Players(); if (ps.Length != 2 || !NetworkManager.Singleton.IsHost) return;
        int before = ps[1].Health;
        ps[0].GetComponent<CharacterMotorCC>().Teleport(ps[1].transform.position + Vector3.left * 5);
        ps[0].transform.forward = Vector3.right; Physics.SyncTransforms();
        ps[0].GetComponent<Attack>().RequestAttack();
        result = "Fuera de alcance (5 m): vida " + before + " → " + ps[1].Health;
        Debug.Log("[PRIA03 LAB] " + result); Snapshot();
    }
    static void ConfigureNetwork()
    {
        var simulator = UnityEngine.Object.FindFirstObjectByType<NetworkSimulator>();
        if (simulator == null) throw new InvalidOperationException("Network Simulator no existe");
        simulator.ConnectionPreset = NetworkSimulatorPreset.Create("PRIA03 150ms ±30 / 2%", packetDelayMs:150, packetJitterMs:30, packetLossPercent:2);
        result = "Simulador: 150 ms ±30 ms; pérdida 2%; disponible=" + simulator.IsAvailable + "; conectado=" + simulator.IsConnected;
        Debug.Log("[PRIA03 LAB] " + result); Snapshot();
    }
    static void Snapshot()
    {
        var nm = NetworkManager.Singleton; var timer = UnityEngine.Object.FindFirstObjectByType<MatchTimer>();
        string state = DateTime.UtcNow.ToString("o") + " | " + Role + " | listening=" + (nm != null && nm.IsListening) + " connected=" + (nm != null && nm.IsConnectedClient) + " | segundos=" + (timer != null ? timer.ElapsedSeconds : -1) + " | " + string.Join("; ", Players().Select(p => "owner=" + p.OwnerClientId + " vida=" + p.Health + " pos=" + p.transform.position)) + " | " + result;
        File.AppendAllText(Prefix + ".log", state + Environment.NewLine);
    }
}
