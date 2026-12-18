using System;
using UnityEngine;
 
public enum PetMood { Sad = 0, Normal = 1, Happy = 2 }
 
public class PetStats : MonoBehaviour
{

    public float fun = 70f;
  
    public float funDecay = 0.8f;
    public float playAmount = 20f;
 

    public float hunger = 70f;
    public float hungerDecay = 0.5f;
    public float feedAmount = 25f;
 

    public float sadBelow = 30f;
    public float happyAbove = 70f;
    public float starvingBelow = 15f;
 
    public PetMood Mood { get; private set; } = PetMood.Normal;
 
    public event Action<float, float, PetMood> StatsChanged;
 
    void Update()
    {
        //reduce pet stats overtime
        fun = Mathf.Clamp(fun - funDecay * Time.deltaTime, 0f, 100f);
        hunger = Mathf.Clamp(hunger - hungerDecay * Time.deltaTime, 0f, 100f);
        RefreshMood();
    }
 
    public void Feed()
    {
        //feed the pet
        hunger = Mathf.Clamp(hunger + feedAmount, 0f, 100f);
        RefreshMood();
    }
 
    public void Play()
    {
        //increase funmeter
        fun = Mathf.Clamp(fun + playAmount, 0f, 100f);
        RefreshMood();
    }
 
    //mood states
    void RefreshMood()
    {
        if (fun < sadBelow || hunger < starvingBelow)
        {
           Mood = PetMood.Sad; 
        } 
        else if (fun > happyAbove)
        {
            Mood = PetMood.Happy;
        } 
        else
        {
            Mood = PetMood.Normal;
        } 

        //updates stats and mood in Refresh() at Grempopup.cs
        StatsChanged?.Invoke(fun, hunger, Mood);
    }
}
 
