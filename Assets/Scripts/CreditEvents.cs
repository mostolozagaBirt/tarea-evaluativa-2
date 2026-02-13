using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
using System.Linq;

public class CreditEvents : MonoBehaviour
{
    private UIDocument _document;
    private List<Button> _buttonList;

    public GameObject _mainMenu;
    private UIDocument _mainMenuUI;
    public AudioClip _bttnSfx;
    private AudioSource _audioSource;

    private void Awake()
    {
        _mainMenuUI= _mainMenu.GetComponent<UIDocument>();
        _document = GetComponent<UIDocument>();
        _audioSource = GetComponent<AudioSource>();

        var returnButton = _document.rootVisualElement.Q<Button>("returnButton");

        returnButton.RegisterCallback<ClickEvent>(OnReturnClicked);
    }

    private void OnReturnClicked(ClickEvent e)
    {
        _audioSource.PlayOneShot(_bttnSfx);
        _mainMenuUI.rootVisualElement.style.display = DisplayStyle.Flex;
        _document.rootVisualElement.style.display = DisplayStyle.None; 
        Debug.Log("Se ha pulsado volver");
    }
}
