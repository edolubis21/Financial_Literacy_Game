using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using UnityEngine;
using UnityEngine.UI;

public class ArrowGuideV2 : MonoBehaviour
{
    public static ArrowGuideV2 Instance { get; private set; }
    private void Awake()
    {
        Instance = this;
    }

    [SerializeField] float _jumpingSpeed = 1;
    [SerializeField] float _jumpingHeight = 1;
    Vector3 _targetPosition;
    public void Set(Vector3 pos)
    {
        GetComponent<Image>().enabled = true;
        _targetPosition = pos;
    }
    public void Hide()
    {
        GetComponent<Image>().enabled = false;
    }


    [SerializeField] Vector3 _bedPosition;
    [SerializeField] Vector3 _pcPosition;
    [SerializeField] Vector3 _keluarHomePosition;
    [SerializeField] Vector3 _orderFoodPosition;
    [SerializeField] Vector3 _cartPosition;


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

    public void Show()
    {
        GetComponent<Image>().enabled = true;
    }

    void DelayedRefresh()
    {
        if (SaveV2.Data.CurrentArrow == 1)
        {
            _targetPosition = _cartPosition;

        }
        if (SaveV2.Data.CurrentArrow == 2)
        {
            _targetPosition = _pcPosition;

        }
        if (SaveV2.Data.CurrentArrow == 3)
        {
            _targetPosition = _bedPosition;

        }
           if (SaveV2.Data.CurrentArrow == 4)
        {
            _targetPosition = _orderFoodPosition;

        }
        return;

    }

    Camera _mainCam;
    void ApplyTargetPosition()
    {
        Vector3 viewportPos = _mainCam.WorldToViewportPoint(_targetPosition);
        if (viewportPos.x > 0 && viewportPos.x < 1 && viewportPos.y > 0 && viewportPos.y < 1)
        {
            transform.right = Vector3.down;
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
        Gizmos.DrawCube(_orderFoodPosition, new Vector3(size, 100, size));
        Gizmos.DrawCube(_cartPosition, new Vector3(size, 100, size));
        Gizmos.DrawCube(_keluarHomePosition, new Vector3(size, 100, size));
    }


    float Parabole(float x)
    {
        return -4 * (x - 0.5f) * (x - 0.5f) + 1;
    }
}
