using UnityEngine;
using UnityEngine.UI;

public class PatrolSpeedDisplay : MonoBehaviour
{
    [SerializeField] private PatrolVehicleController vehicle;
    [SerializeField] private Text label;

    private void Update()
    {
        if (vehicle != null && label != null)
            label.text = Mathf.RoundToInt(vehicle.SpeedKmh) + " км/ч";
    }

    public void Bind(PatrolVehicleController controller, Text textLabel)
    {
        vehicle = controller;
        label = textLabel;
    }
}
