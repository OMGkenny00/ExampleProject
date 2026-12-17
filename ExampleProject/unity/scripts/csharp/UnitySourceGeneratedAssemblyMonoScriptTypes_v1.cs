using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;

[Token(Token = "0x20000AC")]
[GeneratedCode("Unity.MonoScriptGenerator.MonoScriptInfoGenerator", null)]
[EditorBrowsable(EditorBrowsableState.Never)]
[CompilerGenerated]
internal class UnitySourceGeneratedAssemblyMonoScriptTypes_v1
{
	[Token(Token = "0x20000AD")]
	private struct MonoScriptData
	{
		[Token(Token = "0x4000418")]
		[FieldOffset(Offset = "0x0")]
		public byte[] FilePathsData;

		[Token(Token = "0x4000419")]
		[FieldOffset(Offset = "0x8")]
		public byte[] TypesData;

		[Token(Token = "0x400041A")]
		[FieldOffset(Offset = "0x10")]
		public int TotalTypes;

		[Token(Token = "0x400041B")]
		[FieldOffset(Offset = "0x14")]
		public int TotalFiles;

		[Token(Token = "0x400041C")]
		[FieldOffset(Offset = "0x18")]
		public bool IsEditorOnly;
	}

	[MethodImpl((MethodImplOptions)256)]
	[Token(Token = "0x60003E1")]
	[Address(RVA = "0x1DB1D9C", Offset = "0x1DB0D9C", VA = "0x1DB1D9C")]
	private static MonoScriptData Get()
	{
		return default;
	}

	[Token(Token = "0x60003E2")]
	[Address(RVA = "0x1DB1E94", Offset = "0x1DB0E94", VA = "0x1DB1E94")]
	public UnitySourceGeneratedAssemblyMonoScriptTypes_v1()
	{
	}
}
