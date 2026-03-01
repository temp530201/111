using System;
using System.Collections.Generic;
using System.Linq;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using Newtonsoft.Json;
using OPS.Obfuscator.Attribute;
using UnityEngine;

// Token: 0x02000026 RID: 38
[NotObfuscatedCause("Class: Because of compatibility component: .Net Framework - Compatibility : Because of the 'Do not obfuscate serializable classes' settings.")]
[NotObfuscatedCause("Namespace: Because of compatibility component: .Net Framework - Compatibility : Because of the 'Do not obfuscate serializable classes' settings.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[Serializable]
public class ShieldBuff : Buff
{
	// Token: 0x060001A6 RID: 422 RVA: 0x0000DDD5 File Offset: 0x0000BFD5
	private void ps()
	{
		if (this.jcw != null)
		{
			FXController.ntt.chi(this.jcw);
			this.jcw = null;
		}
	}

	// Token: 0x060001A7 RID: 423 RVA: 0x0000DDFC File Offset: 0x0000BFFC
	private void v(MemberUnit a)
	{
		List<string> list = new List<string>();
		foreach (Buff buff in a.activeBuffs.Values)
		{
			if (!buff.isPositive)
			{
				list.Add(buff.buffId);
			}
		}
		foreach (string text in list)
		{
			GameObject gameObject = TownMng.kli.czf(a.guid);
			if (gameObject != null)
			{
				BuffManager component = gameObject.GetComponent<BuffManager>();
				if (component != null)
				{
					component.wa(text);
					Debug.Log(a.mz() + text);
				}
			}
		}
	}

	// Token: 0x060001A8 RID: 424 RVA: 0x0000DEE8 File Offset: 0x0000C0E8
	public float jcs()
	{
		return this.currentShield;
	}

	// Token: 0x060001A9 RID: 425 RVA: 0x0000DEE8 File Offset: 0x0000C0E8
	public float lbb()
	{
		return this.currentShield;
	}

	// Token: 0x060001AA RID: 426 RVA: 0x0000DEF0 File Offset: 0x0000C0F0
	private void xc()
	{
		GameObject gameObject = TownMng.kli.czf(this.targetGuid);
		if (gameObject != null && FXController.ntt != null)
		{
			this.jcw = FXController.ntt.chc(FXController.ntt.fx_shield_buff, gameObject.transform);
		}
	}

	// Token: 0x060001AB RID: 427 RVA: 0x0000DF44 File Offset: 0x0000C144
	[JsonConstructor]
	public ShieldBuff(int level, GameObject shieldEffectPrefab = null)
	{
		this.buffId = a.gr();
		this.buffName = a.na();
		this.isPermanent = false;
		this.isPositive = true;
		this.isStackable = true;
		this.maxStacks = 5;
		foreach (la la in lb.gno())
		{
			if (la.mav == a.gr() && la.maw == level.ToString())
			{
				this.duration = float.Parse(la.may);
				this.shieldAmount = float.Parse(la.mba);
			}
		}
		if (this.currentShield < this.shieldAmount)
		{
			this.currentShield = this.shieldAmount;
		}
		this.shieldEffectPrefab = shieldEffectPrefab;
		if (shieldEffectPrefab == null)
		{
			this.shieldEffectPrefab = FXController.ntt.fx_shield_buff;
		}
	}

	// Token: 0x060001AC RID: 428 RVA: 0x0000E04C File Offset: 0x0000C24C
	public ShieldBuff(int value, float duration)
	{
		this.buffId = a.gr();
		this.buffName = a.na();
		this.isPermanent = false;
		this.isPositive = true;
		this.isStackable = true;
		this.maxStacks = 5;
		this.shieldAmount = (float)value;
		this.duration = duration;
		if (this.currentShield < this.shieldAmount)
		{
			this.currentShield = this.shieldAmount;
		}
		if (this.shieldEffectPrefab == null)
		{
			this.shieldEffectPrefab = FXController.ntt.fx_shield_buff;
		}
	}

	// Token: 0x060001AD RID: 429 RVA: 0x0000E0D8 File Offset: 0x0000C2D8
	public virtual void jmc()
	{
		base.vs();
		if (this.jcv != null)
		{
			global::UnityEngine.Object.Destroy(this.jcv);
			this.jcv = null;
		}
		this.xd();
	}

	// Token: 0x060001AE RID: 430 RVA: 0x0000E108 File Offset: 0x0000C308
	private void wz(MemberUnit a)
	{
		List<string> list = new List<string>();
		foreach (Buff buff in a.activeBuffs.Values)
		{
			if (!buff.isPositive)
			{
				list.Add(buff.buffId);
			}
		}
		foreach (string text in list)
		{
			GameObject gameObject = TownMng.kli.czf(a.guid);
			if (gameObject != null)
			{
				BuffManager component = gameObject.GetComponent<BuffManager>();
				if (component != null)
				{
					component.wa(text);
					Debug.Log(a.nb() + text);
				}
			}
		}
	}

	// Token: 0x060001AF RID: 431 RVA: 0x0000E1F4 File Offset: 0x0000C3F4
	public float xa(float a)
	{
		if (this.currentShield <= 0f)
		{
			return a;
		}
		float num = Mathf.Min(a, this.currentShield);
		this.currentShield -= num;
		float num2 = a - num;
		if (this.currentShield <= 0f)
		{
			this.xd();
			GameObject gameObject = TownMng.kli.czf(this.targetGuid);
			if (gameObject != null)
			{
				BuffManager component = gameObject.GetComponent<BuffManager>();
				if (component != null)
				{
					component.wa(this.buffId);
				}
			}
		}
		return num2;
	}

	// Token: 0x060001B0 RID: 432 RVA: 0x0000E278 File Offset: 0x0000C478
	public override void vv()
	{
		base.vv();
		GameObject gameObject = TownMng.kli.czf(this.targetGuid);
		if (gameObject != null)
		{
			FXController.ntt.chc(FXController.ntt.fx_gain_shield, gameObject.transform);
		}
		this.remainingTime = this.duration;
		if (this.shieldAmount * (float)this.currentStacks > this.currentShield)
		{
			this.currentShield = this.shieldAmount * (float)this.currentStacks;
		}
		if (this.hasCleanseEffect)
		{
			MemberUnit memberUnit = null;
			HeroManager component = gameObject.GetComponent<HeroManager>();
			if (component != null)
			{
				memberUnit = component.heroUnit;
			}
			else
			{
				MonsterManager component2 = gameObject.GetComponent<MonsterManager>();
				if (component2 != null)
				{
					memberUnit = component2.monsterUnit;
				}
			}
			if (memberUnit != null)
			{
				this.wz(memberUnit);
			}
		}
	}

	// Token: 0x060001B1 RID: 433 RVA: 0x0000E33C File Offset: 0x0000C53C
	private void fto(MemberUnit a)
	{
		List<string> list = new List<string>();
		foreach (Buff buff in a.activeBuffs.Values)
		{
			if (!buff.isPositive)
			{
				list.Add(buff.buffId);
			}
		}
		foreach (string text in list)
		{
			GameObject gameObject = TownMng.kli.czf(a.guid);
			if (gameObject != null)
			{
				BuffManager component = gameObject.GetComponent<BuffManager>();
				if (component != null)
				{
					component.wa(text);
					Debug.Log(a.nc() + text);
				}
			}
		}
	}

	// Token: 0x060001B2 RID: 434 RVA: 0x0000DEE8 File Offset: 0x0000C0E8
	public float gmf()
	{
		return this.currentShield;
	}

	// Token: 0x060001B3 RID: 435 RVA: 0x0000E428 File Offset: 0x0000C628
	private void dxy(MemberUnit a)
	{
		List<string> list = new List<string>();
		foreach (Buff buff in a.activeBuffs.Values)
		{
			if (!buff.isPositive)
			{
				list.Add(buff.buffId);
			}
		}
		foreach (string text in list)
		{
			GameObject gameObject = TownMng.kli.czf(a.guid);
			if (gameObject != null)
			{
				BuffManager component = gameObject.GetComponent<BuffManager>();
				if (component != null)
				{
					component.wa(text);
					Debug.Log(a.nd() + text);
				}
			}
		}
	}

	// Token: 0x060001B4 RID: 436 RVA: 0x0000E514 File Offset: 0x0000C714
	public float ith(float a)
	{
		if (this.currentShield <= 2436f)
		{
			return a;
		}
		float num = Mathf.Min(a, this.currentShield);
		this.currentShield -= num;
		float num2 = a - num;
		if (this.currentShield <= 1024f)
		{
			this.xd();
			GameObject gameObject = TownMng.kli.czf(this.targetGuid);
			if (gameObject != null)
			{
				BuffManager component = gameObject.GetComponent<BuffManager>();
				if (component != null)
				{
					component.wa(this.buffId);
				}
			}
		}
		return num2;
	}

	// Token: 0x060001B5 RID: 437 RVA: 0x0000E598 File Offset: 0x0000C798
	public override void vw(MemberUnit a)
	{
		GameObject gameObject = TownMng.kli.czf(a.guid);
		if (this.shieldEffectPrefab != null && this.jcv == null && gameObject != null)
		{
			this.jcv = global::UnityEngine.Object.Instantiate<GameObject>(this.shieldEffectPrefab, gameObject.transform.position, Quaternion.identity);
			this.jcv.transform.SetParent(gameObject.transform);
			cc cc = gameObject.GetComponents<MonoBehaviour>().OfType<cc>().FirstOrDefault<cc>();
			if (cc != null)
			{
				cc.nqd;
				this.jcv.transform.localPosition = Vector3.zero;
				return;
			}
			this.jcv.transform.localPosition = Vector3.zero;
		}
	}

	// Token: 0x060001B6 RID: 438 RVA: 0x0000E0D8 File Offset: 0x0000C2D8
	public virtual void ldi()
	{
		base.vs();
		if (this.jcv != null)
		{
			global::UnityEngine.Object.Destroy(this.jcv);
			this.jcv = null;
		}
		this.xd();
	}

	// Token: 0x060001B7 RID: 439 RVA: 0x0000E664 File Offset: 0x0000C864
	private void lxy()
	{
		GameObject gameObject = TownMng.kli.czf(this.targetGuid);
		if (gameObject != null && FXController.ntt != null)
		{
			this.jcw = FXController.ntt.chc(FXController.ntt.fx_shield_buff, gameObject.transform);
		}
	}

	// Token: 0x060001B8 RID: 440 RVA: 0x0000DEE8 File Offset: 0x0000C0E8
	public float xb()
	{
		return this.currentShield;
	}

	// Token: 0x060001B9 RID: 441 RVA: 0x0000E0D8 File Offset: 0x0000C2D8
	public override void vs()
	{
		base.vs();
		if (this.jcv != null)
		{
			global::UnityEngine.Object.Destroy(this.jcv);
			this.jcv = null;
		}
		this.xd();
	}

	// Token: 0x060001BA RID: 442 RVA: 0x0000DDD5 File Offset: 0x0000BFD5
	private void xd()
	{
		if (this.jcw != null)
		{
			FXController.ntt.chi(this.jcw);
			this.jcw = null;
		}
	}

	// Token: 0x060001BB RID: 443 RVA: 0x0000E6B8 File Offset: 0x0000C8B8
	private void eyj()
	{
		GameObject gameObject = TownMng.kli.czf(this.targetGuid);
		if (gameObject != null && FXController.ntt != null)
		{
			this.jcw = FXController.ntt.chc(FXController.ntt.fx_shield_buff, gameObject.transform);
		}
	}

	// Token: 0x060001BC RID: 444 RVA: 0x0000DEE8 File Offset: 0x0000C0E8
	public float iho()
	{
		return this.currentShield;
	}

	// Token: 0x060001BD RID: 445 RVA: 0x0000DDD5 File Offset: 0x0000BFD5
	private void fp()
	{
		if (this.jcw != null)
		{
			FXController.ntt.chi(this.jcw);
			this.jcw = null;
		}
	}

	// Token: 0x060001BE RID: 446 RVA: 0x0000DDD5 File Offset: 0x0000BFD5
	private void ogh()
	{
		if (this.jcw != null)
		{
			FXController.ntt.chi(this.jcw);
			this.jcw = null;
		}
	}

	// Token: 0x060001BF RID: 447 RVA: 0x0000E70C File Offset: 0x0000C90C
	public virtual void hno(MemberUnit a)
	{
		base.vr(a);
		GameObject gameObject = TownMng.kli.czf(this.targetGuid);
		if (gameObject != null)
		{
			FXController.ntt.chc(FXController.ntt.fx_gain_shield, gameObject.transform);
		}
		if (this.hasCleanseEffect)
		{
			this.wz(a);
		}
		this.xc();
	}

	// Token: 0x060001C0 RID: 448 RVA: 0x0000E0D8 File Offset: 0x0000C2D8
	public virtual void jqu()
	{
		base.vs();
		if (this.jcv != null)
		{
			global::UnityEngine.Object.Destroy(this.jcv);
			this.jcv = null;
		}
		this.xd();
	}

	// Token: 0x060001C1 RID: 449 RVA: 0x0000E76C File Offset: 0x0000C96C
	public override void vr(MemberUnit a)
	{
		base.vr(a);
		GameObject gameObject = TownMng.kli.czf(this.targetGuid);
		if (gameObject != null)
		{
			FXController.ntt.chc(FXController.ntt.fx_gain_shield, gameObject.transform);
		}
		if (this.hasCleanseEffect)
		{
			this.wz(a);
		}
		this.xc();
	}

	// Token: 0x060001C2 RID: 450 RVA: 0x0000E7CC File Offset: 0x0000C9CC
	public virtual void lbd(MemberUnit a)
	{
		base.vr(a);
		GameObject gameObject = TownMng.kli.czf(this.targetGuid);
		if (gameObject != null)
		{
			FXController.ntt.chc(FXController.ntt.fx_gain_shield, gameObject.transform);
		}
		if (this.hasCleanseEffect)
		{
			this.wz(a);
		}
		this.xc();
	}

	// Token: 0x060001C3 RID: 451 RVA: 0x0000E82C File Offset: 0x0000CA2C
	private void lgf(MemberUnit a)
	{
		List<string> list = new List<string>();
		foreach (Buff buff in a.activeBuffs.Values)
		{
			if (!buff.isPositive)
			{
				list.Add(buff.buffId);
			}
		}
		foreach (string text in list)
		{
			GameObject gameObject = TownMng.kli.czf(a.guid);
			if (gameObject != null)
			{
				BuffManager component = gameObject.GetComponent<BuffManager>();
				if (component != null)
				{
					component.wa(text);
					Debug.Log(a.ne() + text);
				}
			}
		}
	}

	// Token: 0x060001C4 RID: 452 RVA: 0x0000DDD5 File Offset: 0x0000BFD5
	private void gq()
	{
		if (this.jcw != null)
		{
			FXController.ntt.chi(this.jcw);
			this.jcw = null;
		}
	}

	// Token: 0x060001C5 RID: 453 RVA: 0x0000E0D8 File Offset: 0x0000C2D8
	public virtual void fln()
	{
		base.vs();
		if (this.jcv != null)
		{
			global::UnityEngine.Object.Destroy(this.jcv);
			this.jcv = null;
		}
		this.xd();
	}

	// Token: 0x04000086 RID: 134
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public bool hasCleanseEffect;

	// Token: 0x04000087 RID: 135
	private GameObject jcv;

	// Token: 0x04000088 RID: 136
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public GameObject shieldEffectPrefab;

	// Token: 0x04000089 RID: 137
	[JsonProperty]
	[NotObfuscatedCause("Because of compatibility component: JSON - Compatibility : Has a JsonPropertyAttribute.")]
	private float shieldAmount;

	// Token: 0x0400008A RID: 138
	[JsonProperty]
	[NotObfuscatedCause("Because of compatibility component: JSON - Compatibility : Has a JsonPropertyAttribute.")]
	private float currentShield;

	// Token: 0x0400008B RID: 139
	private GameObject jcw;
}
