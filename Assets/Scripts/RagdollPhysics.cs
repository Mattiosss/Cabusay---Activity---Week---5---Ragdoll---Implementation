using UnityEngine;
using System.Collections.Generic;
using System.Collections;
using System.Linq;

public class RagdollPhysics : MonoBehaviour
{
    [SerializeField] private Camera _camera;
    private Rigidbody[] _ragdollrb;
    private Animator _animator;
    private CharacterController _characterController;
  

    private enum IdleState
    { 
        Idle,
        Ragdoll
    }

    private IdleState _currentState = IdleState.Idle;
    void Awake()
    {
        _ragdollrb = GetComponentsInChildren<Rigidbody>();
        _animator = GetComponent<Animator>();   
        _characterController = GetComponent<CharacterController>();

        DisableRagdoll();
    }

    void Update()
    {
        switch (_currentState)
        {
            case IdleState.Idle:
                IdleBehavior();
                break;
            case IdleState.Ragdoll:
                RagdollBehavior();
                break;
        }
    }

    private void DisableRagdoll()
    {
        foreach (var rigidbody in _ragdollrb)
        {
            rigidbody.isKinematic = true;
        }


        _animator.enabled = true;
        _characterController.enabled = true;
    }

    private void EnableRagdoll()
    {
        foreach (var rigidbody in _ragdollrb)
        {
            rigidbody.isKinematic = false;
        }

        _animator.enabled = false;
        _characterController.enabled = false;
    }

    public void TriggerRagdoll(Vector3 force, Vector3 hitPoint)
    {
        EnableRagdoll();

        Rigidbody hitRigidBody = _ragdollrb.OrderBy(rigidbody => Vector3.Distance(rigidbody.position, hitPoint)).First();

        hitRigidBody.AddForceAtPosition(force, hitPoint, ForceMode.Impulse);
        _currentState = IdleState.Ragdoll;
    }

    private void IdleBehavior()
    {
        Vector3 direction = _camera.transform.position - transform.position;
        direction.y = 0;
        direction.Normalize();

        Quaternion toRotation = Quaternion.LookRotation(direction, Vector3.up);
        transform.rotation = Quaternion.RotateTowards(transform.rotation, toRotation, 20 * Time.deltaTime);

     
    }

    private void RagdollBehavior()
    {

    }
    

}
