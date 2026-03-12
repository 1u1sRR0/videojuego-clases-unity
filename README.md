# Proyecto Unity — Prácticas de Desarrollo de Videojuegos

Repositorio que contiene las dos prácticas realizadas en Unity donde se desarrolla un pequeño videojuego de plataformas con sistema de monedas, vidas y flujo completo de juego.

---

# Práctica 1 — Mecánicas del juego

En esta práctica se implementaron las mecánicas básicas del juego y la lógica principal.

### Funcionalidades implementadas

**Sistema de monedas**
- El jugador puede recoger monedas en el nivel.
- Las monedas desaparecen al ser recogidas.
- El número de monedas se actualiza en la interfaz.

**GameManager**
- Implementado usando patrón Singleton.
- Gestiona el estado global del juego.
- Controla monedas y vidas del jugador.
- Usa eventos para actualizar la interfaz.

**Sistema de vidas**
- El jugador tiene un número limitado de vidas.
- Al tocar zonas peligrosas pierde una vida.
- Si pierde una vida reaparece en el punto inicial.

**Respawn del jugador**
- Se guarda la posición inicial del jugador.
- Cuando recibe daño:
  - vuelve al punto de respawn
  - se resetea su velocidad.

**Zonas peligrosas**
- Objetos con collider en modo *Trigger*.
- Detectan al jugador y reducen sus vidas.

**Plataformas que caen**
- Al pisarlas esperan un pequeño tiempo y caen.
- Después de caer vuelven a su posición original.

**Interfaz de usuario**
- Contador de monedas.
- Contador de vidas.
- Actualización automática mediante eventos.

---

# Práctica 2 — Flujo completo del juego

En esta práctica se añadió el flujo completo de juego mediante escenas.

### Escenas del proyecto

- **MainMenu** → menú principal
- **SampleScene** → nivel jugable
- **Victory** → pantalla de victoria

### Menú principal
Contiene:
- Botón **Play** para comenzar el nivel.
- Botón **Exit** para cerrar el juego.

### Meta del nivel
- Objeto *Goal* al final del nivel.
- Cuando el jugador lo toca se carga la escena de victoria.

### Escena de victoria
Contiene:
- Texto indicando que el jugador ha ganado.
- Botón **Reintentar** que recarga el nivel.
- Botón **Menú** que vuelve al menú principal.

---

# Flujo completo del juego

El juego sigue el siguiente flujo:

```
MainMenu
   ↓
Play
   ↓
SampleScene (nivel)
   ↓
Recoger monedas / evitar peligros
   ↓
Goal
   ↓
Victory
```

Si el jugador pierde todas las vidas:
- se reinicia el nivel o se vuelve al menú.

---

# Autor

Proyecto realizado como parte de las prácticas de desarrollo de videojuegos en Unity.
