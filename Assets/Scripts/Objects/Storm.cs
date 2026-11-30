using System.Collections;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.Rendering.Universal;

public class Storm : NetworkBehaviour
{
    [SerializeField] private Collider2D area;
    [SerializeField] private GameObject[] shadows;
    [SerializeField] private GameObject[] lightnings;

    [SerializeField] private SoundEffectData rainSound;
    [SerializeField] private SoundEffectData lightningSound;
    [SerializeField] private ParticleSystem rainParticles;

    private Light2D globalLight;

    public static Storm Instance { get; private set; }

    private void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        globalLight = FindAnyObjectByType<Light2D>();
    }

    public void StartStorm()
    {
        globalLight.intensity = 0.2f;
        SoundManager.Instance.ChangeMusic(rainSound.clip);
        SoundManager.Instance.PlaySFX(lightningSound);
        rainParticles.Play();
    }

    public IEnumerator Lightning()
    {
        Vector2[] positions = new Vector2[shadows.Length];

        for (int i = 0; i < shadows.Length; i++)
        {
            positions[i] = GetRandomPosition();
        }

        ChangePositionRpc(positions);

        yield return new WaitForSeconds(0.5f);

        LaunchLightningRpc();

        yield return new WaitForSeconds(0.2f);

        StopLightningRpc();
    }

    [Rpc(SendTo.ClientsAndHost)]
    private void ChangePositionRpc(Vector2[] positions)
    {
        for (int i = 0; i < shadows.Length; i++)
        {
            shadows[i].transform.position = positions[i];
            lightnings[i].transform.position = positions[i];

            shadows[i].SetActive(true);
        }
    }

    [Rpc(SendTo.ClientsAndHost)]
    private void LaunchLightningRpc()
    {
        foreach (GameObject lightning in lightnings)
        {
            lightning.SetActive(true);
        }

        globalLight.intensity = 1.5f;
        SoundManager.Instance.PlaySFX(lightningSound);
    }

    [Rpc(SendTo.ClientsAndHost)]
    private void StopLightningRpc()
    {
        foreach (GameObject shadow in shadows)
        {
            shadow.SetActive(false);
        }

        foreach (GameObject lightning in lightnings)
        {
            lightning.SetActive(false);
        }

        globalLight.intensity = 0.2f;
    }

    private Vector2 GetRandomPosition()
    {
        Bounds bounds = area.bounds;

        float randomX = Random.Range(bounds.min.x, bounds.max.x);
        float randomY = Random.Range(bounds.min.y, bounds.max.y);

        return new Vector2(randomX, randomY);
    }
}