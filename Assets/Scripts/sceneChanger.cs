using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;


public class SceneChanger : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void LoadSceneByName(string sceneName)
    {
        SceneManager.LoadScene(sceneName);
        /*farklı yerlerde farklı scenelere 
        geçiş yapacağımızdan belirli bir scene adı koymuyorum
        değiştirmeyin.*/
    }
}
