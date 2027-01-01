// Rock for caves and mines: the pictures are laid on from three sides (triplanar), so nothing stretches and no face shows an edge.
// The texture coordinates say what a spot is (the bake keeps them, vertex colours it does not): u 0..1 how open to light, 1..2 the hillside's own rock takes over; v +1 floor, 0 rock, -1 ore.
import sbox.surface.v1;


public struct CaveLayer
{
	[Channel( Mask.RGB, Inputs.Color )] Texture2D Color;
	[Process( Inputs.Roughness, ImageOp.Inverse ), InputDefault( Inputs.Roughness, 0.5, 0.5, 0.5 ), Channel( Mask.RGBA, ChannelOp.HemiOctIsoRoughness, Inputs.Normal, Inputs.Roughness )] Texture2D Normal;
	[Order( 80 ), ParameterKey( "g_flTintColor" ), Color] float3 TintColor = 1;
	[Order( 90 ), ParameterKey( "g_flMetres" ), Range( 0.5, 20 )] float Metres = 5;
}

[VertexLayout( VertexLayout.Common )]
public struct IronvaleCave : ISurface
{
	[Sampler( Filter.Anisotropic, Address.Wrap )] SamplerState g_CaveFiltering;

	typealias Varyings = NoVaryings;

	[Group( "Rock", 10 )] CaveLayer A;
	[Group( "Floor", 20 )] CaveLayer B;
	[Group( "Hillside", 25 )] CaveLayer C;
	[Group( "Ore", 30 ), Color] float3 OreColor = float3( 0.30, 0.52, 0.42 );
	[Group( "Ore", 30 ), Color] float3 RustColor = float3( 0.62, 0.36, 0.20 );


	static float Hash( float3 p )
	{
		p = frac( p * 0.3183099 + 0.1 );
		p *= 17.0;
		return frac( p.x * p.y * p.z * ( p.x + p.y + p.z ) );
	}

	static float Noise( float3 x )
	{
		float3 i = floor( x );
		float3 f = frac( x );
		f = f * f * ( 3.0 - 2.0 * f );
		return lerp( lerp( lerp( Hash( i ), Hash( i + float3( 1, 0, 0 ) ), f.x ), lerp( Hash( i + float3( 0, 1, 0 ) ), Hash( i + float3( 1, 1, 0 ) ), f.x ), f.y ),
			lerp( lerp( Hash( i + float3( 0, 0, 1 ) ), Hash( i + float3( 1, 0, 1 ) ), f.x ), lerp( Hash( i + float3( 0, 1, 1 ) ), Hash( i + float3( 1, 1, 1 ) ), f.x ), f.y ), f.z );
	}

	static float3 Tangent( float4 n )
	{
		float2 d = float2( n.r + n.g - 1.00392163, n.r - n.g );
		return normalize( float3( d, 1.0 - abs( d.x ) - abs( d.y ) ) );
	}

	// One side of the projection. U and V are the world directions in which the picture runs right and down.
	void Side( CaveLayer layer, float weight, float2 uv, float2 dx, float2 dy, float3 u, float3 v, inout float3 color, inout float3 bend, inout float rough )
	{
		if ( weight < 0.004 ) return;
		float4 c = layer.Color.SampleGrad( g_CaveFiltering, uv, dx, dy );
		float4 n = layer.Normal.SampleGrad( g_CaveFiltering, uv, dx, dy );
		// The same picture again, larger and turned, breaks up the repetition.
		float4 far = layer.Color.SampleGrad( g_CaveFiltering, float2( uv.y, -uv.x ) * 0.31 + 0.37, float2( dx.y, -dx.x ) * 0.31, float2( dy.y, -dy.x ) * 0.31 );
		float3 t = Tangent( n );
		// and once more much smaller: grain for close up
		float4 grain = layer.Color.SampleGrad( g_CaveFiltering, uv * 4.3 + 0.19, dx * 4.3, dy * 4.3 );
		float4 gn = layer.Normal.SampleGrad( g_CaveFiltering, uv * 4.3 + 0.19, dx * 4.3, dy * 4.3 );
		t = normalize( t + float3( Tangent( gn ).xy * 0.35, 0 ) );
		float3 mixed = lerp( c.rgb, far.rgb, 0.26 ); mixed *= lerp( 1.0, saturate( dot( grain.rgb, float3( 0.33, 0.33, 0.33 ) ) * 2.3 ) + 0.12, 0.22 ); color += weight * mixed;
		bend += weight * ( t.x * u - t.y * v );
		rough += weight * n.b;
	}

