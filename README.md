# NODO con personajes de Mixamo

Proyecto de Unity 6.3 (6000.3.18f1) con Universal Render Pipeline, Input System y Cinemachine.
Versión inicial con cápsulas: https://github.com/acoello6532-debug/NODO

## Escena

`Assets/Scenes/SampleScene_V2.unity`

- Jugador: Kaya. Enemigo: Skeletonzombie.
- Caminata Strut Walking y salto Joyful Jump, con altura de 1,6 unidades.
- Las velocidades y la altura del salto se configuran en el Inspector.
- Las animaciones se controlan con el Animator: `PlayerCharacterV2.controller` y `MonsterV2.controller`, en `Assets/Version2`.

## Controles

| Acción | Teclado y mouse | Mando |
|---|---|---|
| Moverse | WASD | Stick izquierdo |
| Cámara | Mouse | Stick derecho |
| Saltar | Espacio | Botón sur |
| Correr | Shift izquierdo | Presionar stick izquierdo |

El campo **Check Ground** de `PlayerMovement` activa la comprobación de suelo del salto.

## Créditos

Personajes y animaciones de [Mixamo](https://www.mixamo.com) (Adobe).
