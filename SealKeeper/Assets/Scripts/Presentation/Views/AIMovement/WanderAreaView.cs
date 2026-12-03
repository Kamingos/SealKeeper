using System.Collections.Generic;
using System.Linq;
using Unity.Mathematics;
using UnityEngine;

namespace Assets.Scripts.Presentation.Views.AIMovement
{
    public sealed class WanderAreaView : MonoBehaviour
    {
        [Tooltip("Вершины выпуклого многоугольника по порядку обхода, минимум 3")]
        [SerializeField] private Transform[] _corners;

        public IEnumerable<float3> GetCorners()
            => _corners.Select(t => (float3)t.position);

        private void OnDrawGizmos()
        {
            if (_corners == null || _corners.Length < 3) return;

            Gizmos.color = Color.green;
            for (int i = 0; i < _corners.Length; i++)
            {
                var a = _corners[i];
                var b = _corners[(i + 1) % _corners.Length];
                if (a != null && b != null)
                    Gizmos.DrawLine(a.position, b.position);
            }
        }
    }
}