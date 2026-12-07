using UnityEngine;

public class MonsterController : MonoBehaviour
{
    private Animator anim;

    void Start()
    {
        anim = GetComponent<Animator>();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            anim.SetTrigger("Attack");
        }

        if (Input.GetKeyDown(KeyCode.E))
        {
            anim.SetBool("IsSpinning", true);
        }

        if (Input.GetKeyUp(KeyCode.E))
        {
            anim.SetBool("IsSpinning", false);
        }
    }

    public void OnAttackEvent()
    {
        Debug.Log("Сработал Animation Event: Монстр нанес удар!");
    }
}
