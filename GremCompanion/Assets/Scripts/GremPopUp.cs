using UnityEngine;
using UnityEngine.UI;
using TMPro;
 

public class GremPopUp : MonoBehaviour
{
    public PetStats stats;
    public PetController controller;
 

    public GameObject panel;
    public TMP_Text moodText;
    public Slider funBar;
    public Slider hungerBar;
    public Button feedButton;
    public Button playButton;
 

    public Vector3 offset = new Vector3(0.35f, 0.3f, 0f);
 
    Transform cam;
    Transform pet;
 
    public bool IsOpen
    {
        get { return panel.activeSelf; }
    }
 
    void Awake()
    {
        pet = stats.transform;
        cam = Camera.main.transform;
 
        GetComponent<Canvas>().worldCamera = Camera.main;
 
        feedButton.onClick.AddListener(controller.Feed);
        playButton.onClick.AddListener(controller.Play);
        funBar.minValue = hungerBar.minValue = 0f;
        funBar.maxValue = hungerBar.maxValue = 100f;
        funBar.interactable = hungerBar.interactable = false;
    }
 
    void OnEnable()
    {
        stats.StatsChanged += Refresh;
        Refresh(stats.fun, stats.hunger, stats.Mood);
    }
 
   private void OnDisable()
    {
        stats.StatsChanged -= Refresh;
    }
 
    void LateUpdate()
    {
        //keep the ui pointed to the player but next to the pet
        transform.position = pet.position + cam.right * offset.x + Vector3.up * offset.y;
        transform.rotation = Quaternion.LookRotation(transform.position - cam.position, Vector3.up);
    }
 
    void Refresh(float fun, float hunger, PetMood mood)
    {
        funBar.value = fun;
        hungerBar.value = hunger;
        //States to show what mood and color the text are
        switch (mood)
        {
            case PetMood.Sad:
                moodText.text = "Mood: Sad";
                moodText.color = Color.blue;
                break;
            case PetMood.Happy:
                moodText.text = "Mood: Happy";
                moodText.color = Color.green;
                break;
            default:
                moodText.text = "Mood: Normal";
                moodText.color = Color.white;
                break;
        }
    }
 
    //states for UI to appear
    public void Toggle()
    {
        panel.SetActive(!panel.activeSelf);
    }

    public void Open()
    {
        panel.SetActive(true);
    }

    public void Close()
    {
        panel.SetActive(false);
    }
}
 
