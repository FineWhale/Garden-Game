using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class UIManager : MonoBehaviour
{
    [Header("UI Panels")]
    public GameObject welcomePanel;
    public Button startButton;
    public Button tutorialButton;

    [Header("Collectible UI")]
    public Text cropsText;

    private PlayerInteraction playerInteraction;

    void Start()
    {
        // Find player
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            playerInteraction = player.GetComponent<PlayerInteraction>();
        }

        // Show welcome panel
        if (welcomePanel != null)
        {
            welcomePanel.SetActive(true);
        }

        // Setup START button - DIRECT METHOD
        if (startButton != null)
        {
            startButton.onClick.RemoveAllListeners();
            startButton.onClick.AddListener(delegate { StartGame(); });
        }

        // Setup tutorial button
        if (tutorialButton != null)
        {
            tutorialButton.onClick.RemoveAllListeners();
            tutorialButton.onClick.AddListener(delegate { ToggleTutorial(); });
        }

        // Hide crops UI
        if (cropsText != null)
        {
            cropsText.gameObject.SetActive(false);
        }

        // Make sure EventSystem exists
        if (FindObjectOfType<EventSystem>() == null)
        {
            GameObject es = new GameObject("EventSystem");
            es.AddComponent<EventSystem>();
            es.AddComponent<StandaloneInputModule>();
        }
    }

    void Update()
    {
        // Update crops count
        if (cropsText != null && playerInteraction != null && cropsText.gameObject.activeSelf)
        {
            cropsText.text = "Crops: " + playerInteraction.cropCount;
        }

        // ESC for tutorial
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            ToggleTutorial();
        }
    }

    public void StartGame()
    {
        Debug.Log("===== GAME STARTED =====");

        if (welcomePanel != null)
        {
            welcomePanel.SetActive(false);
        }

        if (cropsText != null)
        {
            cropsText.gameObject.SetActive(true);
        }
    }

    public void ToggleTutorial()
    {
        if (welcomePanel != null)
        {
            welcomePanel.SetActive(!welcomePanel.activeSelf);
        }
    }
}
