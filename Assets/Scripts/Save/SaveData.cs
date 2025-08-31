using System;
using UnityEngine;
using System.Collections.Generic;

[Serializable]
public class SaveDataV2
{
    public const int Version = 2;
    public int CurrentVersion = Version;

    [Header("Game Progress")]
    public int CurrentDay = 1;
    public int CurrentDialog = 1;
    public int CurrentArrow = 1;

    public int WrongAnswer = 0;
    public int RightAnswer = 0;

   public List<Todo> TodoList = new List<Todo>();

    [Header("Player Stats")]
    [Range(0, 5)] public float Energy = 5f;
    // [Range(0, 3)] public int Mood = 2; // 0:Depresi, 1:Buruk, 2:Biasa, 3:Baik

    [Header("Economy")]
    public long Money = 800000;

    public void AddMoney(long amount)
    {
        Money += amount;
    }

    public void SleepWell()
    {
        // Mood = Mathf.Clamp(Mood + 1, 0, 3);
        Energy = Mathf.Min(5, Energy + 1);
        CurrentDay++;
    }

    public void SleepNotWell()
    {
        // Mood = Mathf.Clamp(Mood - 1, -1, 3);
         Energy = Mathf.Min(5, Energy - 2);
        CurrentDay++;
    }

    public void Study()
    {
        // Mood = Mathf.Clamp(Mood - 1, -1, 3);
        Energy = Mathf.Min(5, Energy - 2);
    }

    public void Eat(long price, int energy, int mood)
    {
        Money -= price;
        Energy = Mathf.Min(5, Energy + energy);
        // Mood = Mathf.Clamp(Mood + mood, -1, 3);
    }

    public void Buy(long price)
    {
        Money -= price;
    }


    public void DoSomethingElse()
    {
        // Energy = Mathf.Min(5, Energy - 1);
    }
}


[System.Serializable]
public class Todo
{
    public string Name;
    public bool IsDone;
    public TodoType Type;
}

public enum TodoType
{
    Belanja,
    Belajar,
    Makan,
    Lainnya
}