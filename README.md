#  BombermanV2

> Proyecto desarrollado en **Unity** con fines educativos para aprender las bases del desarrollo de videojuegos 2D.

Este proyecto busca servir como material de apoyo para estudiantes que están comenzando con Unity. A través de él podrás comprender cómo se estructura un videojuego, cómo se organizan los recursos y cómo interactúan los distintos componentes del motor.

---

#  Objetivos del proyecto

Al estudiar este proyecto aprenderás a:

- Configurar un personaje controlable.
- Implementar movimiento mediante scripts en C#.
- Trabajar con Tilemaps para construir escenarios.
- Utilizar Layers para controlar colisiones.
- Crear y utilizar Prefabs.
- Implementar bombas y explosiones.
- Configurar enemigos.
- Organizar correctamente un proyecto de Unity.

---

#  Estructura del proyecto

El proyecto está organizado siguiendo una estructura sencilla para facilitar su comprensión.

```
Assets
│
├── Animations        → Animaciones del juego
├── Audio             → Música y efectos de sonido
├── Materials         → Materiales
├── Prefabs           → Objetos reutilizables
├── Scenes            → Escenas del juego
├── Scripts           → Código C#
├── Sprites           → Imágenes del juego
├── Tilemaps          → Recursos del escenario
└── UI                → Interfaz de usuario
```

Cada carpeta contiene únicamente archivos relacionados con una misma función.

---

#  Controles

| Tecla | Acción |
|--------|--------|
| flecha arriba | Mover arriba |
| flecha izquierda | Mover izquierda |
| fecha abajo | Mover abajo |
| fecha derecha | Mover derecha |
| Espacio | Colocar bomba |

---

#  Configuración del jugador

El jugador está compuesto por varios componentes de Unity.

## Componentes principales

- Transform
- Sprite Renderer
- Rigidbody2D
- Collider2D
- Animator
- Script Player

Cada componente cumple una función específica.

### Rigidbody2D

Permite mover físicamente al personaje.

Configuración recomendada:

- Gravity Scale = 0
- Freeze Rotation Z
- Collision Detection = Continuous

### Collider2D

Se utiliza para detectar colisiones con:

- Muros
- Bombas
- Enemigos
- Objetos

### Script Player

Controla:

- Movimiento
- Dirección del personaje
- Colocación de bombas
- Animaciones

---

#  ¿Cómo funciona el movimiento?

El movimiento se implementó mediante un script en C#.

Su funcionamiento general es:

1. Leer las teclas presionadas.
2. Obtener una dirección.
3. Multiplicar esa dirección por la velocidad.
4. Mover el Rigidbody2D.

Este método es ideal para comprender el funcionamiento básico del control de personajes antes de utilizar sistemas más avanzados.

---

#  Sistema de bombas

Las bombas utilizan un **Prefab**.

Proceso general:

1. El jugador coloca una bomba.
2. Se inicia un temporizador.
3. Al terminar el tiempo se genera una explosión.
4. La explosión destruye bloques y elimina enemigos.
5. Finalmente la bomba desaparece.

---

#  Configuración de los enemigos

Cada enemigo contiene:

- Sprite Renderer
- Rigidbody2D
- Collider2D
- Script Enemy
- Animator (opcional)

El comportamiento del enemigo depende del script asignado.

Es posible crear diferentes tipos de enemigos simplemente cambiando su lógica de movimiento.

---

#  Tilemaps

El escenario fue construido utilizando Tilemaps.

Se recomienda organizar el mapa utilizando varias capas.

Ejemplo:

```
Grid
│
├── Floor
├── Walls
├── Breakable Blocks
├── Decorations
└── Items
```

Esta organización facilita:

- Editar mapas
- Agregar nuevos niveles
- Mantener el proyecto ordenado

---

#  Uso de Layers

Las Layers permiten controlar qué objetos pueden interactuar entre sí.

Ejemplo recomendado:

| Layer | Función |
|--------|----------|
| Player | Jugador |
| Enemy | Enemigos |
| Bomb | Bombas |
| Explosion | Explosiones |
| Wall | Muros |
| Breakable | Bloques destruibles |
| Item | Objetos |

Las Layers pueden configurarse desde:

```
Edit
→ Project Settings
→ Physics 2D
```

Esto permite activar o desactivar colisiones entre distintos tipos de objetos.

---

#  Prefabs

Los Prefabs permiten reutilizar objetos.

En este proyecto se utilizan para:

- Jugador
- Bombas
- Explosiones
- Enemigos
- Objetos

Modificar un Prefab actualiza automáticamente todas sus instancias.

---

#  Scripts

Los scripts están organizados según su responsabilidad.

Ejemplo:

```
Player.cs
Control del jugador

Enemy.cs
Movimiento enemigo

Bomb.cs
Control de bombas

Explosion.cs
Generación de explosiones

GameManager.cs
Control general del juego
```

Se recomienda mantener un script por funcionalidad para facilitar el mantenimiento.

---

#  ¿Cómo estudiar este proyecto?

Si estás comenzando con Unity, se recomienda seguir este orden:

1. Abrir la escena principal.
2. Ejecutar el juego.
3. Revisar el objeto **Player**.
4. Analizar sus componentes.
5. Leer el script del jugador.
6. Revisar el Prefab de la bomba.
7. Analizar los enemigos.
8. Revisar los Tilemaps.
9. Comprender la configuración de las Layers.

Este orden permite entender el proyecto paso a paso.

---

#  Ejercicios recomendados

Una vez comprendido el funcionamiento del proyecto, intenta realizar las siguientes modificaciones.

Cambiar la velocidad del jugador.

Crear un enemigo nuevo.

Agregar un Power-Up.

Diseñar un nuevo mapa utilizando Tilemaps.

Modificar el tiempo de explosión de las bombas.

Crear un nuevo nivel.

Estos ejercicios ayudan a reforzar el aprendizaje de Unity.

---

# Recomendaciones

- Mantener organizada la carpeta **Assets**.
- Utilizar nombres descriptivos para los GameObjects.
- Crear Prefabs para objetos reutilizables.
- Utilizar Layers correctamente.
- Comentar el código cuando sea necesario.
- Realizar cambios pequeños y probar el juego con frecuencia.

---

##  Guía en Video del Juego

### 1. Explicación General del Juego
[![Explicación del juego](https://img.youtube.com/vi/2X-KpsDUn6U/maxresdefault.jpg)](https://youtu.be/2X-KpsDUn6U)
> *Video explicativo sobre las mecánicas y bases generales del juego.*

---

### 2. Guía para Principiantes (Parte 1)
[![Guía para principiantes - Parte 1](https://img.youtube.com/vi/eLM11C0NXoQ/maxresdefault.jpg)](https://youtu.be/eLM11C0NXoQ)
> *Introducción y primeros pasos orientados a jugadores principiantes.*

---

### 3. Guía para Principiantes (Parte 2)
[![Guía para principiantes - Parte 2](https://img.youtube.com/vi/x7PK_ysJYaM/maxresdefault.jpg)](https://youtu.be/x7PK_ysJYaM)
> *Segunda parte de la guía con consejos avanzados para principiantes.*
