string Sig(System.Reflection.MemberInfo m) => m switch {
	System.Reflection.PropertyInfo p => $"P {p.PropertyType.Name} {p.Name}{(p.CanWrite?" set":"")}",
	System.Reflection.FieldInfo f => $"F {f.FieldType.Name} {f.Name}",
	System.Reflection.MethodInfo q => $"M {q.ReturnType.Name} {q.Name}({string.Join(", ",q.GetParameters().Select(a=>a.ParameterType.Name+" "+a.Name))})",
	_ => null };
var flags = System.Reflection.BindingFlags.Public|System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.Static|System.Reflection.BindingFlags.DeclaredOnly;
var sb = new System.Text.StringBuilder();
foreach ( var t in new[]{ typeof(Terrain), typeof(TerrainStorage), typeof(TerrainMaterial), typeof(CompactTerrainMaterial), typeof(PolygonMesh), typeof(MeshComponent), typeof(WaterVolume), typeof(SkyBox2D), typeof(DirectionalLight), typeof(ModelBuilder), typeof(Cloud) } )
{
	sb.AppendLine( "## "+t.Name );
	foreach ( var m in t.GetMembers( flags ) )
	{
		if ( m is System.Reflection.MethodInfo q && q.IsSpecialName ) continue;
		var s = Sig( m ); if ( s != null ) sb.AppendLine( s );
	}
}
return sb.ToString();
