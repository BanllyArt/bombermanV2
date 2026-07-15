# BombermanV2

Proyecto desarrollado en Unity para la materia de Desarrollo de Videojuegos.

## Objetivo

El objetivo del proyecto es comprender los fundamentos del desarrollo de videojuegos 2D utilizando Unity.

## Funcionalidades implementadas

- Movimiento del jugador
- Sistema de bombas
- Explosiones
- Enemigos
- Recolección de objetos
- Menú principal
- Victoria y derrota

## Estructura del proyecto

Assets/
│
├── Scripts
├── Sprites
├── Prefabs
├── Scenes
├── Audio
└── Animations

# los tilemaps
es como usar un pincel para poder dibujar en el escenario. es mas comodo de usar enves de colocar un sprite uno por uno y asi poder dibujar un mapa completo

# los layers
en la version de unity 6.1 hay esa opcion o configuracion de poder hacer que los objetos detecten las capas de colision, por ejemplo al entrar al enemigo
en el inspector, debemos colocar dos layers, el del mapa y los ladrillos del juego, y asi el enemigo no saldra disparado o no se saldra del mapa,
ojo, esos layers deben llamarse al igual que le le esta llamando el enemigo para que detecte las capas
