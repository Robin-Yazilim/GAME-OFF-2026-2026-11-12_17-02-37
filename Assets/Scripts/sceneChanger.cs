using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneChanger : MonoBehaviour
{
    public string targetSceneName; 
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
            LoadSceneByName(targetSceneName);
        }
    }

    public void LoadSceneByName(string sceneName)
    {
        SceneManager.LoadScene(sceneName);
    }
}
