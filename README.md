# GED_FinalExam
## Game Functionality
I made the basic player control such as moving and speed up(will explain at dirty flag section). However, I failed on creating shooting and enemy spawning and moving mechanics. Enemies can be created by clicking num 1 and 2.
## Singleton 
Singleton is used for GameManager and ScoreManager because there is only one instance is needed throuout the whole game. Meanwhile, we dont want their instance to be created every time they get called since there is many scripts depending on them. I first created a singleton script and set it as the only reference there could be by checking if the SingletonT is null and destroy whichever create that first.
## Factory
Factory is used for spawning enemies by seperating the object logic from the object. I first made a SpawnFactory script and inherit two enmies' factory from it. Also, spawn function is in the factory scripts. Finally, attach two types of factories under GameManager and spawn function get used by GameManager.
## Observer
Observer is used for score UI update. Every time an enmey get killed, score will be updated within score UI script and notify ScoreManager to update the UI text.
## State
I created three states: Enter, Tick, Exit. In the GameManager, by clicking P to pause the game and O to resume the game. Also, I moved the enemy spawning fucntion into the playing Tick to make sure when the game paused, no enemy will be created.
## Dirty Flag
Dirty flag is used for accelerating player. By clicking K, player's speed will be multipied by speed multiplier and updated when the player moves.
## Plugin
I used plugin from DOTween ( Link: https://assetstore.unity.com/packages/tools/animation/dotween-hotween-v2-27676 ). It is implemented for scale up and down the score UI for a shor time. Adding more details to the game.
