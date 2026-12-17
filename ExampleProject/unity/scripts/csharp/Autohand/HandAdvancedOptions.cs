using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

namespace Autohand;

[Token(Token = "0x2000103")]
[RequireComponent(typeof(Hand))]
[DefaultExecutionOrder(10000)]
public class HandAdvancedOptions : MonoBehaviour
{
	[Token(Token = "0x400070E")]
	[FieldOffset(Offset = "0x20")]
	[Tooltip("Meant for things childed under the Hand. These transforms will not be set to the hand layer on start")]
	public List<Collider> ignoreHandCollider;

	[Token(Token = "0x400070F")]
	[FieldOffset(Offset = "0x28")]
	private Hand hand;

	[Token(Token = "0x6000644")]
	[Address(RVA = "0x1DDD42C", Offset = "0x1DDC42C", VA = "0x1DDD42C")]
	private void Awake()
	{
	}

	[Token(Token = "0x6000645")]
	[Address(RVA = "0x1DDD484", Offset = "0x1DDC484", VA = "0x1DDD484")]
	private void Start()
	{
	}

	[Token(Token = "0x6000646")]
	[Address(RVA = "0x1DDD528", Offset = "0x1DDC528", VA = "0x1DDD528")]
	public HandAdvancedOptions()
	{
	}
}
