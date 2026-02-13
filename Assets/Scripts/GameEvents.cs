using UnityEngine;
using UnityEngine.UIElements;

public class GameEvents : MonoBehaviour
{
    public GameObject mainMenu;
    private UIDocument mainMenuUI;

    private void Awake()
    {
        mainMenuUI = mainMenu.GetComponent<UIDocument>();
    }

    private void Update()
    {
        // Detecta cuando se presiona la tecla Espacio
        if (Input.GetKeyDown(KeyCode.Space))
        {
            mainMenuUI.rootVisualElement.style.display = DisplayStyle.Flex;
            Debug.Log("Se ha vuelto a mostrar el menú principal");
        }
    }
}
