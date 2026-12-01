using Unity.Netcode;
using Unity.Netcode.Transports.SinglePlayer;
using Unity.Netcode.Transports.UTP;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuManager : MonoBehaviour
{
    [SerializeField] SinglePlayerTransport singlePlayerTransport;
    [SerializeField] UnityTransport unityTransport;

    public void StartGameLocal()
    {
        GameStatusManager.Instance.isSingleplayer = true;
        NetworkManager.Singleton.NetworkConfig.NetworkTransport = singlePlayerTransport;
        NetworkManager.Singleton.StartHost();
        NetworkManager.Singleton.SceneManager.LoadScene("Game", LoadSceneMode.Single);

        return;
    }

    public void StartGameOnline()
    {
        GameStatusManager.Instance.isSingleplayer = false;
        NetworkManager.Singleton.NetworkConfig.NetworkTransport = unityTransport;

        SceneManager.LoadScene("RoomMenu");
    }

    public void Settings()
    {
        SceneManager.LoadScene("Settings");
    }

    public void Credits()
    {
        SceneManager.LoadScene("MainCredits");
    }

    public void ExitGame()
    {
        Application.Quit();
    }
}
