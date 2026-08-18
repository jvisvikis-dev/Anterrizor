using UnityEngine;

public class Ragdoll : MonoBehaviour
{
    [SerializeField] private Transform centerPosition;
    [SerializeField] private Rigidbody spine;
    [SerializeField] private float force = 100f;

    // Update is called once per frame
    void Update()
    {
        Vector3 direction = centerPosition.position - spine.position;
        spine.AddForce(direction * force);
    }
}
