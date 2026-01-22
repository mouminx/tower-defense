texture Texture;
texture BloomTexture;
sampler2D TextureSampler = sampler_state
{
    Texture = <Texture>;
};
sampler2D BloomSampler = sampler_state
{
    Texture = <BloomTexture>;
};

float BloomIntensity = 1.1;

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
    float3 scene = tex2D(TextureSampler, input.TexCoord).rgb;
    float3 bloom = tex2D(BloomSampler, input.TexCoord).rgb * BloomIntensity;
    return float4(scene + bloom, 1.0) * input.Color;
}

technique Technique1
{
    pass Pass1
    {
        VertexShader = compile vs_2_0 SpriteVertexShader();
        PixelShader = compile ps_2_0 SpritePixelShader();
    }
}
