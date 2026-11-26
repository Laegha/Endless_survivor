using Codice.CM.Client.Differences.Graphic;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(CustomLineData))]
public class CustomLineDataEditor : Editor
{
    Dictionary<Type, int> _modifierTypes = new Dictionary<Type, int>();
    SerializedProperty _tileInfo;
    SerializedProperty _lineMaterial;
    //SerializedProperty _lineWidth;
    //SerializedProperty _lineWidthMultiplier;
    SerializedProperty _lineRenderOffset;
    SerializedProperty _lineStartPointAnimation;
    SerializedProperty _lineEndPointAnimation;
    SerializedProperty _lineModifiers;

    private void OnEnable()
    {
        _tileInfo = serializedObject.FindProperty("_tileInfo");
        _lineMaterial = serializedObject.FindProperty("_lineMaterial");
        _lineRenderOffset = serializedObject.FindProperty("_lineRenderOffset");
        _lineStartPointAnimation = serializedObject.FindProperty("_lineStartPointAnimation");
        _lineEndPointAnimation = serializedObject.FindProperty("_lineEndPointAnimation");
        _lineModifiers = serializedObject.FindProperty("_lineModifiers");
        if (_lineModifiers == null)
        {
            var data = target as CustomLineData;
            data.LineModifiers = new();
        }
        _lineModifiers = serializedObject.FindProperty("_lineModifiers");

        Debug.Log(_lineModifiers + "  line modifiers");

        List<Type> modifierTypes = Utility.GetSubclassesOf(typeof(CustomLineModifierBase));
        CustomLineData lineData = (CustomLineData)target;
        modifierTypes.ForEach(type => _modifierTypes.Add(type, lineData.LineModifiers.Where(behaviour => behaviour.GetType() == type).Count()));
    }

    public override void OnInspectorGUI()
    {
        EditorGUILayout.PropertyField(_tileInfo);
        EditorGUILayout.PropertyField(_lineMaterial);
        EditorGUILayout.PropertyField(_lineRenderOffset);
        EditorGUILayout.PropertyField(_lineStartPointAnimation);
        EditorGUILayout.PropertyField(_lineEndPointAnimation);

        serializedObject.ApplyModifiedProperties();
        serializedObject.Update();
        CustomLineData lineData= (CustomLineData)target;


        EditorGUILayout.LabelField("Line Modifiers");

        lineData.LineModifiers.RemoveAll(x => x == null);
        for (int i = 0; i < lineData.LineModifiers.Count; i++)
        {
            if (_lineModifiers.arraySize <= i)
            {
                break;
            }
            SerializedProperty behaviourProp = _lineModifiers.GetArrayElementAtIndex(i);
            if (behaviourProp != null)
                EditorGUILayout.PropertyField(behaviourProp, new GUIContent(lineData.LineModifiers[i].GetType().Name), true);
        }

        //SyncBehaviourTypes(lineData);

        EditorGUILayout.BeginHorizontal();
        if (GUILayout.Button("Add Modifier"))
        {
            GenericMenu menu = new GenericMenu();
            foreach (var type in _modifierTypes)
            {
                int modifierCurrStacks = type.Value;

                var modifierMaxStacksProperty = type.Key.GetProperty("maxStacks", System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static);
                int modifierMaxStacks = modifierMaxStacksProperty == null ? 0 : (int)modifierMaxStacksProperty.GetValue(null);
                if (modifierMaxStacksProperty == null || modifierMaxStacks >= 0 && modifierMaxStacks <= modifierCurrStacks)
                    continue;

                menu.AddItem(new GUIContent(type.Key.Name), false, () =>
                {
                    CustomLineModifierBase newModifier = (CustomLineModifierBase)Activator.CreateInstance(type.Key);
                    lineData.LineModifiers.Add(newModifier);
                    _modifierTypes[type.Key]++;
                    EditorUtility.SetDirty(lineData);
                });
            }
            menu.ShowAsContext();
        }
        if (GUILayout.Button("Remove Modifier"))
        {
            GenericMenu menu = new GenericMenu();
            foreach (var modifier in lineData.LineModifiers)
            {
                menu.AddItem(new GUIContent(modifier.GetType().Name), false, () =>
                {
                    lineData.LineModifiers.Remove(modifier);
                    _modifierTypes[modifier.GetType()]--;
                    EditorUtility.SetDirty(lineData);
                });
            }
            menu.ShowAsContext();
        }
        EditorGUILayout.EndHorizontal();

        serializedObject.ApplyModifiedProperties();
        serializedObject.Update();
    }

}