texture Texture;
sampler2D TextureSampler = sampler_state
{
    Texture = <Texture>;
};

float2 Direction;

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
    float2 uv = input.TexCoord;
    float4 color = tex2D(TextureSampler, uv) * 0.227027;
    color += tex2D(TextureSampler, uv + Direction * 1.384615) * 0.316216;
    color += tex2D(TextureSampler, uv - Direction * 1.384615) * 0.316216;
    color += tex2D(TextureSampler, uv + Direction * 3.230769) * 0.070270;
    color += tex2D(TextureSampler, uv - Direction * 3.230769) * 0.070270;
    return color * input.Color;
}

technique Technique1
{
    pass Pass1
    {
        VertexShader = compile vs_2_0 SpriteVertexShader();
        PixelShader = compile ps_2_0 SpritePixelShader();
    }
}
