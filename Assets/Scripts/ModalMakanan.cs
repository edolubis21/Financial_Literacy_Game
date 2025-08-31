using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;

public class ModalMakanan : MonoBehaviour
{

    [SerializeField] WorldUIV2 worldUIV2;

    [SerializeField] ArrowGuideV2 arrowGuideV2;
    [SerializeField] DialogManager dialogManager;
    [SerializeField] UnityEvent onCloseModal;
    [SerializeField] ListBelanjaStory listBelanjaStory;

    void Awake()
    {
        for (int i = 1; i <= 10; i++)
        {
            string buttonName = "Button" + i;
            GameObject buttonObj = GameObject.Find(buttonName);

            if (buttonObj != null)
            {

                ButtonUI unityButton = buttonObj.GetComponent<ButtonUI>(); // untuk ambil komponen Button-nya

                if (unityButton != null)
                {
                    int capturedIndex = i; // penting: supaya tidak semua mengarah ke 10
                    unityButton.OnClick.AddListener(() => OnButtonClicked(capturedIndex));
                }
                else
                {
                    Debug.LogWarning($"{buttonName} tidak punya komponen Button");
                }
            }
            else
            {
                Debug.LogWarning($"{buttonName} tidak ditemukan di scene");
            }
        }
    }

    void OnButtonClicked(int index)
    {
        if (index == 10)
        {
            return;
        }
        listBelanjaStory.RemoveTodoByText("Makan");
        int price = 0;
        int mood = 0;
        int energy = 0;
        if (index == 1)
        {
            price = 25000;
            energy = 1;
        }
        else if (index == 2)
        {
            listBelanjaStory.RemoveTodoByText("Makan Ayam Geprek");
            price = 40000;
            energy = 1;

        }
        else if (index == 3)
        {
            listBelanjaStory.RemoveTodoByText("Makan Nasi Padang");
            price = 60000;
            mood = 1;
            energy = 2;

        }
        else if (index == 4)
        {
            listBelanjaStory.RemoveTodoByText("Makan Sushi");
            price = 75000;
            mood = 2;
            energy = 3;

        }
        else if (index == 5)
        {
            listBelanjaStory.RemoveTodoByText("Makan Waffle");
            price = 100000;
            mood = 2;
            energy = 5;
        }

        SaveV2.Data.Eat(price, energy, mood);
        SaveV2.SaveDataToFile();

        if (SaveV2.Data.CurrentArrow == 4)
        {
            arrowGuideV2.Hide();
        }

        if (SaveV2.Data.CurrentDay == 2 && SaveV2.Data.CurrentArrow == 4)
        {
            onCloseModal?.Invoke();
            DialogManager.Instance.StartoDialogDay2_2();
        }

        worldUIV2.RefreshStates();
    }
}
