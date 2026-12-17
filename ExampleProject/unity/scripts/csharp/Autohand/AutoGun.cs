using Il2CppDummyDll;
using UnityEngine;

namespace Autohand;

[Token(Token = "0x20000CC")]
[RequireComponent(typeof(Grabbable))]
public class AutoGun : MonoBehaviour
{
	[Token(Token = "0x40004AD")]
	[FieldOffset(Offset = "0x20")]
	[AutoHeader("Auto Gun", 0, 0)]
	public bool ignoreMe1;

	[Token(Token = "0x40004AE")]
	[FieldOffset(Offset = "0x28")]
	[Tooltip("The local forward of this transform is where the bullet raycast will come from")]
	public Transform shootForward;

	[Token(Token = "0x40004AF")]
	[FieldOffset(Offset = "0x30")]
	[Tooltip("(Optional) GrabbableHeldJoint recommended for triggering the LoadSlide event, if connected this will trigger the slide movement when shooting ")]
	public GrabbableHeldJoint slideJoint;

	[Token(Token = "0x40004B0")]
	[FieldOffset(Offset = "0x38")]
	[Tooltip("The place point for the ammo")]
	public PlacePoint magazinePoint;

	[Token(Token = "0x40004B1")]
	[FieldOffset(Offset = "0x40")]
	[AutoSmallHeader("Gun Settings", 0, 0)]
	public bool ignoreMe2;

	[Token(Token = "0x40004B2")]
	[FieldOffset(Offset = "0x44")]
	[Tooltip("The automatic fire rate while holding the trigger, 0 is semi-automatic")]
	public float automaticFireRate;

	[Token(Token = "0x40004B3")]
	[FieldOffset(Offset = "0x48")]
	[Tooltip("The force applied to the target's rigidbody when hit")]
	public float hitForce;

	[Token(Token = "0x40004B4")]
	[FieldOffset(Offset = "0x4C")]
	[Tooltip("The force applied to the gun when shooting")]
	public float recoilForce;

	[Token(Token = "0x40004B5")]
	[FieldOffset(Offset = "0x50")]
	[Tooltip("The maximum distance a target can be hit")]
	public float maxHitDistance;

	[Token(Token = "0x40004B6")]
	[FieldOffset(Offset = "0x54")]
	[Tooltip("If true the gun will hit every target until it hits a static collider")]
	public bool useBulletPenetration;

	[Token(Token = "0x40004B7")]
	[FieldOffset(Offset = "0x55")]
	[Tooltip("Whether or not the LoadSlide function needs to be called externally or if it is automatically called when the ammo is loaded")]
	public bool requireSlideLoading;

	[Token(Token = "0x40004B8")]
	[FieldOffset(Offset = "0x56")]
	[Tooltip("Whether or not the ammo clip should automatically be removed from the place point when it's empty")]
	public bool autoEjectEmptyClip;

	[Token(Token = "0x40004B9")]
	[FieldOffset(Offset = "0x57")]
	[AutoSmallHeader("Events", 0, 0)]
	public bool ignoreMe5;

	[Token(Token = "0x40004BA")]
	[FieldOffset(Offset = "0x58")]
	public UnityGunEvent OnShoot;

	[Token(Token = "0x40004BB")]
	[FieldOffset(Offset = "0x60")]
	public UnityGunEvent OnEmptyShoot;

	[Token(Token = "0x40004BC")]
	[FieldOffset(Offset = "0x68")]
	public UnityGunHitEvent OnHitEvent;

	[Token(Token = "0x40004BD")]
	[FieldOffset(Offset = "0x70")]
	public UnityAmmoEvent OnAmmoPlaceEvent;

	[Token(Token = "0x40004BE")]
	[FieldOffset(Offset = "0x78")]
	public UnityAmmoEvent OnAmmoRemoveEvent;

	[Token(Token = "0x40004BF")]
	[FieldOffset(Offset = "0x80")]
	public UnityGunSlideEvent OnSlideEvent;

	[Token(Token = "0x40004C0")]
	[FieldOffset(Offset = "0x88")]
	protected AutoAmmo loadedAmmo;

