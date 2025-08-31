using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;
public class DialogV2 : MonoBehaviour
{
    [SerializeField] DialogData _data;
    public static Action<DialogData> s_OnDialogFinished;
    public static Action<DialogData> s_OnDialogStart;
    [SerializeField] TextMeshProUGUI _systemText;
    [SerializeField] TextMeshProUGUI _mcText;
    [SerializeField] TextMeshProUGUI _dialogText;
    [SerializeField] float _delayEachCharacter = 0.05f;
    [SerializeField] bool _playOnStart = false;
    [SerializeField] AnimationUI _animationUI;

    [Header("Dialog boxes")]
    [SerializeField] GameObject _dialogAngkasa;
    [SerializeField] GameObject _dialogSus;


    void Start()
    {
        if (_playOnStart) Play();
    }
    int _currentContentIndex = 0;

    bool _isPlaying = false;
    public void SetDataAndPlay(DialogData data)
    {
        Debug.Log("DialogV2 SetDataAndPlay called with data: " + data.name);
        _data = data;
        _currentContentIndex = 0;
        _dialogText.text = "";
        _dialogText.maxVisibleCharacters = 0;
        Play();
        Next();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space) || Input.GetMouseButtonDown(0))
        {
            if (_isPlaying)
            {
                Next();
            }
        }
    }


    public static Action s_OnDialogNext;
    public void Next()
    {
        s_OnDialogNext?.Invoke();
        if (_currentContentIndex < _data.Content.Length)
        {
            _dialogText.text = _data.Content[_currentContentIndex].Text;

            StartCoroutine(TextAnimation());

            if (_data.Content[_currentContentIndex].SusLevel == SusLevel.MC)
            {
                _dialogAngkasa.SetActive(true);
                _dialogSus.SetActive(false);
                _systemText.gameObject.SetActive(false);
                _mcText.gameObject.SetActive(true);
            }
            else if (_data.Content[_currentContentIndex].SusLevel == SusLevel.System)
            {
                _dialogAngkasa.SetActive(false);
                _dialogSus.SetActive(true);
                _systemText.gameObject.SetActive(true);
                _mcText.gameObject.SetActive(false);
            }
            _currentContentIndex++;
        }
        else
        {
            Stop();
        }
    }

    public void Skip()
    {
        _currentContentIndex = _data.Content.Length;
        _dialogText.maxVisibleCharacters = _dialogText.text.Length;
        Stop();
    }

    public void Play()
    {
        s_OnDialogStart?.Invoke(_data);
        _isPlaying = true;
        this.Invoke(() =>
        {
            _animationUI.Play();
        }, 0.05f);
    }

    public void Stop()
    {
        _isPlaying = false;
        _animationUI.PlayReversed();
        s_OnDialogFinished?.Invoke(_data);
    }

    byte _key = 0;
    IEnumerator TextAnimation()
    {
        byte requirement = ++_key;
        // for(int i = 0; i < _dialogText.text.Length; i++)
        // {
        //     _dialogText.maxVisibleCharacters = i;
        //     yield return new WaitForSeconds(_delayEachCharacter);
        //     if(_key != requirement) break;
        // }
        // if(_key == requirement)
        //     _dialogText.maxVisibleCharacters = _dialogText.text.Length;
        float initialTime = Time.time;
        _dialogText.maxVisibleCharacters = 0;
        while (_dialogText.maxVisibleCharacters <= _dialogText.text.Length && _key == requirement)
        {
            _dialogText.maxVisibleCharacters = (int)((Time.time - initialTime) / _delayEachCharacter);
            yield return null;
        }
    }
}
