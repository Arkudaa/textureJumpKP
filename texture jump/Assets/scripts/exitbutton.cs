using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class exitbutton : MonoBehaviour
{
    
    public void BackToMenu()
    {
        Debug.Log("test");
        SceneManager.LoadScene(0);
    }



}
