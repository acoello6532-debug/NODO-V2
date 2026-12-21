# NODO: versiones con personajes de Mixamo

Proyecto de Unity 6.3 (6000.3.18f1) con Universal Render Pipeline, Input System y Cinemachine.
Versión inicial con cápsulas: https://github.com/acoello6532-debug/NODO

## Escenas

| | Versión 1 | Versión 2 |
|---|---|---|
| Escena | `Assets/Scenes/SampleScene.unity` | `Assets/Scenes/SampleScene_V2.unity` |
| Jugador / enemigo | Remy / Warrok | Kaya / Skeletonzombie |
| Caminata | Standard Walk | Strut Walking |
| Salto | Jumping Up, altura 1,2 | Joyful Jump, altura 1,6 |
| Archivos | `Assets/Character`, `Assets/Monster` | `Assets/Version2` |

Las dos escenas usan los mismos scripts; las velocidades y la altura del salto se configuran en el Inspector.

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
