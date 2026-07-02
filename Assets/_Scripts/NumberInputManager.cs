using TMPro;
using UnityEngine;

public class NumberInputManager : MonoBehaviour
{
    public MultipleTrackingImageManager multipleTrackingImageManager;

    [HideInInspector] public GameObject targetObject;
    public TMP_Text textToShow;

    public string correctPassword = "1340";

    private TouchScreenKeyboard keyboard;
    private bool keyboardOpened;

    private bool keyboardDone;
    private string userInput;

    void Update()
    {
        if (targetObject == null &&
            multipleTrackingImageManager.spawnedPrefabs.Count > 2)
        {
            targetObject = multipleTrackingImageManager.spawnedPrefabs[2];
        }

        if (targetObject == null)
            return;

        if (targetObject.activeInHierarchy && !keyboardOpened)
        {
            if (keyboardDone == false)
            {
                keyboardOpened = true;
            }

            userInput = "";

            textToShow.gameObject.SetActive(true);
            textToShow.text = "";
            textToShow.color = Color.white;

            if (keyboardDone == false)
            {
                keyboard = TouchScreenKeyboard.Open(
                "",
                TouchScreenKeyboardType.NumberPad
            );
            }
        }

        if (!targetObject.activeInHierarchy && keyboardOpened)
        {
            keyboardOpened = false;

            keyboard = null;

            userInput = "";

            textToShow.text = "";
            textToShow.gameObject.SetActive(false);
        }

        if (keyboard == null)
            return;

        if (keyboard.text.Length > 4)
            keyboard.text = keyboard.text.Substring(0, 4);

        userInput = keyboard.text;
        textToShow.text = userInput;

        if (keyboard.status == TouchScreenKeyboard.Status.Done)
        {
            string cleanInput = userInput.Trim();

            if (cleanInput == correctPassword)
            {
                textToShow.color = Color.green;

                Animator anim = targetObject.GetComponentInChildren<Animator>(true);
                anim.SetTrigger("Open");

                keyboard = null;
                keyboardOpened = false;
                keyboardDone = true;

                Debug.Log("Correct Password");
            }
            else
            {
                textToShow.color = Color.red;
                Debug.Log("Wrong Password");
            }

            keyboard = null;
            keyboardOpened = false;
        }

        if (keyboard.status == TouchScreenKeyboard.Status.Canceled)
        {
            keyboard = null;
            keyboardOpened = false;

            textToShow.text = "";
        }
    }
}