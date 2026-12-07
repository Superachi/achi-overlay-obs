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
uniform bool picture_on = false;
// Each layer has its picture twice, as one sampler can only filter one way: smooth with
// mipmaps, or pixelated. _sharp says which one is used.
uniform sampler2D picture : source_color, filter_linear_mipmap, repeat_enable;
uniform sampler2D picture_pixels : source_color, filter_nearest, repeat_enable;
uniform bool picture_sharp = false;
// Where one picture starts and how big it is drawn, in box pixels.
uniform vec2 picture_origin = vec2(0.0);
uniform vec2 picture_extent = vec2(1.0);
// 1 on an axis where the picture repeats, 0 where it is drawn once.
uniform vec2 picture_tile = vec2(0.0);

// A second picture whose see-through cuts the first, or the plain colour, into a shape.
uniform bool mask_on = false;
uniform bool mask_invert = false;
uniform sampler2D mask : source_color, filter_linear_mipmap, repeat_enable;
uniform sampler2D mask_pixels : source_color, filter_nearest, repeat_enable;
uniform bool mask_sharp = false;
uniform vec2 mask_origin = vec2(0.0);
uniform vec2 mask_extent = vec2(1.0);
uniform vec2 mask_tile = vec2(0.0);

// Quarter turns clockwise, then 1 on the axes that are mirrored.
uniform int picture_turn = 0;
uniform vec2 picture_flip = vec2(0.0);
uniform int mask_turn = 0;
uniform vec2 mask_flip = vec2(0.0);
// The radius of a blur, in pixels of the texture; 0 is sharp.
uniform float picture_blur = 0.0;
uniform float mask_blur = 0.0;

// As a 9-slice a layer fills the box: its extent is then the picture's own size, and its
// tile says which edges repeat. Borders are left, top, right, bottom.
uniform bool picture_sliced = false;
uniform vec4 picture_borders = vec4(0.0);
uniform float picture_slice_scale = 1.0;
uniform bool picture_center = true;
uniform bool mask_sliced = false;
uniform vec4 mask_borders = vec4(0.0);
uniform float mask_slice_scale = 1.0;
uniform bool mask_center = true;

#include "texture/texture_layer.gdshaderinc"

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

	vec2 point = p + half_size;
	if (picture_on) {
		vec4 pic = picture_sliced
			? sample_slices(picture, picture_pixels, picture_sharp, point, box_size, picture_extent,
				picture_borders, picture_slice_scale, picture_tile, picture_center,
				picture_blur, picture_turn, picture_flip)
			: sample_layer(picture, picture_pixels, picture_sharp, point,
				picture_origin, picture_extent, picture_tile, picture_blur, picture_turn, picture_flip);
		base = vec4(base.rgb * pic.rgb, base.a * pic.a);
	}

	if (mask_on) {
		float cut = mask_sliced
			? sample_slices(mask, mask_pixels, mask_sharp, point, box_size, mask_extent,
				mask_borders, mask_slice_scale, mask_tile, mask_center, mask_blur, mask_turn,
				mask_flip).a
			: sample_layer(mask, mask_pixels, mask_sharp, point,
				mask_origin, mask_extent, mask_tile, mask_blur, mask_turn, mask_flip).a;
		base.a *= mask_invert ? 1.0 - cut : cut;
	}

	// The incoming COLOR carries the widget's Modulate, so it is multiplied in.
	COLOR *= vec4(base.rgb, base.a * shape);
}
