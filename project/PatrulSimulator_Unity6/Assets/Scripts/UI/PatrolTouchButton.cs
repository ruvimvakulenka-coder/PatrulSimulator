using UnityEngine;
using UnityEngine.EventSystems;

public class PatrolTouchButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler
{
    public enum Control { Forward, Reverse, Left, Right, Brake }
    [SerializeField] private Control control;
    private PatrolVehicleController vehicle;

    public void Bind(PatrolVehicleController controller) => vehicle = controller;

    public void OnPointerDown(PointerEventData eventData) => Apply(true);
    public void OnPointerUp(PointerEventData eventData) => Apply(false);
    public void OnPointerExit(PointerEventData eventData) => Apply(false);

    private void Apply(bool pressed)
    {
        if (vehicle == null) return;
        switch (control)
        {
            case Control.Forward: vehicle.SetThrottle(pressed ? 1f : 0f); break;
            case Control.Reverse: vehicle.SetThrottle(pressed ? -1f : 0f); break;
            case Control.Left: vehicle.SetSteering(pressed ? -1f : 0f); break;
            case Control.Right: vehicle.SetSteering(pressed ? 1f : 0f); break;
            case Control.Brake: vehicle.SetBrake(pressed); break;
        }
    }

    public void Configure(Control value, PatrolVehicleController controller)
    {
        control = value;
        vehicle = controller;
    }
}
