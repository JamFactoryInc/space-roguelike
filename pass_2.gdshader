shader_type spatial;
render_mode unshaded, depth_draw_always;



uniform sampler2D depth_tex: hint_depth_texture;

void vertex() {
	// Called for every vertex the material is visible on.
}

void fragment() {
	//ALBEDO = vec3(1.0, 1.0, 1.0);

	ALBEDO = vec3(1.0, 0.0, 0.0);
	DEPTH = 0.5;
	ALPHA = 1.0;// ceil(depth);
}

//void light() {
	// Called for every pixel for every light affecting the material.
	// Uncomment to replace the default light processing function with this one.
//}
