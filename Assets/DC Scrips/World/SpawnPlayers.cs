using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI; 

public class SpawnPlayers : MonoBehaviour {

    public GameObject playersManager;
    ManagePlayers playerManagerComp;

    public GameObject worldManager;
    public Transform playerOne;
    public Transform playerTwo;
    public Transform playerThree;
    public Transform playerFour;

    Vector3 playerOneSpawn;
    Vector3 playerTwoSpawn;
    Vector3 playerThreeSpawn;
    Vector3 playerFourSpawn;

    public GameObject playerOneObj;
    public GameObject playerTwoObj;
    public GameObject playerThreeObj;
    public GameObject playerFourObj;
    public GameObject pOneClone;
    public GameObject pTwoClone;
    public GameObject pThreeClone;
    public GameObject pFourClone;

    public GameObject pOneHUD;
    public GameObject pOneHUDClone;
    public GameObject pTwoHUD;
    public GameObject pTwoHUDClone;

    public GameObject pOneCamObj;
    public GameObject pTwoCamObj;
    public Camera pOneCam;
    public Camera pTwoCam;

    public int pOneSpec;
    public int pTwoSpec;
    public int pThreeSpec;
    public int pFourSpec; 

    public Canvas globalHud;
 



    public void Awake()
    {
        #region Floor Set Up
       
        playerOne = GameObject.FindGameObjectWithTag("P1Spawn").transform;
        playerTwo = GameObject.FindGameObjectWithTag("P2Spawn").transform;
        playerThree = GameObject.FindGameObjectWithTag("P3Spawn").transform;
        playerFour = GameObject.FindGameObjectWithTag("p4Spawn").transform;

        #endregion
        playersManager = GameObject.Find("PlayersManager");
        worldManager = GameObject.Find("Manager");
        playerManagerComp = playersManager.GetComponent<ManagePlayers>();
        playerOneObj = playerManagerComp.playerOneClass;
        playerTwoObj = playerManagerComp.playerTwoClass;
        //playerThreeObj = playerManagerComp.playerThreeClass;
        //playerFourObj = playerManagerComp.playerFourClass;

        playerOneSpawn = playerOne.position;
        playerTwoSpawn = playerTwo.position;
        playerThreeSpawn = playerThree.position;
        playerFourSpawn = playerFour.position;

        pOneHUD = playerManagerComp.p1Hud;
        pTwoHUD = playerManagerComp.p2Hud;

        pOneSpec = playerManagerComp.p1SpecialSlot;
        pTwoSpec = playerManagerComp.p2SpecialSlot;
        //pThreeSpec = playerManagerComp.p3SpecialSlot;
        //pFourSpec = playerManagerComp.p4SpecialSlot;


        if (playerManagerComp.singleSelected == true)
        {
            SingleSelected();
        }

        else if (playerManagerComp.twoSelected == true)
        {
            PlayerTwoSelected();
        }

        else if (playerManagerComp.threeSelected == true)
        {
            PlayerThreeSelected();
        }

        else if (playerManagerComp.fourSelected == true)
        {
            PlayerFourSelected();
        }

    }

    private void Start()
    {
        
    }

