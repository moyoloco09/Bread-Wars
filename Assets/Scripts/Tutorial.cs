using UnityEngine;
using TMPro;

public class Tutorial : MonoBehaviour
{
    public TextMeshProUGUI textComponent;
    public void DisplayMovementTutorial()
    {
        textComponent.text = "Press WASD keys to move around.";
    }
}
