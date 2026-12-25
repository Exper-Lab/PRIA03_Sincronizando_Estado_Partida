using Unity.Netcode;
using UnityEngine;
using UnityEngine.UI;

// Adaptador opcional: botón de UI para el jugador local, nunca el remoto.
[DisallowMultipleComponent]
[RequireComponent(typeof(Button))]
public class AttackButton : MonoBehaviour
{
    private Button button;
    private Attack localAttack;

    private void Awake() => button = GetComponent<Button>();
    private void OnEnable() => button.onClick.AddListener(OnClick);
    private void OnDisable() => button.onClick.RemoveListener(OnClick);

    private void Update()
    {
        var manager = NetworkManager.Singleton;
        var player = manager != null && manager.IsConnectedClient
            ? manager.LocalClient?.PlayerObject : null;
        localAttack = player != null && player.IsSpawned && player.IsOwner
            ? player.GetComponent<Attack>() : null;
        button.interactable = localAttack != null;
    }

    private void OnClick()
    {
        if (localAttack != null) localAttack.RequestAttack();
    }
}
