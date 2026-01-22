texture Texture;
sampler2D TextureSampler = sampler_state
{
    Texture = <Texture>;
};

float Threshold = 0.7;

struct VertexInput
{
    float4 Position : POSITION0;
    float4 Color : COLOR0;
    float2 TexCoord : TEXCOORD0;
};

struct PixelInput
{
    float4 Position : POSITION0;
    float4 Color : COLOR0;
    float2 TexCoord : TEXCOORD0;
};

PixelInput SpriteVertexShader(VertexInput input)
{
    PixelInput output;
    output.Position = input.Position;
    output.Color = input.Color;
    output.TexCoord = input.TexCoord;
    return output;
}

float4 SpritePixelShader(PixelInput input) : COLOR0
{
    float3 color = tex2D(TextureSampler, input.TexCoord).rgb;
    float brightness = max(color.r, max(color.g, color.b));
    float mask = saturate((brightness - Threshold) / (1.0 - Threshold));
    return float4(color * mask, 1.0) * input.Color;
}

technique Technique1
{
    pass Pass1
    {
        VertexShader = compile vs_2_0 SpriteVertexShader();
        PixelShader = compile ps_2_0 SpritePixelShader();
    }
}
