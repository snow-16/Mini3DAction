using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

[Serializable]
public class InputEvent
{
    [SerializeField]
    private int _mapIndex = 0;
    [SerializeField]
    private int _actionIndex = 0;
    [SerializeField]
    private InputType _inputType;

    [SerializeField]
    private UnityEvent<float> _buttonInputEvent;
    [SerializeField]
    private UnityEvent<Vector2> _valueInputEvent;

    [SerializeField]
    private InputAction _action;

    public void Enable()
    {
        _action.Enable();
    }

    public void Update()
    {
        switch(_inputType)
        {
            case InputType.IsPressing :
            {
                _action.Enable();
                if(_action.IsPressed())
                {
                    FireEvent();
                }
                break;
            }
            case InputType.Pressed :
            {
                if(_action.WasPressedThisFrame())
                {
                    FireEvent();
                }
                break;
            }
            case InputType.Releaced :
            {
                if(_action.WasReleasedThisFrame())
                {
                    FireEvent();
                }
                break;
            }
        }
    }

    private void FireEvent()
    {
        switch(Type.GetTypeCode(GetActionValueType()))
        {
            case TypeCode.Single :
            {
                FireEvent(_buttonInputEvent);
                break;
            }
            case TypeCode.Object when _action.activeValueType == typeof(Vector2) :
            {
                FireEvent(_valueInputEvent);
                break;
            }
        };
    }

    private void FireEvent<T>(UnityEvent<T> @event) where T : struct
    {
        @event?.Invoke(_action.ReadValue<T>());
    }

    public Type GetActionValueType()
    {
        switch(_action.expectedControlType)
        {
            case "Vector2":
            {
                return typeof(Vector2);
            }
            default :
            {
                return typeof(float);
            }
        }
    }
}

public enum InputType
{
    IsPressing,
    Pressed,
    Releaced
}