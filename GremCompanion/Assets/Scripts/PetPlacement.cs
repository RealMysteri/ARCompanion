using System.Collections.Generic;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;


public class PetPlacement : MonoBehaviour
{
    public ARRaycastManager raycastManager;
    public ARPlaneManager planeManager;

    public GameObject reticle;
    public GameObject petPrefab;

    public Button confirmButton;
    public GameObject scanHint;
    public bool hidePlanesAfterSpawn = true;

    static readonly List<ARRaycastHit> hits = new List<ARRaycastHit>();
    
    Pose placementPose;
    bool poseIsValid;
    GameObject spawnedPet;

    void Start()
    {
        reticle.SetActive(false);
        confirmButton.onClick.AddListener(SpawnPet);
        confirmButton.interactable = false;
    }

    void Update()
    {
        if (spawnedPet != null)
        {
            return;
        } 

        UpdatePlacementPose();

        //checks if can place reticle
        reticle.SetActive(poseIsValid);
        confirmButton.interactable = poseIsValid;
        if (scanHint != null)
        {
            scanHint.SetActive(!poseIsValid);
        } 

        if (poseIsValid)
        {
            reticle.transform.SetPositionAndRotation(placementPose.position, placementPose.rotation);
        }
            
    }

    void UpdatePlacementPose()
    {
        //reticle spawns based on raycast from palyer to the plane
        poseIsValid = false;
        Vector2 screenCentre = new Vector2(Screen.width * 0.5f, Screen.height * 0.5f);

        if (!raycastManager.Raycast(screenCentre, hits, TrackableType.PlaneWithinPolygon))
        {
            return;
        }
            
        ARPlane plane = planeManager.GetPlane(hits[0].trackableId);
        if (plane == null || plane.alignment != PlaneAlignment.HorizontalUp)
        {
            return;
        }
            

        Vector3 toCamera = Camera.main.transform.position - hits[0].pose.position;
        toCamera.y = 0f;
        Quaternion rot = hits[0].pose.rotation;
        if (toCamera.sqrMagnitude > 0.0001f)
        {
            rot = Quaternion.LookRotation(toCamera.normalized, Vector3.up);
        }

        placementPose = new Pose(hits[0].pose.position, rot);
        poseIsValid = true;
    }

    void SpawnPet()
    {
        //once pet spawned everything else has to disappear (start button , reticle etc)
        if (!poseIsValid || spawnedPet != null)
        {
            return;
        } 

        spawnedPet = Instantiate(petPrefab, placementPose.position, placementPose.rotation);

        reticle.SetActive(false);
        if (scanHint != null)
        {
            scanHint.SetActive(false);
        } 
        confirmButton.interactable = false;
        StartCoroutine(HideConfirmNextFrame());

        if (hidePlanesAfterSpawn)
        {
            foreach (ARPlane p in planeManager.trackables)
            {
                SetPlaneVisible(p, false);
            }
            planeManager.trackablesChanged.AddListener(OnPlanesChanged);
        }
    }

    IEnumerator HideConfirmNextFrame()
    {
        yield return null;
        confirmButton.gameObject.SetActive(false);
    }

    void OnPlanesChanged(ARTrackablesChangedEventArgs<ARPlane> args)
    {
        //makes the ARfeather planes disappear (visually) cause they were annoying to see at times
        foreach (ARPlane p in args.added)
        {
            SetPlaneVisible(p, false);
        } 
        foreach (ARPlane p in args.updated)
        {
            if (p.gameObject.activeSelf)
            {
                SetPlaneVisible(p, false);
            }
        }  
    }

    static void SetPlaneVisible(ARPlane plane, bool visible)
    {
        plane.gameObject.SetActive(visible);
    }

    void OnDestroy()
    {
        if (planeManager != null)
        {
           planeManager.trackablesChanged.RemoveListener(OnPlanesChanged); 
        } 
    }
}
