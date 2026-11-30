using Unity.Netcode;
using UnityEngine;

public class Diamond : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            FinalManager.Instance.StartFinal();
            Destroy(gameObject);
            gameObject.GetComponent<NetworkObject>().Despawn();
        }
    }
}
