using UnityEngine;

public class UIManager : MonoBehaviour
{
   public static UIManager instance;
    public GameObject hitUI;

    private void Awake()
    {
        instance = this;
    }

    public void InstantiateHitUI()
    {
        Instantiate(hitUI, transform);
    }
}
