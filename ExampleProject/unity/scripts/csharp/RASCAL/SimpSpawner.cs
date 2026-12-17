using Il2CppDummyDll;
using UnityEngine;

namespace RASCAL;

[Token(Token = "0x20000B5")]
public class SimpSpawner : MonoBehaviour
{
	[Token(Token = "0x20000B6")]
	public class DestroyAfter : MonoBehaviour
	{
		[Token(Token = "0x6000401")]
		[Address(RVA = "0x1DB2B1C", Offset = "0x1DB1B1C", VA = "0x1DB2B1C")]
		public void Init(float time)
		{
		}

		[Token(Token = "0x6000402")]
		[Address(RVA = "0x1DB3DE4", Offset = "0x1DB2DE4", VA = "0x1DB3DE4")]
		private void Kill()
		{
		}

		[Token(Token = "0x6000403")]
		[Address(RVA = "0x1DB3E50", Offset = "0x1DB2E50", VA = "0x1DB3E50")]
		public DestroyAfter()
		{
		}
	}

	[Token(Token = "0x400043D")]
	[FieldOffset(Offset = "0x20")]
	public float delay;

	[Token(Token = "0x400043E")]
	[FieldOffset(Offset = "0x24")]
	public float lifeTime;

	[Token(Token = "0x400043F")]
	[FieldOffset(Offset = "0x28")]
	public Vector3 force;

	[Token(Token = "0x4000440")]
	[FieldOffset(Offset = "0x34")]
	public Vector3 pos;

	[Token(Token = "0x4000441")]
	[FieldOffset(Offset = "0x40")]
	public GameObject prefab;

	[Token(Token = "0x4000442")]
	[FieldOffset(Offset = "0x48")]
	private Transform spawns;

	[Token(Token = "0x60003FD")]
	[Address(RVA = "0x1DB3AF4", Offset = "0x1DB2AF4", VA = "0x1DB3AF4")]
	private void Start()
	{
	}

	[Token(Token = "0x60003FE")]
	[Address(RVA = "0x1DB3B60", Offset = "0x1DB2B60", VA = "0x1DB3B60")]
	private void Spawn()
	{
	}

	[Token(Token = "0x60003FF")]
	[Address(RVA = "0x1DB3D64", Offset = "0x1DB2D64", VA = "0x1DB3D64")]
	private Vector3 RandVec(Vector3 vec)
	{
		return default;
	}

	[Token(Token = "0x6000400")]
	[Address(RVA = "0x1DB3DCC", Offset = "0x1DB2DCC", VA = "0x1DB3DCC")]
	public SimpSpawner()
	{
	}
}
