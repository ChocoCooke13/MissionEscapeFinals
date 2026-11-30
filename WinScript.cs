using UnityEngine;

public class WinScript : MonoBehaviour
{
    public GameManager gameManager;
    public void OnTriggerEnter(Collider other)
    {
        if(other.tag == "Player") 
        {

            gameManager.WinGame();

        }
    }
}

