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
    
    public JediProperties[] jediProperties;
    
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
    }
}
