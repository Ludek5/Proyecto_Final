using UnityEngine;

public class Button2Players : MonoBehaviour
{
    public Door door;

    private int playersOnButton = 0;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            playersOnButton++;
            CheckDoor();
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            playersOnButton--;
        }
    }

    void CheckDoor()
    {
        if (playersOnButton >= 2)
        {
            door.OpenDoor();
        }
    }
}