// Changes the old low trees over pavements, plazas, car parks and lanes in the open master scene into those of kit_tree.py, in place, by the same rules as the area scripts (edit_city_trees.py): so no area script has to run again only for its trees.
// Same place, height and direction; collision comes with the model, the old "Trunk" helpers go. Parks and gardens keep oak_tree_3. A second run changes nothing. Run: python sb.py cs lib.cs swap_trees.cs   then tree_clear_check.cs
var kit = new Dictionary<string, Model>(); var missing = new List<string>(); foreach ( var n in "street_oval street_round street_slim street_vase plaza_round plaza_spread plaza_young".Split( ' ' ) ) { var m = Model.Load( $"models/ironvale_kit/oak_tree_{n}.vmdl" ); if ( m is null || m.IsError || (m.Physics?.Parts.Count ?? 0) == 0 ) missing.Add( n ); else kit[n] = m; }
if ( missing.Count > 0 ) return new { nothingChanged = true, missing };
string[] street = { "street_oval", "street_round", "street_slim", "street_vase" };
bool Near( float x, float y, params (float x, float y)[] at ) => at.Any( q => MathF.Abs( q.x - x ) < .6f && MathF.Abs( q.y - y ) < .6f );
(string id, float scale)? New( string root, string old, float x, float y, float s )
{
	float mix = MathF.Abs( x * .37f + y * .19f ) % 1; int ix = (int)MathF.Abs( x );
	switch ( root )
	{
		case "Downtown Streets": if ( old != "weed_tree_large" ) return null; float was = s / (7.9f / (361.87f + 3.83f) * U); return (street[(int)MathF.Abs( x * .37f + y * .53f ) % 4], Math.Clamp( .94f + (was - 1.15f) * .4f, .94f, 1.06f ));
		case "Downtown District": return (street[(int)MathF.Abs( x * .37f + y * .53f ) % 4], .94f + MathF.Abs( x + y ) % 1f * .1f);
		case "Downtown Civic": return (s > .7f ? "plaza_spread" : ix % 2 == 0 ? "plaza_round" : "plaza_young", .92f + mix * .14f);
		case "Downtown Finance": return y < -255 ? ("plaza_young", x < -244 ? 1f : .94f) : (s > .9f ? ix % 2 == 0 ? "plaza_round" : "plaza_spread" : s > .82f ? "plaza_round" : "plaza_young", .92f + mix * .16f);
		case "Downtown Halls": return Near( x, y, (-276, -66) ) ? ("plaza_round", 1f) : Near( x, y, (-276, -22) ) ? ("plaza_spread", 1f) : null;
		case "Downtown Retail": return (s < .55f ? "plaza_young" : y > -240 ? "plaza_spread" : x < -410 ? "plaza_round" : "plaza_young", s < .55f ? .93f : 1f);
		case "Downtown Police": return ("plaza_young", 1f);
		case "Downtown Hotel and Square": return y < -250 ? (ix % 3 == 0 ? "street_round" : ix % 3 == 1 ? "street_oval" : "street_slim", .94f) : null;
		case "Downtown Apartments": return Near( x, y, (-505, -333), (-472, -364) ) ? ("plaza_round", 1f) : Near( x, y, (-506.5f, -341), (-483, -374.5f) ) ? ("plaza_young", 1f) : Near( x, y, (-470, -331.5f) ) ? ("plaza_spread", 1f) : null;
		case "Downtown Medical":
			if ( Near( x, y, (-462.5f, -106.2f) ) ) return ("street_slim", .94f); if ( Near( x, y, (-453.5f, -106.2f) ) ) return ("street_oval", .94f); if ( y < -170 && y > -195 ) return (new[] { "street_slim", "street_oval", "street_round" }[(int)(MathF.Abs( x + y ) / 11.4f) % 3], .94f);
			if ( y < -205 ) return (new[] { "plaza_round", "plaza_spread", "plaza_young" }[ix % 3], .94f + mix * .14f); if ( y > -80 ) return ("plaza_young", .96f); return null;   // the rest is the quiet garden
		case "Sable Heights": return Near( x, y, (1010.5f, -850) ) ? ("street_round", 1f) : null;
	}
	return null;
}
var all = scene.GetAllComponents<ModelRenderer>().Where( r => (r.Model?.Name ?? "").EndsWith( "oak_tree_3.vmdl" ) || (r.Model?.Name ?? "").EndsWith( "weed_tree_large.vmdl" ) ).ToArray(); var changed = new Dictionary<string, int>(); var kept = new Dictionary<string, int>(); int trunks = 0;
foreach ( var r in all )
{
	cancellationToken.ThrowIfCancellationRequested(); var g = r.GameObject; string root = g.Root.Name; var at = g.WorldPosition / U; if ( New( root, System.IO.Path.GetFileNameWithoutExtension( r.Model.Name ), at.x, at.y, g.WorldScale.x ) is not { } to ) { if ( root.StartsWith( "Downtown" ) || root == "Sable Heights" ) kept[root] = kept.GetValueOrDefault( root ) + 1; continue; }
	foreach ( var c in g.Components.GetAll<Collider>( FindMode.EverythingInSelf ).ToArray() ) c.Destroy(); foreach ( var t in g.Parent.Children.Where( q => q.Name == "Trunk" && (q.WorldPosition - g.WorldPosition).Length < .3f * U ).ToArray() ) { t.DestroyImmediate(); trunks++; }
	r.Model = kit[to.id]; g.Name = "oak_tree_" + to.id; g.WorldScale = to.scale; var mc = g.Components.Create<ModelCollider>(); mc.Model = kit[to.id]; mc.Static = true; changed[$"{root}: {to.id}"] = changed.GetValueOrDefault( $"{root}: {to.id}" ) + 1;
}
// three trees that stood with their crown round a lamp head (tree_sight_check.cs), as in dt_medical.cs and dt_hotel.cs
int aside = 0; foreach ( var r in scene.GetAllComponents<ModelRenderer>().Where( r => (r.Model?.Name ?? "").Contains( "oak_tree_street_" ) ).ToArray() ) { var p = r.GameObject.WorldPosition / U; var (dx, root) = (0f, r.GameObject.Root.Name); if ( root == "Downtown Medical" && Near( p.x, p.y, (-507, -175.75f), (-507, -193.75f) ) ) dx = -2.7f; if ( root == "Downtown Hotel and Square" && Near( p.x, p.y, (-193.8f, -255.3f) ) ) dx = 1; if ( dx != 0 ) { r.GameObject.WorldPosition += Vector3.Forward * dx * U; aside++; } }
return new { aside, total = changed.Values.Sum(), changed, keptNatural = kept, trunksRemoved = trunks, seconds = clock.Elapsed.TotalSeconds };
