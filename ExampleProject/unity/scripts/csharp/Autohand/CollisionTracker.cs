using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

namespace Autohand;

[Token(Token = "0x2000143")]
public class CollisionTracker : MonoBehaviour
{
	[Token(Token = "0x40008F7")]
	[FieldOffset(Offset = "0x20")]
	public bool disableCollisionTracking;

	[Token(Token = "0x40008F8")]
	[FieldOffset(Offset = "0x21")]
	public bool disableTriggersTracking;

	[Token(Token = "0x40008F9")]
	[FieldOffset(Offset = "0x28")]
	[CompilerGenerated]
	private CollisionEvent m_OnCollisionFirstEnter;

	[Token(Token = "0x40008FA")]
	[FieldOffset(Offset = "0x30")]
	[CompilerGenerated]
	private CollisionEvent m_OnCollisionLastExit;

	[Token(Token = "0x40008FB")]
	[FieldOffset(Offset = "0x38")]
	[CompilerGenerated]
	private CollisionEvent m_OnTriggerFirstEnter;

	[Token(Token = "0x40008FC")]
	[FieldOffset(Offset = "0x40")]
	[CompilerGenerated]
	private CollisionEvent m_OnTriggeLastExit;

	[Token(Token = "0x170000C7")]
	public int collisionCount
	{
		[Token(Token = "0x6000815")]
		[Address(RVA = "0x1DFBF14", Offset = "0x1DFAF14", VA = "0x1DFBF14")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x170000C8")]
	public int triggerCount
	{
		[Token(Token = "0x6000816")]
		[Address(RVA = "0x1DFF778", Offset = "0x1DFE778", VA = "0x1DFF778")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x170000C9")]
	public List<GameObject> triggerObjects
	{
		[Token(Token = "0x6000817")]
		[Address(RVA = "0x1DFF7C0", Offset = "0x1DFE7C0", VA = "0x1DFF7C0")]
		[CompilerGenerated]
		get
		{
			return null;
		}
		[Token(Token = "0x6000818")]
		[Address(RVA = "0x1DFF7C8", Offset = "0x1DFE7C8", VA = "0x1DFF7C8")]
		[CompilerGenerated]
		protected set
		{
		}
	}

	[Token(Token = "0x170000CA")]
	public List<int> triggerObjectsCount
	{
		[Token(Token = "0x6000819")]
		[Address(RVA = "0x1DFF7D0", Offset = "0x1DFE7D0", VA = "0x1DFF7D0")]
		[CompilerGenerated]
		get
		{
			return null;
		}
		[Token(Token = "0x600081A")]
		[Address(RVA = "0x1DFF7D8", Offset = "0x1DFE7D8", VA = "0x1DFF7D8")]
		[CompilerGenerated]
		protected set
		{
		}
	}

	[Token(Token = "0x170000CB")]
	public List<GameObject> collisionObjects
	{
		[Token(Token = "0x600081B")]
		[Address(RVA = "0x1DFF7E0", Offset = "0x1DFE7E0", VA = "0x1DFF7E0")]
		[CompilerGenerated]
		get
		{
			return null;
		}
		[Token(Token = "0x600081C")]
		[Address(RVA = "0x1DFF7E8", Offset = "0x1DFE7E8", VA = "0x1DFF7E8")]
		[CompilerGenerated]
		protected set
		{
		}
	}

	[Token(Token = "0x170000CC")]
	public List<int> collisionObjectsCount
	{
		[Token(Token = "0x600081D")]
		[Address(RVA = "0x1DFF7F0", Offset = "0x1DFE7F0", VA = "0x1DFF7F0")]
		[CompilerGenerated]
		get
		{
			return null;
		}
		[Token(Token = "0x600081E")]
		[Address(RVA = "0x1DFF7F8", Offset = "0x1DFE7F8", VA = "0x1DFF7F8")]
		[CompilerGenerated]
		protected set
		{
		}
	}

	[Token(Token = "0x170000CD")]
	public List<Collision> collisions
	{
		[Token(Token = "0x600081F")]
		[Address(RVA = "0x1DFF800", Offset = "0x1DFE800", VA = "0x1DFF800")]
		[CompilerGenerated]
		get
		{
			return null;
		}
		[Token(Token = "0x6000820")]
		[Address(RVA = "0x1DFF808", Offset = "0x1DFE808", VA = "0x1DFF808")]
		[CompilerGenerated]
		protected set
		{
		}
	}

	[Token(Token = "0x14000014")]
	public event CollisionEvent OnCollisionFirstEnter
	{
		[Token(Token = "0x600080D")]
		[Address(RVA = "0x1DFF298", Offset = "0x1DFE298", VA = "0x1DFF298")]
		[CompilerGenerated]
		add
		{
		}
		[Token(Token = "0x600080E")]
		[Address(RVA = "0x1DFF334", Offset = "0x1DFE334", VA = "0x1DFF334")]
		[CompilerGenerated]
		remove
		{
		}
	}

	[Token(Token = "0x14000015")]
	public event CollisionEvent OnCollisionLastExit
	{
		[Token(Token = "0x600080F")]
		[Address(RVA = "0x1DFF3D0", Offset = "0x1DFE3D0", VA = "0x1DFF3D0")]
		[CompilerGenerated]
		add
		{
		}
		[Token(Token = "0x6000810")]
		[Address(RVA = "0x1DFF46C", Offset = "0x1DFE46C", VA = "0x1DFF46C")]
		[CompilerGenerated]
		remove
		{
		}
	}

	[Token(Token = "0x14000016")]
	public event CollisionEvent OnTriggerFirstEnter
	{
		[Token(Token = "0x6000811")]
		[Address(RVA = "0x1DFF508", Offset = "0x1DFE508", VA = "0x1DFF508")]
		[CompilerGenerated]
		add
		{
		}
		[Token(Token = "0x6000812")]
		[Address(RVA = "0x1DFF5A4", Offset = "0x1DFE5A4", VA = "0x1DFF5A4")]
		[CompilerGenerated]
		remove
		{
		}
	}

	[Token(Token = "0x14000017")]
	public event CollisionEvent OnTriggeLastExit
	{
		[Token(Token = "0x6000813")]
		[Address(RVA = "0x1DFF640", Offset = "0x1DFE640", VA = "0x1DFF640")]
		[CompilerGenerated]
		add
		{
		}
		[Token(Token = "0x6000814")]
		[Address(RVA = "0x1DFF6DC", Offset = "0x1DFE6DC", VA = "0x1DFF6DC")]
		[CompilerGenerated]
		remove
		{
		}
	}

	[Token(Token = "0x6000821")]
	[Address(RVA = "0x1DFF810", Offset = "0x1DFE810", VA = "0x1DFF810")]
	public void Clear()
	{
	}

	[Token(Token = "0x6000822")]
	[Address(RVA = "0x1DFF8D8", Offset = "0x1DFE8D8", VA = "0x1DFF8D8", Slot = "4")]
	protected virtual void OnDisable()
	{
	}

	[Token(Token = "0x6000823")]
	[Address(RVA = "0x1DFFB24", Offset = "0x1DFEB24", VA = "0x1DFFB24")]
	private void FixedUpdate()
	{
	}

	[Token(Token = "0x6000824")]
	[Address(RVA = "0x1DFFB28", Offset = "0x1DFEB28", VA = "0x1DFFB28")]
	private void CheckCollisions()
	{
	}

	[Token(Token = "0x6000825")]
	[Address(RVA = "0x1DFFDF0", Offset = "0x1DFEDF0", VA = "0x1DFFDF0", Slot = "5")]
	protected virtual void OnCollisionEnter(Collision collision)
	{
	}

	[Token(Token = "0x6000826")]
	[Address(RVA = "0x1E000CC", Offset = "0x1DFF0CC", VA = "0x1E000CC", Slot = "6")]
	protected virtual void OnCollisionExit(Collision collision)
	{
	}

	[Token(Token = "0x6000827")]
	[Address(RVA = "0x1E002D8", Offset = "0x1DFF2D8", VA = "0x1E002D8", Slot = "7")]
	protected virtual void OnTriggerEnter(Collider other)
	{
	}

	[Token(Token = "0x6000828")]
	[Address(RVA = "0x1E0050C", Offset = "0x1DFF50C", VA = "0x1E0050C", Slot = "8")]
	protected virtual void OnTriggerExit(Collider other)
	{
	}

	[Token(Token = "0x6000829")]
	[Address(RVA = "0x1E006D0", Offset = "0x1DFF6D0", VA = "0x1E006D0")]
	private void OnDrawGizmos()
	{
	}

	[Token(Token = "0x600082A")]
	[Address(RVA = "0x1E008BC", Offset = "0x1DFF8BC", VA = "0x1E008BC")]
	public CollisionTracker()
	{
	}
}
