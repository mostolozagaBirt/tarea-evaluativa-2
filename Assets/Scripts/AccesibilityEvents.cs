using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
using System.Linq;
using Unity.VisualScripting;
using System;

public class AccesibilityEvents : MonoBehaviour
{
    private UIDocument _document;
    private List<Button> _buttonList;

    public AudioClip _bttnSfx;
    public GameObject _credits;
    private UIDocument _creditsUI;
    public GameObject _mainMenu;
    private UIDocument _mainMenuUI;
    private AudioSource _audioSource;
    private List<Button> _mainButtonList;
    private List<Button> _creditsButtonList;
    private List<Label> _creditsLabelList;
    private Boolean contrasteAlto = false;
    private Boolean fuenteGrande = false;

    private void Awake()
    {
        _creditsUI = _credits.GetComponent<UIDocument>();
        _mainMenuUI = _mainMenu.GetComponent<UIDocument>();

        _document = GetComponent<UIDocument>();
        _audioSource = GetComponent<AudioSource>();

        _mainButtonList = _mainMenuUI.rootVisualElement.Query<Button>().ToList();
        _creditsButtonList = _creditsUI.rootVisualElement.Query<Button>().ToList();
        _creditsLabelList = _creditsUI.rootVisualElement.Query<Label>().ToList();

        _buttonList = _document.rootVisualElement.Query<Button>().ToList();
        foreach (var btn in _buttonList)
        {
            btn.RegisterCallback<ClickEvent>(PlaySFX);
        }

        var contrastButton = _document.rootVisualElement.Q<Button>("bttnAltoContrasteAccesibilidad");
        contrastButton.RegisterCallback<ClickEvent>(OnContrastClicked);

        var fontButton = _document.rootVisualElement.Q<Button>("bttnFuenteGrandeAccesibilidad");
        fontButton.RegisterCallback<ClickEvent>(OnFontClicked);

        var exitButton = _document.rootVisualElement.Q<Button>("bttnSalirAccesibilidad");
        exitButton.RegisterCallback<ClickEvent>(OnExitClicked);
    }

    private void PlaySFX(ClickEvent e)
    {
        if (_bttnSfx == null || _audioSource == null)
            return;

        _audioSource.PlayOneShot(_bttnSfx);
    }

    private void OnContrastClicked(ClickEvent e)
    {        
        if (!contrasteAlto)
        {
            foreach (var btn in _mainButtonList)
            {
                btn.style.backgroundColor = new StyleColor(new Color32(242, 232, 120, 255));
            }
            foreach (var btn in _creditsButtonList)
            {
                btn.style.backgroundColor = new StyleColor(new Color32(242, 232, 120, 255));
            }
            foreach (var btn in _buttonList)
            {
                btn.style.backgroundColor = new StyleColor(new Color32(242, 232, 120, 255));
            }
        } else
        {
            foreach (var btn in _mainButtonList)
            {
                btn.style.backgroundColor = new StyleColor(new Color32(234, 218, 49, 255));
            }
            foreach (var btn in _creditsButtonList)
            {
                btn.style.backgroundColor = new StyleColor(new Color32(234, 218, 49, 255));
            }
            foreach (var btn in _buttonList)
            {
                btn.style.backgroundColor = new StyleColor(new Color32(234, 218, 49, 255));
            }
        }

        contrasteAlto = !contrasteAlto;
        Debug.Log("Se ha cambiado el contraste");
    }

    private void OnFontClicked(ClickEvent e)
    {
        // Cantidad en la que quieres aumentar la fuente
        int incremento = 5;
        if (!fuenteGrande)
        {
            foreach (var btn in _mainButtonList)
            {
                btn.style.fontSize = btn.resolvedStyle.fontSize + incremento;
            }
            foreach (var btn in _creditsButtonList)
            {
                btn.style.fontSize = btn.resolvedStyle.fontSize + incremento;
            }
            foreach (var lbl in _creditsLabelList)
            {
                lbl.style.fontSize = lbl.resolvedStyle.fontSize + incremento;
            }
            foreach (var btn in _buttonList)
            {
                btn.style.fontSize = btn.resolvedStyle.fontSize + incremento;
            }
        }
        else
        {
            foreach (var btn in _mainButtonList)
            {
                btn.style.fontSize = btn.resolvedStyle.fontSize - incremento;
            }
            foreach (var btn in _creditsButtonList)
            {
                btn.style.fontSize = btn.resolvedStyle.fontSize - incremento;
            }
            foreach (var lbl in _creditsLabelList)
            {
                lbl.style.fontSize = lbl.resolvedStyle.fontSize - incremento;
            }
            foreach (var btn in _buttonList)
            {
                btn.style.fontSize = btn.resolvedStyle.fontSize - incremento;
            }
        }

        fuenteGrande = !fuenteGrande;

        Debug.Log("Se ha aumentado la fuente");
    }

    private void OnExitClicked(ClickEvent e)
    {
        _document.rootVisualElement.style.display = DisplayStyle.None;
        Debug.Log("Se ha pulsado salir");
    }
}
