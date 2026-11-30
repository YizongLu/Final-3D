# GDIM 31 Final: 3D
## Devlogs
### Milestone 1
I wrote drop a item wrong that it will drop at a random position in the scene. At first, I thought the sphere is a child of katamari, so I thought that I should change the position of sphere from local coordinate to world coordinate. In Katamari.cs OnCollisionEnter method, I wrote the transform.TransformVector. However, it refers to a wrong position. So I check the document and found that transform.position is already a world coordinate but transform.localposition is local coordinate. Therefore, I don't need to change the position coordinate. 

### Milestone 2
TODO.

## Playtesting Reports
### Milestone 1
#### Report 1
The player switches between idle, walking, jumping, and kicking animations based on its current state.But movement input could make the player walking immediately, I think the kicking animation should finishes before returning to walking.

#### Report 2
I think your code working well when katamari collect items, but your katamari will move to oneside if it collide with items. It isn’t always in front of the player.

### Milestone 2
#### Report 1
TODO.

#### Report 2
TODO.

## Open-Source Assets
- [Ground textures and skybox](https://assetstore.unity.com/packages/3d/environments/landscapes/mountain-stylized-fantasy-environment-307488)
- [Quirky animals and animations](https://assetstore.unity.com/packages/3d/characters/animals/quirky-series-free-animals-pack-178235)
- [Building and RPG objects](https://assetstore.unity.com/packages/3d/environments/landscapes/rpg-poly-pack-lite-148410)
- [Dust cloud texture](https://assetstore.unity.com/packages/vfx/particles/fire-explosions/free-stylized-smoke-effects-pack-226406)
- [Sound effects](https://assetstore.unity.com/packages/audio/sound-fx/rpg-essentials-sound-effects-free-227708)
- [Jazz music](https://freesound.org/people/Mrthenoronha/sounds/518918/)