    public void SingleSelected()
    {

        pOneClone =  Instantiate(playerOneObj, playerOneSpawn, Quaternion.identity);
        pOneHUDClone = Instantiate(pOneHUD, playerOneSpawn, Quaternion.identity);
        pOneCam = pOneClone.GetComponentInChildren<Camera>();
        pOneHUDClone.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceCamera;
        pOneHUDClone.GetComponent<Canvas>().worldCamera = pOneCam;
        pOneHUDClone.GetComponent<HUDElements>().player = pOneClone;


        pOneClone.AddComponent<PlayerMov>();
        pOneClone.AddComponent<playerAnim>();
        pOneClone.AddComponent<cameraControl>();
        pOneClone.AddComponent<PlayerCombat>();

        pOneClone.GetComponentInChildren<Camera>().rect = new Rect(0, 0, 1, 1);

        if(pOneClone.GetComponent<PlayerStats>().playerClassType.ToString() == "Warrior (Classes)")
        {
            pOneClone.GetComponent<PlayerStats>().usesAtk = true; 
            switch (pOneSpec)
            {
                case 1:
                    pOneClone.GetComponent<ExplosiveRoar>().enabled = true;
                    pOneClone.GetComponent<ExplosiveRoar>().isEnabled = true;
                    Destroy(pOneClone.GetComponent<WaveBreak>());
                    Destroy(pOneClone.GetComponent<IngressDive>());
                    Destroy(pOneClone.GetComponent<Rally>());
                    break;

                case 2:
                    pOneClone.GetComponent<WaveBreak>().enabled = true;
                    pOneClone.GetComponent<WaveBreak>().isEnabled = true;
                    Destroy(pOneClone.GetComponent<ExplosiveRoar>());
                    Destroy(pOneClone.GetComponent<IngressDive>());
                    Destroy(pOneClone.GetComponent<Rally>());
                    break;

                case 3:
                    pOneClone.GetComponent<IngressDive>().enabled = true;
                    pOneClone.GetComponent<IngressDive>().isEnabled = true;
                    Destroy(pOneClone.GetComponent<WaveBreak>());
                    Destroy(pOneClone.GetComponent<ExplosiveRoar>());
                    Destroy(pOneClone.GetComponent<Rally>());
                    break;

                case 4:
                    pOneClone.GetComponent<Rally>().enabled = true;
                    pOneClone.GetComponent<Rally>().isEnabled = true;
                    Destroy(pOneClone.GetComponent<WaveBreak>());
                    Destroy(pOneClone.GetComponent<ExplosiveRoar>());
                    Destroy(pOneClone.GetComponent<IngressDive>());
                    break;
            }
        }

        if (pOneClone.GetComponent<PlayerStats>().playerClassType.ToString() == "Rogue (Classes)")
        {
            pOneClone.GetComponent<PlayerStats>().usesAtk = true;
            switch (pOneSpec)
            {
                case 1:
                    pOneClone.GetComponent<FadeAway>().enabled = true;
                    pOneClone.GetComponent<FadeAway>().isEnabled = true;
                    Destroy(pOneClone.GetComponent<PoisonTipped>());
                    Destroy(pOneClone.GetComponent<MirageBomb>());
                    Destroy(pOneClone.GetComponent<BreadTrail>());
                    break;

                case 2:
                    pOneClone.GetComponent<PoisonTipped>().enabled = true;
                    pOneClone.GetComponent<PoisonTipped>().isEnabled = true;
                    Destroy(pOneClone.GetComponent<FadeAway>());
                    Destroy(pOneClone.GetComponent<MirageBomb>());
                    Destroy(pOneClone.GetComponent<BreadTrail>());
                    break;

                case 3:
                    pOneClone.GetComponent<MirageBomb>().enabled = true;
                    pOneClone.GetComponent<MirageBomb>().isEnabled = true;
                    Destroy(pOneClone.GetComponent<FadeAway>());
                    Destroy(pOneClone.GetComponent<PoisonTipped>());
                    Destroy(pOneClone.GetComponent<BreadTrail>());
                    break;

                case 4:
                    pOneClone.GetComponent<BreadTrail>().enabled = true;
                    pOneClone.GetComponent<BreadTrail>().isEnabled = true;
                    Destroy(pOneClone.GetComponent<FadeAway>());
                    Destroy(pOneClone.GetComponent<PoisonTipped>());
                    Destroy(pOneClone.GetComponent<MirageBomb>());
                    break;
            }
        }

        if (pOneClone.GetComponent<PlayerStats>().playerClassType.ToString() == "Ranger (Classes)")
        {
            pOneClone.GetComponent<PlayerStats>().usesAtk = true;
            switch (pOneSpec)
            {
                case 1:
                    pOneClone.GetComponent<PariShot>().enabled = true;
                    pOneClone.GetComponent<PariShot>().isEnabled = true;
                    Destroy(pOneClone.GetComponent<VitalShot>());
                    Destroy(pOneClone.GetComponent<ImplosiveArrow>());
                    Destroy(pOneClone.GetComponent<RFW>());
                    break;

                case 2:
                    pOneClone.GetComponent<VitalShot>().enabled = true;
                    pOneClone.GetComponent<VitalShot>().isEnabled = true;
                    Destroy(pOneClone.GetComponent<PariShot>());
                    Destroy(pOneClone.GetComponent<ImplosiveArrow>());
                    Destroy(pOneClone.GetComponent<RFW>());
                    break;

                case 3:
                    pOneClone.GetComponent<ImplosiveArrow>().enabled = true;
                    pOneClone.GetComponent<ImplosiveArrow>().isEnabled = true;
                    Destroy(pOneClone.GetComponent<PariShot>());
                    Destroy(pOneClone.GetComponent<VitalShot>());
                    Destroy(pOneClone.GetComponent<RFW>());
                    break;

                case 4:
                    pOneClone.GetComponent<RFW>().enabled = true;
                    pOneClone.GetComponent<RFW>().isEnabled = true;
                    Destroy(pOneClone.GetComponent<VitalShot>());
                    Destroy(pOneClone.GetComponent<PariShot>());
                    Destroy(pOneClone.GetComponent<ImplosiveArrow>());
                    break;
            }
        }


    }

