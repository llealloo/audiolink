#if !COMPILER_UDONSHARP && UNITY_EDITOR && UNITY_POST_PROCESSING_STACK_V2
using UnityEditor;
using UnityEngine;

namespace AudioLink.Editor
{
    [CustomEditor(typeof(AudioReactivePostProcessing))]
    public class AudioReactivePostProcessingEditor : AudioReactiveCommon
    {
        public override void OnInspectorGUI()
        {
            StandardReactiveEditorHeader("AudioLink Reactive Post Processing:\nAffect the Weight of a PostProcessingVolume.\nCan be used to affect Bloom, Chromatic Abberation, Ambient Occusion, Depth of Field, etc.");

            StandardReactiveEditor("Weight");

            EditorGUILayout.Space();
            EditorGUILayout.LabelField("Reactivity Settings", EditorStyles.boldLabel);

            serializedObject.Update();

            SerializedProperty fromWeightProperty = serializedObject.FindProperty(nameof(AudioReactivePostProcessing.fromWeight));
            SerializedProperty toWeightProperty = serializedObject.FindProperty(nameof(AudioReactivePostProcessing.toWeight));

            float fromWeight = fromWeightProperty.floatValue;
            float toWeight = toWeightProperty.floatValue;

            Rect rangeSliderHorizontal = EditorGUILayout.BeginHorizontal();

                Rect rangeSliderLabel = EditorGUI.PrefixLabel(rangeSliderHorizontal, new GUIContent("Weight Range"));
                rangeSliderLabel.height += 18;

                RangeSliderWithFields(rangeSliderLabel, ref fromWeight, ref toWeight);

            EditorGUILayout.EndHorizontal();

            fromWeightProperty.floatValue = fromWeight;
            toWeightProperty.floatValue = toWeight;

            serializedObject.ApplyModifiedProperties();

            EditorGUILayout.Space(20);
        }
    }
}
#endif
