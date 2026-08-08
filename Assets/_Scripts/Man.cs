using System.Runtime.CompilerServices;
using UnityEngine;

public class Man : MonoBehaviour
{
    [SerializeField] private Rigidbody[] rigidbodies;
    [SerializeField] private Rigidbody mainRigidbody;
    [SerializeField] private float flyForce = 1000f;

    private void OnTriggerEnter(Collider other)
    {
        
        if(other.gameObject.CompareTag("Player"))
        {
            SetRigidbodyKinematics(false);
            SendFlying((transform.position - other.gameObject.transform.position).normalized);
        }
    }

    private void SetRigidbodyKinematics(bool state)
    {
        foreach (Rigidbody rb in rigidbodies)
        {
            rb.isKinematic = state;
        }
    }

    private void SendFlying(Vector3 direction)
    {
        mainRigidbody.AddForce(direction*flyForce+transform.up*2f);
    }
}
