// A rectangle with rounded corners, as a fill or an outline, with an optional gradient.
// Everything is measured in the rectangle's own pixels, so scaling the widget scales it.
shader_type canvas_item;

uniform vec2 box_size = vec2(100.0);
// Top left, top right, bottom right, bottom left.
uniform vec4 radii = vec4(0.0);
// 0 fills the whole box, above it only a border of this width, inside the edge.
uniform float outline_width = 0.0;
// Colours with their see-through already in the alpha.
uniform vec4 start_color : source_color = vec4(1.0);
uniform vec4 end_color : source_color = vec4(1.0);
// Where the colour runs to, as a unit vector. Zero means no gradient.
uniform vec2 direction = vec2(0.0);
// A picture the colours are multiplied into: the colours then are its mask and tint.
uniform bool textured = false;
// Its filtering is the surface's TextureFilter: smooth with mipmaps, or pixelated.
uniform sampler2D picture : source_color, repeat_enable;
// Where one picture starts and how big it is drawn, in box pixels.
uniform vec2 picture_origin = vec2(0.0);
uniform vec2 picture_extent = vec2(1.0);
// 1 on an axis where the picture repeats, 0 where it is drawn once.
uniform vec2 tile = vec2(0.0);
// 1 on an axis where the picture is mirrored in the box. The colours stay.
uniform vec2 flip = vec2(0.0);

// Distance to the edge in pixels: negative inside.
float box_distance(vec2 p, vec2 half_size, vec4 r) {
	float radius = p.x > 0.0 ? (p.y > 0.0 ? r.z : r.y) : (p.y > 0.0 ? r.w : r.x);
	vec2 q = abs(p) - half_size + radius;
	return min(max(q.x, q.y), 0.0) + length(max(q, 0.0)) - radius;
}

// 1 inside, 0 outside, smooth over about a pixel on screen.
float coverage(float distance_to_edge) {
	float soft = max(fwidth(distance_to_edge), 0.0001);
	return clamp(0.5 - distance_to_edge / soft, 0.0, 1.0);
}

void fragment() {
	vec2 half_size = box_size * 0.5;
	vec2 p = UV * box_size - half_size;
	float d = box_distance(p, half_size, radii);

	float shape = coverage(d);
	if (outline_width > 0.0)
		shape = clamp(shape - coverage(d + outline_width), 0.0, 1.0);

	vec4 base = start_color;
	if (length(direction) > 0.0) {
		// How far across the box, along the direction, where its corners are 0 and 1.
		float extent = dot(abs(direction), box_size);
		float t = clamp(dot(p, direction) / extent + 0.5, 0.0, 1.0);
		// Mixed with the alpha multiplied in, so fading out doesn't turn the colour grey.
		vec4 mixed = mix(vec4(start_color.rgb * start_color.a, start_color.a),
			vec4(end_color.rgb * end_color.a, end_color.a), t);
		base = vec4(mixed.a > 0.0 ? mixed.rgb / mixed.a : vec3(0.0), mixed.a);
	}

	if (textured) {
		vec2 mirrored = p * mix(vec2(1.0), vec2(-1.0), flip);
		vec2 uv = (mirrored + half_size - picture_origin) / picture_extent;
		// Repeating is left to the sampler, which keeps the mipmap choice seamless. An axis
		// that doesn't tile shows nothing outside the picture, and keeps off the far edge.
		vec2 texel = 0.5 / vec2(textureSize(picture, 0));
		vec2 inside = vec2(1.0);
		vec2 at = uv;
		if (tile.x < 0.5) {
			inside.x = step(0.0, uv.x) * step(uv.x, 1.0);
			at.x = clamp(uv.x, texel.x, 1.0 - texel.x);
		}
		if (tile.y < 0.5) {
			inside.y = step(0.0, uv.y) * step(uv.y, 1.0);
			at.y = clamp(uv.y, texel.y, 1.0 - texel.y);
		}
		vec4 pic = textureGrad(picture, at, dFdx(uv), dFdy(uv));
		base = vec4(base.rgb * pic.rgb, base.a * pic.a * inside.x * inside.y);
	}

	// The incoming COLOR carries the widget's Modulate, so it is multiplied in.
	COLOR *= vec4(base.rgb, base.a * shape);
}
