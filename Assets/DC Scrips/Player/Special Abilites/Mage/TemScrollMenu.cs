using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class TemScrollMenu : MonoBehaviour
{
    public TextMeshProUGUI scrollText;
    public TemerScrollPack temPack;
    public int currentScroll;

    public CanvasGroup tsCanvas;

    public bool tsActive = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if(tsActive)
        {
            tsCanvas.alpha = 1;
        }

        else
        {
            tsCanvas.alpha = 0;
        }
    }

    // Update is called once per frame
    void Update()
    {
        currentScroll = temPack.scrollNumber;

        switch(currentScroll)
        {
            case 1:
                scrollText.text = "Scroll of Rejection";
                break;
            case 2:
                scrollText.text = "Scroll of Static";
                break;
            case 3:
                scrollText.text = "Scroll of Infernos";
                break;
            case 4:
                scrollText.text = "Scroll of Toxic Growth";
                break;
            case 5:
                scrollText.text = "Scroll of Rejuvenation";
                break;
            case 6:
                scrollText.text = "Scroll of Fracturing";
                break;
        }
    }
}
