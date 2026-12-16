# Maze Escape AI

This is my GMPR2010 final project part 2.

You control the player with WASD or arrow keys. The blue companion
follows you in the maze. To finish the level, both of you need to
stand in the EXIT area at the same time. If you go there alone,
the sign will show WAIT, so you need to wait for the companion.

## How to run

Open `Assets/Scenes/Maze Escape.unity` in Unity 6000.4.12f1, then press Play.

- WASD / Arrow Keys - move
- P - show / hide paths
- R - restart

## The three agents

- Pursuer (red) - it walks to random search points. When it sees
  the player, it will chase the player.
- Patrol Guard (orange) - it patrols between three points and stops
  a little at each point. If it sees the player, it leaves the patrol route.
- Companion (blue) - it follows the player. If an enemy comes close,
  it runs to the safe area first, and comes back after the enemy leaves.

The two enemies use the same states: Roam, Chase, Search, Return.
The companion uses Idle, Follow, Flee and Regroup.

## Code

All scripts are in `Assets/Scripts`.

- `States` - the state machine and all the states
- `Navigation` - grid and A* pathfinding
- `Perception` - check if the enemy can see the player
- `Player` - input and movement
- `Exit` - check both characters are in the exit

For navigation I used A* on a grid. The grid uses Physics.CheckBox
to find the walls, and the agents move along the path node by node.
