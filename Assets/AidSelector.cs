using UnityEngine;

public class AidSelector : MonoBehaviour
{
    public GameObject cprPrefab;
    public TapToPlace tapToPlace;

    public void SelectCPR()
    {
        tapToPlace.SetPrefab(cprPrefab);
    }
}