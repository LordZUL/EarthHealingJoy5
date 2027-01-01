using UnityEngine;
using UnityEngine.Events;

public class RememberState : MonoBehaviour
{
    public UnityEvent onRestore;

    string Id => gameObject.scene.name + "/" + gameObject.name;

    void Start()
    {
        if (Inventory.collected.Contains(Id)) onRestore.Invoke();
    }

    public void MarkDone() => Inventory.collected.Add(Id);
}