    public void PlayerTwoSelected()
    {

        pOneClone = Instantiate(playerOneObj, playerOneSpawn, Quaternion.identity);
        pTwoClone = Instantiate(playerTwoObj, playerTwoSpawn, Quaternion.identity);

        pOneHUDClone = Instantiate(pOneHUD, playerOneSpawn, Quaternion.identity);
        pOneCam = pOneClone.GetComponentInChildren<Camera>();
        pOneHUDClone.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceCamera;
        pOneHUDClone.GetComponent<Canvas>().worldCamera = pOneCam;
        pOneHUDClone.GetComponent<HUDElements>().player = pOneClone;

        pTwoHUDClone = Instantiate(pTwoHUD, playerTwoSpawn, Quaternion.identity);
        pTwoCam = pTwoClone.GetComponentInChildren<Camera>();
        pTwoHUDClone.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceCamera;
        pTwoHUDClone.GetComponent<Canvas>().worldCamera = pTwoCam;
        pTwoHUDClone.GetComponent<HUDElements>().player = pTwoClone;

        pOneClone.AddComponent<PlayerMov>();
        pOneClone.AddComponent<playerAnim>();
        pOneClone.AddComponent<cameraControl>();
        pOneClone.AddComponent<PlayerCombat>();

        pTwoClone.AddComponent<PlayerMovP2>();
        pTwoClone.AddComponent<PAnimP2>();
        pTwoClone.AddComponent<P2CamCtrl>();
        pTwoClone.AddComponent<P2Combat>();

        if (pOneClone.GetComponent<PlayerStats>().playerClassType.ToString() == "Warrior (Classes)")
        {
            pOneClone.GetComponent<PlayerStats>().usesAtk = true;
            
            switch (pOneSpec)
            {
                case 1:
                    pOneClone.GetComponent<ExplosiveRoar>().enabled = true;
                    pOneClone.GetComponent<ExplosiveRoar>().isEnabled = true;
                    Destroy(pOneClone.GetComponent<WaveBreak>());
                    Destroy(pOneClone.GetComponent<IngressDive>());
                    Destroy(pOneClone.GetComponent<Rally>());
                    break;

                case 2:
                    pOneClone.GetComponent<WaveBreak>().enabled = true;
                    pOneClone.GetComponent<WaveBreak>().isEnabled = true;
                    Destroy(pOneClone.GetComponent<ExplosiveRoar>());
                    Destroy(pOneClone.GetComponent<IngressDive>());
                    Destroy(pOneClone.GetComponent<Rally>());
                    break;

                case 3:
                    pOneClone.GetComponent<IngressDive>().enabled = true;
                    pOneClone.GetComponent<IngressDive>().isEnabled = true;
                    Destroy(pOneClone.GetComponent<WaveBreak>());
                    Destroy(pOneClone.GetComponent<ExplosiveRoar>());
                    Destroy(pOneClone.GetComponent<Rally>());
                    break;

                case 4:
                    pOneClone.GetComponent<Rally>().enabled = true;
                    pOneClone.GetComponent<Rally>().isEnabled = true;
                    Destroy(pOneClone.GetComponent<WaveBreak>());
                    Destroy(pOneClone.GetComponent<ExplosiveRoar>());
                    Destroy(pOneClone.GetComponent<IngressDive>());
                    break;
            }
        }

        if (pOneClone.GetComponent<PlayerStats>().playerClassType.ToString() == "Rogue (Classes)")
        {
            pOneClone.GetComponent<PlayerStats>().usesAtk = true;
            pTwoClone.GetComponent<PlayerStats>().usesAtk = true;
            switch (pOneSpec)
            {
                case 1:
                    pOneClone.GetComponent<FadeAway>().enabled = true;
                    pOneClone.GetComponent<FadeAway>().isEnabled = true;
                    Destroy(pOneClone.GetComponent<PoisonTipped>());
                    Destroy(pOneClone.GetComponent<MirageBomb>());
                    Destroy(pOneClone.GetComponent<BreadTrail>());
                    break;

                case 2:
                    pOneClone.GetComponent<PoisonTipped>().enabled = true;
                    pOneClone.GetComponent<PoisonTipped>().isEnabled = true;
                    Destroy(pOneClone.GetComponent<FadeAway>());
                    Destroy(pOneClone.GetComponent<MirageBomb>());
                    Destroy(pOneClone.GetComponent<BreadTrail>());
                    break;

                case 3:
                    pOneClone.GetComponent<MirageBomb>().enabled = true;
                    pOneClone.GetComponent<MirageBomb>().isEnabled = true;
                    Destroy(pOneClone.GetComponent<FadeAway>());
                    Destroy(pOneClone.GetComponent<PoisonTipped>());
                    Destroy(pOneClone.GetComponent<BreadTrail>());
                    break;

                case 4:
                    pOneClone.GetComponent<BreadTrail>().enabled = true;
                    pOneClone.GetComponent<BreadTrail>().isEnabled = true;
                    Destroy(pOneClone.GetComponent<FadeAway>());
                    Destroy(pOneClone.GetComponent<PoisonTipped>());
                    Destroy(pOneClone.GetComponent<MirageBomb>());
                    break;
            }
        }

        if (pOneClone.GetComponent<PlayerStats>().playerClassType.ToString() == "Ranger (Classes)")
        {
            switch (pOneSpec)
            {
                case 1:
                    pOneClone.GetComponent<PariShot>().enabled = true;
                    pOneClone.GetComponent<PariShot>().isEnabled = true;
                    Destroy(pOneClone.GetComponent<VitalShot>());
                    Destroy(pOneClone.GetComponent<ImplosiveArrow>());
                    Destroy(pOneClone.GetComponent<RFW>());
                    break;

                case 2:
                    pOneClone.GetComponent<VitalShot>().enabled = true;
                    pOneClone.GetComponent<VitalShot>().isEnabled = true;
                    Destroy(pOneClone.GetComponent<PariShot>());
                    Destroy(pOneClone.GetComponent<ImplosiveArrow>());
                    Destroy(pOneClone.GetComponent<RFW>());
                    break;

                case 3:
                    pOneClone.GetComponent<ImplosiveArrow>().enabled = true;
                    pOneClone.GetComponent<ImplosiveArrow>().isEnabled = true;
                    Destroy(pOneClone.GetComponent<PariShot>());
                    Destroy(pOneClone.GetComponent<VitalShot>());
                    Destroy(pOneClone.GetComponent<RFW>());
                    break;

                case 4:
                    pOneClone.GetComponent<RFW>().enabled = true;
                    pOneClone.GetComponent<RFW>().isEnabled = true;
                    Destroy(pOneClone.GetComponent<VitalShot>());
                    Destroy(pOneClone.GetComponent<PariShot>());
                    Destroy(pOneClone.GetComponent<ImplosiveArrow>());
                    break;
            }
        }

        if (pTwoClone.GetComponent<PlayerStats>().playerClassType.ToString() == "Warrior (Classes)")
        {
            pTwoClone.GetComponent<PlayerStats>().usesAtk = true;
            switch (pTwoSpec)
            {
                case 1:
                    pTwoClone.GetComponent<ExplosiveRoar>().enabled = true;
                    pTwoClone.GetComponent<ExplosiveRoar>().isEnabled = true;
                    Destroy(pTwoClone.GetComponent<WaveBreak>());
                    Destroy(pTwoClone.GetComponent<IngressDive>());
                    Destroy(pTwoClone.GetComponent<Rally>());
                    break;

                case 2:
                    pTwoClone.GetComponent<WaveBreak>().enabled = true;
                    pTwoClone.GetComponent<WaveBreak>().isEnabled = true;
                    Destroy(pTwoClone.GetComponent<ExplosiveRoar>());
                    Destroy(pTwoClone.GetComponent<IngressDive>());
                    Destroy(pTwoClone.GetComponent<Rally>());
                    break;

                case 3:
                    pTwoClone.GetComponent<IngressDive>().enabled = true;
                    pTwoClone.GetComponent<IngressDive>().isEnabled = true;
                    Destroy(pTwoClone.GetComponent<WaveBreak>());
                    Destroy(pTwoClone.GetComponent<ExplosiveRoar>());
                    Destroy(pTwoClone.GetComponent<Rally>());
                    break;

                case 4:
                    pTwoClone.GetComponent<Rally>().enabled = true;
                    pTwoClone.GetComponent<Rally>().isEnabled = true;
                    Destroy(pTwoClone.GetComponent<WaveBreak>());
                    Destroy(pTwoClone.GetComponent<ExplosiveRoar>());
                    Destroy(pTwoClone.GetComponent<IngressDive>());
                    break;
            }
        }

        if (pTwoClone.GetComponent<PlayerStats>().playerClassType.ToString() == "Rogue (Classes)")
        {
            pTwoClone.GetComponent<PlayerStats>().usesAtk = true;
            switch (pTwoSpec)
            {
                case 1:
                    pTwoClone.GetComponent<FadeAway>().enabled = true;
                    pTwoClone.GetComponent<FadeAway>().isEnabled = true;
                    Destroy(pTwoClone.GetComponent<PoisonTipped>());
                    Destroy(pTwoClone.GetComponent<MirageBomb>());
                    Destroy(pTwoClone.GetComponent<BreadTrail>());
                    break;

                case 2:
                    pTwoClone.GetComponent<PoisonTipped>().enabled = true;
                    pTwoClone.GetComponent<PoisonTipped>().isEnabled = true;
                    Destroy(pTwoClone.GetComponent<FadeAway>());
                    Destroy(pTwoClone.GetComponent<MirageBomb>());
                    Destroy(pTwoClone.GetComponent<BreadTrail>());
                    break;

                case 3:
                    pTwoClone.GetComponent<MirageBomb>().enabled = true;
                    pTwoClone.GetComponent<MirageBomb>().isEnabled = true;
                    Destroy(pTwoClone.GetComponent<FadeAway>());
                    Destroy(pTwoClone.GetComponent<PoisonTipped>());
                    Destroy(pTwoClone.GetComponent<BreadTrail>());
                    break;

                case 4:
                    pTwoClone.GetComponent<BreadTrail>().enabled = true;
                    pTwoClone.GetComponent<BreadTrail>().isEnabled = true;
                    Destroy(pTwoClone.GetComponent<FadeAway>());
                    Destroy(pTwoClone.GetComponent<PoisonTipped>());
                    Destroy(pTwoClone.GetComponent<MirageBomb>());
                    break;
            }
        }

        if (pTwoClone.GetComponent<PlayerStats>().playerClassType.ToString() == "Ranger (Classes)")
        {
            pTwoClone.GetComponent<PlayerStats>().usesAtk = true;
            switch (pTwoSpec)
            {
                case 1:
                    pTwoClone.GetComponent<PariShot>().enabled = true;
                    pTwoClone.GetComponent<PariShot>().isEnabled = true;
                    Destroy(pTwoClone.GetComponent<VitalShot>());
                    Destroy(pTwoClone.GetComponent<ImplosiveArrow>());
                    Destroy(pTwoClone.GetComponent<RFW>());
                    break;

                case 2:
                    pTwoClone.GetComponent<VitalShot>().enabled = true;
                    pTwoClone.GetComponent<VitalShot>().isEnabled = true;
                    Destroy(pTwoClone.GetComponent<PariShot>());
                    Destroy(pTwoClone.GetComponent<ImplosiveArrow>());
                    Destroy(pTwoClone.GetComponent<RFW>());
                    break;

                case 3:
                    pTwoClone.GetComponent<ImplosiveArrow>().enabled = true;
                    pTwoClone.GetComponent<ImplosiveArrow>().isEnabled = true;
                    Destroy(pTwoClone.GetComponent<PariShot>());
                    Destroy(pTwoClone.GetComponent<VitalShot>());
                    Destroy(pTwoClone.GetComponent<RFW>());
                    break;

                case 4:
                    pTwoClone.GetComponent<RFW>().enabled = true;
                    pTwoClone.GetComponent<RFW>().isEnabled = true;
                    Destroy(pTwoClone.GetComponent<VitalShot>());
                    Destroy(pTwoClone.GetComponent<PariShot>());
                    Destroy(pTwoClone.GetComponent<ImplosiveArrow>());
                    break;
            }
        }

        pOneClone.GetComponentInChildren<Camera>().rect = new Rect(0, 0.5f, 1, 0.5f);
        pTwoClone.GetComponentInChildren<Camera>().rect = new Rect(0, 0, 1, 0.5f);
    }

    public void PlayerThreeSelected()
    {

        pOneClone = Instantiate(playerOneObj, playerThreeSpawn, Quaternion.identity);
        pTwoClone = Instantiate(playerTwoObj, playerTwoSpawn, Quaternion.identity);
        pThreeClone = Instantiate(playerThreeObj, playerOneSpawn, Quaternion.identity);

        pOneClone.AddComponent<PlayerMov>();
        pTwoClone.AddComponent<PlayerMovP2>();
        pThreeClone.AddComponent<PlayerMovP3>();
    }

    public void PlayerFourSelected()
    {

        pOneClone = Instantiate(playerOneObj, playerOneSpawn, Quaternion.identity);
        pTwoClone = Instantiate(playerTwoObj, playerTwoSpawn, Quaternion.identity);
        pThreeClone = Instantiate(playerThreeObj, playerThreeSpawn, Quaternion.identity);
        pFourClone = Instantiate(playerFourObj, playerFourSpawn, Quaternion.identity);

        pOneClone.AddComponent<PlayerMov>();
        pTwoClone.AddComponent<PlayerMovP2>();
        pThreeClone.AddComponent<PlayerMovP3>();
        pThreeClone.AddComponent<PlayerMovP4>();

    }
}
