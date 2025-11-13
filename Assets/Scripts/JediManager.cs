using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

[Serializable]
public struct JediProperties
{
    public Jedi jedi;
    public Sprite icon;
    public String jediName;
    public String jediFreeAction;
}

public class JediManager : MonoBehaviour
{
    public Image jediIconImage;
    public TextMeshProUGUI jediName;
    public TextMeshProUGUI jediFreeAction;
    public GameObject trooperIcon;
    public TextMeshProUGUI actionPointsUsedTxt;
    public TextMeshProUGUI actionPointsAvailableTxt;
    public TextMeshProUGUI slashTxt;
    public Button useActionPointsButtom;    
    public Image starImage;
    public Color starDefaultColor;
    public Color starSpecialColor;

    public GameObject[] healthHearts;
    public JediProperties[] jediProperties;

    private int _actionPointsUsed = 0;
    private int _actionPointsAvailable = 4;
    private int _jediHealth = 4;
    private bool _isSpecialActionActive = false;



    private readonly Dictionary<Jedi, Sprite> _jediIconsDictionary = new Dictionary<Jedi, Sprite>();

    public void SelectJedi(Jedi jedi)
    {
        if (_jediIconsDictionary.Count == 0)
        {
            foreach (var jediIcon in jediProperties)
            {
                _jediIconsDictionary[jediIcon.jedi] = jediIcon.icon;
            }
        }

        jediIconImage.sprite = _jediIconsDictionary[jedi];
        jediName.text = Array.Find(jediProperties, jp => jp.jedi == jedi).jediName;
        jediFreeAction.text = Array.Find(jediProperties, jp => jp.jedi == jedi).jediFreeAction;

        trooperIcon.SetActive(jedi == Jedi.Anakin);

        _actionPointsUsed = 0;
        actionPointsUsedTxt.text = _actionPointsUsed.ToString();
    }

    public void UseActionPoint()
    {
        if(_actionPointsUsed < _actionPointsAvailable)
        {
            _actionPointsUsed++;
            actionPointsUsedTxt.text = _actionPointsUsed.ToString();

            if(_actionPointsUsed >= _actionPointsAvailable) useActionPointsButtom.interactable = false;
        }                    
    }

    public void ResetActionPoints()
    {
        _actionPointsUsed = 0;
        actionPointsUsedTxt.text = _actionPointsUsed.ToString();
        useActionPointsButtom.interactable = true;

        _isSpecialActionActive = false;
        actionPointsAvailableTxt.color = starDefaultColor;
        _actionPointsAvailable = 4;
        actionPointsAvailableTxt.text = _actionPointsAvailable.ToString();
        actionPointsUsedTxt.color = starDefaultColor;
        slashTxt.color = starDefaultColor;        
        starImage.color = starDefaultColor;
        if (_actionPointsUsed > _actionPointsAvailable)
        {
            _actionPointsUsed = _actionPointsAvailable;
            actionPointsUsedTxt.text = _actionPointsUsed.ToString();
        }
    }

    public void TakeDamage()
    {
        if (_jediHealth > 0)
        {
            _jediHealth--;
            healthHearts[_jediHealth].SetActive(false);
        }
    }

    public void HealDamage()
    {
        if (_jediHealth < healthHearts.Length)
        {
            healthHearts[_jediHealth].SetActive(true);
            _jediHealth++;
        }
    }

    public void SpecialAction()
    {
        if(!_isSpecialActionActive)
        {
            _isSpecialActionActive = true;
            actionPointsAvailableTxt.color = starSpecialColor;
            _actionPointsAvailable = 7;
            actionPointsAvailableTxt.text = _actionPointsAvailable.ToString();
            actionPointsUsedTxt.color = starSpecialColor;
            slashTxt.color = starSpecialColor;
            starImage.color = starSpecialColor;
            useActionPointsButtom.interactable = true;
        }
        else
        {
            _isSpecialActionActive = false;
            actionPointsAvailableTxt.color = starDefaultColor;
            _actionPointsAvailable = 4;
            actionPointsAvailableTxt.text = _actionPointsAvailable.ToString();
            actionPointsUsedTxt.color = starDefaultColor;
            slashTxt.color = starDefaultColor;
            starImage.color = starDefaultColor;
            if (_actionPointsUsed > _actionPointsAvailable)
            {
                _actionPointsUsed = _actionPointsAvailable;
                actionPointsUsedTxt.text = _actionPointsUsed.ToString();
                useActionPointsButtom.interactable = false;
            }
        }

    }
}
