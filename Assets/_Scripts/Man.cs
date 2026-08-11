using System.Collections;
using System.IO;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.AI;

public class Man : MonoBehaviour
{
    [SerializeField] private NavMeshAgent agent;
    [SerializeField] private Transform[] npcDestinations;
    [SerializeField] private Animator animator;
    [SerializeField] private Rigidbody[] rigidbodies;
    [SerializeField] private AudioClip[] rageVoiceLines;
    [SerializeField] private string[] rageChatLines;
    [SerializeField] private string gamerTag;
    [SerializeField] private float flyForce = 1000f;
    [SerializeField] private bool isRed = false; 
    private bool isRaging = false;
    private bool isFlying = false;
    private int destIdx = 0;
    private float origSpeed;
    public enum State { Running,Shooting,Ragdoll}
    public State state = State.Running;
    private void Start()
    {
        agent.SetDestination(npcDestinations[0].position);
        SetRigidbodyKinematics(true);
        origSpeed = agent.speed;
    }
    private void Update()
    {
        switch (state) {
            case State.Running:
            {
                agent.speed = origSpeed;
                Vector3 currentPos = transform.position;
                currentPos.y -= agent.baseOffset;
                    
                if (Vector3.Distance(currentPos, agent.destination) <= .1f)
                {
                        agent.SetDestination(npcDestinations[++destIdx%npcDestinations.Length].position);
                }
                break;
            }
            case State.Ragdoll:
            {
                agent.speed = 0f;
                break;
            }
            
        
        }
    }
    
    private void OnTriggerEnter(Collider other)
    {
        
        if(other.gameObject.CompareTag("Player") && !isFlying)
        {
            isFlying = true;
            //SetAgentStatus(false);
            SendFlying((transform.position - other.gameObject.transform.position).normalized);
            animator.SetBool("Ragdoll", true);
            //StartCoroutine(DelayRagdoll(1f));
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

    private void SetAgentStatus(bool state)
    {
        agent.enabled = state;
    }

    private void SendFlying(Vector3 direction)
    {
        Debug.Log("Send Flying");
        rigidbodies[0].isKinematic = false;
        rigidbodies[0].AddForce(flyForce*direction + transform.up*2f);
    }

    private void Rage()
    {
        state = State.Ragdoll;
        if (!isRaging && rageVoiceLines.Length > 0)
        {
            isRaging = true;
            int idx = Random.Range(0, rageVoiceLines.Length);
            AudioManager.Instance.Play2DSound(rageVoiceLines[idx]);
            UIManager.Instance.InstantiateVoiceChatUI(gamerTag, rageVoiceLines[idx].length, isRed);
            StartCoroutine(StopRagingAfter(rageVoiceLines[idx].length));
            return;
        }
        else if(!isRaging && rageChatLines.Length > 0)
        {
            isRaging = true;
            int idx = Random.Range(0, rageChatLines.Length);
            UIManager.Instance.InstantiateTextChatUI(gamerTag, rageChatLines[idx], isRed);
            StartCoroutine(StopRagingAfter(5f));
            return;
        }
    }

    private IEnumerator DelayRagdoll(float time)
    {
        yield return new WaitForSeconds(time);
        SetRigidbodyKinematics(false);
    }

    private IEnumerator StopRagingAfter(float time)
    {
        yield return new WaitForSeconds(time);
        isRaging = false;
        isFlying = false;
        SetRigidbodyKinematics(true);
        SetAgentStatus(true);
        state = State.Running;
        animator.SetBool("Ragdoll", false);
    }
}