	SurfaceOutput Layer( SurfaceInput<Varyings> i, CaveLayer layer, float3 w, float3 p, float3 px, float3 py )
	{
		SurfaceOutput m = SurfaceOutput.For( i );
		float s = 1.0 / ( layer.Metres * 39.37 );
		float3 color = 0;
		float3 bend = 0;
		float rough = 0;
		Side( layer, w.x, float2( p.y, -p.z ) * s, float2( px.y, -px.z ) * s, float2( py.y, -py.z ) * s, float3( 0, 1, 0 ), float3( 0, 0, -1 ), color, bend, rough );
		Side( layer, w.y, float2( p.x, -p.z ) * s, float2( px.x, -px.z ) * s, float2( py.x, -py.z ) * s, float3( 1, 0, 0 ), float3( 0, 0, -1 ), color, bend, rough );
		Side( layer, w.z, float2( p.x, -p.y ) * s, float2( px.x, -px.y ) * s, float2( py.x, -py.y ) * s, float3( 1, 0, 0 ), float3( 0, -1, 0 ), color, bend, rough );
		m.Albedo = color * layer.TintColor;
		m.Normal = normalize( i.Normal + bend * 1.25 );
		m.Roughness = clamp( rough, 0.45, 1.0 );
		return m;
	}

	public void Evaluate( SurfaceInput<Varyings> i, inout SurfaceOutput o )
	{
		float3 p = i.Position;
		float3 px = ddx( p );
		float3 py = ddy( p );
		float3 w = pow( abs( i.Normal ), float3( 5, 5, 5 ) );
		w /= w.x + w.y + w.z;

		float3 q = p / 39.37;
		float broad = Noise( q * 0.55 );
		float mid = Noise( q * 2.1 + 11.0 );
		float fine = Noise( q * 7.0 + 5.0 );
		float ragged = ( mid - 0.5 ) * 0.55 + ( fine - 0.5 ) * 0.35;

		SurfaceOutput rock = Layer( i, A, w, p, px, py );
		float open = saturate( i.Uv.x - 1.0 );
		if ( open > 0.01 )
		{
			SurfaceOutput hill = Layer( i, C, w, p, px, py );
			rock = SurfaceOutput.LerpBase( rock, hill, smoothstep( 0.15, 0.85, open + ragged * 0.5 * ( 1.0 - abs( open * 2.0 - 1.0 ) ) ) );
		}
		float light = dot( rock.Albedo, float3( 0.3, 0.6, 0.1 ) );

		float ore = saturate( -i.Uv.y );
		if ( ore > 0.01 )
		{
			// Thin crooked seams inside the painted zone, strongest in its middle.
			float vein = 1.0 - abs( Noise( q * 1.3 + broad * 2.0 ) * 2.0 - 1.0 );
			float amount = smoothstep( 0.62, 0.95, vein + ( fine - 0.5 ) * 0.22 + ( ore - 1.0 ) * 0.55 );
			float rust = smoothstep( 0.45, 0.8, vein + ( ore - 1.0 ) * 0.6 ) * 0.45;
			rock.Albedo = lerp( rock.Albedo, RustColor * ( 0.35 + light * 1.7 ), rust );
			rock.Albedo = lerp( rock.Albedo, OreColor * ( 0.4 + light * 1.9 ), amount * 0.85 );
			rock.Roughness = lerp( rock.Roughness, 0.42, amount * 0.7 );
		}

		o = rock;
		float ground = saturate( i.Uv.y );
		if ( ground > 0.01 )
		{
			float amount = smoothstep( 0.32, 0.68, ground + ragged * ( 1.0 - abs( ground * 2.0 - 1.0 ) ) );
			SurfaceOutput bed = Layer( i, B, w, p, px, py );
			o = SurfaceOutput.LerpBase( rock, bed, amount );
		}
		float shade = saturate( i.Uv.x ) * ( 0.86 + 0.28 * broad );
		o.Albedo *= shade * i.VertexTint.rgb;
		o.Opacity = 1;
	}
}
