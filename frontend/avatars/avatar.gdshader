shader_type canvas_item;

// An avatar with rounded corners: 0 is square, 1 is a circle.
uniform float roundness : hint_range(0.0, 1.0) = 1.0;
uniform vec2 box_size = vec2(64.0);

void fragment() {
	vec2 half_size = box_size * 0.5;
	float radius = roundness * min(half_size.x, half_size.y);
	vec2 q = abs((UV - 0.5) * box_size) - (half_size - vec2(radius));
	float distance_out = length(max(q, 0.0)) + min(max(q.x, q.y), 0.0) - radius;
	COLOR = texture(TEXTURE, UV);
	// One pixel of edge, so the curve is smooth.
	COLOR.a *= clamp(0.5 - distance_out, 0.0, 1.0);
}
