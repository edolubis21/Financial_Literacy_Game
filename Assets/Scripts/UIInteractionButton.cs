using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using UnityEngine;
using UnityEngine.UI;
using System;
using UnityEngine.Events;
using System.Linq;

public class UIInteractionButton : MonoBehaviour
{
    public static UIInteractionButton Instance { get; private set; }
    [SerializeField] ListBelanjaStory listBelanjaStory;
    private void Awake()
    {
        Instance = this;
        _button = GetComponent<ButtonUI>();
        _button.gameObject.SetActive(false);
        _button.OnClick.AddListener(HandleClick);

        if (SaveV2.Data.CurrentDay > 1)
        {
            arrowGuideV2.Hide();
        }
    }

    [SerializeField] UnityEvent _onSleepInteract;

    [SerializeField] UnityEvent _onStudyInteract;

    [SerializeField] UnityEvent _onSoSomethingInteract;

    [SerializeField] UnityEvent _onNextDayInteract;

    [SerializeField] PlayerLocomotion playerLocomotion;


    [SerializeField] float _jumpingSpeed = 1;
    [SerializeField] float _jumpingHeight = 1;
    Vector3 _targetPosition;

    [SerializeField] ArrowGuideV2 arrowGuideV2;

    [SerializeField] WorldUIV2 worldUIV2;
    public void Set(Vector3 pos)
    {
        GetComponent<Image>().enabled = true;
        _targetPosition = pos;
    }
    public void Hide()
    {
        GetComponent<Image>().enabled = false;
    }



    [SerializeField] Vector3 _clothesPosition;

    [SerializeField] Vector3 _bedPosition;
    [SerializeField] Vector3 _pcPosition;

    [SerializeField] DialogManager dialogManager;


    [SerializeField] GameObject clothes;
    [SerializeField] GameObject interactableClothes;



#if UNITY_EDITOR
    [Header("Editor Only")]
    [SerializeField] Vector3 _testPosition;
    [ContextMenu("Test Position")]
    public void TestPosition()
    {
        if (_mainCam == null) _mainCam = Camera.main;
        _targetPosition = _testPosition;
        ApplyTargetPosition();
    }
#endif


    void Start()
    {
        _mainCam = Camera.main;
        Refresh();
    }

    public void Refresh()
    {
        Invoke(nameof(DelayedRefresh), 0.05f);
    }

    void DelayedRefresh()
    {
        //  _targetPosition = _pcPosition;
        return;
    }

    Camera _mainCam;
    void ApplyTargetPosition()
    {
        Vector3 viewportPos = _mainCam.WorldToViewportPoint(_targetPosition);
        if (viewportPos.x > 0 && viewportPos.x < 1 && viewportPos.y > 0 && viewportPos.y < 1)
        {
            // transform.right = Vector3.down;
            transform.position = _mainCam.WorldToScreenPoint(_targetPosition);
        }
        else
        {
            Vector3 direction = _targetPosition - _mainCam.transform.position;
            direction = Vector3.ProjectOnPlane(direction, _mainCam.transform.forward);
            transform.right = direction;

            Vector3 screenPos = _mainCam.WorldToScreenPoint(_targetPosition);
            Vector3 edgePos = screenPos;
            if (viewportPos.x > 1) edgePos.x = _mainCam.pixelWidth;
            if (viewportPos.x < 0) edgePos.x = 0;
            if (viewportPos.y > 1) edgePos.y = _mainCam.pixelHeight;
            if (viewportPos.y < 0) edgePos.y = 0;

            transform.position = edgePos;
        }
    }
    void Update()
    {
        ApplyTargetPosition();
        transform.position += Vector3.up * Parabole(Frac(Time.time * _jumpingSpeed)) * _jumpingHeight;
    }
    float Frac(float value)
    {
        return value - Mathf.Floor(value);
    }

    void OnDrawGizmos()
    {
        Gizmos.color = UnityEngine.Color.red;
        float size = 0.025f;
        Gizmos.DrawCube(_bedPosition, new Vector3(size, 100, size));
        Gizmos.DrawCube(_pcPosition, new Vector3(size, 100, size));
        Gizmos.DrawCube(_clothesPosition, new Vector3(size, 100, size));
    }


    float Parabole(float x)
    {
        return -4 * (x - 0.5f) * (x - 0.5f) + 1;
    }

    public void SetActive(bool isActive, InteractionType interactionType)
    {
        currentInteractionType = interactionType;
        if (interactionType == InteractionType.Study) _targetPosition = _pcPosition;
        if (interactionType == InteractionType.Sleep) _targetPosition = _bedPosition;
        if (interactionType == InteractionType.Clothes) _targetPosition = _clothesPosition;
        _button.gameObject.SetActive(isActive);
    }
    private ButtonUI _button;

    private InteractionType currentInteractionType;


    void HandleClick()
    {

        arrowGuideV2.Hide();
        if (currentInteractionType == InteractionType.Study)
        {
            bool alreadyStudy = listBelanjaStory.ListTodo
          .Where(todo => todo.Type == TodoType.Belajar)
          .Any(todo => todo.IsDone);
            if (alreadyStudy)
            {
                DialogManager.Instance.StartAlreadyStudi();
                return;
            }

            _onStudyInteract?.Invoke();

        }
        else if (currentInteractionType == InteractionType.Sleep)
        {

            bool unfinishedTasks = listBelanjaStory.ListTodo.Any(todo => !todo.IsDone);
            var data = SaveV2.Data;
            if (unfinishedTasks)
            {
                SaveV2.Data.SleepNotWell();
            }
            else
            {
                SaveV2.Data.SleepWell();
            }

            SaveV2.SaveDataToFile();
            _onSleepInteract?.Invoke();
            _onNextDayInteract?.Invoke();
            worldUIV2.StartNextDay();

            playerLocomotion.ResetToCenter();

        }
        else
        {
            listBelanjaStory.RemoveTodoByText("Merapikan");
            Debug.Log("lkajsdfkljaskldfjlaksf");
            SaveV2.Data.DoSomethingElse();
            SaveV2.SaveDataToFile();
            clothes.gameObject.SetActive(false);
            interactableClothes.gameObject.SetActive(false);
            Debug.Log("saldfjkaljsdfkljalksdfjlkajsdf");
        }
        _button.gameObject.SetActive(false);
        worldUIV2.RefreshStates();
    }

    public InteractionType ConvertInteractionType(string type)
    {
        switch (type)
        {
            case "Study":
                return InteractionType.Study;
            case "Eat":
                return InteractionType.Eat;
            case "Sleep":
                return InteractionType.Sleep;
            case "Clothes":
                return InteractionType.Clothes;
            default:
                return InteractionType.DoSomethingElse;
        }
    }

}

public enum InteractionType
{
    Study,
    Eat,
    Sleep,
    Clothes,
    DoSomethingElse
}