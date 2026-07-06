using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Menu : MonoBehaviour
{
    // script references
    public Player player;
    public GameManeger gm;

    // UI elements
    public Slider sliderHealth, sliderEnergy;
    public Button buttonHome, buttonPark, buttonMarket;
    public TextMeshProUGUI scoreText;
    public GameObject warning;

    // variables
    public bool homeB, parkB, marketB, runReady;
    public float time;

    void Start()
    {
        if (player == null)
            player = GameObject.FindFirstObjectByType<Player>();

        homeB = parkB = marketB = false; // buttons are false at start
        runReady = true;
    }

    public void clickHome() // when the home button is clicked
    {
        // set homeB true and others false
        homeB = true; 
        parkB = marketB = false;
    }

    public void clickPark()
    {
        parkB = true;
        homeB = marketB = false;
    }

    public void clickMarket()
    {
        marketB = true;
        homeB = parkB = false;
    }

    public void clickRun()
    {
        Debug.Log("Toggle");
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Alpha1))
        {
            buttonHome.onClick.Invoke();
        }

        if (Input.GetKeyDown(KeyCode.Alpha2))
        {
            buttonPark.onClick.Invoke();
        }

        if (Input.GetKeyDown(KeyCode.Alpha3))
        {
            buttonMarket.onClick.Invoke();
        }

        // if one of the buttons is set to target, the player moves to that target
        if (homeB)
            player.go(player.homeP);

        if (parkB)
            player.go(player.parkP);

        if (marketB)
            player.go(player.marketP);

        // if Space is pressed and energy > 1 and ready to run
        if (Input.GetKey(KeyCode.Space) && sliderEnergy.value > 1 && runReady && player.agent.speed != 0) 
        {
            player.agent.speed = 3; // increase speed
            player.animator.SetBool("run", true); // run
            sliderEnergy.value -= 10f * Time.deltaTime; // decrease energy
            time = 0f; // reset time

            if (sliderEnergy.value == 1) // if energy equals 1
                runReady = false; // not ready to run
        }

        else // if Space is not pressed or energy <= 1 or not ready to run
        {
            player.agent.speed = 1; // decrease speed
            player.animator.SetBool("run", false); // walk
            sliderEnergy.value += 3f * Time.deltaTime; // increase energy

            time += Time.deltaTime; // accumulate time
            if(time >= 3f) // if time >= 3
            {
                runReady = true; // become ready to run
            }
        }


        if (!runReady && time <= 2f) // if not ready to run and time <= 2
            warning.SetActive(true); // show warning

        else // if ready to run or time > 2
            warning.SetActive(false); // hide warning

        scoreText.text = $"Score: {player.score}";

        if (sliderHealth.value <= 2) // if health is less than or equal to 2
        {
            Debug.Log("Karakter öldü");
            gm.Lose(); // show lose screen
        }
            
    }
}
