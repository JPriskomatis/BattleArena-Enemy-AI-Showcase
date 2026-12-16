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
