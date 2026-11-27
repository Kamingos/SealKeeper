/// <summary>
/// Сервис управления логикой перемещения в пределах заданной многоугольной зоны (WanderAreaModel).
/// 
/// Общая логика работы:
/// 1. Выбор цели (ChooseNextDestination): находит случайную точку внутри зоны патрулирования, 
///    записывает её в состояние (state.Destination) и переводит агента в статус движения.
/// 2. Генерация случайной точки (GetRandomPoint): работает по принципу триангуляции веером (разбивает 
///    выпуклый многоугольник на треугольники от первой вершины c[0]).
/// 3. Равномерное распределение: сначала вычисляет общую площадь всех треугольников, затем выбирает 
///    конкретный треугольник с вероятностью, пропорциональной его площади (чтобы точки не скапливались в мелких углах).
/// 4. Точка внутри треугольника (InTriangle): смешивает координаты трех вершин со случайными 
///    весами (барицентрический метод). Квадратный корень используется для выравнивания 
///    плотности, чтобы точки не скапливались в одном углу треугольника.
/// </summary>
using Assets.Scripts.Domain_Models.AI_Movement;
using Unity.Mathematics;
using System;

namespace Assets.Scripts.Domain_Services.AI_Movement
{
    public class MovementService
    {
        private readonly System.Random _random = new(Guid.NewGuid().GetHashCode());

        public float3 ChooseNextDestination(MovementStateData state, WanderAreaModel area)
        {
            var point = GetRandomPoint(area);
            state.IsMoving = true;
            state.Destination = point;
            return point;
        }
        public void CompleteMovement(MovementStateData state) => state.IsMoving = false;

        public float3 GetRandomPoint(WanderAreaModel area)
        {
            var c = area.Corners;

            float total = 0f;
            for (int i = 1; i < c.Count - 1; i++) total += Area(c[0], c[i], c[i + 1]);

            double pick = _random.NextDouble() * total, acc = 0;
            for (int i = 1; i < c.Count - 1; i++)
            {
                acc += Area(c[0], c[i], c[i + 1]);
                if (pick <= acc || i == c.Count - 2)
                    return InTriangle(c[0], c[i], c[i + 1]);
            }
            return c[0];
        }

        private static float Area(float3 a, float3 b, float3 c)
            => math.abs((b.x - a.x) * (c.z - a.z) - (c.x - a.x) * (b.z - a.z)) * 0.5f;

        private float3 InTriangle(float3 a, float3 b, float3 c)
        {
            float r1 = (float)System.Math.Sqrt(_random.NextDouble());
            float r2 = (float)_random.NextDouble();
            return (1 - r1) * a + r1 * (1 - r2) * b + r1 * r2 * c;
        }
    }
}