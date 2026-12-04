// Blurs an image, from a few samples of a smaller mipmap, so that it costs the
// same at any strength. The node's texture filter has to use mipmaps.
shader_type canvas_item;

// The radius, in pixels of the original file.
uniform float blur = 0.0;

const int SAMPLES = 48;
// Turning by this between samples spreads them evenly over the disc.
const float GOLDEN_ANGLE = 2.39996323;

// The widget's Modulate, which setting COLOR would otherwise lose.
varying vec4 tint;

void vertex() {
	tint = COLOR;
}

void fragment() {
	// Mipmap pixels about as far apart as the samples, so there are no gaps.
	float lod = log2(max(blur / 2.5, 1.0));
	vec3 color = vec3(0.0);
	float alpha = 0.0;
	float total = 0.0;

	for (int i = 0; i < SAMPLES; i++) {
		// 0 in the middle of the disc, 1 at its edge.
		float distance_out = sqrt((float(i) + 0.5) / float(SAMPLES));
		float angle = float(i) * GOLDEN_ANGLE;
		vec2 offset = vec2(cos(angle), sin(angle)) * distance_out * blur;
		// Closer samples count for more.
		float weight = exp(-2.0 * distance_out * distance_out);

		vec4 pixel = textureLod(TEXTURE, UV + offset * TEXTURE_PIXEL_SIZE, lod);
		// Weighted by alpha, so see-through pixels don't add their colour.
		color += pixel.rgb * pixel.a * weight;
		alpha += pixel.a * weight;
		total += weight;
	}

	COLOR = vec4(color / max(alpha, 0.0001), alpha / total) * tint;
}
