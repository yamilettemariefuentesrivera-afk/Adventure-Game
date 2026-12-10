# Adventure Game


Proyecto final: juego de aventura en consola hecho con C# y .NET.

El juego se construye por lecciones (Lesson 01 a Lesson 10) aplicando programación orientada a objetos: clases, interfaces, polimorfismo, encapsulación y pruebas.

=====================================================================================================

# Requisitos

- .NET SDK 10 (o superior)
- Git

=====================================================================================================

# Clonar, compilar y ejecutar

```
git clone https://github.com/yamilettemariefuentesrivera-afk/Adventure-Game.git
cd Adventure-Game
dotnet build
dotnet test
dotnet run --project src/AdventureGame
```

- `dotnet build` compila la solución.
- `dotnet test` ejecuta las pruebas.
- `dotnet run --project src/AdventureGame` inicia el juego.

=====================================================================================================

## Cómo jugar

Escribe un comando por línea, ya sea en mayuscula o minuscula.

| Comando | Qué hace |
|---|---|
| `GO <dirección>` | Te mueve por las salidas disponibles: `NORTH`, `SOUTH`, `EAST`, `WEST` |
| `LOOK` | Muestra la sala actual |
| `TAKE <objeto>` | Toma un objeto de la sala |
| `DROP <objeto>` | Deja un objeto del inventario en la sala |
| `INVENTORY` | Muestra lo que llevas encima |
| `USE <objeto>` | Usa un objeto que llevas |
| `USE <objeto> ON <objetivo>` | Usa un objeto sobre un objetivo de la sala, por ejemplo `USE WEAPON ON GOBLIN` |
| `OPEN <objeto>` | Abre una puerta o el cofre del tesoro. Si está cerrado con llave, necesitas la llave correcta para continuar |
| `INTERACT <objeto>` | Interactúa con un mecanismo especifico de la sala |
| `QUIT` | Salir del juego |

=====================================================================================================

Reglas:

- Algunas salas están oscuras. Si entras sin luz y haces algo que no sea retroceder o volver a encender la lámpara, el Grue te derrota.
- La lámpara (`Lamp`) ilumina la sala si está encendida.
- La puerta de hierro (`Iron Door`) solo se abre con la llave de hierro (`Iron Key`). La llave no se gasta.
- La palanca (`Lever`) no se puede tomar: al activarla con `INTERACT`, abre un pasaje nuevo entre dos salas.
- Un Goblin vigila la salida este de Workshop. El primer intento de pasar te deja herido (`Wounded`) y no te mueves; un segundo intento estando herido te derrota. Las demás salidas siguen siendo seguras.
- La poción (`Potion`) está en Workshop: si estás herido, `USE POTION` te cura y se consume; si estás sano, no se gasta.
- El arma (`Weapon`) está en Storage: `USE WEAPON ON GOBLIN` derrota al Goblin de la sala y abre la salida. El arma no se gasta.
- En Inner Hall hay una llave (`Chest Key`) y un cofre cerrado (`Treasure Chest`). El cofre no se puede tomar. `OPEN TREASURE CHEST` solo funciona si llevas la `Chest Key` (la `Iron Key` no sirve); al abrirlo, el tesoro (`Treasure`) aparece en la sala. La llave no se gasta.
- Ganas (`Victory`) cuando tomas el tesoro con `TAKE TREASURE`. Abrir el cofre no basta, y el juego termina al ganar.

=====================================================================================================

Ejemplo de partida ganadora:

```
GO EAST
TAKE LAMP
USE LAMP
GO NORTH
TAKE IRON KEY
GO SOUTH
OPEN IRON DOOR
GO EAST
TAKE WEAPON
INTERACT LEVER
GO NORTH
GO EAST
TAKE POTION
USE POTION
USE WEAPON ON GOBLIN
GO EAST
OPEN TREASURE CHEST
TAKE CHEST KEY
OPEN TREASURE CHEST
TAKE TREASURE
```

El primer `GO EAST` en Workshop te hiere (el Goblin te bloquea), por eso se usa la poción antes de derrotar al Goblin. El primer `OPEN TREASURE CHEST` falla porque aún no llevas la llave.
=====================================================================================================

## Estructura del repositorio

- `src/AdventureGame`: código del juego.
- `tests/AdventureGame.Tests`: proyecto de pruebas (xUnit).
- `RTM.MD`: matriz de trazabilidad de requisitos del GDD, con evidencia y estado de cada uno.
- `AdventureGame.slnx`: solución.

=====================================================================================================

## Historial por lecciones

Cada lección tiene su propia rama (`lesson-01` a `lesson-10`) y sus commits. Para ver los commits de una lección:

```
git log --oneline lesson-09..lesson-10
```

Para volver a una lección anterior y ejecutarla:

```
git switch lesson-03
dotnet test
git switch lesson-10
```

=====================================================================================================

| Lección | Tema | Estado |
|---|---|---|
| 01 | Dungeon and Player | Completa |
| 02 | Items, Take, Drop, and Inventory | Completa |
| 03 | State, Darkness, and the Grue | Completa |
| 04 | Command Refactoring | Completa |
| 05 | Lamp | Completa |
| 06 | Doors, Keys, and Locks | Completa |
| 07 | Levers and World-State | Completa |
| 08 | Goblins | Completa |
| 09 | Potions and Weapons | Completa |
| 10 | Treasure Chests and Victory | Completa |

=====================================================================================================

## Trazabilidad de requisitos

`RTM.MD` relaciona cada requisito del GDD (`AGB-FR-xxx`, `AGB-RULE-xxx`, `AGB-NFR-xxx`) con el código, las pruebas y la evidencia. Se actualiza en cada lección.

=====================================================================================================

## Pruebas

Las pruebas estan en `tests/AdventureGame.Tests` y contienen salas, jugador, objetos, comandos, la lámpara, las puertas y llaves, la palanca, el Goblin, la poción, el arma, el cofre del tesoro, la condición de victoria y las reglas de oscuridad. Actualmente existen 98 pruebas, todas pasando.