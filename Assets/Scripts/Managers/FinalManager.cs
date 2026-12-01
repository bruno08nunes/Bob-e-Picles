using System.Collections;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.SceneManagement;

public class FinalManager : NetworkBehaviour
{
    static public FinalManager Instance { get; private set; }

    private void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    public void StartFinal()
    {
        StartStormRpc();

        if (!IsServer)
        {
            return;
        }

        InvokeRepeating(nameof(Lightning), 2, 1.2f);
    }

    [Rpc(SendTo.ClientsAndHost)]
    private void StartStormRpc()
    {
        Storm.Instance.StartStorm();
        StartCoroutine(FinalTimer());
    }

    private void Lightning()
    {
        StartCoroutine(Storm.Instance.Lightning());
    }

    private IEnumerator FinalTimer()
    {
        yield return new WaitForSeconds(20f);

        CancelInvoke(nameof(Lightning));
        if (SessionManager.Instance != null)
        {
            SessionManager.Instance.LeaveRoom();
        }
        SceneManager.LoadScene("Credits");
    }
}