![AI Spawner artwork showing three androids appearing in a desert canyon](docs/ai-spawner.jpg)

# AI Spawner for Unreal Engine

Spawn a group when a player approaches and remove it when the area is clear. AI Spawner uses MassEntity to check proximity in parallel. The spawned characters are ordinary Unreal Actors, so you can keep your existing AI controllers and behavior.

[Get AI Spawner on Fab](https://www.fab.com/listings/488fc203-06d9-4ff4-ba67-4339f554a02c) · [Watch the demo](https://youtu.be/y7xAnUlk7po) · [Tutorial](https://youtu.be/B3yLLXBoKss) · [Wiki](https://github.com/Dexied/AISpawnerDemo/wiki) · [Discord](https://discord.gg/mqV52Qf)

## Run the demo

This public repository contains the example project. **The AI Spawner plugin is required separately.** The current project targets Unreal Engine 5.9 and AI Spawner 1.4.

1. Install AI Spawner for the matching engine version through Fab. If you have a project-local copy, place it at `Plugins/AISpawner/AISpawner.uplugin`. Use one installation.
2. Clone or download this repository. Generate project files for `AISpawnerDemo.uproject` and build the **AISpawnerDemoEditor** target in **Development Editor** using a compatible C++ toolchain.
3. Open the project with AI Spawner and its MassGameplay dependency enabled. The startup level is [ThirdPersonMap](Content/ThirdPerson/Maps/ThirdPersonMap.umap).
4. Select a `BP_AISpawnerActor` in the level, check its detection radius and press **Play**. Approach the spawner, then move away from both the spawn area and the characters. Allow a few seconds for the checks to run.

## Explore the Blueprints

Open [Content/AISpawnerDemo/Blueprints](Content/AISpawnerDemo/Blueprints) in the Content Browser. Start with `BP_AISpawnerActor` to see which classes trigger the encounter. Each color pairs a spawn entry with a character.

| Example | Spawn entry | Character |
| --- | --- | --- |
| [Blue](Content/AISpawnerDemo/Blueprints/Blue) | BP_BlueAISpawnerObject | BP_BlueAICharacter |
| [Green](Content/AISpawnerDemo/Blueprints/Green) | BP_GreenAISpawnerObject | BP_GreenAICharacter |
| [Red](Content/AISpawnerDemo/Blueprints/Red) | BP_RedAISpawnerObject | BP_RedAICharacter |

## Build your first encounter

1. Place an **AI Spawner Actor** in your level. Add your player character class to **Detect Actor Classes**. The player needs a dynamic collision object type with query collision enabled.
2. Create a Blueprint derived from **AI Spawner Object**. Set **AI Actor Class** to the character you want to spawn. Add an instance to **AI Spawner Objects** on the placed spawner. Add one entry per actor in the group.
3. Choose a placement method. **Spawn Point Actor** takes priority. Otherwise, enable **Use Random Nav Point in Radius** for NavMesh placement or leave it off for random XY offsets around the spawner. **AI Height** adds a vertical offset in all three modes.
4. Enable **Enable Debug** for the test. In play, yellow marks a detection check and red indicates a match. Blue marks a despawn check and orange indicates that a matching actor is keeping the group active.

### Why a guard stays in pursuit

With the native defaults, a player within 20 m activates the group. Walking 26 m from the spawner clears the central check, but a guard following 6 m behind the player still keeps the group active. Once the player is more than 10 m from every guard and outside the central area, the next clear check removes the group.

| Setting | Native default | Purpose |
| --- | ---: | --- |
| Detect Sphere Radius | 2,000 cm | Activate the encounter |
| Detect Interval | 1 s | Repeat detection while idle |
| Spawn Radius | 200 cm | NavMesh search radius or full width of the random XY area |
| Despawn Check Radius | 2,500 cm | Keep the group active around its origin |
| Despawn Check Radius Near AI | 1,000 cm | Check around each spawned actor when enabled |
| Despawn Interval | 5 s | Repeat checks while active |

The first detection check is staggered by 1–5 seconds. The first despawn check is staggered by 5–10 seconds. Blueprint and level instances can override the intervals that follow.

## Customize an entry

Override `IsReadyToSpawn` to gate an entry on a quest or gameplay condition. It runs when the group activates. For example, to keep a guard’s health between visits, store it on the **AI Spawner Object** in `NativeOnDespawnAI` before the actor is destroyed. Restore the value in `NativeOnSpawnAI`. Use `NativeOnPreSpawnAI` for initialization before deferred spawning finishes. The stored value lasts for the lifetime of the spawner object.

Spawn and despawn decisions run on the server or in standalone play. Enable replication on the spawned Actor class if clients need to see it. For optional worker-thread ticks, keep work thread-safe and dispatch gameplay changes through `AsyncGameThreadEvent`.

## Troubleshooting

- **Nothing appears** — Check the detection class, collision settings, spawn entries and `IsReadyToSpawn`. For navigation placement, press **P** in the editor and verify that the search area overlaps the NavMesh.
- **The group stays active** — Check for other matching actors near the spawner or any member of the group. Temporarily disable **Make Despawn Check Near AI** to isolate the central check.
- **Missing plugin on startup** — Check the engine version and plugin location before opening or resaving the example Blueprints.

The plugin descriptor lists Win64, Linux and Mac. Linux and Mac builds remain unverified.

© 2027 Dexied Games · Sultan Sultanov
