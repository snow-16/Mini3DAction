using System.Collections.Generic;
using UnityEngine;

public class InputObserver : MonoBehaviour
{
    [SerializeField]
    private List<InputEvent> _events;

    void Start()
    {
        foreach(var e in _events)
        {
            e.Enable();
        }
    }

    void Update()
    {
        foreach(var e in _events)
        {
            e.Update();
        }
    }
}