	[Token(Token = "0x40004C1")]
	[FieldOffset(Offset = "0x90")]
	internal Grabbable grabbable;

	[Token(Token = "0x40004C2")]
	[FieldOffset(Offset = "0x98")]
	protected bool slideLoaded;

	[Token(Token = "0x40004C3")]
	[FieldOffset(Offset = "0x9C")]
	private float lastFireTime;

	[Token(Token = "0x40004C4")]
	[FieldOffset(Offset = "0xA0")]
	private bool squeezingTrigger;

	[Token(Token = "0x40004C5")]
	[FieldOffset(Offset = "0xA1")]
	private bool lastSqueezingTrigger;

	[Token(Token = "0x600044D")]
	[Address(RVA = "0x1DB7E6C", Offset = "0x1DB6E6C", VA = "0x1DB7E6C")]
	private void Start()
	{
	}

	[Token(Token = "0x600044E")]
	[Address(RVA = "0x1DB7FA4", Offset = "0x1DB6FA4", VA = "0x1DB7FA4")]
	private void OnEnable()
	{
	}

	[Token(Token = "0x600044F")]
	[Address(RVA = "0x1DB814C", Offset = "0x1DB714C", VA = "0x1DB814C")]
	private void OnDisable()
	{
	}

	[Token(Token = "0x6000450")]
	[Address(RVA = "0x1DB82F4", Offset = "0x1DB72F4", VA = "0x1DB82F4")]
	private void FixedUpdate()
	{
	}

	[Token(Token = "0x6000451")]
	[Address(RVA = "0x1DB8840", Offset = "0x1DB7840", VA = "0x1DB8840")]
	public void PressTrigger()
	{
	}

	[Token(Token = "0x6000452")]
	[Address(RVA = "0x1DB884C", Offset = "0x1DB784C", VA = "0x1DB884C")]
	public void ReleaseTrigger()
	{
	}

	[Token(Token = "0x6000453")]
	[Address(RVA = "0x1DB8368", Offset = "0x1DB7368", VA = "0x1DB8368")]
	public void Shoot()
	{
	}

	[Token(Token = "0x6000454")]
	[Address(RVA = "0x1DB8934", Offset = "0x1DB7934", VA = "0x1DB8934")]
	public void LoadSlide()
	{
	}

	[Token(Token = "0x6000455")]
	[Address(RVA = "0x1DB8854", Offset = "0x1DB7854", VA = "0x1DB8854")]
	public void FireLoadSlide()
	{
	}

	[Token(Token = "0x6000456")]
	[Address(RVA = "0x1DB8A14", Offset = "0x1DB7A14", VA = "0x1DB8A14")]
	public void UnloadSlide()
	{
	}

	[Token(Token = "0x6000457")]
	[Address(RVA = "0x1DB8A1C", Offset = "0x1DB7A1C", VA = "0x1DB8A1C")]
	public bool IsSlideLoaded()
	{
		return default;
	}

	[Token(Token = "0x6000458")]
	[Address(RVA = "0x1DB8A24", Offset = "0x1DB7A24", VA = "0x1DB8A24")]
	public int GetAmmo()
	{
		return default;
	}

	[Token(Token = "0x6000459")]
	[Address(RVA = "0x1DB8AD8", Offset = "0x1DB7AD8", VA = "0x1DB8AD8")]
	private void OnMagPlace(PlacePoint point, Grabbable mag)
	{
	}

	[Token(Token = "0x600045A")]
	[Address(RVA = "0x1DB8B9C", Offset = "0x1DB7B9C", VA = "0x1DB8B9C")]
	private void OnMagRemove(PlacePoint point, Grabbable mag)
	{
	}

	[Token(Token = "0x600045B")]
	[Address(RVA = "0x1DB8C00", Offset = "0x1DB7C00", VA = "0x1DB8C00", Slot = "4")]
	protected virtual void OnHit(RaycastHit hit)
	{
	}

	[Token(Token = "0x600045C")]
	[Address(RVA = "0x1DB8DCC", Offset = "0x1DB7DCC", VA = "0x1DB8DCC")]
	public AutoGun()
	{
	}
}
