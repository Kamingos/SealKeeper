using System;
using System.Collections.Generic;
using System.Linq;
using Unity.Mathematics;

namespace Assets.Scripts.Domain_Models.AI_Movement
{
    public sealed class WanderAreaModel
    {
        private readonly float3[] _corners;
        public IReadOnlyList<float3> Corners => _corners;

        public WanderAreaModel(IEnumerable<float3> corners)
        {
            _corners = corners.ToArray();
            if (_corners.Length < 3)
                throw new ArgumentException("Нужно минимум 3 вершины", nameof(corners));
        }
    }
}