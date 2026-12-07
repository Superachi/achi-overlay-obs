// The blur of a layer, included by texture_layer.gdshaderinc, whose functions it uses.
// A few samples spread over a disc, of a smaller mipmap, so it costs the same at any
// strength. blur is the radius in pixels of the texture.

const int BLUR_SAMPLES = 48;
// Turning by this between samples spreads them evenly over the disc.
const float GOLDEN_ANGLE = 2.39996323;

// A sample's place in a disc of radius 1 (xy) and how much it counts (z): closer ones more.
vec3 blur_sample(int i) {
	// 0 in the middle of the disc, 1 at its edge.
	float distance_out = sqrt((float(i) + 0.5) / float(BLUR_SAMPLES));
	float angle = float(i) * GOLDEN_ANGLE;
	return vec3(vec2(cos(angle), sin(angle)) * distance_out,
		exp(-2.0 * distance_out * distance_out));
}

// Mipmap pixels about as far apart as the samples, so there are no gaps; smaller ones still
// if the picture is shown that small.
float blur_level(float blur, vec2 size, vec2 slope_x, vec2 slope_y) {
	return max(log2(max(blur / 2.5, 1.0)),
		log2(max(length(slope_x * size), length(slope_y * size))));
}

// Added up with the alpha multiplied in, so see-through pixels don't add their colour.
vec4 weighed(vec4 pixel, float weight) {
	return vec4(pixel.rgb * pixel.a, pixel.a) * weight;
}

vec4 averaged(vec4 sum, float total) {
	return vec4(sum.rgb / max(sum.a, 0.0001), sum.a / max(total, 0.0001));
}

// The picture around a point of it as drawn. On an axis that doesn't tile the samples stay
// inside the picture, or the far edge would show.
vec4 read_blurred(sampler2D tex, vec2 at, vec2 slope_x, vec2 slope_y, float blur, vec2 tiles,
		int turn, vec2 flip) {
	vec2 size = drawn_size(tex, turn);
	float lod = blur_level(blur, size, slope_x, slope_y);
	vec2 edge = min(0.5 * exp2(ceil(lod)) / size, vec2(0.5));
	vec4 sum = vec4(0.0);
	float total = 0.0;

	for (int i = 0; i < BLUR_SAMPLES; i++) {
		vec3 disc = blur_sample(i);
		vec2 spot = at + disc.xy * blur / size;
		if (tiles.x < 0.5)
			spot.x = clamp(spot.x, edge.x, 1.0 - edge.x);
		if (tiles.y < 0.5)
			spot.y = clamp(spot.y, edge.y, 1.0 - edge.y);

		sum += weighed(textureLod(tex, file_place(spot, turn, flip), lod), disc.z);
		total += disc.z;
	}

	return averaged(sum, total);
}

// The same for a 9-slice, as the box shows it: every sample is a place in the box, which
// then finds its own piece. So neither the repeats of a tiled piece nor the borders between
// pieces leave a seam. at and room are in pixels of the picture, as in sample_slices.
vec4 read_blurred_slices(sampler2D tex, vec2 at, vec2 room, vec2 whole, vec4 borders,
		vec2 tiles, bool center, vec2 slope_x, vec2 slope_y, float blur, int turn, vec2 flip) {
	vec2 size = drawn_size(tex, turn);
	float lod = blur_level(blur, size, slope_x, slope_y);
	// Half a mipmap pixel, in pixels of the picture.
	vec2 texel = 0.5 * exp2(ceil(lod)) / size * whole;
	vec2 radius = blur * whole / size;
	vec4 sum = vec4(0.0);
	float total = 0.0;

	for (int i = 0; i < BLUR_SAMPLES; i++) {
		vec3 disc = blur_sample(i);
		vec2 spot = clamp(at + disc.xy * radius, vec2(0.0), room);
		bool middle_x;
		bool middle_y;
		vec4 x = slice_axis(spot.x, room.x, whole.x, borders.x, borders.z, tiles.x > 0.5, middle_x);
		vec4 y = slice_axis(spot.y, room.y, whole.y, borders.y, borders.w, tiles.y > 0.5, middle_y);
		// A middle that isn't drawn adds nothing.
		if (!center && middle_x && middle_y)
			continue;

		vec2 low = vec2(x.z, y.z);
		vec2 high = vec2(x.w, y.w);
		vec2 edge = min(texel, max(high - low, vec2(0.0)) * 0.5);
		vec2 place = clamp(vec2(x.x, y.x), low + edge, high - edge) / whole;
		sum += weighed(textureLod(tex, file_place(place, turn, flip), lod), disc.z);
		total += disc.z;
	}

	return averaged(sum, total);
}
