using UnityEngine;
using UnityEngine.UI;

public class LivesUI : MonoBehaviour
{
    [Header("Assign Life Icon Images in Order")]
    [SerializeField] private Image[] lifeIcons;

    // Link this method to PacManHealth -> OnLivesChanged in the Inspector
    public void UpdateLivesDisplay(int currentLives)
    {
        for (int i = 0; i < lifeIcons.Length; i++)
        {
            lifeIcons[i].enabled = i < currentLives;
        }
    }
}
