using System;
using UnityEditor;

namespace UtilityAI.EditorTools
{
    /** <summary>Adds, copies, moves and removes list entries with undo, never leaving two sharing an instance.</summary> */
    public static class ListEditing
    {
        #region Public API

        /** <summary>Adds an entry: an empty reference, or a copy of the last one that the reset then clears.</summary> */
        public static void Add(SerializedProperty list, Action<SerializedProperty> reset = null)
        {
            list.serializedObject.Update();
            var index = list.arraySize;
            list.InsertArrayElementAtIndex(index);
            var entry = list.GetArrayElementAtIndex(index);
            if (entry.propertyType == SerializedPropertyType.ManagedReference) entry.managedReferenceValue = null;
            else Detach(entry);
            reset?.Invoke(entry);
            list.serializedObject.ApplyModifiedProperties();
        }

        /** <summary>Inserts a deep copy of an entry after it.</summary> */
        public static void Duplicate(SerializedProperty list, int index, Action<SerializedProperty> copied = null)
        {
            list.serializedObject.Update();
            list.InsertArrayElementAtIndex(index);
            var entry = list.GetArrayElementAtIndex(index + 1);
            Detach(entry);
            copied?.Invoke(entry);
            list.serializedObject.ApplyModifiedProperties();
        }

        /** <summary>Removes an entry.</summary> */
        public static void Remove(SerializedProperty list, int index)
        {
            list.serializedObject.Update();
            list.DeleteArrayElementAtIndex(index);
            list.serializedObject.ApplyModifiedProperties();
        }

        /** <summary>Moves an entry to another place.</summary> */
        public static void Move(SerializedProperty list, int from, int to)
        {
            if (to < 0 || to >= list.arraySize) return;
            list.serializedObject.Update();
            list.MoveArrayElement(from, to);
            list.serializedObject.ApplyModifiedProperties();
        }

        /** <summary>Gives an option entry a new id.</summary> */
        public static void NewId(SerializedProperty option)
        {
            option.FindPropertyRelative("id").stringValue = Guid.NewGuid().ToString("N");
        }

        /** <summary>Makes an entry a new, empty option of weight 1 with its own id.</summary> */
        public static void ResetOption(SerializedProperty option)
        {
            NewId(option);
            option.FindPropertyRelative("label").stringValue = string.Empty;
            option.FindPropertyRelative("tier").intValue = 0;
            option.FindPropertyRelative("weight").floatValue = 1f;
            option.FindPropertyRelative("commitTime").floatValue = 0f;
            option.FindPropertyRelative("isFallback").boolValue = false;
            option.FindPropertyRelative("subjectStep").enumValueIndex = 0;
            option.FindPropertyRelative("childAsset").objectReferenceValue = null;
            foreach (var name in new[] { "gate", "action", "child", "subjects", "subjectWeight" })
                option.FindPropertyRelative(name).managedReferenceValue = null;
            option.FindPropertyRelative("tierBoosts").ClearArray();
            option.FindPropertyRelative("considerations").ClearArray();
            var limits = option.FindPropertyRelative("limits");
            foreach (var name in new[] { "perLifetime", "cooldownCommits", "mostInARow" })
                limits.FindPropertyRelative(name).intValue = 0;
            limits.FindPropertyRelative("cooldownSeconds").floatValue = 0f;
            limits.FindPropertyRelative("cooldownFrom").enumValueIndex = 0;
            limits.FindPropertyRelative("onlyAfter").ClearArray();
            limits.FindPropertyRelative("neverAfter").ClearArray();
        }

        #endregion

        #region Helpers

        private static void Detach(SerializedProperty property)
        {
            if (property.propertyType == SerializedPropertyType.ManagedReference)
            {
                var value = property.managedReferenceValue;
                if (value != null) property.managedReferenceValue = CloneHolder.Clone(value);
                return;
            }

            if (property.propertyType != SerializedPropertyType.Generic) return;
            var child = property.Copy();
            var end = property.GetEndProperty();
            if (!child.Next(true)) return;
            while (!SerializedProperty.EqualContents(child, end))
            {
                Detach(child.Copy());
                if (!child.Next(false)) return;
            }
        }

        #endregion
    }
}
