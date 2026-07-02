using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class TrackingStageManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private MultipleTrackingImageManager multipleTrackingImageManager;
    [SerializeField] private NumberInputManager numberInputManager;

    [Header("Sprites")]
    [SerializeField] private List<Sprite> sprites = new();

    private bool firstDone;
    private bool secondDone;

    private void Update()
    {
        CheckPrefabActiveState();
        ResetCrumbledPaperText();
    }

    private void CheckPrefabActiveState()
    {
        if (multipleTrackingImageManager == null)
            return;

        var prefabs = multipleTrackingImageManager.spawnedPrefabs;

        if (prefabs == null || prefabs.Count < 3)
            return;

        GameObject firstPrefab = prefabs[0];
        GameObject secondPrefab = prefabs[1];
        GameObject thirdPrefab = prefabs[2];

        // Stage 1
        if (!firstDone && firstPrefab != null && firstPrefab.activeSelf)
        {
            firstDone = true;

            Image image = GetImageComponent(1);

            if (image != null && sprites.Count > 0)
            {
                image.sprite = sprites[0];
            }
        }

        // Stage 2
        if (secondPrefab != null && secondPrefab.activeSelf)
        {

            UniversalFader fader =
                secondPrefab.GetComponentInChildren<UniversalFader>();

            if (!secondDone && fader != null && GetImageComponent(1).sprite == sprites[0])
            {
                fader.FadeIn(3f);
                secondDone = true;
            }

            if (thirdPrefab != null && thirdPrefab.transform.childCount > 1)
            {
                if (GetImageComponent(1).sprite == sprites[0])
                {
                    Image image = GetImageComponent(2);

                    if (image != null)
                    {
                        image.enabled = false;
                    }
                    numberInputManager.enabled = true;
                    thirdPrefab.transform.GetChild(1).gameObject.SetActive(true);
                }
            }
        }
    }

    private Image GetImageComponent(int index)
    {
        var prefabs = multipleTrackingImageManager.spawnedPrefabs;

        if (prefabs == null || index < 0 || index >= prefabs.Count)
            return null;

        if (prefabs[index] == null)
            return null;

        return prefabs[index].GetComponentInChildren<Image>();
    }

    private void ResetCrumbledPaperText()
    {
        SetSecondPrefabState();

        UniversalFader fader =
                multipleTrackingImageManager.spawnedPrefabs[1].GetComponentInChildren<UniversalFader>();

        if (multipleTrackingImageManager.spawnedPrefabs[1].activeSelf && checkSecondPrefabState && GetImageComponent(1).sprite == sprites[0])
        {
            fader.FadeIn(3f);
            checkSecondPrefabState = false;
        }
    }

    private bool checkSecondPrefabState;
    private bool onceCheck;
    private void SetSecondPrefabState()
    {
        if (multipleTrackingImageManager.spawnedPrefabs[1].activeSelf && onceCheck)
        {
            checkSecondPrefabState = true;
            onceCheck = false;
        }
        if (multipleTrackingImageManager.spawnedPrefabs[1].activeSelf == false)
        {
            onceCheck = true;
        }
    }
}