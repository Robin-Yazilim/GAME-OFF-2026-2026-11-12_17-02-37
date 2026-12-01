using UnityEngine;

public class CharacterAnimController : MonoBehaviour
{
    private Animator anim;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        anim = GetComponent<Animator>();
    }

    public void IsWalking(bool Walking)
    {
        anim.SetBool("Walk", Walking);
    }
    public void WalkingForward(bool Walking)
    {
        anim.SetBool("WalkingForward", Walking);
    }
    public void WalkingBackward(bool Walking)
    {
        anim.SetBool("WalkingBackward", Walking);
    }

    public void IsIdle(int idle, bool Idle) //1 for ılde1 ve 2 for ilde2
    {
        if (idle == 1)
        {
            anim.SetBool("Idle1", Idle);
        }
        else if (idle == 2)
        {
            anim.SetBool("Idle2", true);
        }
        else
        {
            anim.SetBool("Idle1", true);
        }
    }

    public void TriggerPlanting()
    {
        anim.SetTrigger("Plant");
    }
    // Update is called once per frame
    void Update()
    {

    }
}
