# Interfaces Inteligentes: Sensores Android y Control de Personaje en Unity3D

## Estructura del Proyecto

El proyecto consta de dos escenas principales ubicadas en la carpeta `Assets/Scenes/` y está configurado para **Android** con **URP** (Universal Render Pipeline) y el **New Input System** (`Both` en *Project Settings > Player*):

1. **Escena Lectora de Sensores (Fase 1):**
   * Interfaz que detecta y muestra en tiempo real los valores de los sensores disponibles en el dispositivo móvil (`Accelerometer`, `Gyroscope`, `Gravity`, `Attitude`, `LinearAccel`, `MagneticField`, `Light`, `Proximity` y `StepCounter`).
   * Solicita los permisos necesarios en `AndroidManifest.xml` y en tiempo de ejecución (`ACTIVITY_RECOGNITION`).
2. **Escena Control de Personaje con Sensores (Fase 2):**
   * Escena 3D con un personaje de la Asset Store (`RFA_Animator`, con materiales convertidos de Built-in a URP) controlado íntegramente por los sensores del dispositivo móvil.
   * Permite orientar al personaje hacia el norte con la brújula, moverlo mediante la inclinación del acelerómetro, atacar al tocar la pantalla, saltar con un golpe vertical y gestionar su muerte/resurrección según unos límites de coordenadas GPS.

---

## Controles y Funcionamiento

### Escena 1: App Lectora de Sensores (Fase 1)
| Sensor | Dato mostrado / Comportamiento |
| :--- | :--- |
| **Accelerometer / Gravity** | Vector de aceleración y gravedad en los ejes X, Y, Z (en reposo ronda `1G`). |
| **Gyroscope / Attitude** | Velocidad angular y cuaternión de orientación del dispositivo. |
| **LinearAccel** | Aceleración lineal sin la componente gravitatoria. |
| **MagneticField (µT)** | Intensidad del campo magnético terrestre en microteslas. |
| **Light (lux)** | Nivel de iluminación ambiental. |
| **Proximity (cm)** | Sensor binario en el dispositivo de pruebas (`5 cm` libre, `0 cm` cubierto). |
| **StepCounter** | Reportado como disponible por el dispositivo, aunque permanece en `0`. |

*(Los sensores de presión, humedad y temperatura ambiente no aparecen porque el dispositivo físico no dispone de ellos).*

### Escena 2: Personaje con Sensores (Fase 2)
| Sensor / Acción | Componente | Acción |
| :---: | :--- | :--- |
| **Inclinación del móvil** | Acelerómetro (`CharacterSensorController.cs`) | Desplaza al personaje en los ejes `InputX` e `InputY` aplicando una zona muerta (`deadZone`) para mantenerlo en `Idle` si está plano. |
| **Girar sobre sí mismo** | Brújula (`Input.compass.trueHeading`) | Orienta al personaje suavemente hacia el norte geográfico en modo `Landscape Left`. |
| **Toque en pantalla** | Pantalla táctil (`Touchscreen`) | Dispara el trigger `Attack` en el `Animator`. |
| **Golpe brusco hacia arriba** | Acelerómetro (eje `Y`) | Dispara el trigger `Jump` en el `Animator` (conectado a `RFA_Jump_Start`). |
| **Salir del área GPS** | GPS (`Input.location`) | Detiene al personaje, inicia la cuenta atrás (`timeToDeath`) y activa `IsDead = true` (`Death`). Al volver dentro del área, revive automáticamente (`IsDead = false`). |

---

## Scripts Principales (`Assets/Scripts/`)

* **`SensorReader.cs`**: Lee los sensores físicos disponibles a través del New Input System, solicita el permiso `ACTIVITY_RECOGNITION` en Android y formatea los datos en un componente `TextMeshProUGUI`.
* **`CharacterSensorController.cs`**: Gestiona los permisos y arranque del GPS y la brújula, lee el acelerómetro y la pantalla táctil, y sincroniza el movimiento y las acciones con los parámetros de `RFA_Animator` (`InputX`, `InputY`, `Attack`, `Jump`, `IsDead`).
* **`AndroidManifest.xml` (`Assets/Plugins/Android/`)**: Declara los permisos de ubicación (`ACCESS_FINE_LOCATION`, `ACCESS_COARSE_LOCATION`) y actividad física (`ACTIVITY_RECOGNITION`).

---

## Demostración de la Ejecución

A continuación se muestran las mediciones y el funcionamiento de las distintas partes de la práctica:

### 1. Fase 1: Medición de Sensores en Interior
<p align="center">
  <img src="Imagenes/sensores_interior.jpeg" alt="Medición Sensores Interior" width="600">
</p>

### 3. Fase 2: Control del Personaje con Sensores y Límites GPS
#### 1. Movimiento Personaje
<p align="center">
  <img src="Gif/Movimiento.gif" alt="Demostración Control de Personaje" width="600">
</p>

#### 2. Muerte Personaje
<p align="center">
  <img src="Gif/Muerte.gif" alt="Demostración Muerte de Personaje" width="600">
</p>
