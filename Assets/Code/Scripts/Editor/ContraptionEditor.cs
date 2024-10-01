using Project;
using Project.Contraption;
using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(Contraption))]
public class ContraptionEditor : Editor
{
    private Contraption _contraption;
    private bool _editMode = false;

    private void OnEnable()
    {
        _contraption = (Contraption)target;
    }

    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();

        // Button to toggle edit mode
        _editMode = GUILayout.Toggle(_editMode, "Enable Cube Edit Mode");

        if (_editMode)
        {
            EditorGUILayout.HelpBox("Edit mode enabled: Move cubes using the scene view arrows", MessageType.Info);
        }

        if (GUILayout.Button("Update Grid Positions"))
        {
            _contraption.SetCubeGridPositions();
            EditorUtility.SetDirty(target);
        }
    }

    private void OnSceneGUI()
    {
        if (!_editMode) return;

        foreach (Transform child in _contraption.transform)
        {
            if (child.TryGetComponent(out Cube cube))
            {
                EditorGUI.BeginChangeCheck();

                // Display move handles at the grid position
                Vector3 newPosition = Handles.PositionHandle(child.position, Quaternion.identity);

                // Manually create custom rotation sliders for CubeRotation (X, Y, Z)
                CubeRotation currentRotation = cube.Rotation;

                // Show GUI for rotation sliders
                RotationAngle newXRotation = ShowRotationHandle("X Rotation", currentRotation.X, child.position, Vector3.right);
                RotationAngle newYRotation = ShowRotationHandle("Y Rotation", currentRotation.Y, child.position, Vector3.up);
                RotationAngle newZRotation = ShowRotationHandle("Z Rotation", currentRotation.Z, child.position, Vector3.forward);

                CubeRotation newRotation = new(newXRotation, newYRotation, newZRotation);

                // Snap the position to the grid
                newPosition = SnapToGrid(newPosition);

                // Convert newPosition to a local position
                newPosition = _contraption.transform.InverseTransformPoint(newPosition);

                if (EditorGUI.EndChangeCheck())
                {
                    Undo.RecordObject(cube, "Move Cube");

                    Vector3Int newGridPos = Vector3Int.RoundToInt(newPosition / Constants.CUBE_SIZE);
                    cube.GridPosition = newGridPos;
                    cube.Rotation = newRotation;

                    cube.UpdateTransform();
                    EditorUtility.SetDirty(cube);
                }
            }
        }

        // Draw the origin of the contraption (0,0,0) of the contraption grid as three axes
        Handles.color = Color.red;
        Handles.DrawSolidDisc(_contraption.transform.position, _contraption.transform.up, 0.1f);
    }

    private RotationAngle ShowRotationHandle(string label, RotationAngle currentAngle, Vector3 position, Vector3 axis)
    {
        // Display a rotation handle that works in 90-degree increments (aligned with RotationAngle)
        EditorGUI.BeginChangeCheck();

        // We use Euler angles to modify the current rotation visually in the editor
        Quaternion rotation = Quaternion.Euler((int)currentAngle * 90f * axis); // Convert to degrees
        Quaternion newRotation = Handles.Disc(rotation, position, axis, Constants.CUBE_SIZE, true, 15f); // 15 degrees snapping for visual handle

        if (EditorGUI.EndChangeCheck())
        {
            // Calculate how much the rotation changed, and adjust the RotationAngle accordingly
            float deltaAngle = Quaternion.Angle(rotation, newRotation);

            if (deltaAngle > 45f) // To avoid small inaccuracies, we check if delta exceeds 45° (1/2 of 90°)
            {
                // Clockwise or counterclockwise? Positive or negative?
                Vector3 cross = Vector3.Cross(rotation * Vector3.forward, newRotation * Vector3.forward);
                float dot = Vector3.Dot(cross, axis);
                if (dot > 0)
                {
                    // Clockwise -> Increase angle
                    currentAngle = (RotationAngle)(((int)currentAngle + 1) % 4); // Wrap around 0-3
                }
                else
                {
                    // Counterclockwise -> Decrease angle
                    currentAngle = (RotationAngle)(((int)currentAngle + 3) % 4); // Wrap around
                }
            }
        }

        return currentAngle;
    }

    private Vector3 SnapToGrid(Vector3 position)
    {
        float gridSize = Constants.CUBE_SIZE;
        return new Vector3(
            Mathf.Round(position.x / gridSize) * gridSize,
            Mathf.Round(position.y / gridSize) * gridSize,
            Mathf.Round(position.z / gridSize) * gridSize
        );
    }
}
