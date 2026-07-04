using UnityEngine;

public class Collactable : MonoBehaviour
{

    [SerializeField] public bool isRefreshment;
    public void CollectCollactable()
    {
        // This method can be expanded to include any additional logic when the collactable is collected.
        Destroy(gameObject);
    }
}
