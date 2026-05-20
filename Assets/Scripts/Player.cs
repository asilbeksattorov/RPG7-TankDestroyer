using PrimeTween;
using UnityEngine;

public class Player : MonoBehaviour
{
    [Header("Animation")]
    [SerializeField] private Animator animator;
    
    private readonly int _isAimingHash = Animator.StringToHash("Is Aiming");
    
    [SerializeField] private Camera playerCamera;
    
    private void Update()
    {
        if (Input.GetMouseButtonDown(1))
        {
            Tween.CameraFieldOfView(playerCamera, 40, 0.33f);
        }
        if (Input.GetMouseButtonUp(1))
        {
            Tween.CameraFieldOfView(playerCamera, 60, 0.33f);
        }
        
        animator.SetBool(_isAimingHash, Input.GetMouseButton(1));
    }
}
