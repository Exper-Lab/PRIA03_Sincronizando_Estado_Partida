using Unity.Netcode;
using UnityEngine;
using TMPro;
using System;

// Un único objeto de escena con NetworkObject. Solo el servidor calcula el reloj.
[DisallowMultipleComponent]
[RequireComponent(typeof(NetworkObject))]
public class MatchTimer : NetworkBehaviour
{
    [SerializeField] private TMP_Text timerText;
    private readonly NetworkVariable<int> elapsedSeconds = new NetworkVariable<int>(
        0, NetworkVariableReadPermission.Everyone,
        NetworkVariableWritePermission.Server);
    private double startServerTime;

    public int ElapsedSeconds => elapsedSeconds.Value;

    public override void OnNetworkSpawn()
    {
        if (IsServer)
        {
            startServerTime = NetworkManager.ServerTime.Time;
            elapsedSeconds.Value = 0;
        }
        elapsedSeconds.OnValueChanged += OnTimeChanged;
        RefreshText(elapsedSeconds.Value);
    }

    private void Update()
    {
        if (!IsSpawned || !IsServer) return;
        double elapsed = Math.Max(0d, NetworkManager.ServerTime.Time - startServerTime);
        int seconds = (int)Math.Min(int.MaxValue, Math.Floor(elapsed));
        // Si hay bloqueo puntual de un frame no se acumula deriva de deltaTime.
        if (seconds > elapsedSeconds.Value) elapsedSeconds.Value = seconds;
    }

    private void OnTimeChanged(int previous, int current) => RefreshText(current);

    private void RefreshText(int seconds)
    {
        if (timerText != null) timerText.text = $"Tiempo: {seconds / 60:00}:{seconds % 60:00}";
    }

    public override void OnNetworkDespawn()
    {
        elapsedSeconds.OnValueChanged -= OnTimeChanged;
        if (timerText != null) timerText.text = "Tiempo: --:--";
    }
}
