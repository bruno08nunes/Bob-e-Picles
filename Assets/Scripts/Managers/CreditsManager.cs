using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class CreditsManager : MonoBehaviour
{
    [SerializeField] RectTransform credits;
    [SerializeField] float startTime = 4f;
    [SerializeField] float exitTime = 20f;

    bool isRolling = false;

    void Start()
    {
        StartCoroutine(StartRollCredits());
        StartCoroutine(GoToMainMenu());

        if (SoundManager.Instance != null)
        {
            SoundManager.Instance.ChangeToDefaultMusic();
        }
    }

    void Update()
    {
        if (isRolling)
        {
            credits.position += new Vector3(0, 75) * Time.deltaTime;
        }
    }

    IEnumerator StartRollCredits()
    {
        yield return new WaitForSeconds(startTime);

        isRolling = true;
    }

    IEnumerator GoToMainMenu()
    {
        yield return new WaitForSeconds(exitTime);

        SceneManager.LoadScene("MainMenu");
    }
}
