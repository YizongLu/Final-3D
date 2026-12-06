# GDIM 31 Final: 3D
## Devlogs
### Milestone 1

I wrote drop a item wrong that it will drop at a random position in the scene. At first, I thought the sphere is a child of katamari, so I thought that I should change the position of sphere from local coordinate to world coordinate. In Katamari.cs OnCollisionEnter method, I wrote the transform.TransformVector. However, it refers to a wrong position. So I check the document and found that transform.position is already a world coordinate but transform.localposition is local coordinate. Therefore, I don't need to change the position coordinate. 

### Milestone 2

At first I don't know how to add obstacles. I searched for NavMesh Documentation. I learned that I have to add Nav Mesh Obstacle to the obstacle buildings. 

When I added explosion VFX and sound effect in to scene, at first, they only play when I start the game and keep looping during the game. So I search for VFX playing, they said that I have to save the explosion VFX and sound effect as prefabs, and I have to uncheck Play on Awake and Loop. Then, I have to Instantiate them when the game should play explosion VFX and sound effect and destroy VFX after it finished. And I have to make sure NPC game object destory after explosion VFX and sound effect finished.

## Playtesting Reports
### Milestone 1
#### Report 1
The player switches between idle, walking, jumping, and kicking animations based on its current state.But movement input could make the player walking immediately, I think the kicking animation should finishes before returning to walking.

#### Report 2
I think your code working well when katamari collect items, but your katamari will move to oneside if it collide with items. It isn’t always in front of the player.

### Milestone 2
#### Report 1
I think your cat movement is good. I can kick everything and explode everything, but sometimes I cannot jump on the ground. And the animation stuck after I kick. I think you should fix that.

#### Report 2
I think everything is ok except the drop part. I think your items drop too high above katamari. I didn't even feel the item eject from katamari. 

## Open-Source Assets
- [Ground textures and skybox](https://assetstore.unity.com/packages/3d/environments/landscapes/mountain-stylized-fantasy-environment-307488)
- [Quirky animals and animations](https://assetstore.unity.com/packages/3d/characters/animals/quirky-series-free-animals-pack-178235)
- [Building and RPG objects](https://assetstore.unity.com/packages/3d/environments/landscapes/rpg-poly-pack-lite-148410)
- [Dust cloud texture](https://assetstore.unity.com/packages/vfx/particles/fire-explosions/free-stylized-smoke-effects-pack-226406)
- [Sound effects](https://assetstore.unity.com/packages/audio/sound-fx/rpg-essentials-sound-effects-free-227708)
- [Jazz music](https://freesound.org/people/Mrthenoronha/sounds/518918/)