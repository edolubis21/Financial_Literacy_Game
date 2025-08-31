using System.Collections.Generic;
using UnityEngine;
using TMPro;
using System;
using Unity.VisualScripting;
using System.Linq;

public class ListBelanjaStory : MonoBehaviour
{
    [SerializeField] public List<Todo> ListTodo = new List<Todo>();

    [Header("UI Settings")]
    [SerializeField] private GameObject textItemPrefab; // Prefab yang hanya berisi TextMeshProUGUI
    [SerializeField] private Transform listContainer;   // GameObject dengan VerticalLayoutGroup
    private Dictionary<int, Action> dayActions;
    void Awake()
    {
        // Load existing todos from save data
        if (SaveV2.Data != null && SaveV2.Data.TodoList != null && SaveV2.Data.TodoList.Any())
        {
            Debug.Log(SaveV2.Data.TodoList);
            foreach (var todo in SaveV2.Data.TodoList)
            {
                // Add to local list
                ListTodo.Add(todo);

                // Create UI
                GameObject itemGO = Instantiate(textItemPrefab, listContainer);
                itemGO.transform.localScale = Vector3.one;

                TextMeshProUGUI text = itemGO.GetComponentInChildren<TextMeshProUGUI>();
                if (text != null)
                {
                    text.text = todo.IsDone ? $"<s>{todo.Name}</s>" : todo.Name;
                }
            }
        }
        else
        {
            Day1();

        }



    }

    public void Day1()
    {
        AddTodo("Beli Sabun Mandi", TodoType.Belanja);
        AddTodo("Beli Pasta Gigi", TodoType.Belanja);
        AddTodo("Belajar", TodoType.Belajar);
    }

    public void Day2()
    {
        AddTodo("Makan", TodoType.Makan);
        AddTodo("Belajar", TodoType.Belajar);
    }

    public void Day3()
    {
        AddTodo("Makan Sushi", TodoType.Makan);
        AddTodo("Beli Deterjen", TodoType.Belanja);
        AddTodo("Belajar", TodoType.Belajar);
    }

    public void Day4()
    {
        AddTodo("Makan", TodoType.Makan);
        AddTodo("Belajar", TodoType.Belajar);
    }

    public void Day5()
    {
        AddTodo("Makan", TodoType.Makan);
        AddTodo("Beli Alat Kebersihan", TodoType.Belanja);
        AddTodo("Belajar", TodoType.Belajar);
    }

    public void Day6()
    {
        AddTodo("Makan", TodoType.Makan);
        AddTodo("Belajar", TodoType.Belajar);
        AddTodo("Merapikan Pakaian", TodoType.Lainnya);
    }

    public void Day7()
    {
        AddTodo("Makan", TodoType.Makan);
        AddTodo("Belajar", TodoType.Belajar);
        AddTodo("Beli Minyak", TodoType.Belanja);
    }

    public void Day8()
    {
        AddTodo("Makan Ayam Geprek", TodoType.Makan);
        AddTodo("Belajar", TodoType.Belajar);
    }

    public void Day9()
    {
        AddTodo("Beli Deterjen", TodoType.Belanja);
        AddTodo("Belajar", TodoType.Belajar);
        AddTodo("Makan", TodoType.Makan);
    }

    public void Day10()
    {
        AddTodo("Makan Waffle", TodoType.Makan);
        AddTodo("Belajar", TodoType.Belajar);
    }

    public void Day11()
    {
        AddTodo("Beli Minyak", TodoType.Belanja);
        AddTodo("Makan Sushi", TodoType.Makan);
        AddTodo("Belajar", TodoType.Belajar);
    }

    public void Day12()
    {
        AddTodo("Beli Beras", TodoType.Belanja);
        AddTodo("Belajar", TodoType.Belajar);
        AddTodo("Merapikan Pakaian", TodoType.Belajar);
    }

    public void Day13()
    {
        AddTodo("Makan", TodoType.Makan);
        AddTodo("Belajar", TodoType.Belajar);
        AddTodo("Beli Deterjen", TodoType.Belanja);
    }

    public void Day14()
    {
        AddTodo("Beli Sabun Mandi", TodoType.Belanja);
        AddTodo("Makan", TodoType.Makan);
    }

    public void Day15()
    {
        AddTodo("Belajar", TodoType.Belajar);
        AddTodo("Makan Sushi", TodoType.Makan);
        AddTodo("Beli Alat Kebersihan", TodoType.Belanja);
    }

    public void Day16()
    {
        AddTodo("Beli Pasta Gigi", TodoType.Belanja);
        AddTodo("Belajar", TodoType.Belajar);
    }

    public void Day17()
    {
        AddTodo("Makan Waffle", TodoType.Makan);
        AddTodo("Belajar", TodoType.Belajar);
        AddTodo("Beli Beras", TodoType.Belanja);
    }

    public void Day18()
    {
        AddTodo("Beli Deterjen", TodoType.Belanja);
        AddTodo("Makan", TodoType.Makan);
        AddTodo("Merapikan Pakaian", TodoType.Belajar);
    }

