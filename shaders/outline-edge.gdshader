shader_type spatial;
//render_mode cull_front;
render_mode depth_draw_always;

uniform float outline_thickness = 0.05;
uniform vec4 outline_color : source_color = vec4(0.0, 0.0, 0.0, 1.0);

void vertex() {
	//NORMAL = normalize(NORMAL);
    //VERTEX += NORMAL * outline_thickness;
	VERTEX += vec3(outline_thickness, outline_thickness, outline_thickness);
}

void fragment() {
    ALBEDO = outline_color.rgb;
}
