shader_type canvas_item;

const float LAYER_HEIGHT = 0.032;

uniform int layerCount;
uniform sampler2DArray shipLayers: filter_nearest;

const int MAX_WEAPON_COUNT = 8;
const float BASE_WEAPON_SHRINK = 1.0;

const vec2 NEG_X = vec2(-1.0, 1);
const vec2 HALF = vec2(0.5, 0.5);

uniform lowp float roll = 0.0;

uniform int weaponCount;
uniform sampler2DArray weaponTextures: filter_nearest;
// pos.x, pos.y, rotation (rad), layer
uniform vec4[MAX_WEAPON_COUNT] weaponData;

lowp vec2 rotateUv(lowp vec2 uv, lowp float angle) {
	lowp vec2 sincos = vec2(sin(angle), cos(angle));
	lowp mat2 transform = mat2(sincos.yx * NEG_X, sincos.xy);
	lowp vec2 centeredUv = uv - HALF;
	return centeredUv * transform + HALF;
}

void fragment() {
	lowp float parallaxOffset = sin(roll);
	lowp float parallaxRatio = cos(roll);

	//ivec2 texSize = textureSize(TEXTURE, 0);
	//int spriteCount = texSize.y / texSize.x;

	COLOR.a = 0.0;
	lowp vec4 col = COLOR;

	int i = -1;
	do {
		lowp float z = float(i) + 1.0;
		lowp float texLayer = max(0.0, float(i));

		lowp float scale = parallaxRatio;
		lowp float height = z * LAYER_HEIGHT;
		lowp vec2 scaledUv = (UV - HALF) / vec2(scale, 1.0) + HALF;
		lowp vec2 uv = scaledUv + vec2(parallaxOffset * height, 0.0);
		lowp vec4 texCol = texture(shipLayers, vec3(uv, texLayer));

		for (int w = 0; w < weaponCount; ++w) {
			vec4 weaponDatum = weaponData[w];
			vec2 weaponPos = weaponDatum.xy;
			float weaponRot = weaponDatum.z;
			float weaponLayer = weaponDatum.w;
			vec2 weaponUv = uv - weaponPos;
			vec2 scaledWeaponUv = (weaponUv - HALF) * BASE_WEAPON_SHRINK + HALF;
			vec2 rotatedWeaponUv = rotateUv(scaledWeaponUv, weaponRot);
			vec4 weaponCol = texture(weaponTextures, vec3(rotatedWeaponUv,weaponLayer));

			float drawWeapon = weaponCol.a * max(float(int(weaponLayer) == i), float(int(weaponLayer) == i + 1));

			col = drawWeapon * weaponCol + (1.0 - drawWeapon) * col;
		}

		lowp float isPixelEmpty = (1.0 - texCol.a);
		lowp float isPixelSet = texCol.a;

		col = col * isPixelEmpty + texCol * isPixelSet;
	} while (++i < layerCount);

	//for (int i = -1; i < layerCount; ++i) {
		//lowp float z = float(i) + 1.0;
		//lowp float texLayer = max(0.0, float(i));
//
		//lowp float scale = parallaxRatio;
		//lowp float height = z * LAYER_HEIGHT;
		//lowp vec2 scaledUv = (UV - HALF) / vec2(scale, 1.0) + HALF;
		//lowp vec2 uv = scaledUv + vec2(parallaxOffset * height, 0.0);
		//lowp vec4 texCol = texture(shipLayers, vec3(uv, texLayer));
		//
		////for (int w = 0; w < weaponCount; ++w) {
			////vec2 weaponPos = weaponPositions[w];
			////float weaponRot = weaponRotations[w];
			////int weaponLayer = weaponLayers[w];
			////vec2 weaponUv = uv - weaponPos;
			////vec2 scaledWeaponUv = (weaponUv - HALF) * BASE_WEAPON_SHRINK + HALF;
			////vec2 rotatedWeaponUv = rotateUv(scaledWeaponUv, weaponRot);
			////vec4 weaponCol = texture(weaponTextures, vec3(rotatedWeaponUv, float(weaponLayer)));
			////
			////float drawWeapon = weaponCol.a * max(float(weaponLayer == i), float(weaponLayer == i + 1));
			////
			////col = drawWeapon * weaponCol + (1.0 - drawWeapon) * col;
		////}
		//
		//lowp float isPixelEmpty = (1.0 - texCol.a);
		//lowp float isPixelSet = texCol.a;
		//
		//col = col * isPixelEmpty + texCol * isPixelSet;
	//}

	COLOR = col;
}
