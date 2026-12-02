using System;
using System.Linq;
using UnityEditor;
using UnityEditor.Rendering;
using UnityEngine;
using UnityEngine.InputSystem;

[CustomPropertyDrawer(typeof(InputEvent))]
public class InputEventEditor : PropertyDrawer
{
    private InputEvent _inputHub;
    private static readonly InputActionMap[] _maps = new InputSystem_Actions().asset.actionMaps.ToArray();
    private string[] _mapOptions = _maps.Select(a => a.name).ToArray();
    private string[] _actionOptions = _maps[0].Select(a => a.name).ToArray();

    public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
    {
        property.serializedObject.Update();

        _inputHub = property.boxedValue as InputEvent;

        var mapIndex = property.FindPropertyRelative("_mapIndex").intValue;
        var copyI = mapIndex;
        mapIndex = EditorGUILayout.Popup("カテゴリ", mapIndex, _mapOptions);

        if(mapIndex != copyI)
        {
            property.FindPropertyRelative("_mapIndex").intValue = mapIndex;
            _actionOptions = _maps[mapIndex].Select(a => a.name).ToArray();
        }

        var actionIndex = Math.Min(property.FindPropertyRelative("_actionIndex").intValue, _actionOptions.Length);
        copyI = actionIndex;
        actionIndex = EditorGUILayout.Popup("アクション", actionIndex, _actionOptions);

        if(actionIndex != copyI)
        {
            property.FindPropertyRelative("_action").boxedValue = _maps[mapIndex].ToArray()[actionIndex].Clone();
            property.FindPropertyRelative("_actionIndex").intValue = actionIndex;
        }

        EditorGUILayout.PropertyField(property.FindPropertyRelative("_inputType"));

        if(_inputHub.GetActionValueType() == typeof(float))
        {
            EditorGUILayout.PropertyField(property.FindPropertyRelative("_buttonInputEvent"));
        }
        else if(_inputHub.GetActionValueType() == typeof(Vector2))
        {
            EditorGUILayout.PropertyField(property.FindPropertyRelative("_valueInputEvent"));
        }

        EditorGUI.LabelField(position, new GUIContent($"{_mapOptions[mapIndex]}/{_actionOptions[actionIndex]}/{property.FindPropertyRelative("_inputType").GetEnumName<InputType>()}"));

        property.serializedObject.ApplyModifiedProperties();
    }
}
