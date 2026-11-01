using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class PlayerSelectMenu : MonoBehaviour {
    public GameObject manager;
    ManagePlayers managerScript;
    public Canvas pOneClasses;
    public Canvas pTwoClasses;
    public Canvas pThreeClasses;
    public Canvas pFourClasses;
    public Canvas pOneSpec;
    public Canvas pTwoSpecs;
    public Canvas loadingBar;
    public Slider loadingSlider; 
    int sceneNumber;
    public Camera sceneCamera;
    AsyncOperation asyncLoad;

    // Use this for initialization

    private void Awake()
    {
        sceneNumber = Random.Range(2, 2);
        manager = GameObject.Find("PlayersManager");
        managerScript = manager.GetComponent<ManagePlayers>();
        pOneClasses.enabled = false;
        pTwoClasses.enabled = false;
        loadingBar.enabled = false; 

        //pThreeClasses.enabled = false;
        //pFourClasses.enabled = false;
    }

    void Start () {
        StartCoroutine(LoadingScene());

    }
	
	// Update is called once per frame
	void Update () {
		
	}

    public void SinglePlayer()
    {
        managerScript.singleSelected = true;
        managerScript.twoSelected = false;
        managerScript.threeSelected = false;
        managerScript.fourSelected = false;
        pOneClasses.enabled = true;
        
    }

    public void TwoPlayer()
    {
        managerScript.singleSelected = false;
        managerScript.twoSelected = true;
        managerScript.threeSelected = false;
        managerScript.fourSelected = false;
        pOneClasses.enabled = true;
        pTwoClasses.enabled = true;
        pThreeClasses.enabled = false;
        pFourClasses.enabled = false;
    }
    public void ThreePlayer()
    {
        managerScript.singleSelected = false;
        managerScript.twoSelected = false;
        managerScript.threeSelected = true;
        managerScript.fourSelected = false;
        pOneClasses.enabled = true;
        pTwoClasses.enabled = true;
        pThreeClasses.enabled = true;
        pFourClasses.enabled = false;
    }

    public void FourPlayer()
    {
        managerScript.singleSelected = false;
        managerScript.twoSelected = false;
        managerScript.threeSelected = false;
        managerScript.fourSelected = true;
        pOneClasses.enabled = true;
        pTwoClasses.enabled = true;
        pThreeClasses.enabled = true;
        pFourClasses.enabled = true;
    }

    public void Begin()
    {
        if(asyncLoad.progress >= 0.9f)
        {
            asyncLoad.allowSceneActivation = true;
            loadingSlider.value = asyncLoad.progress; 
        }

        else
        {
            pOneSpec.enabled = false;
            pTwoSpecs.enabled = false; 
            loadingBar.enabled = true; 
        }
    }

    IEnumerator LoadingScene()
    {
        yield return null;

        asyncLoad = SceneManager.LoadSceneAsync(sceneNumber);
        asyncLoad.allowSceneActivation = false;
        loadingSlider.value = asyncLoad.progress;
        loadingSlider.maxValue = 1.0f;

    }
}
