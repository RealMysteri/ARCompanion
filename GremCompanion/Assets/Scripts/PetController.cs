using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;
 
/// <summary>

[RequireComponent(typeof(PetStats))]
public class PetController : MonoBehaviour
{

    public Animator animator;
    public GremPopUp popup;
 

    public float startFollowDistance = 1.5f;
    public float stopDistance = 0.7f;
    public float moveSpeed = 0.4f;
    public float turnSpeed = 360f;
    public bool snapToPlanes = true;
 
    public float eatDuration = 2f;
    public float playDuration = 1.5f;
 
    PetStats stats;
    Transform player;
    ARRaycastManager raycastManager;
    bool isFollowing;
    bool isBusy; 
    static readonly List<ARRaycastHit> hits = new List<ARRaycastHit>();
 
    static readonly int IsMovingHash = Animator.StringToHash("IsMoving");
    static readonly int MoodHash = Animator.StringToHash("Mood");
    static readonly int EatHash = Animator.StringToHash("Eat");
    static readonly int PlayHash = Animator.StringToHash("Play");
 
    void Awake()
    {
        stats = GetComponent<PetStats>();
        if (animator == null)
        {
            animator = GetComponentInChildren<Animator>();
        } 
        if (popup == null)
        {
            popup = GetComponentInChildren<GremPopUp>(true);
        } 
    }
 
    void Start()
    {
        player = Camera.main.transform;
        raycastManager = FindFirstObjectByType<ARRaycastManager>();
    }
 
    void Update()
    {
        animator.SetInteger(MoodHash, (int)stats.Mood);
 
        if (isBusy)
        {
            animator.SetBool(IsMovingHash, false);
            return;
        }
 
        Vector3 toPlayer = player.position - transform.position;
        toPlayer.y = 0f;
        float distance = toPlayer.magnitude;
 
        if (!isFollowing && distance > startFollowDistance)
        {
            //if too far away from player popupui closes
            isFollowing = true;
            if (popup != null)
            {
                popup.Close();
            } 
        }
        else if (isFollowing && distance < stopDistance)
        {
            isFollowing = false;
        }
 
        if (isFollowing)
        {
            //move to player/user
            Quaternion look = Quaternion.LookRotation(toPlayer.normalized, Vector3.up);
            transform.rotation = Quaternion.RotateTowards(transform.rotation, look, turnSpeed * Time.deltaTime);
            transform.position += transform.forward * moveSpeed * Time.deltaTime;
            if (snapToPlanes)
            {
                SnapToGround();
            } 
        }
        FacePlayer();
        animator.SetBool(IsMovingHash, isFollowing);
    }
 
    void SnapToGround()
    {
        //find highest y point and snap to that area
        if (raycastManager == null)
        {
            return;
        } 
        var ray = new Ray(transform.position + Vector3.up * 0.5f, Vector3.down);
        if (raycastManager.Raycast(ray, hits, TrackableType.PlaneWithinPolygon))
        {
            Vector3 p = transform.position;
            p.y = hits[0].pose.position.y;
            transform.position = p;
        }

    }
 

    public void Feed()
    {
        if (isBusy)
        {
           return; 
        } 
        stats.Feed();
        StartCoroutine(DoAction(EatHash, eatDuration));
    }
 
    public void Play()
    {
        if (isBusy)
        {
           return; 
        } 
        stats.Play();
        StartCoroutine(DoAction(PlayHash, playDuration));
    }
 
    IEnumerator DoAction(int trigger, float duration)
    {
        //Action to be done eat or play
        isBusy = true;
        isFollowing = false;
        FacePlayer();
        animator.SetTrigger(trigger);
        yield return new WaitForSeconds(duration);
        isBusy = false;
    }
 
    void FacePlayer()
    {
        //litterally face the player
        Vector3 d = player.position - transform.position;
        d.y = 0f;
        if (d.sqrMagnitude > 0.0001f)
        {
            transform.rotation = Quaternion.LookRotation(d.normalized, Vector3.up);
        } 
    }
}
 
