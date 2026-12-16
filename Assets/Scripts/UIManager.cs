
using Unity.Netcode;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UIManager : MonoBehaviour
{
    public Button hostButton;
    public Button clientButton;
    public Button colorButton;

    public TMP_Text statusText;
    public TMP_Text playersText;

    private MovementPlayer miSumotoriScript;

    void Start()
    {
        hostButton.onClick.AddListener(StartHost);
        clientButton.onClick.AddListener(StartClient);
        colorButton.onClick.AddListener(ChangeColor);

        NetworkManager.Singleton.OnClientConnectedCallback += UpdatePlayers;
        NetworkManager.Singleton.OnClientDisconnectCallback += UpdatePlayers;
    }

    void StartHost()
    {
        NetworkManager.Singleton.StartHost();
        statusText.text = "Modo HOST";
    }

    void StartClient()
    {
        NetworkManager.Singleton.StartClient();
        statusText.text = "Modo CLIENTE";
    }

    void UpdatePlayers(ulong id)
    {
        playersText.text = "Jugadores conectados:\n";

        foreach (var client in NetworkManager.Singleton.ConnectedClientsList)
        {
            playersText.text += "Cliente ID: " + client.ClientId + "\n";
        }

        // Obtener el personaje del jugador local.
        if (miSumotoriScript == null &&
            NetworkManager.Singleton.LocalClient != null &&
            NetworkManager.Singleton.LocalClient.PlayerObject != null)
        {
            var playerObject = NetworkManager.Singleton.LocalClient.PlayerObject;
            miSumotoriScript = playerObject.GetComponent<MovementPlayer>();
        }
    }

    void ChangeColor()
    {
        if (miSumotoriScript != null)
        {
            miSumotoriScript.ChangeColorRandomRpc();
        }
        else
        {
            Debug.LogWarning("No se ha encontrado el personaje del jugador local.");
        }
    }
}
