#if UNITY_EDITOR

using UnityEditor;
using Visometry.VisionLib.SDK.Core.Details;

namespace Visometry.VisionLib.SDK.Examples
{
    [CustomEditor(typeof(DistanceMeasurement))]
    public class DistanceMeasurementEditor : Editor
    {
        private DistanceMeasurement distanceMeasurement;

        private void OnEnable()
        {
            this.distanceMeasurement = this.serializedObject.targetObject as DistanceMeasurement;
        }

        public override void OnInspectorGUI()
        {
            this.distanceMeasurement.GetSceneIssues().Draw();

            DrawDefaultInspector();

            this.serializedObject.ApplyModifiedProperties();
        }
    }
}

#endif
