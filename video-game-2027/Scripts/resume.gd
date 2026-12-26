extends Button

@onready var main = get_tree().current_scene




func _on_quit_pressed() -> void:
	get_tree().quit()



func _on_resume_pressed() -> void:
	main.pauseMenu()
