
using UnityEngine;
using Unity.Mathematics;

public sealed class ConvexPolygonArea : MonoBehaviour
{
    [SerializeField] private Transform[] _corners;

    public float3[] GetCorners()
    {
        if (_corners == null || _corners.Length < 3)
            throw new System.InvalidOperationException(
                "ƒл€ области перемещени€ нужно минимум 3 вершины.");

        float3[] result = new float3[_corners.Length];

        for (int i = 0; i < _corners.Length; i++)
        {
            if (_corners[i] == null)
                throw new System.InvalidOperationException(
                    $"¬ершина области под номером {i} не назначена.");

            Vector3 position = _corners[i].position;
            result[i] = new float3(position.x, position.y, position.z);
        }

        return result;
    }

    private void OnDrawGizmos()
    {
        if (_corners == null || _corners.Length < 3)
            return;

        Gizmos.color = Color.green;

        for (int i = 0; i < _corners.Length; i++)
        {
            if (_corners[i] == null)
                continue;

            Transform next = _corners[(i + 1) % _corners.Length];

            if (next != null)
                Gizmos.DrawLine(_corners[i].position, next.position);
        }
    }
}
