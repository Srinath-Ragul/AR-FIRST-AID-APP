using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;
using System.Collections.Generic;

public class TapToPlace : MonoBehaviour
{
    public GameObject prefab; // set by AidSelector
    private GameObject spawnedObject;
    private ARRaycastManager raycastManager;
    private List<ARRaycastHit> hits = new List<ARRaycastHit>();

    void Awake()
    {
        raycastManager = GetComponent<ARRaycastManager>();
    }

    void Update()
    {
        if (prefab == null) return; // ❗ nothing selected yet

        if (Input.touchCount == 0) return;

        Touch touch = Input.GetTouch(0);

        if (touch.phase == TouchPhase.Began)
        {
            if (raycastManager.Raycast(touch.position, hits, TrackableType.PlaneWithinPolygon))
            {
                Pose pose = hits[0].pose;

                if (spawnedObject == null)
                {
                    spawnedObject = Instantiate(prefab, pose.position, pose.rotation);
                }
                else
                {
                    spawnedObject.transform.position = pose.position;
                }
            }
        }
    }

    // 👇 called from button
    public void SetPrefab(GameObject newPrefab)
    {
        prefab = newPrefab;
    }
}