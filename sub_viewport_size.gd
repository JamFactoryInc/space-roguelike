extends SubViewport

@onready var parent: SubViewportContainer = $".."
@onready var root_node: Control = $"/root/Space"
@onready var window : Window = get_window()

func _process(_delta: float) -> void:
#	size = parent.size
	var window_viewport_size: float = root_node.get_viewport().get_visible_rect().size.x as float
	var scale_ratio: float =  window.size.x as float / window_viewport_size

#	parent.stretch_shrink = scale_ratio
#	size = parent.size * scale_ratio
#	size_2d_override = parent.scale
#	parent.scale = Vector2.ONE * 1.0 / scale_ratio
	
	print("Window: %s, Viewport: %s, scale: %s" % [window.size, root_node.get_viewport().get_visible_rect(), scale_ratio])
#	print(parent.size)
	
