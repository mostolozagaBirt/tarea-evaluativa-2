using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
using System.Linq;
using Unity.VisualScripting;

public class MainMenuEvents : MonoBehaviour
{
    private UIDocument _document;
    private List<Button> _buttonList;

    public AudioClip _bttnSfx;
    public GameObject _credits;
    private UIDocument _creditsUI;
    public GameObject _accesibility;
    private UIDocument _accesibilityUI;

    private AudioSource _audioSource;

    private void Awake()
    {
        _creditsUI=_credits.GetComponent<UIDocument>();
        _accesibilityUI=_accesibility.GetComponent<UIDocument>();
        _creditsUI.rootVisualElement.style.display = DisplayStyle.None;
        _accesibilityUI.rootVisualElement.style.display= DisplayStyle.None;
        _document = GetComponent<UIDocument>();
        _audioSource = GetComponent<AudioSource>();

        var newGameButton = _document.rootVisualElement.Q<Button>("bttn-nueva-partida");
        newGameButton.RegisterCallback<ClickEvent>(OnNuevaPartidaClicked);

        var creditsButton = _document.rootVisualElement.Q<Button>("bttn-creditos");
        creditsButton.RegisterCallback<ClickEvent>(OnCreditsClicked);

        var accesibilityButton = _document.rootVisualElement.Q<Button>("bttn-accesibilidad");
        accesibilityButton.RegisterCallback<ClickEvent>(OnAccesibilityClicked);

        var exitButton = _document.rootVisualElement.Q<Button>("bttn-salir");
        exitButton.RegisterCallback<ClickEvent>(OnExitClicked);

        _buttonList = _document.rootVisualElement.Query<Button>().ToList();
        foreach (var btn in _buttonList)
        {
            btn.RegisterCallback<ClickEvent>(PlaySFX);
        }
    }

    private void PlaySFX(ClickEvent e)
    {
        if (_bttnSfx == null || _audioSource == null)
            return;

        _audioSource.PlayOneShot(_bttnSfx);
    }

    private void OnNuevaPartidaClicked(ClickEvent e)
    {
        _document.rootVisualElement.style.display = DisplayStyle.None;
        Debug.Log("Se ha pulsado Nueva Partida");
    }

    private void OnAccesibilityClicked(ClickEvent e)
    {
        _accesibilityUI.rootVisualElement.style.display = DisplayStyle.Flex;
        Debug.Log("Se ha pulsado Accesibilidad");
    }

    private void OnCreditsClicked(ClickEvent e)
    {
        _document.rootVisualElement.style.display = DisplayStyle.None;
        _creditsUI.rootVisualElement.style.display = DisplayStyle.Flex;
        Debug.Log("Se ha pulsado Creditos");
    }

    private void OnExitClicked(ClickEvent e)
    {
        Application.Quit();
    }
}
