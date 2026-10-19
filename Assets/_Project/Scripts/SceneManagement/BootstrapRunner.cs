using UnityEngine;
using Zenject;

public class BootstrapRunner : MonoBehaviour
{
    private SceneLoader _sceneLoader;

    [Inject]
    public void Construct(SceneLoader sceneLoader)
    {
        _sceneLoader = sceneLoader;
        Debug.Log("SceneLoader injected successfully");
    }

    private void Start()
    {
        _sceneLoader.LoadScene("Forest");
    }
}