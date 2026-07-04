using UnityEngine;
using TMPro;

public class UIManager : MonoBehaviour
{
    [SerializeField] Transform healthBar;
    [SerializeField] PlayerController player;
    [SerializeField] TextMeshProUGUI collactableAmountText;
    [SerializeField] public GameObject pausePanel;
    [SerializeField] public GameObject winPanel;
    [SerializeField] public GameObject losePanel;


    private void Update()
    {
        UpdateHealthBarInfo();
    }

    private void UpdateHealthBarInfo()
    {
        float percent = player.currentHP / player.maxHP;
        healthBar.localScale = new Vector3(percent, 1, 1);
    }

    public void UpdateCollactables()
    {
        collactableAmountText.text = player.collactableAmount.ToString();
    }
}
