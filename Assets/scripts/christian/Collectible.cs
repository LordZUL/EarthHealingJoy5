using UnityEngine;

public class Collectible : MonoBehaviour
{
    public bool isMold;

    string Id => gameObject.scene.name + "/" + gameObject.name;

    void Start()
    {
        if (Inventory.collected.Contains(Id)) Destroy(gameObject);
    }

    public void Collect()
    {
        if (Inventory.collected.Add(Id) && isMold) Inventory.moldCount++;
        Destroy(gameObject);
    }
}
