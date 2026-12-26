sampler TextureSampler : register(s0);

float uTime;
float uSpeed;
float uWidth;
float uIntensity;

float4 Shine(float4 color : COLOR0,
             float2 uv : TEXCOORD0) : COLOR0
{
    float4 pixel = tex2D(TextureSampler, uv);

    float position = frac(uTime * uSpeed) * 2.0 - 0.3;

    float distance = abs(uv.x + uv.y * 0.4 - position);

    float shine = 1.0 - smoothstep(0.0, uWidth, distance);

    pixel.rgb = lerp(
        pixel.rgb,
        float3(1.0, 1.0, 1.0) * pixel.a,
        shine * uIntensity
    );

    return pixel * color;
}

technique Technique1
{
    pass ShinePass
    {
        PixelShader = compile ps_3_0 Shine();
    }
}