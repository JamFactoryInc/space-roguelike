shader_type spatial;
render_mode unshaded;

varying vec4 custom_data;

void vertex() {
	custom_data = INSTANCE_CUSTOM;
	
}

void fragment() {
	ALBEDO = vec3(1.0, 0.0, 0.0);
	ALPHA = 1.0;
	
}

//void light() {
	// Called for every pixel for every light affecting the material.
	// Uncomment to replace the default light processing function with this one.
//}
