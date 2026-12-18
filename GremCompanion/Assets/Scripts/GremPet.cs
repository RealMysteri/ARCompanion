using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
 

public class GremPet : MonoBehaviour
{
    public LayerMask petLayer;
    public float maxDistance = 20f;
 
    void Update()
    {
        //Allows to test on both unity client and phone
        Pointer pointer = Pointer.current; 

        if (pointer == null || !pointer.press.wasPressedThisFrame)
        {
            return;
        }

        if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
        {
            return;
        }
 
        // checks clicks on the pet through layer raycast
        Ray ray = Camera.main.ScreenPointToRay(pointer.position.ReadValue());
        if (Physics.Raycast(ray, out RaycastHit hit, maxDistance, petLayer))
        {
            GremPopUp popup = hit.collider.transform.root.GetComponentInChildren<GremPopUp>(true);
            if (popup != null) popup.Toggle();
        }
    }
}
 
