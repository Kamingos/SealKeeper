using R3;
using Unity.Mathematics;

namespace Assets.Scripts.Presentation.Views.AIMovement
{
    public interface IAIMovementView
    {
        Observable<Unit> OnNeedDestination { get; }   // пора выбрать новую точку
        Observable<Unit> OnArrived { get; }           // агент дошёл до точки
        bool MoveTo(float3 position);                 // false, если точка недостижима
        void StartPause();                            // запустить паузу перед следующей точкой
    }
}