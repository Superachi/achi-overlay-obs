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

// A layer's picture at a point of the box, in box pixels, with the see-through in alpha.
// The picture is turned clockwise by turn quarters, then mirrored where flip is 1.
// Repeating is left to the sampler, which keeps the mipmap choice seamless. An axis that
// doesn't tile shows nothing outside the picture, and keeps off the far edge.
vec4 sample_layer(sampler2D smooth_tex, sampler2D sharp_tex, bool sharp, vec2 point,
		vec2 origin, vec2 extent, vec2 tiles, int turn, vec2 flip) {
	vec2 uv = (point - origin) / extent;
	vec2 slope_x = dFdx(uv);
	vec2 slope_y = dFdy(uv);
	// Half a texel of the mip level that is sampled, which is wider than the first one when
	// the picture is shown smaller than it is: or the far edge bleeds in at the near one.
	vec2 size = vec2(textureSize(smooth_tex, 0));
	if (turn == 1 || turn == 3)
		size = size.yx;
	float level = max(0.0, log2(max(length(slope_x * size), length(slope_y * size))));
	vec2 texel = min(0.5 * exp2(level) / size, vec2(0.5));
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

	vec2 mirror = vec2(1.0) - 2.0 * flip;
	at = unturned((at - 0.5) * mirror, turn) + 0.5;
	slope_x = unturned(slope_x * mirror, turn);
	slope_y = unturned(slope_y * mirror, turn);
	vec4 pic = sharp ? textureGrad(sharp_tex, at, slope_x, slope_y)
		: textureGrad(smooth_tex, at, slope_x, slope_y);
	return vec4(pic.rgb, pic.a * inside.x * inside.y);
}
