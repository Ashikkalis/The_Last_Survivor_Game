using UnityEngine;
using UnityEngine.UI;

public class PlayerHealthUI : MonoBehaviour
{
    public PlayerMovement player;
    public Image healthBarFill;

    void Update()
    {
        if (player != null && healthBarFill != null)
        {
            float fillAmount = (float)player.currentHealth / 100f;
            healthBarFill.fillAmount = fillAmount;
        }
    }
}
