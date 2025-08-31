using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using System.Globalization;
using System;

public class WorldUIV2 : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI _dateText;
    [SerializeField] TextMeshProUGUI _moneyText;
    [SerializeField] TextMeshProUGUI _moodText;
    [SerializeField] TextMeshProUGUI _HealthyText;

    [SerializeField] ListBelanjaStory listBelanja;

    [SerializeField] GameOverManager gameOverManager;

    [SerializeField] GameObject clothes;
    [SerializeField] GameObject interactableClothes;

    [SerializeField] DayTransitionManager dayTransitionManager;

    bool isBanckrupt()
    {
        return (SaveV2.Data.Energy < 0 || SaveV2.Data.Money <= 0);
    }

    void Awake()
    {
        if (isBanckrupt())
        {
            SaveV2.DeleteSaveData();
        }
        RefreshStates();
        if (SaveV2.Data.CurrentDay % 3 == 0 && !clothes.gameObject.activeInHierarchy)
        {
            clothes.gameObject.SetActive(true);
            interactableClothes.gameObject.SetActive(true);
        }

    }

    public void RefreshStates()
    {
        _dateText.text = SaveV2.Data.CurrentDay.ToString();

        _moneyText.text = Math.Max(SaveV2.Data.Money, 0).ToString("N0", new CultureInfo("id-ID"));
        // _moodText.text = SaveV2.Data.Mood.ToString();
        _HealthyText.text = SaveV2.Data.Energy.ToString();


        if (isBanckrupt())
        {
            gameOverManager.ShowGameOver();
        }




    }

    public void StartNextDay()
    {
        if (SaveV2.Data.CurrentDay == 26)
        {
            gameOverManager.ShowFinishGame();
            return;
        }


        StartCoroutine(GoListNextDayCoroutine());
    }

    private IEnumerator GoListNextDayCoroutine()
    {
        listBelanja.ClearAllTodos();

        int currentDay = SaveV2.Data.CurrentDay;

        if (currentDay >= 1 && currentDay <= 30)
        {
            string methodName = $"Day{currentDay}";
            var method = listBelanja.GetType().GetMethod(methodName);

            if (method != null)
            {
                method.Invoke(listBelanja, null);
            }
            else
            {
                Debug.LogWarning($"Metode {methodName} tidak ditemukan.");
            }
        }
        else
        {
            Debug.LogWarning("Hari tidak valid (harus antara 1-30).");
        }
        // Tampilkan transisi hari (bisa juga diberi delay kalau mau)
        dayTransitionManager.ShowDay(SaveV2.Data.CurrentDay);


        if (SaveV2.Data.CurrentDay == 2)
        {
            yield return new WaitForSeconds(2.3f);
            DialogManager.Instance.StartoDialogDay2_1();
        }

        if (SaveV2.Data.CurrentDay == 4)
        {
            yield return new WaitForSeconds(2.3f);
            DialogManager.Instance.StartoDialogDay4_1();
        }

        if (SaveV2.Data.CurrentDay == 6)
        {
            yield return new WaitForSeconds(2.3f);
            DialogManager.Instance.StartoDialogDay6_1();
        }
        if (SaveV2.Data.CurrentDay == 9)
        {
            yield return new WaitForSeconds(2.3f);
            DialogManager.Instance.StartoDialogDay9_1();
            SaveV2.Data.AddMoney(1000000);
            SaveV2.SaveDataToFile();
            RefreshStates();
        }
        if (SaveV2.Data.CurrentDay == 13)
        {
            yield return new WaitForSeconds(2.3f);
            DialogManager.Instance.StartoDialogDay13_1();
        }
        if (SaveV2.Data.CurrentDay == 16)
        {
            yield return new WaitForSeconds(2.3f);
            DialogManager.Instance.StartoDialogDay16_1();
        }
        if (SaveV2.Data.CurrentDay == 20)
        {
            yield return new WaitForSeconds(2.3f);
            DialogManager.Instance.StartoDialogDay20_1();
        }

        if (SaveV2.Data.CurrentDay == 21)
        {
            yield return new WaitForSeconds(2.3f);
            DialogManager.Instance.StartoDialogDay21_1();
            SaveV2.Data.AddMoney(1000000);
            SaveV2.SaveDataToFile();
            RefreshStates();
        }

        if (SaveV2.Data.CurrentDay % 3 == 0 && !clothes.gameObject.activeInHierarchy)
        {
            clothes.gameObject.SetActive(true);
            interactableClothes.gameObject.SetActive(true);
        }

    }



}
