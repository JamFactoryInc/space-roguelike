shader_type spatial;
render_mode depth_draw_always, unshaded;


const float LAYER_HEIGHT = 0.032;
const vec2 NEG_X = vec2(-1.0, 1);
const vec2 HALF = vec2(0.5, 0.5);

uniform float rotation;
uniform float roll;
uniform float depthOffset = 0.0;
uniform float lateralOffset = 0.2;
uniform float heightScale = 1.0;

uniform sampler2DArray textureLayers: filter_nearest, source_color;
uniform sampler2DArray aaShipLayers;


void vertex() {
	// Called for every vertex the material is visible on.
}

lowp vec2 rotateUv(lowp vec2 uv, lowp vec2 sincos) {
	lowp mat2 transform = mat2(sincos.yx * NEG_X, sincos.xy);
	lowp vec2 centeredUv = uv - HALF;
	return centeredUv * transform + HALF;
}

void fragment() {
	ALBEDO.rgb = vec3(1.0);
	lowp float parallaxOffset = sin(roll);
	lowp float parallaxRatio = cos(roll);
	
	//ivec2 texSize = textureSize(TEXTURE, 0);
	//int spriteCount = texSize.y / texSize.x;
	
	//ALPHA = 0.0;
	lowp vec4 col = COLOR;
	lowp float depth = 0.0;
	col.a = 0.0;
	
	lowp float darken = 0.0;
	lowp vec2 rotationSinCos = vec2(sin(rotation), cos(rotation));
	
	ivec3 texSize = textureSize(textureLayers, 0);
	int layerCount = texSize.z;
	
	lowp float effective_layer_height = LAYER_HEIGHT * heightScale;
		
	const float TEX_PIXEL_UV_SIZE = 1.0 / 64.0;
	
	lowp vec2 absSinCos = abs(rotationSinCos);
	lowp float rotated_tex_pixel_uv_width = (absSinCos.x + absSinCos.y) * TEX_PIXEL_UV_SIZE * 0.5;
	lowp float inv_rotated_tex_pixel_uv_width = 1.0 / rotated_tex_pixel_uv_width;
	
		
	int i = -1;
	do {
		lowp float z = float(i) + 1.0;
		lowp float texLayer = max(0.0, float(i));

		lowp float scale = parallaxRatio;
		lowp float height = z * effective_layer_height;
		
		lowp vec2 baseUv = UV - vec2(lateralOffset, 0.0);
		lowp vec2 scaledUv = (baseUv - HALF) / vec2(scale, 1.0) + HALF;
		
		lowp float layerUvOffset = (parallaxOffset) * height + lateralOffset;
		lowp vec2 offsetUv = scaledUv + vec2(layerUvOffset, 0.0);
		
		//lowp float unrotatedPixelIsPresent = texture(shipLayers, vec3(offsetUv, texLayer)).a;
		//lowp float isTopLayer = float(i == layerCount - 1);
		//lowp float texture_connect_offset = 1.0 - mod(scaledUv.x + lateralOffset, rotated_tex_pixel_uv_width) * inv_rotated_tex_pixel_uv_width;
		//texture_connect_offset *= 1.0 - unrotatedPixelIsPresent;
		//texture_connect_offset *= 1.0 - isTopLayer;
		//
		//// offset the uv to snap to the 
		//offsetUv -= vec2(texture_connect_offset, 0.0);
		
		//ALBEDO.rgb =  vec3(texture_connect_offset) + (isTopLayer) * ALBEDO.rgb;
		
		lowp vec2 unRotatedUv = offsetUv;
		
		lowp vec2 uv = rotateUv(unRotatedUv, rotationSinCos);
		
		lowp vec4 texCol = texture(textureLayers, vec3(uv, texLayer));
		
		//lowp vec4 nonParallaxTexCol = texture(shipLayers, vec3(UV, texLayer));
		
		lowp float isPixelEmpty = (1.0 - texCol.a);
		lowp float isPixelSet = texCol.a;
		
		col = col * isPixelEmpty + texCol * isPixelSet;
		depth = depth * isPixelEmpty + (z + 1.0) * isPixelSet;
		
		lowp float blurredCol = texture(aaShipLayers, vec3(uv, texLayer)).a / 3.0;
		darken = 1.0 - blurredCol * isPixelEmpty;
		
	} while (++i < layerCount);
		
	DEPTH = (depth + depthOffset / 2.0) / float(layerCount + 1) / 50.0;
	ALBEDO.rgb = ((col.a * col.rgb) + ((1.0 - col.a) * ALBEDO.rgb))  * darken;
	ALPHA = col.a;
	
	//ALBEDO.rgb = col.rgb  * darken;
	
}

//void light() {
	 //
//}
