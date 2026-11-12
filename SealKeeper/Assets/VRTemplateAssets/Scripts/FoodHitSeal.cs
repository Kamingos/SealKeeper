
using UnityEngine;

public class FoodHitSeal : MonoBehaviour
{
    private void OnCollisionEnter(Collision collision)
    {
        SealHappiness seal = collision.collider
            .GetComponentInParent<SealHappiness>();

        if (seal != null)
        {
            seal.IncreaseHappiness();

            Debug.Log("“юлень получил еду");

            Destroy(gameObject);
        }
    }
}
