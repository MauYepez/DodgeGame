Dodge Game
A simple, fast-paced 2D arcade game built in Unity where the player controls a square that moves horizontally to dodge an endless barrage of falling obstacles.

Gameplay
Player: A nimble square that moves left and right at the bottom of the screen.
Objective: Survive for as long as possible by avoiding falling objects.
Controls: Use the Left/Right Arrow Keys or A/D to move.
My Custom Feature: Variable Falling Speeds
To increase the challenge and unpredictability of the game, I implemented Different Falling Speeds for the obstacles:

Obstacles no longer fall at a uniform rate.
Each object spawns with a randomly assigned speed modifier (using a minSpeed and maxSpeed variables as a range to choose from in the Start() function).
