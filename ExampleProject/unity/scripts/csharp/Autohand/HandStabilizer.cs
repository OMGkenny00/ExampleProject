using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Rendering;

namespace Autohand;

[Token(Token = "0x200012C")]
[DefaultExecutionOrder(-5)]
public class HandStabilizer : MonoBehaviour
{
	[Token(Token = "0x4000850")]
	[FieldOffset(Offset = "0x20")]
	public HandBase hand;

	[Token(Token = "0x6000771")]
	[Address(RVA = "0x1DF23E8", Offset = "0x1DF13E8", VA = "0x1DF23E8")]
	private void Start()
	{
	}

	[Token(Token = "0x6000772")]
	[Address(RVA = "0x1DF249C", Offset = "0x1DF149C", VA = "0x1DF249C")]
	private void OnEnable()
	{
	}

	[Token(Token = "0x6000773")]
	[Address(RVA = "0x1DF25D4", Offset = "0x1DF15D4", VA = "0x1DF25D4")]
	private void OnDisable()
	{
	}

	[Token(Token = "0x6000774")]
	[Address(RVA = "0x1DF270C", Offset = "0x1DF170C", VA = "0x1DF270C")]
	private void Update()
	{
	}

	[Token(Token = "0x6000775")]
	[Address(RVA = "0x1DF278C", Offset = "0x1DF178C", VA = "0x1DF278C")]
	private void OnPreRender()
	{
	}

	[Token(Token = "0x6000776")]
	[Address(RVA = "0x1DF27D8", Offset = "0x1DF17D8", VA = "0x1DF27D8")]
	private void OnPostRender()
	{
	}

	[Token(Token = "0x6000777")]
	[Address(RVA = "0x1DF2824", Offset = "0x1DF1824", VA = "0x1DF2824")]
	private void OnPreRender(ScriptableRenderContext src, Camera cam)
	{
	}

	[Token(Token = "0x6000778")]
	[Address(RVA = "0x1DF2870", Offset = "0x1DF1870", VA = "0x1DF2870")]
	private void OnPostRender(ScriptableRenderContext src, Camera cam)
	{
	}

	[Token(Token = "0x6000779")]
	[Address(RVA = "0x1DF28BC", Offset = "0x1DF18BC", VA = "0x1DF28BC")]
	public HandStabilizer()
	{
	}
}
