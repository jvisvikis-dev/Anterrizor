using UnityEngine;

public class LegAnimation : MonoBehaviour
{
    [SerializeField] private Transform[] legSources;
    [SerializeField] private Transform[] legTargets;
    private Vector3[] targetPositions;
    private Vector3[] sourceLookDirections;

    private void Awake()
    {
        targetPositions = new Vector3[legTargets.Length];
        for(int i = 0; i<legTargets.Length; i++)
        {
            targetPositions[i] = legTargets[i].position;
        }
    }

    private void Update()
    {
        for (int i = 0; i < legTargets.Length; i++)
        {
            legTargets[i].position = targetPositions[i];
        }
        for
    }


}
