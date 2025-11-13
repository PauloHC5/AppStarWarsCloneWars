using System;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

public enum Jedi
{
    Anakin,
    ObiWan,
    Yoda,
    MaceWindu,
    Ahsoka,
    AaylaSecura,
    Luminara
}

[Serializable]
public struct JediCards
{
    public Jedi jedi;
    public Sprite card;
}
    

public class MenuManager : MonoBehaviour
{
    public JediCards[] jediCardsArray;
    
    [Space]
    public Image jediCardImage;
    public GameObject jediCanvas;
    
    private Jedi _selectedJedi;

    public void NextJedi()
    {
        Array jediValues = Enum.GetValues(typeof(Jedi)); // Get all enum values
        int currentIndex = Array.IndexOf(jediValues, _selectedJedi); // Find current index
        int nextIndex = (currentIndex + 1) % jediValues.Length; // Calculate next index with wrap-around
        jediCardImage.sprite = jediCardsArray[(int)jediValues.GetValue(nextIndex)].card; // Update image
        _selectedJedi = (Jedi)jediValues.GetValue(nextIndex);
    }

    public void PreviousJedi()
    {
        Array jediValues = Enum.GetValues(typeof(Jedi)); // Get all enum values
        int currentIndex = Array.IndexOf(jediValues, _selectedJedi); // Find current index
        int previousIndex = (currentIndex - 1 + jediValues.Length) % jediValues.Length; // Calculate previous index with wrap-around
        jediCardImage.sprite = jediCardsArray[(int)jediValues.GetValue(previousIndex)].card; // Update image
        _selectedJedi = (Jedi)jediValues.GetValue(previousIndex);
    }

    public void SelectJedi()
    {
        jediCanvas.SetActive(true);
        jediCanvas.GetComponent<JediManager>().SelectJedi(_selectedJedi);
        gameObject.SetActive(false);
    }
}
