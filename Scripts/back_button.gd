extends Button

func _on_pressed() -> void:
	load_scene("res://Scenes/Menu.tscn")

func load_scene(path : String) -> void:
	get_tree().change_scene_to_file(path)
