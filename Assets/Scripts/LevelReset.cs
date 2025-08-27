using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelReset : MonoBehaviour
{

    public ParticleSystem explosion;

    void Start()
    {
        explosion.Stop();
    }
    
    public void GameOver()
    {
       gameObject.SetActive(false); 
       explosion.transform.position = transform.position;
       explosion.Play();
    
       Invoke("GameOverScreen", 2);
    }

    void GameOverScreen() {

        SceneManager.LoadScene("GO");
        Invoke("Reload", 2);

    }

    void Reload()
    {
        SceneManager.LoadScene("Colors");

    }
}

