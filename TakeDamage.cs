using UnityEngine;

public class TakeDamage : MonoBehaviour
{


    public GameManager gameManager;
    public void OnTriggerEnter(Collider other)
    {
        if(other.tag == "Player") 
        {

            gameManager.LoseLife();

        }
    }
}
