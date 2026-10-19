using UnityEngine;
using Zenject;

public class PlayerInteractor : MonoBehaviour
{
    [Header("Interaction")]
    [SerializeField] private Camera _camera;
    [SerializeField] private float _distance = 3f;
    [SerializeField] private LayerMask _mask;

    private InteractionUI _interactionUI;
    private IInputService _inputService;
    private InteractionDetector _detector;

    [Inject]
    public void Construct(IInputService inputService, InteractionUI interactionUI)
    {
        _inputService = inputService;
        _interactionUI = interactionUI;
    }

    private void Start()
    {
        _detector = new InteractionDetector(_camera, _distance, _mask);
    }

    private void Update()
    {
        if (!_inputService.IsGameplayInputEnabled) return;
        CheckInteraction();
    }

    private void CheckInteraction()
    {
        IInteractable target = _detector.Detect();
        if (target == null)
        {
            _interactionUI.Hide();
            return;
        }

        _interactionUI.Show(target.GetPrompt());
        if (_inputService.IsInteractPressed)
        {
            target.Interact();
        }
    }
}