    public void Day19()
    {
        AddTodo("Beli Alat Kebersihan", TodoType.Belanja);
        AddTodo("Belajar", TodoType.Belajar);
    }

    public void Day20()
    {
        AddTodo("Makan", TodoType.Makan);
        AddTodo("Belajar", TodoType.Belajar);
        AddTodo("Beli Sabun Mandi", TodoType.Belanja);
    }

    public void Day21()
    {
        AddTodo("Beli Minyak", TodoType.Belanja);
        AddTodo("Makan", TodoType.Makan);
    }

    public void Day22()
    {
        AddTodo("Belajar", TodoType.Belajar);
        AddTodo("Beli Beras", TodoType.Belanja);
        AddTodo("Makan", TodoType.Makan);
    }

    public void Day23()
    {
        AddTodo("Makan Waffle", TodoType.Makan);
        AddTodo("Belajar", TodoType.Belajar);
    }

    public void Day24()
    {
        AddTodo("Beli Sabun Mandi", TodoType.Belanja);
        AddTodo("Belajar", TodoType.Belajar);
        AddTodo("Makan Sushi", TodoType.Makan);
        AddTodo("Merapikan Pakaian", TodoType.Belajar);
    }

    public void Day25()
    {
        AddTodo("Makan", TodoType.Makan);
        AddTodo("Belajar", TodoType.Belajar);
    }

    public void Day26()
    {
        AddTodo("Beli Pasta Gigi", TodoType.Belanja);
        AddTodo("Makan", TodoType.Makan);
        AddTodo("Belajar", TodoType.Belajar);
    }

    public void Day27()
    {
        AddTodo("Belajar", TodoType.Belajar);
        AddTodo("Beli Deterjen", TodoType.Belanja);
        AddTodo("Makan Waffle", TodoType.Makan);
    }

    public void Day28()
    {
        AddTodo("Makan Sushi", TodoType.Makan);
        AddTodo("Belajar", TodoType.Belajar);
        AddTodo("Beli Minyak", TodoType.Belanja);
    }

    public void Day29()
    {
        AddTodo("Beli Beras", TodoType.Belanja);
        AddTodo("Makan Waffle", TodoType.Makan);
        AddTodo("Belajar", TodoType.Belajar);
    }

    public void Day30()
    {
        AddTodo("Belajar", TodoType.Belajar);
        AddTodo("Beli Alat Kebersihan", TodoType.Belanja);
        AddTodo("Makan", TodoType.Makan);
        AddTodo("Merapikan Pakaian", TodoType.Belajar);
    }


    public void AddTodo(string name, TodoType type)
    {
        Todo todo = new Todo
        {
            Name = name,
            IsDone = false,
            Type = type
        };
        ListTodo.Add(todo);

        // Tambahkan ke SaveDataV2
        if (SaveV2.Data != null)
        {
            SaveV2.Data.TodoList.Add(todo);
            SaveV2.SaveDataToFile();
        }

        // Buat teks di UI secara dinamis
        GameObject itemGO = Instantiate(textItemPrefab, listContainer);
        itemGO.transform.localScale = Vector3.one;

        TextMeshProUGUI text = itemGO.GetComponentInChildren<TextMeshProUGUI>();
        if (text != null)
        {
            text.text = name;
        }
    }

    public void MarkTodoAsDone(int index)
    {
        if (index >= 0 && index < ListTodo.Count)
        {
            ListTodo[index].IsDone = true;

            // Update in save data
            if (SaveV2.Data != null)
            {
                var todoInSave = SaveV2.Data.TodoList.Find(t => t.Name == ListTodo[index].Name);
                if (todoInSave != null)
                {
                    todoInSave.IsDone = true;
                    SaveV2.SaveDataToFile();
                }
            }
        }
    }


    public void RemoveTodoByText(string keyword)
    {
        for (int i = 0; i < ListTodo.Count; i++)
        {
            if (ListTodo[i].Name.Contains(keyword))
            {
                string todoName = ListTodo[i].Name.Trim();
                string[] words = todoName.Split(' ', StringSplitOptions.RemoveEmptyEntries);

                if (keyword.Equals("makan", StringComparison.OrdinalIgnoreCase) && words.Length >= 2)
                {
                    continue;
                }

                // Tandai sebagai selesai
                ListTodo[i].IsDone = true;

                // Ubah tampilan teks di UI (pakai strikethrough)
                if (i < listContainer.childCount)
                {
                    TextMeshProUGUI text = listContainer.GetChild(i).GetComponentInChildren<TextMeshProUGUI>();
                    if (text != null)
                    {
                        text.text = $"<s>{ListTodo[i].Name}</s>";
                    }
                }
            }
        }
    }


    public void ClearAllTodos()
    {
        // 1. Kosongkan list data
        ListTodo.Clear();

        // 2. Clear save data
        if (SaveV2.Data != null)
        {
            SaveV2.Data.TodoList.Clear();
            SaveV2.SaveDataToFile();
        }

        // 3. Hapus semua child di listContainer
        foreach (Transform child in listContainer)
        {
            Destroy(child.gameObject);
        }
    }
}

