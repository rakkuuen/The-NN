using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class SceneSwitcher : MonoBehaviour {


    public void OnMouseUp()
    {
        SceneChooser sc = GameObject.FindObjectOfType<SceneChooser>();

        if (sc.myScene != null)
        {

            SceneManager.LoadScene(sc.myScene);

        }
    }
}
