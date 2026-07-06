using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GameManeger : MonoBehaviour
{
    public Image imageLose; // lose screen
    public TextMeshProUGUI totalScore; // total score
    public Menu menu; // menu script
    public void Lose()
    {
        Debug.Log("Kaybetme ekranı gösterildi");
        imageLose.gameObject.SetActive(true); // activate the lose screen
        totalScore.text = $"Score: {menu.player.score}"; // show total score
    }
}
