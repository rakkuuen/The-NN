using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SceneChooser : MonoBehaviour {

    public string myScene;

    public void SelectScene(string prefab)
    {
        myScene = prefab;

    }
}
