using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;
using System.Linq;

public class ModalBelanja : MonoBehaviour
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
        Debug.Log($"Button {index} diklik");
        int price = 0;
        if (index == 1)
        {
            Debug.Log("Aksi untuk Button 1");
            price = 25000;
            listBelanjaStory.RemoveTodoByText("Sabun Mandi");
        }
        else if (index == 2)
        {
            Debug.Log("Aksi untuk Button 2");
            price = 30000;

            listBelanjaStory.RemoveTodoByText("Pasta Gigi");
        }
        else if (index == 3)
        {
            Debug.Log("Aksi untuk Button 3");
            price = 50000;

            listBelanjaStory.RemoveTodoByText("Deterjen");
        }
        else if (index == 4)
        {
            Debug.Log("Aksi untuk Button 4");
            price = 75000;
            listBelanjaStory.RemoveTodoByText("Minyak");        
             listBelanjaStory.RemoveTodoByText("Beras");
        }
        else if (index == 5)
        {
            Debug.Log("Aksi untuk Button 5");
            price = 100000;
            listBelanjaStory.RemoveTodoByText("Kebersihan");
        }
        else if (index == 6)
        {
            Debug.Log("Aksi untuk Button 6");
        }

        SaveV2.Data.Buy(price);
        SaveV2.SaveDataToFile();


        worldUIV2.RefreshStates();

        if (SaveV2.Data.CurrentArrow == 1)
        {
            // Ambil semua item bertipe Belanja
            var todosBelanja = listBelanjaStory.ListTodo
                .Where(todo => todo.Type == TodoType.Belanja)
                .ToList();

            // Cek apakah list belanja ada
            if (todosBelanja.Count == 0 || todosBelanja.All(todo => todo.IsDone))
            {
                // Semua item belanja sudah selesai, lanjutkan ke dialog berikutnya
                SaveV2.Data.CurrentArrow++;
                SaveV2.SaveDataToFile();
                onCloseModal?.Invoke();
                arrowGuideV2.Hide();
                dialogManager.StartoDialogDay1_1();
                worldUIV2.RefreshStates();
                return;
            }
            else
            {
                // Masih ada item belanja yang belum selesai
                Debug.Log("Masih ada item belanja yang belum selesai.");
            }

        }

    }
}
