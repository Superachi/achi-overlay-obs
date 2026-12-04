// Diagonal stripes for the game space. Everything between them is see-through.
shader_type canvas_item;

uniform vec4 stripe_color : source_color;
uniform float stripe_width = 24.0;

void fragment() {
	// FRAGCOORD is the pixel on screen, so scaling the widget doesn't stretch them.
	bool on_stripe = mod(FRAGCOORD.x + FRAGCOORD.y, stripe_width * 2.0) < stripe_width;
	// The incoming COLOR carries the widget's Modulate, so it is multiplied in.
	COLOR *= on_stripe ? stripe_color : vec4(0.0);
}
