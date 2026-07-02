using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

public class MultipleTrackingImageManager : MonoBehaviour
{
    public List<GameObject> prefabToSpawn = new List<GameObject>();
    public List<GameObject> spawnedPrefabs = new List<GameObject>();
    private ARTrackedImageManager _trackedImageManager;

    private Dictionary<string, GameObject> _arObjects;

    void Start()
    {
        _trackedImageManager = GetComponent<ARTrackedImageManager>();
        if (_trackedImageManager == null) return;
        _arObjects = new Dictionary<string, GameObject>();
        _trackedImageManager.trackablesChanged.AddListener(OnImagesTrackedChanged);
        SetupSceneElements();
    }

    GameObject arObject;

    private void SetupSceneElements()
    {
        foreach (var prefab in prefabToSpawn)
        {
            arObject = Instantiate(prefab, Vector3.zero, Quaternion.identity);
            arObject.name = prefab.name;
            arObject.gameObject.SetActive(false);
            prefabPos = arObject.transform.position;
            _arObjects.Add(arObject.name, arObject);

            spawnedPrefabs.Add(arObject);
        }
    }

    private Vector3 prefabPos;

    private void OnImagesTrackedChanged(ARTrackablesChangedEventArgs<ARTrackedImage> eventArgs)
    {
        foreach (var trackedImage in eventArgs.added)
        {
            UpdateTrackedImages(trackedImage);
        }
        foreach (var trackedImage in eventArgs.updated)
        {
            UpdateTrackedImages(trackedImage);
        }
        foreach (var trackedImage in eventArgs.removed)
        {
            UpdateTrackedImages(trackedImage.Value);
        }
    }

    private void UpdateTrackedImages(ARTrackedImage trackedImage)
    {
        if (trackedImage == null) return;
        if (trackedImage.trackingState is TrackingState.Limited or TrackingState.None)
        {
            _arObjects[trackedImage.referenceImage.name].SetActive(false);
            return;
        }

        trackedImage.gameObject.SetActive(false);
        _arObjects[trackedImage.referenceImage.name].SetActive(true);
        _arObjects[trackedImage.referenceImage.name].transform.position = trackedImage.transform.position;
        _arObjects[trackedImage.referenceImage.name].transform.rotation = trackedImage.transform.rotation;
    }

    void OnDestroy()
    {
        _trackedImageManager.trackablesChanged.RemoveListener(OnImagesTrackedChanged);
    }
}