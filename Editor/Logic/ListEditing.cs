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

        /** <summary>Makes an entry a new option, as constructed, with its own id.</summary> */
        public static void ResetOption(SerializedProperty option)
        {
            option.boxedValue = Activator.CreateInstance(option.boxedValue.GetType());
            NewId(option);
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
