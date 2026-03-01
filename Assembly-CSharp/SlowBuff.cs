using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using Newtonsoft.Json;
using OPS.Obfuscator.Attribute;
using UnityEngine;

// Token: 0x02000028 RID: 40
[NotObfuscatedCause("Class: Because of compatibility component: .Net Framework - Compatibility : Because of the 'Do not obfuscate serializable classes' settings.")]
[NotObfuscatedCause("Namespace: Because of compatibility component: .Net Framework - Compatibility : Because of the 'Do not obfuscate serializable classes' settings.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[Serializable]
public class SlowBuff : Buff
{
	// Token: 0x060001D4 RID: 468 RVA: 0x0000EC34 File Offset: 0x0000CE34
	public virtual void iqp(MemberUnit a)
	{
		base.vr(a);
		this.xi();
	}

	// Token: 0x060001D5 RID: 469 RVA: 0x0000EC44 File Offset: 0x0000CE44
	public virtual void fbs(MemberUnit a)
	{
		if (this.slowEffectPrefab != null && this.jcx == null)
		{
			GameObject gameObject = TownMng.kli.czf(a.guid);
			if (gameObject != null)
			{
				this.jcx = global::UnityEngine.Object.Instantiate<GameObject>(this.slowEffectPrefab, gameObject.transform.position, Quaternion.identity);
				this.jcx.transform.SetParent(gameObject.transform);
				this.jcx.transform.localPosition = Vector3.zero;
			}
		}
	}

	// Token: 0x060001D6 RID: 470 RVA: 0x0000ECD4 File Offset: 0x0000CED4
	private void xj()
	{
		if (TownMng.kli.czg(this.targetGuid) == null)
		{
			return;
		}
		Debug.Log(string.Format(a.nv(), this.appliedMoveSpeedModifier));
		if (this.appliedMoveSpeedModifier != 0f)
		{
			TownMng.kli.czg(this.targetGuid).bpy(a.le(), this.appliedMoveSpeedModifier, ch.Buff, this.buffId);
			this.appliedMoveSpeedModifier = 0f;
		}
	}

	// Token: 0x060001D7 RID: 471 RVA: 0x0000EC34 File Offset: 0x0000CE34
	public override void vr(MemberUnit a)
	{
		base.vr(a);
		this.xi();
	}

	// Token: 0x060001D8 RID: 472 RVA: 0x0000ED4D File Offset: 0x0000CF4D
	public override void vv()
	{
		base.vv();
		if (TownMng.kli.czf(this.targetGuid) != null)
		{
			this.xi();
		}
	}

	// Token: 0x060001D9 RID: 473 RVA: 0x0000ED74 File Offset: 0x0000CF74
	public virtual void euk(MemberUnit a)
	{
		if (this.slowEffectPrefab != null && this.jcx == null)
		{
			GameObject gameObject = TownMng.kli.czf(a.guid);
			if (gameObject != null)
			{
				this.jcx = global::UnityEngine.Object.Instantiate<GameObject>(this.slowEffectPrefab, gameObject.transform.position, Quaternion.identity);
				this.jcx.transform.SetParent(gameObject.transform);
				this.jcx.transform.localPosition = Vector3.zero;
			}
		}
	}

	// Token: 0x060001DA RID: 474 RVA: 0x0000EE04 File Offset: 0x0000D004
	public virtual void cvm(MemberUnit a)
	{
		if (this.slowEffectPrefab != null && this.jcx == null)
		{
			GameObject gameObject = TownMng.kli.czf(a.guid);
			if (gameObject != null)
			{
				this.jcx = global::UnityEngine.Object.Instantiate<GameObject>(this.slowEffectPrefab, gameObject.transform.position, Quaternion.identity);
				this.jcx.transform.SetParent(gameObject.transform);
				this.jcx.transform.localPosition = Vector3.zero;
			}
		}
	}

	// Token: 0x060001DB RID: 475 RVA: 0x0000EE94 File Offset: 0x0000D094
	public override void vs()
	{
		base.vs();
		if (TownMng.kli.czf(this.targetGuid) != null)
		{
			this.xj();
			if (this.jcx != null)
			{
				global::UnityEngine.Object.Destroy(this.jcx);
				this.jcx = null;
			}
		}
	}

	// Token: 0x060001DC RID: 476 RVA: 0x0000EC34 File Offset: 0x0000CE34
	public virtual void mbb(MemberUnit a)
	{
		base.vr(a);
		this.xi();
	}

	// Token: 0x060001DD RID: 477 RVA: 0x0000EEE8 File Offset: 0x0000D0E8
	public SlowBuff(float slowAmount, float duration, bool isStackable, int maxStacks = 1, GameObject slowEffectPrefab = null)
	{
		this.buffId = a.gl();
		this.buffName = a.nw();
		this.slowAmount = slowAmount;
		this.duration = duration;
		this.isPermanent = false;
		this.isPositive = false;
		this.isStackable = isStackable;
		this.maxStacks = maxStacks;
		this.slowEffectPrefab = slowEffectPrefab;
		if (slowEffectPrefab == null)
		{
			this.slowEffectPrefab = FXController.ntt.fx_run_smoke;
		}
	}

	// Token: 0x060001DE RID: 478 RVA: 0x0000EF60 File Offset: 0x0000D160
	public virtual void idv()
	{
		base.vs();
		if (TownMng.kli.czf(this.targetGuid) != null)
		{
			this.xj();
			if (this.jcx != null)
			{
				global::UnityEngine.Object.Destroy(this.jcx);
				this.jcx = null;
			}
		}
	}

	// Token: 0x060001DF RID: 479 RVA: 0x0000EFB4 File Offset: 0x0000D1B4
	private void hmx()
	{
		if (TownMng.kli.czg(this.targetGuid) == null)
		{
			return;
		}
		this.xj();
		this.appliedMoveSpeedModifier = -this.slowAmount * (float)this.currentStacks;
		TownMng.kli.czg(this.targetGuid).bpt(a.nx(), this.appliedMoveSpeedModifier, ch.Buff, this.buffId);
		Debug.Log(string.Format(a.ny(), this.appliedMoveSpeedModifier, this.currentStacks));
	}

	// Token: 0x060001E0 RID: 480 RVA: 0x0000F03C File Offset: 0x0000D23C
	private void mjw()
	{
		if (TownMng.kli.czg(this.targetGuid) == null)
		{
			return;
		}
		Debug.Log(string.Format(a.nz(), this.appliedMoveSpeedModifier));
		if (this.appliedMoveSpeedModifier != 5435f)
		{
			TownMng.kli.czg(this.targetGuid).bpy(a.oa(), this.appliedMoveSpeedModifier, ch.Buff, this.buffId);
			this.appliedMoveSpeedModifier = -2651f;
		}
	}

	// Token: 0x060001E1 RID: 481 RVA: 0x0000F0B8 File Offset: 0x0000D2B8
	private void kfe()
	{
		if (TownMng.kli.czg(this.targetGuid) == null)
		{
			return;
		}
		this.xj();
		this.appliedMoveSpeedModifier = -this.slowAmount * (float)this.currentStacks;
		TownMng.kli.czg(this.targetGuid).bpt(a.ob(), this.appliedMoveSpeedModifier, ch.Buff, this.buffId);
		Debug.Log(string.Format(a.oc(), this.appliedMoveSpeedModifier, this.currentStacks));
	}

	// Token: 0x060001E2 RID: 482 RVA: 0x0000F140 File Offset: 0x0000D340
	public override void vw(MemberUnit a)
	{
		if (this.slowEffectPrefab != null && this.jcx == null)
		{
			GameObject gameObject = TownMng.kli.czf(a.guid);
			if (gameObject != null)
			{
				this.jcx = global::UnityEngine.Object.Instantiate<GameObject>(this.slowEffectPrefab, gameObject.transform.position, Quaternion.identity);
				this.jcx.transform.SetParent(gameObject.transform);
				this.jcx.transform.localPosition = Vector3.zero;
			}
		}
	}

	// Token: 0x060001E3 RID: 483 RVA: 0x0000F1D0 File Offset: 0x0000D3D0
	private void xi()
	{
		if (TownMng.kli.czg(this.targetGuid) == null)
		{
			return;
		}
		this.xj();
		this.appliedMoveSpeedModifier = -this.slowAmount * (float)this.currentStacks;
		TownMng.kli.czg(this.targetGuid).bpt(a.le(), this.appliedMoveSpeedModifier, ch.Buff, this.buffId);
		Debug.Log(string.Format(a.od(), this.appliedMoveSpeedModifier, this.currentStacks));
	}

	// Token: 0x060001E4 RID: 484 RVA: 0x0000F258 File Offset: 0x0000D458
	private void glu()
	{
		if (TownMng.kli.czg(this.targetGuid) == null)
		{
			return;
		}
		this.xj();
		this.appliedMoveSpeedModifier = -this.slowAmount * (float)this.currentStacks;
		TownMng.kli.czg(this.targetGuid).bpt(a.oe(), this.appliedMoveSpeedModifier, ch.Buff, this.buffId);
		Debug.Log(string.Format(a.of(), this.appliedMoveSpeedModifier, this.currentStacks));
	}

	// Token: 0x060001E5 RID: 485 RVA: 0x0000F2E0 File Offset: 0x0000D4E0
	public virtual void oub(MemberUnit a)
	{
		if (this.slowEffectPrefab != null && this.jcx == null)
		{
			GameObject gameObject = TownMng.kli.czf(a.guid);
			if (gameObject != null)
			{
				this.jcx = global::UnityEngine.Object.Instantiate<GameObject>(this.slowEffectPrefab, gameObject.transform.position, Quaternion.identity);
				this.jcx.transform.SetParent(gameObject.transform);
				this.jcx.transform.localPosition = Vector3.zero;
			}
		}
	}

	// Token: 0x0400008C RID: 140
	[JsonProperty]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	[NotObfuscatedCause("Because of compatibility component: JSON - Compatibility : Has a JsonPropertyAttribute.")]
	public float slowAmount;

	// Token: 0x0400008D RID: 141
	private GameObject jcx;

	// Token: 0x0400008E RID: 142
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public GameObject slowEffectPrefab;

	// Token: 0x0400008F RID: 143
	[JsonProperty]
	[NotObfuscatedCause("Because of compatibility component: JSON - Compatibility : Has a JsonPropertyAttribute.")]
	private float appliedMoveSpeedModifier;
}
