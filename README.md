# Procedural Planet Generator
I have recently been playing these wonderful games called "Outer Wilds" and "No Man's Sky". They are magnificent and i really like playing them, 
specifically No Man's Sky's seemingly infinite planets, it is really interesting and i wanted to recreate it. 
Youtuber Sebastian lague has a really comprehensive deep dive of this system and thats where i learned from as well. Thank you sebastian. 

## What is it? 
This is a procedural planet generation "game" which allows one to fiddle around with noise parameters to generate planet geometry of various kinds. 
The defining feature can be: 
- Adjustable resolution of the planet
- Multiple Noise Layers to generate terrain details at different levels. 
- Each noise layer having in built noise layers that refine the outcome.
- <img width="1015" height="542" alt="Screenshot 2026-12-18 155527" src="https://github.com/user-attachments/assets/bf0eab43-7857-42a3-be7e-48930d02c972" />


## What issues were faced: 
First off I was very new to this style of gamedev, i felt it was very low level as the planet sphere itself was made by accounting each and every vertex of the sphere and calulating the triangles of the mesh. It was very fun to learn about this and apply concepts of maths that i found arbitrary at first to be actually practical like matrices and graph manipulation. 
<img width="1911" height="885" alt="Screenshot 2026-12-18 145038" src="https://github.com/user-attachments/assets/7476a9f2-4d59-4e6d-9b48-914c8c2d6210" />

A problem I was stuck for quite some time was the UI, it just wasnt behaving and thinking about how to present it to the player, so i gave them the free look similar to what you get while making a game in unity.
<img width="1910" height="1012" alt="Screenshot 2026-12-18 170111" src="https://github.com/user-attachments/assets/cbf18afe-afcf-4fde-b045-c5e74f98f70e" />


## How to use it: 
Heres the web playable link for it: https://ksfdev.itch.io/procedural-planet-generator
just go and fiddle around with the parameters!!



*Made by Mohd Altaaf*

