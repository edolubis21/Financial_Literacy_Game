using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "DialogData", menuName = "DialogData", order = 1)]
public class DialogData : ScriptableObject
{
    public DialogContent[] Content => _content;
    [SerializeField] DialogContent[] _content;
}


public enum DialogActor
{
    MC,
    System,


}

public enum SusLevel
{
    MC,
    System,
}

[System.Serializable]
public class DialogContent
{
    // public string ActorLeft => getString(_actorLeft);
    public string ActorRight => getString(_actorRight);

    public string Text => _text;


    string getString(DialogActor _actor)
    {
        switch (_actor)
        {
            case DialogActor.MC: return "MC";

            case DialogActor.System: return "System";
        }
        return "MC";
    }
    // [SerializeField] DialogActor _actorLeft;
    [SerializeField] DialogActor _actorRight;
    public DialogActor DialogActor => _actorRight;
    [SerializeField] SusLevel _susLevel;
    public SusLevel SusLevel => _susLevel;


    [TextArea]
    [SerializeField] string _text;
}
