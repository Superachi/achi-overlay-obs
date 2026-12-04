// Frosted glass: shows what is behind, blurred and tinted, in the shape of what the
// node draws. Reads the screen at a smaller mipmap and takes a few samples around,
// so that it costs the same at any strength.
shader_type canvas_item;
render_mode blend_mix;

uniform sampler2D screen : hint_screen_texture, repeat_disable, filter_linear_mipmap;
// The radius, in screen pixels.
uniform float blur = 24.0;
// 0 is only the blur, 1 only the colour of what is drawn.
uniform float tint = 0.7;

const int SAMPLES = 32;
// Turning by this between samples spreads them evenly over the disc.
const float GOLDEN_ANGLE = 2.39996323;

void fragment() {
	// Mipmap pixels about as far apart as the samples, so there are no gaps.
	float lod = log2(max(blur / 2.5, 1.0));
	vec3 behind = vec3(0.0);
	float total = 0.0;

	for (int i = 0; i < SAMPLES; i++) {
		// 0 in the middle of the disc, 1 at its edge.
		float distance_out = sqrt((float(i) + 0.5) / float(SAMPLES));
		float angle = float(i) * GOLDEN_ANGLE;
		vec2 offset = vec2(cos(angle), sin(angle)) * distance_out * blur;
		// Closer samples count for more.
		float weight = exp(-2.0 * distance_out * distance_out);

		behind += textureLod(screen, SCREEN_UV + offset * SCREEN_PIXEL_SIZE, lod).rgb * weight;
		total += weight;
	}

	// The alpha stays: it holds the shape, such as rounded corners, and any fading.
	COLOR.rgb = mix(behind / total, COLOR.rgb, tint);
}
