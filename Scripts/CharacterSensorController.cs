using System.Collections;
using UnityEngine;
using UnityEngine.Android;
using UnityEngine.InputSystem;

public class CharacterSensorController : MonoBehaviour
{
    [Header("Referencias")]
    public Animator animator;

    [Header("Movimiento (Acelerómetro)")]
    public float speed = 5f;
    public float deadZone = 0.1f;

    [Header("Brújula")]
    public float rotationSmoothSpeed = 5f;

    [Header("Límites GPS (ajusta a tu zona de pruebas)")]
    public float minLat = 28.4810f;
    public float maxLat = 28.4840f;
    public float minLon = -16.3230f;
    public float maxLon = -16.3200f;
    public float timeToDeath = 5f;

    [Header("Salto (pico vertical)")]
    public float jumpThreshold = 1.5f;
    public float jumpCooldown = 0.8f;

    private float outOfBoundsTimer = 0f;
    private float lastJumpTime = -10f;
    private bool isOutOfBounds = false;

    IEnumerator Start()
    {
        Screen.orientation = ScreenOrientation.LandscapeLeft;

        if (!Permission.HasUserAuthorizedPermission(Permission.FineLocation))
        {
            Permission.RequestUserPermission(Permission.FineLocation);
            yield return new WaitForSeconds(1f);
        }

        if (Input.location.isEnabledByUser)
        {
            Input.location.Start();
            Input.compass.enabled = true;
        }
    }

    void OnEnable()
    {
        if (Accelerometer.current != null)
            InputSystem.EnableDevice(Accelerometer.current);
    }

    void OnDisable()
    {
        if (Accelerometer.current != null)
            InputSystem.DisableDevice(Accelerometer.current);
    }

    void Update()
    {
        HandleCompass();
        HandleGPSBounds();

        if (!isOutOfBounds)
        {
            HandleMovement();
            HandleActions();
        }
    }

    private void HandleCompass()
    {
        float heading = Input.compass.trueHeading;
        Quaternion targetRotation = Quaternion.Euler(0f, -heading, 0f);
        transform.rotation = Quaternion.Slerp(
            transform.rotation,
            targetRotation,
            Time.deltaTime * rotationSmoothSpeed
        );
    }

    private void HandleGPSBounds()
    {
        if (Input.location.status != LocationServiceStatus.Running)
            return;

        float lat = Input.location.lastData.latitude;
        float lon = Input.location.lastData.longitude;

        bool inside = (lat >= minLat && lat <= maxLat && lon >= minLon && lon <= maxLon);

        if (!inside)
        {
            isOutOfBounds = true;
            outOfBoundsTimer += Time.deltaTime;

            animator.SetFloat("InputX", 0f);
            animator.SetFloat("InputY", 0f);

            if (outOfBoundsTimer >= timeToDeath)
                animator.SetBool("IsDead", true);
        }
        else if (isOutOfBounds)
        {
            isOutOfBounds = false;
            outOfBoundsTimer = 0f;
            animator.SetBool("IsDead", false);
        }
    }

    private void HandleMovement()
    {
        if (Accelerometer.current == null) return;

        Vector3 accel = Accelerometer.current.acceleration.ReadValue();

        float InputX = accel.x;
        float InputY = -accel.z; // Invertido respecto al dispositivo

        if (Mathf.Abs(InputX) < deadZone) InputX = 0f;
        if (Mathf.Abs(InputY) < deadZone) InputY = 0f;

        Vector3 move = new Vector3(InputX, 0f, InputY);
        transform.Translate(move * speed * Time.deltaTime, Space.Self);

        animator.SetFloat("InputX", InputX);
        animator.SetFloat("InputY", InputY);
    }

    private void HandleActions()
    {
        // Attack al tocar la pantalla
        if (Touchscreen.current != null && Touchscreen.current.primaryTouch.press.wasPressedThisFrame)
        {
            animator.SetTrigger("Attack");
        }

        // Jump con un pico brusco en el eje vertical
        if (Accelerometer.current != null && Time.time - lastJumpTime > jumpCooldown)
        {
            Vector3 accel = Accelerometer.current.acceleration.ReadValue();
            if (accel.y > jumpThreshold)
            {
                animator.SetTrigger("Jump");
                lastJumpTime = Time.time;
            }
        }
    }
}
