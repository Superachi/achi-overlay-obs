// One image of a Surface: how surface.gdshader reads it, for the picture and the mask alike.
// "Drawn" is the picture as it shows, turned and mirrored; "file" is the picture as stored.

// Turns a direction a quarter turn at a time, from drawn to file: the opposite of the
// clockwise turn the picture shows.
vec2 unturned(vec2 v, int turn) {
	if (turn == 1)
		return vec2(v.y, -v.x);
	if (turn == 2)
		return -v;
	if (turn == 3)
		return vec2(-v.y, v.x);
	return v;
}

// The size of the texture as it shows.
vec2 drawn_size(sampler2D tex, int turn) {
	vec2 size = vec2(textureSize(tex, 0));
	return turn == 1 || turn == 3 ? size.yx : size;
}

// Half a texel of the mip level that is sampled, as part of the picture. It is wider than
// the first one when the picture is shown smaller than it is: or the far edge bleeds in
// at the near one.
vec2 half_texel(vec2 size, vec2 slope_x, vec2 slope_y) {
	float level = max(0.0, log2(max(length(slope_x * size), length(slope_y * size))));
	return min(0.5 * exp2(level) / size, vec2(0.5));
}

// Where a point of the picture as drawn is in the file, which is turned clockwise by turn
// quarters, then mirrored where flip is 1.
vec2 file_place(vec2 at, int turn, vec2 flip) {
	return unturned((at - 0.5) * (vec2(1.0) - 2.0 * flip), turn) + 0.5;
}

// One axis of a 9-slice, all in pixels of the picture: at is the place in a box of length
// room, whole the picture's length, begin and end its borders. Gives the place in the
// picture, how fast it moves along with at, and the piece it is in (from, to).
// middle is true between the borders. Tiling fits whole tiles, so none is cut off.
vec4 slice_axis(float at, float room, float whole, float begin, float end, bool tile,
		out bool middle) {
	middle = false;
	if (at < begin)
		return vec4(at, 1.0, 0.0, begin);
	if (at >= room - end)
		return vec4(whole - (room - at), 1.0, whole - end, whole);

	middle = true;
	float source = max(whole - begin - end, 0.0);
	float space = max(room - begin - end, 0.0001);
	if (tile && source > 0.0) {
		float count = max(1.0, floor(space / max(source, 1.0) + 0.5));
		float length_of_one = space / count;
		return vec4(begin + fract((at - begin) / length_of_one) * source, source / length_of_one,
			begin, whole - end);
	}

	return vec4(begin + (at - begin) * source / space, source / space, begin, whole - end);
}

#include "texture_blur.gdshaderinc"

// The picture at a point of it as drawn. Blurred, it is always read smoothly.
vec4 read_picture(sampler2D smooth_tex, sampler2D sharp_tex, bool sharp, vec2 at,
		vec2 slope_x, vec2 slope_y, float blur, vec2 tiles, int turn, vec2 flip) {
	if (blur > 0.0)
		return read_blurred(smooth_tex, at, slope_x, slope_y, blur, tiles, turn, flip);

	vec2 mirror = vec2(1.0) - 2.0 * flip;
	vec2 uv = file_place(at, turn, flip);
	vec2 dx = unturned(slope_x * mirror, turn);
	vec2 dy = unturned(slope_y * mirror, turn);
	return sharp ? textureGrad(sharp_tex, uv, dx, dy) : textureGrad(smooth_tex, uv, dx, dy);
}

// A layer's picture at a point of the box, in box pixels, with the see-through in alpha.
// Repeating is left to the sampler, which keeps the mipmap choice seamless. An axis that
// doesn't tile shows nothing outside the picture, and keeps off the far edge.
vec4 sample_layer(sampler2D smooth_tex, sampler2D sharp_tex, bool sharp, vec2 point,
		vec2 origin, vec2 extent, vec2 tiles, float blur, int turn, vec2 flip) {
	vec2 uv = (point - origin) / extent;
	vec2 slope_x = dFdx(uv);
	vec2 slope_y = dFdy(uv);
	vec2 texel = half_texel(drawn_size(smooth_tex, turn), slope_x, slope_y);
	vec2 inside = vec2(1.0);
	vec2 at = uv;
	if (tiles.x < 0.5) {
		inside.x = step(0.0, uv.x) * step(uv.x, 1.0);
		at.x = clamp(uv.x, texel.x, 1.0 - texel.x);
	}
	if (tiles.y < 0.5) {
		inside.y = step(0.0, uv.y) * step(uv.y, 1.0);
		at.y = clamp(uv.y, texel.y, 1.0 - texel.y);
	}

	vec4 pic = read_picture(smooth_tex, sharp_tex, sharp, at, slope_x, slope_y, blur, tiles,
		turn, flip);
	return vec4(pic.rgb, pic.a * inside.x * inside.y);
}

// A layer drawn as a 9-slice that fills the box: the corners keep their shape, the edges
// and middle stretch or tile. whole is the picture's size as drawn, borders left, top, right
// and bottom in its pixels, and scale how much bigger than that it is drawn.
vec4 sample_slices(sampler2D smooth_tex, sampler2D sharp_tex, bool sharp, vec2 point, vec2 box,
		vec2 whole, vec4 borders, float scale, vec2 tiles, bool center, float blur, int turn,
		vec2 flip) {
	vec2 at = point / scale;
	vec2 room = box / scale;
	bool middle_x;
	bool middle_y;
	vec4 x = slice_axis(at.x, room.x, whole.x, borders.x, borders.z, tiles.x > 0.5, middle_x);
	vec4 y = slice_axis(at.y, room.y, whole.y, borders.y, borders.w, tiles.y > 0.5, middle_y);

	// From the smooth place in the box, as the place in the picture jumps between pieces.
	vec2 rate = vec2(x.y, y.y) / whole;
	vec2 slope_x = dFdx(at) * rate;
	vec2 slope_y = dFdy(at) * rate;
	// Kept half a texel inside its piece, so neighbours don't bleed into it.
	vec2 low = vec2(x.z, y.z);
	vec2 high = vec2(x.w, y.w);
	vec2 edge = min(half_texel(drawn_size(smooth_tex, turn), slope_x, slope_y) * whole,
		max(high - low, vec2(0.0)) * 0.5);
	vec2 place = clamp(vec2(x.x, y.x), low + edge, high - edge) / whole;

	vec4 pic = blur > 0.0
		? read_blurred_slices(smooth_tex, at, room, whole, borders, tiles, center, slope_x,
			slope_y, blur, turn, flip)
		: read_picture(smooth_tex, sharp_tex, sharp, place, slope_x, slope_y, 0.0, vec2(0.0),
			turn, flip);
	float shown = !center && middle_x && middle_y ? 0.0 : 1.0;
	return vec4(pic.rgb, pic.a * shown);
}
