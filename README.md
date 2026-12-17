[![Tests and Build](https://github.com/JPriskomatis/BattleArena-Enemy-AI-Showcase/actions/workflows/ci.yml/badge.svg)](https://github.com/JPriskomatis/BattleArena-Enemy-AI-Showcase/actions/workflows/ci.yml)
# BattleArena – Enemy AI & 2-Player Online Co-op


https://github.com/user-attachments/assets/9ffb9f85-5e3b-49cb-854a-14005e2de768

A gameplay-focused project developed in **Unity 6**, exploring intelligent enemy behavior through the combination of **Behavior Trees** and **Finite State Machines (FSM)** using Unity's built-in **Behavior Graph** system, and extending it into a **2-player online co-op** game with **Netcode for GameObjects**.

The goal of this project is to showcase practical AI and multiplayer implementation in a gameplay environment, focusing on decision-making, perception, combat, state-driven behavior and server-authoritative networking.

## Overview

The project is built around three connected systems:

- **Enemy AI:** Behavior Trees handle high-level decision-making, while a Finite State Machine manages distinct states such as Idle, Patrol, Investigate, Chase, Attack, Hurt, and Death.
- **Combat:** A modular, interface-based weapon and damage system driven by animation events.
- **Multiplayer:** Two players connect through a join code and fight the enemy together, with the server making every important gameplay decision.

By combining these approaches, the AI can react dynamically to its surroundings while maintaining structured and predictable behavior, both in single-player and when shared across the network.


Multiplayer Co-op Showcase using Unity's Multiplayer Play Mode



https://github.com/user-attachments/assets/8ea4666d-ee3f-4df0-af4c-9bf145ce2ae6



## AI Architecture

### Finite State Machine

The AI uses a Finite State Machine (FSM) to keep track of its current behavioral state, such as Idle, Patrol, Investigate, Chase, Attack-. These states provide a clear representation of the AI's current behavior and help organize its different behavioral modes.

```csharp
public enum AIStates
{
    Idle,
    Patrol,
    Investigate,
    Chase,
    Attack,
    Hurt,
    Death
}
```

Each state represents a different behavioral condition, providing a clear structure for managing AI behavior and transitions.

### Behavior Graph & State Management

The AI uses Unity's Behavior Graph system alongside a Finite State Machine (FSM) to manage its behavior.

The Behavior Graph handles the execution of the AI's behaviors, while the FSM determines which behavioral state should be active based on the AI's perception.

Two Blackboard variables drive the state selection:

- **TargetDetected:** Indicates whether the AI currently has visual contact with the player.
- **HeardNoise:** Indicates whether the AI has detected a sound and has a location to investigate.

Whenever either perception variable changes, the FSM evaluates the current conditions and determines the next state based on the previous state.

For example, when the AI is Idle:
- If a target is detected, it transitions to **Chase** and clears the `HeardNoise` flag.
- If no target is detected but a noise has been heard, it transitions to **Investigate**.
- If neither condition is met, it transitions to **Patrol**.

This separation allows the FSM to manage state transitions while the Behavior Graph executes the behaviors associated with each state.

<table>
  <tr>
    <td width="50%" align="center">
      <img src="https://github.com/user-attachments/assets/e1652b40-6189-414a-95df-1b4095796da5" width="100%" alt="Behavior Graph overview"/>
    </td>
    <td width="50%" align="center">
      <img src="https://github.com/user-attachments/assets/7346722a-0bfd-4bad-8328-efb0b558eb88" width="100%" alt="Behavior Graph implementation"/>
    </td>
  </tr>
</table>

## AI Perception Systems

### Perception & Noise Detection

The AI features a hearing-based perception system that allows enemies to detect player movement through emitted noise.

**Line of Sight Detection**

The `LineOfSightDetector` handles visual perception by checking whether a potential target is within the agent's field of view and detection range.

- **Field of View:** Uses a configurable horizontal viewing angle to determine whether a target is within sight.
- **Detection Range:** Casts a ray from a configurable detection height to check for targets within range.
- **Obstacle Detection:** Uses a layer mask to determine which objects can be detected and ensures obstacles block visibility.
- **Debug Visualization:** Draws detection rays and a semi-transparent Scene view cone to make the detection area easy to inspect and configure.

This allows AI agents to detect targets based on both their position and visibility, rather than simply checking distance.

<img width="1539" height="565" alt="image" src="https://github.com/user-attachments/assets/a4a883b5-741c-4711-8d64-a97df2703806" />


### Player Noise
- Generates noise when the player moves faster than their walking speed.
- Uses configurable noise radius and emission intervals.
- Detects nearby enemies using `Physics.OverlapSphereNonAlloc`.
- Sends noise information to nearby enemies.
  
<img width="1601" height="670" alt="image" src="https://github.com/user-attachments/assets/4a6f1512-67dd-480c-8d56-b027adc3ecf3" />

### Enemy Hearing
- Receives noise events and checks whether the source is within its effective hearing range.
- Uses a configurable hearing multiplier.
- Updates the Behavior Graph Blackboard with:
  - `NoisePosition`
  - `HeardNoise`

This allows enemies to investigate sounds and react to player movement, creating opportunities for stealth-oriented gameplay.

## Multiplayer (2-Player Co-op)

The project has been extended into a **2-player online co-op** experience using **Netcode for GameObjects** and Unity's **Multiplayer Services** (Sessions + Relay). It keeps the existing AI and combat systems and makes every important decision **server-authoritative**.

### Sessions & Join Codes

Players connect through Unity's **Sessions** API, which combines Lobby and Relay into a single workflow. One player hosts the game, and the other joins using a short code generated by the service.

- **Host:** Creates a private session with a maximum of two players. The session allocates a Relay server and starts Netcode as the host automatically.
- **Join Code:** The generated code is displayed to the host in a read-only field, so it can be copied and shared but not edited by mistake.
- **Client:** Enters the code to join the session, which connects them through Relay and starts Netcode as a client.
- **Authentication:** Players sign in anonymously through Unity Authentication the first time they press Host or Join, so the main menu loads instantly.
- **Session Lock:** When the host starts the match, the session is locked, so no new player can use the code to take a free slot mid-match.

```csharp
var options = new SessionOptions { MaxPlayers = maxPlayers, IsPrivate = true }
    .WithRelayNetwork();

hostSession = await MultiplayerService.Instance.CreateSessionAsync(options);
onSessionCreated?.Invoke(hostSession.Code);
```

Because all traffic goes through Relay, players can connect over the internet without port forwarding or sharing IP addresses.

### Network Authority

Each system is assigned a clear owner, balancing responsiveness for the players with server authority over gameplay outcomes.

- **Players:** Own their movement, camera and animation for responsive controls.
- **Enemy:** Spawned by the server. The Behavior Graph runs only on the server, and its health and current AI state are replicated to clients.
- **Damage & Health:** Processed on the server and stored in server-written `NetworkVariable`s, so clients can display health but never modify it.
- **Noise:** Sent to the server through an RPC, so the enemy can hear both players.
- **Player Names:** Entered in the main menu, submitted to the server and displayed above each character.

```csharp
private readonly NetworkVariable<int> netHealth =
    new(writePerm: NetworkVariableWritePermission.Server);
```

This separation prevents clients from changing values such as health directly, while keeping player input free of network delay.

### Target Selection

Players register themselves in a ScriptableObject `TargetSet` when they spawn. `DetectPlayer` iterates over it and picks the nearest valid target, automatically ignoring dead players. The `TargetSet` is covered by EditMode tests.

```csharp
public interface ITargetable
{
    bool IsTargetable { get; }
    Transform TargetTransform { get; }
}
```

Since each target decides whether it can be targeted, the enemy does not need to know anything about player health or death.

### Scene Flow & Spawning

The game is split into three scenes: `Bootstrap` → `MainMenu` → `ArenaScene`.

- **Bootstrap:** Contains the only `NetworkManager`, which persists across scenes, and then loads the main menu. Returning to the menu after a match therefore never creates a duplicate `NetworkManager`.
- **`LobbyManager`:** Tracks the connected players and only lets the host start the match once both have joined.
- **`PlayerSpawner`:** Waits until every client has loaded the arena, then spawns each player at their own spawn point with `SpawnAsPlayerObject`.
- **`EnemySpawner`:** Spawns the enemy from a prefab on the server and injects its scene references, such as patrol points, into the Behavior Graph before it is spawned.

All spawned objects are destroyed together with the arena scene, so every match starts from a clean state.

### Match Flow

The outcome of a match is decided only on the server, then shown to every player before everyone returns to the main menu.

**Victory**
- `EnemySpawner` listens for the spawned enemy's death and reports it.
- The enemy enters its Death state: it plays the death animation, ends its Behavior Graph, and disables its movement and weapon collider.

**Defeat**
- `PlayerSpawner` keeps a set of the players that are still alive, identified by client ID.
- A dead player can no longer move or act. When the set is empty, the match is lost.

**Disconnects**
- A player who disconnects is treated as down, and their partner can continue the match alone.
- Because players are stored in a set, a player who dies and then disconnects is only removed once, so defeat can never trigger while someone is still alive.
- If the host leaves, the client automatically returns to the main menu.

**Ending the Match**
- **`MatchDirector`:** The single place that decides the match is over. A guard ensures that only the first result counts, even if the enemy and the last player die at the same moment. The result is then sent to every player through an RPC.

```csharp
public void EndMatch(bool outcome)
{
    if (!IsServer || matchOver) return;

    matchOver = true;

    OutcomeRPC(outcome);

}


[Rpc(SendTo.Everyone)]
private void OutcomeRPC(bool outcome)
{
    if (outcome)
    {
        onVictory?.Invoke();
    }
    else
    {
        onDefeat?.Invoke();
    }
    StartCoroutine(ReturnAfterDelay());
}
```

- **`MatchExit`:** The single exit path. It leaves the session (which deletes it when the host leaves), shuts down Netcode and loads the main menu.

``` csharp
foreach(var session in MultiplayerService.Instance.Sessions.Values.ToList())
{
    try
    {
        await session.LeaveAsync();
    }
    catch(Exception e)
    {
        Debug.LogException(e);
    }
}

if (NetworkManager.Singleton.IsListening)
{
    NetworkManager.Singleton.Shutdown();
}
```


Routing every way a match can end through the same two components keeps the flow predictable. Victory, defeat, a disconnect and the host leaving all finish in the same, clean state.

## Combat System

The project also includes a modular combat implementation.

### Attack Handling
- Uses animation triggers to initiate attacks.
- Implements an attack cooldown based on the equipped weapon's attack speed.
- Uses animation events to control the actual damage window.

### Weapon System
- Enables and disables the weapon's attack collider during the appropriate animation frames.
- Detects targets through trigger collisions.
- Uses an `IDamageable` interface to support different damageable entities.
- Prevents the same target from receiving multiple hits during a single attack.

### Damage Interface

```csharp
public interface IDamageable
{
    public void TakeDamage(int damage);
}
```

Using an interface-based approach keeps the weapon system decoupled from specific enemy implementations and makes it easier to extend.

<img width="506" height="270" alt="image" src="https://github.com/user-attachments/assets/7dd8e087-f093-42b7-8864-ffa855785b05" />


## Testing & CI
- EditMode tests (NUnit) on perception, CameraZoom and combat rules, plus 3 PlayMode physics tests
- Gameplay logic extracted from MonoBehaviours into a separate `BattleArena.Core` assembly
- GitHub Actions + GameCI run every test on each push and PR, then build a Windows player
- Tests caught a real bug: gamepad zoom always snapped to max distance (swapped clamp bounds)
<img width="655" height="407" alt="image" src="https://github.com/user-attachments/assets/fd801fc4-2cb4-4e15-bb29-2c14e21b083d" />

## Technologies & Tools

- **Engine:** Unity 6
- **AI:** Unity Behavior Graph
- **Multiplayer:** Netcode for GameObjects, Unity Multiplayer Services (Sessions, Relay, Lobby), Unity Authentication
- **Architecture:** Behavior Trees & Finite State Machines
- **Programming Language:** C#
- **Physics:** Unity Physics & Trigger Collisions
- **Input:** Unity Input System
- **Asynchronous Operations:** UniTask
- **Data Management:** ScriptableObjects

## About

This project serves as a practical exploration of gameplay AI programming, with an emphasis on:

- Combining Behavior Trees with Finite State Machines.
- Creating modular and extensible AI systems.
- Implementing environmental perception through sound detection.
- Managing AI decision-making through Blackboard variables.
- Developing reusable combat and damage systems.
- Connecting animation events with gameplay logic.
- Extending a single-player project into a server-authoritative online co-op experience.
- Managing a complete match lifecycle, from joining a session to victory, defeat and disconnects.
