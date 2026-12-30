using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UIElements;


public class Player : MonoBehaviour
{
    public GameDirector gameDirector;

    public Transform spawnPoint;

    public InputSystem_Actions input;

    public PausedMenu pausedMenu;

    private void Start()
    {
        input = new InputSystem_Actions();
        input.Enable();

        input.Player.Esc.performed += ctx => Pause();
    }

    void Pause()
    {
        Debug.Log("Pause");
        pausedMenu.root.style.display = DisplayStyle.Flex;
        Time.timeScale = 0f;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("coin"))
        {
            other.gameObject.SetActive(false);
        }

        if (other.CompareTag("chest"))
        {
            other.gameObject.SetActive(false);
        }

        if (other.CompareTag("Sphere"))
        {
            gameDirector.restartGame();
        }
    }
}
