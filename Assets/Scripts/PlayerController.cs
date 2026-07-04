using UnityEngine;

public class PlayerController : MonoBehaviour
{
    // Variables
    [SerializeField] public float maxHP;
    [SerializeField] public float currentHP;
    [SerializeField] public int collactableAmount;
    [SerializeField] public int winAmount;
    [SerializeField] Rigidbody2D rb;
    [SerializeField] Animator playerAnim;
    [SerializeField] Vector2 upwards;
    [SerializeField] Vector2 rightwards;
    [SerializeField] Vector2 downwards;
    [SerializeField] Vector2 leftwards;
    [SerializeField] UIManager uIManager;


    // Events
    private void Start()
    {
        if (Time.timeScale < 1)
        {
            Time.timeScale = 1;
        }

    }

    private void Update()
    {
        PlayerMovementLogic();
        TakeDamageOverTime();
        PauseUnpauseGame();
        WinTheGame();
        LoseTheGame();
    }

    private void FixedUpdate()
    {
        PlayerMovementPhysics();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {


        if (collision.gameObject.GetComponent<Collactable>())
        {
            if (collision.gameObject.GetComponent<Collactable>().isRefreshment)
            {
                collision.gameObject.GetComponent<Collactable>().CollectCollactable();
                currentHP += 20;
                if (currentHP > maxHP)
                {
                    currentHP = maxHP;
                }
            }
            else
            {
                collision.gameObject.GetComponent<Collactable>().CollectCollactable();
                collactableAmount++;
                uIManager.UpdateCollactables();
            }

        }
    }

    // Methods
    private void PlayerMovementLogic()
    {
        if (Input.GetKey(KeyCode.A))
        {
            playerAnim.SetBool("walk", true);
            playerAnim.transform.localEulerAngles = new Vector3(0, 0, 90);
        }
        if (Input.GetKey(KeyCode.W))
        {
            playerAnim.SetBool("walk", true);
            playerAnim.transform.localEulerAngles = new Vector3(0, 0, 0);
        }
        if (Input.GetKey(KeyCode.D))
        {
            playerAnim.SetBool("walk", true);
            playerAnim.transform.localEulerAngles = new Vector3(0, 0, -90);
        }
        if (Input.GetKey(KeyCode.S))
        {
            playerAnim.SetBool("walk", true);
            playerAnim.transform.localEulerAngles = new Vector3(0, 0, -180);
        }

        if (Input.GetKeyUp(KeyCode.A))
        {
            playerAnim.SetBool("walk", false);
        }
        if (Input.GetKeyUp(KeyCode.W))
        {
            playerAnim.SetBool("walk", false);
        }
        if (Input.GetKeyUp(KeyCode.D))
        {
            playerAnim.SetBool("walk", false);
        }
        if (Input.GetKeyUp(KeyCode.S))
        {
            playerAnim.SetBool("walk", false);
        }
    }

    private void PlayerMovementPhysics()
    {
        if (Input.GetKey(KeyCode.A))
        {
            rb.AddForce(leftwards);
        }
        if (Input.GetKey(KeyCode.S))
        {
            rb.AddForce(downwards);
        }
        if (Input.GetKey(KeyCode.D))
        {
            rb.AddForce(rightwards);
        }
        if (Input.GetKey(KeyCode.W))
        {
            rb.AddForce(upwards);
        }
    }

    private void TakeDamageOverTime()
    {
        if (currentHP > 0)
        {
            currentHP -= Time.deltaTime * 10;

        }
    }

    void PauseUnpauseGame()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (Time.timeScale == 1)
            {
                Time.timeScale = 0;
                uIManager.pausePanel.SetActive(true);
            }
            else
            {
                Time.timeScale = 1;
                uIManager.pausePanel.SetActive(false);
            }
        }
    }

    public void WinTheGame()
    {
        if (collactableAmount == winAmount)
        {
            Time.timeScale = 0;
            uIManager.winPanel.SetActive(true);
        }
    }

    public void LoseTheGame()
    {
        if (currentHP <= 0)
        {
            Time.timeScale = 0;
            uIManager.losePanel.SetActive(true);
        }
    }

    //Buttton Methods
    public void ResumeGame()
    {
        Time.timeScale = 1;
        uIManager.pausePanel.SetActive(false);
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}