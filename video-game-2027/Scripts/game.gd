extends Node2D

@onready var pause_menu = $"Practice-Player/Pause Menu"
var pause = false

# Called every frame. 'delta' is the elapsed time since the previous frame.
func _process(delta: float) -> void:
	if Input.is_action_just_pressed("pause"):
		pauseMenu()
	
func pauseMenu():
	if pause:
		pause_menu.hide()
		Engine.time_scale = 1
	else:
		pause_menu.show()
		Engine.time_scale = 0
		
	pause=!pause
	


	


func _on_menu_but_pressed() -> void:
	pause_menu.show()
	Engine.time_scale = 0
