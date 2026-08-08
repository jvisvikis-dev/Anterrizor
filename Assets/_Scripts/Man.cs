using System.Collections;
using System.Runtime.CompilerServices;
using UnityEngine;

public class Man : MonoBehaviour
{
    [SerializeField] private Rigidbody[] rigidbodies;
    [SerializeField] private Rigidbody mainRigidbody;
    [SerializeField] private AudioClip[] rageVoiceLines;
    [SerializeField] private string gamerTag;
    [SerializeField] private float flyForce = 1000f;
    private bool isRaging = false;

    private void OnTriggerEnter(Collider other)
    {
        
        if(other.gameObject.CompareTag("Player"))
        {
            SetRigidbodyKinematics(false);
            SendFlying((transform.position - other.gameObject.transform.position).normalized);
            Rage();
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

    private void Rage()
    {
        if (!isRaging && rageVoiceLines.Length > 0)
        {
            isRaging = true;
            int idx = Random.Range(0, rageVoiceLines.Length);
            AudioManager.Instance.Play2DSound(rageVoiceLines[idx]);
            UIManager.Instance.InstantiateVoiceChatUI(gamerTag, rageVoiceLines[idx].length);
            StartCoroutine(StopRagingAfter(rageVoiceLines[idx].length));
        }
    }

    private IEnumerator StopRagingAfter(float time)
    {
        yield return new WaitForSeconds(time);
        isRaging = false;
    }
}
