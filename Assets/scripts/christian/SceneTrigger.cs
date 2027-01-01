using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneTrigger : MonoBehaviour
{
#if UNITY_EDITOR
    public UnityEditor.SceneAsset scene;

    void OnValidate()
    {
        if (scene != null) sceneName = scene.name;
    }
#endif

    [HideInInspector] public string sceneName;

    void OnTriggerEnter(Collider other)
    {
        if (other.attachedRigidbody != null && other.attachedRigidbody.CompareTag("Player"))
            SceneManager.LoadScene(sceneName);
    }
}
