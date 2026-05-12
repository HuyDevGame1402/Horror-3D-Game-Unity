using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PasswordManagers : MonoBehaviour
{
    public Button button0;
    public Button button1;
    public Button button2;
    public Button button3;
    public Button button4;
    public Button button5;
    public Button button6;
    public Button button7;
    public Button button8;
    public Button button9;
    public Button goButton;
    public Button noButton;

    public GameObject lockPanel;
    public GameObject lockGameObject;
    public Light pointLight;
    public float activationDistance = 1.6f;
    private string correctPassword = "0741";
    private string enteredPassword = "";
    private int guesCount = 0;
    private int maxGuesses = 3;
    private bool doorUnlocked = false;
    private Transform playerTransform;
    public AudioClip buttonPressSound;
    public AudioClip incorrectPasswordSound;
    public AudioClip doorUnlockSound;
    private AudioSource audioSource;

    private void Start()
    {
        playerTransform = GameObject.FindGameObjectWithTag("Player").transform;
        button0.onClick.AddListener(() => OnDigitButtonClicked("0"));
        button1.onClick.AddListener(() => OnDigitButtonClicked("1"));
        button2.onClick.AddListener(() => OnDigitButtonClicked("2"));
        button3.onClick.AddListener(() => OnDigitButtonClicked("3"));
        button4.onClick.AddListener(() => OnDigitButtonClicked("4"));
        button5.onClick.AddListener(() => OnDigitButtonClicked("5"));
        button6.onClick.AddListener(() => OnDigitButtonClicked("6"));
        button7.onClick.AddListener(() => OnDigitButtonClicked("7"));
        button8.onClick.AddListener(() => OnDigitButtonClicked("8"));
        button9.onClick.AddListener(() => OnDigitButtonClicked("9"));

        goButton.onClick.AddListener(OnGoButtonClicked);
        noButton.onClick.AddListener(OnNoButtonClick);
        lockPanel.SetActive(false);
        audioSource = playerTransform.gameObject.GetComponent<AudioSource>();
    }
    private void Update()
    {
        if(Vector3.Distance(playerTransform.position, lockGameObject.transform.position)
             > activationDistance)
        {
            lockPanel.SetActive(false);
            Cursor.lockState = CursorLockMode.Locked;
        }
        if (Input.GetKeyDown(KeyCode.E))
        {
            OnActiveLockButtonClicked();
        }
    }
    private void OnActiveLockButtonClicked()
    {
        if (Vector3.Distance(playerTransform.position, lockGameObject.transform.position)
             <= activationDistance)
        {
            lockPanel.SetActive(true);
            Cursor.lockState = CursorLockMode.None;
        }
    }

    private void OnDigitButtonClicked(string digit)
    {
        if(enteredPassword.Length < 4 && guesCount < maxGuesses)
        {
            enteredPassword += digit;
            PlaySound(buttonPressSound);
        }
    }
    private void OnGoButtonClicked()
    {
        if(guesCount < maxGuesses)
        {
            if(enteredPassword == correctPassword)
            {
                doorUnlocked = true;
                lockPanel.gameObject.SetActive(false);
                pointLight.color = Color.green;
                PlaySound(doorUnlockSound);
            }
            else
            {
                guesCount++;
                PlaySound(incorrectPasswordSound);
            }
            enteredPassword = "";
        }
        if(guesCount >= maxGuesses)
        {
            SetButtonInteractable(false);
        }
    }
    private void SetButtonInteractable(bool interactable)
    {
        button0.interactable = interactable;
        button1.interactable = interactable;
        button2.interactable = interactable;
        button3.interactable = interactable;
        button4.interactable = interactable;
        button5.interactable = interactable;
        button6.interactable = interactable;
        button7.interactable = interactable;
        button8.interactable = interactable;
        button9.interactable = interactable;
        goButton.interactable = interactable;
        noButton.interactable = interactable;
    }
    private void OnNoButtonClick()
    {
        enteredPassword = "";
    }
    private void PlaySound(AudioClip clip)
    {
        if(clip != null) audioSource.PlayOneShot(clip);
    }
}
