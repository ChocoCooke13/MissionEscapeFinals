using UnityEngine;

public class ButtonActivate : MonoBehaviour

{
    public GameManager gameManager;
    public void OnTriggerEnter(Collider other)
    {
        
        if(other.tag == "Player")
        {

            gameManager.AddButton();

        }
    }
}

