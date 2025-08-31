using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class InteractableV2 : MonoBehaviour
{

    public UIInteractionButton interactionButton;

    [SerializeField] string type = "";

    string _playerTag = "Player";
    bool _isShowingPrompt = false;
    public bool IsShowingPrompt => _isShowingPrompt;
    protected PlayerCore _playerInstance = null;

    void Update()
    {
    }

    public void OnTriggerEnter(Collider col)
    {
        if (_playerInstance == null) _playerInstance = col.GetComponent<PlayerCore>();
        if (col.CompareTag(_playerTag)) SetActiveLabel(true);
    }
    public void OnTriggerExit(Collider col)
    {
        if (col.CompareTag(_playerTag)) SetActiveLabel(false);
    }

    public void SetActiveLabel(bool isActive)
    {
        var data = SaveV2.Data;
        if (data.CurrentArrow == 1)
        {
            return;
        }

        if (data.CurrentArrow == 3 && type == "Study")
        {
            return;
        }

        if (data.CurrentArrow == 2 && type == "Sleep")
        {
            return;
        }

        if (data.CurrentArrow == 4 && type == "Sleep")
        {
            return;
        }

        if (data.CurrentArrow == 4 && type == "Study")
        {
            return;
        }
        if (data.CurrentDay < 3 && type == "Clothes")
        {
            return;
        }


        _isShowingPrompt = isActive;
        if (_isShowingPrompt)
        {
            interactionButton.SetActive(true, interactionButton.ConvertInteractionType(type));
        }
        else
        {
            interactionButton.SetActive(false, interactionButton.ConvertInteractionType(type));
        }
    }

}
