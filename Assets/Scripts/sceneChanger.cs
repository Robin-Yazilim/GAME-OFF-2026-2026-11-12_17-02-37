using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class SceneChanger : MonoBehaviour
{
    public playerMouvement playerScript;
    public string targetSceneName; 
    private bool isTransitioning = false;
    private bool canWork;
    private float timer = 0f ;

    void Start()
    {
        timer = 3f ;
    }

    void Update()
    {
        timer -= Time.deltaTime;

    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") && timer <= 0)
        {
        
            
            StartCoroutine(WalkThenChangeScene());
        }
    }
    
    
    private IEnumerator WalkThenChangeScene()
    {
        isTransitioning = true;

        if (playerScript != null)
        {
            yield return playerScript.StartCoroutine(playerScript.WalkRoutine(1.4f, "up"));
        }

        LoadSceneByName(targetSceneName);
    }

    public void LoadSceneByName(string sceneName)
    {
        SceneManager.LoadScene(sceneName);
    }
}
