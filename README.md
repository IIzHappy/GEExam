# GEExam

Singleton:
Player - single player game that contains health and position
Enemy manager - Contains enemy, wave and score information
UI manager - Ui is easily accessable

Factory:
Projectiles - Spawns projectiles for both enemies and player, attack direction and layer is decided in spawner
Enemy manager - waves and enemy type are spawned with reference to spawner (only one enemy type but more type can be created for the spawner)

Object pooling:
Projectiles - both enemy and player projectiles are the same
