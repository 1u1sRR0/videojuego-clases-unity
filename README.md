# First Person Shooter (FPS) – Práctica 3

## Descripción

Este proyecto consiste en el desarrollo de un prototipo de videojuego en primera persona (FPS) utilizando Unity. El jugador puede desplazarse por el escenario, apuntar, disparar y enfrentarse a enemigos que reaccionan dinámicamente a su presencia.

El objetivo principal del juego es eliminar todos los enemigos presentes en la escena para alcanzar la condición de victoria.

---

## Funcionalidades implementadas

### 1. Control del jugador (First Person Controller)
- Movimiento con teclas WASD
- Salto con la tecla Espacio
- Control de cámara con el ratón:
  - Movimiento horizontal: rota el jugador
  - Movimiento vertical: rota la cámara (limitado con clamp)
- Sistema de físicas mediante Rigidbody
- Detección de suelo para permitir salto

### 2. Sistema de disparo
- Implementado mediante Raycast
- Disparo en dirección forward de la cámara/arma
- Detección de impactos con objetos
- Aplicación de daño a enemigos mediante el sistema de vida

### 3. Sistema de enemigos

#### Enemy (Base)
- Uso de NavMeshAgent
- Persecución constante del jugador
- Actualización continua del destino

#### EnemyFast
- Mayor velocidad de movimiento
- Mayor rango de detección
- Hereda comportamiento del enemigo base

#### EnemyPatrol
- Movimiento entre puntos de patrulla
- Cambio de comportamiento:
  - Patrulla cuando el jugador está lejos
  - Persecución cuando el jugador entra en rango

### 4. Sistema de vida (Health)
- Sistema reutilizable para jugador y enemigos
- Método TakeDamage(int amount)
- Comportamiento:
  - Enemigos: se destruyen al llegar a 0 de vida
  - Jugador: pierde vidas y respawnea
- Integración con GameManager

### 5. Sistema de daño
- Los enemigos infligen daño al jugador mediante colisiones
- Sistema de cooldown para evitar daño continuo excesivo

### 6. Respawn del jugador
- Reaparición en un punto inicial tras perder vida
- Reinicio de velocidad y rotación

### 7. Interfaz de usuario (UI)
- Visualización de:
  - Vida del jugador
  - Monedas (opcional)
- Implementación mediante Canvas y TextMeshPro
- Actualización dinámica con script UIUpdater

### 8. Sistema de victoria
- Condición: eliminar todos los enemigos
- Detección mediante GameObject.FindGameObjectsWithTag("Enemy")
- Al cumplirse:
  - Carga de la escena Victory
  - Visualización del mensaje "¡HAS GANADO!"

### 9. GameManager
- Gestión global del juego:
  - Vidas
  - Monedas
  - Estado del juego
- Control de:
  - Respawn del jugador
  - Reinicio de escena
  - Condición de victoria

---

## Estructura del proyecto

### Scripts principales
- PlayerControllerFPS
- ShootRaycast
- Enemy
- EnemyFast
- EnemyPatrol
- EnemyDamage
- Health
- GameManager
- UIUpdater

### Escenas
- MainScene: escena principal jugable
- Victory: escena de victoria

---

## Requisitos técnicos

- Unity 6 (6000.x LTS o compatible)
- Uso de:
  - Rigidbody
  - Collider
  - NavMesh
  - Raycast
  - UI (Canvas + TextMeshPro)

---

## Instrucciones de uso

1. Abrir el proyecto en Unity
2. Cargar la escena MainScene
3. Ejecutar el juego (Play)
4. Eliminar todos los enemigos para completar el objetivo

---

## Estado del proyecto

Proyecto completamente funcional que cumple con todos los requisitos de la práctica:
- Movimiento FPS
- Sistema de disparo
- IA de enemigos
- Sistema de vida
- Interfaz
- Condición de victoria

---

## Autor

Proyecto desarrollado como parte de la práctica de desarrollo de videojuegos en Unity.
