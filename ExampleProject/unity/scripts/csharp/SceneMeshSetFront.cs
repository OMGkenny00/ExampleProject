using System;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x200002D")]
public class SceneMeshSetFront : MonoBehaviour
{
	[Serializable]
	[Token(Token = "0x200002E")]
	public struct SetFrontTarget
	{
		[Token(Token = "0x4000127")]
		[FieldOffset(Offset = "0x0")]
		public Transform targetObj;

		[Token(Token = "0x4000128")]
		[FieldOffset(Offset = "0x8")]
		public Vector3 targetVec;

		[Token(Token = "0x4000129")]
		[FieldOffset(Offset = "0x14")]
		public float yRot;
	}

	[Token(Token = "0x4000122")]
	[FieldOffset(Offset = "0x20")]
	public SetFrontTarget[] targets;

	[Token(Token = "0x4000123")]
	[FieldOffset(Offset = "0x28")]
	private Transform playerEye;

	[Token(Token = "0x4000124")]
	[FieldOffset(Offset = "0x30")]
	[SerializeField]
	private AudioClip setAudio;

	[Token(Token = "0x4000125")]
	[FieldOffset(Offset = "0x38")]
	[SerializeField]
	private AudioClip closeAudio;

	[Token(Token = "0x4000126")]
	[FieldOffset(Offset = "0x40")]
	private AudioSource audioSource;

	[Token(Token = "0x60000E6")]
	[Address(RVA = "0x1D89EAC", Offset = "0x1D88EAC", VA = "0x1D89EAC")]
	private void Start()
	{
	}

	[Token(Token = "0x60000E7")]
	[Address(RVA = "0x1D89F20", Offset = "0x1D88F20", VA = "0x1D89F20")]
	public void SetFront()
	{
	}

	[Token(Token = "0x60000E8")]
	[Address(RVA = "0x1D8A2D0", Offset = "0x1D892D0", VA = "0x1D8A2D0")]
	public void CloseWindow()
	{
	}

	[Token(Token = "0x60000E9")]
	[Address(RVA = "0x1D8A32C", Offset = "0x1D8932C", VA = "0x1D8A32C")]
	public SceneMeshSetFront()
	{
	}
}
