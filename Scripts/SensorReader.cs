using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.Android;
using UnityEngine.InputSystem;
using Gyroscope = UnityEngine.InputSystem.Gyroscope;

public class SensorReader : MonoBehaviour
{
    public TextMeshProUGUI outputText;

    void Start()
    {
        if (!Permission.HasUserAuthorizedPermission("android.permission.ACTIVITY_RECOGNITION"))
        {
            Permission.RequestUserPermission("android.permission.ACTIVITY_RECOGNITION");
        }
    }

    void OnEnable()
    {
        if (Accelerometer.current != null) InputSystem.EnableDevice(Accelerometer.current);
        if (Gyroscope.current != null) InputSystem.EnableDevice(Gyroscope.current);
        if (GravitySensor.current != null) InputSystem.EnableDevice(GravitySensor.current);
        if (AttitudeSensor.current != null) InputSystem.EnableDevice(AttitudeSensor.current);
        if (LinearAccelerationSensor.current != null) InputSystem.EnableDevice(LinearAccelerationSensor.current);
        if (MagneticFieldSensor.current != null) InputSystem.EnableDevice(MagneticFieldSensor.current);
        if (LightSensor.current != null) InputSystem.EnableDevice(LightSensor.current);
        if (PressureSensor.current != null) InputSystem.EnableDevice(PressureSensor.current);
        if (ProximitySensor.current != null) InputSystem.EnableDevice(ProximitySensor.current);
        if (HumiditySensor.current != null) InputSystem.EnableDevice(HumiditySensor.current);
        if (AmbientTemperatureSensor.current != null) InputSystem.EnableDevice(AmbientTemperatureSensor.current);
        if (StepCounter.current != null) InputSystem.EnableDevice(StepCounter.current);
    }

    void OnDisable()
    {
        if (Accelerometer.current != null) InputSystem.DisableDevice(Accelerometer.current);
        if (Gyroscope.current != null) InputSystem.DisableDevice(Gyroscope.current);
        if (GravitySensor.current != null) InputSystem.DisableDevice(GravitySensor.current);
        if (AttitudeSensor.current != null) InputSystem.DisableDevice(AttitudeSensor.current);
        if (LinearAccelerationSensor.current != null) InputSystem.DisableDevice(LinearAccelerationSensor.current);
        if (MagneticFieldSensor.current != null) InputSystem.DisableDevice(MagneticFieldSensor.current);
        if (LightSensor.current != null) InputSystem.DisableDevice(LightSensor.current);
        if (PressureSensor.current != null) InputSystem.DisableDevice(PressureSensor.current);
        if (ProximitySensor.current != null) InputSystem.DisableDevice(ProximitySensor.current);
        if (HumiditySensor.current != null) InputSystem.DisableDevice(HumiditySensor.current);
        if (AmbientTemperatureSensor.current != null) InputSystem.DisableDevice(AmbientTemperatureSensor.current);
        if (StepCounter.current != null) InputSystem.DisableDevice(StepCounter.current);
    }

    void Update()
    {
        StringBuilder sb = new StringBuilder();

        if (Accelerometer.current != null)
            sb.AppendLine($"Accelerometer: {Accelerometer.current.acceleration.ReadValue()}");
        if (Gyroscope.current != null)
            sb.AppendLine($"Gyroscope: {Gyroscope.current.angularVelocity.ReadValue()}");
        if (GravitySensor.current != null)
            sb.AppendLine($"Gravity: {GravitySensor.current.gravity.ReadValue()}");
        if (AttitudeSensor.current != null)
            sb.AppendLine($"Attitude: {AttitudeSensor.current.attitude.ReadValue()}");
        if (LinearAccelerationSensor.current != null)
            sb.AppendLine($"LinearAccel: {LinearAccelerationSensor.current.acceleration.ReadValue()}");
        if (MagneticFieldSensor.current != null)
            sb.AppendLine($"MagneticField (µT): {MagneticFieldSensor.current.magneticField.ReadValue()}");
        if (LightSensor.current != null)
            sb.AppendLine($"Light (lux): {LightSensor.current.lightLevel.ReadValue()}");
        if (PressureSensor.current != null)
            sb.AppendLine($"Pressure (hPa): {PressureSensor.current.atmosphericPressure.ReadValue()}");
        if (ProximitySensor.current != null)
            sb.AppendLine($"Proximity (cm): {ProximitySensor.current.distance.ReadValue()}");
        if (HumiditySensor.current != null)
            sb.AppendLine($"Humidity (%): {HumiditySensor.current.relativeHumidity.ReadValue()}");
        if (AmbientTemperatureSensor.current != null)
            sb.AppendLine($"Temperature (°C): {AmbientTemperatureSensor.current.ambientTemperature.ReadValue()}");
        if (StepCounter.current != null)
            sb.AppendLine($"Steps: {StepCounter.current.stepCounter.ReadValue()}");

        outputText.text = sb.ToString();
    }
}
