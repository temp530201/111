using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using Newtonsoft.Json;
using OPS.Obfuscator.Attribute;
using UnityEngine;

// Token: 0x02000029 RID: 41
[NotObfuscatedCause("Class: Because of compatibility component: .Net Framework - Compatibility : Because of the 'Do not obfuscate serializable classes' settings.")]
[NotObfuscatedCause("Namespace: Because of compatibility component: .Net Framework - Compatibility : Because of the 'Do not obfuscate serializable classes' settings.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[Serializable]
public class StunBuff : Buff
{
	// Token: 0x060001E6 RID: 486 RVA: 0x0000F370 File Offset: 0x0000D570
	private void xm()
	{
		if (TownMng.kli.czg(this.targetGuid) == null)
		{
			return;
		}
		this.xn();
		this.appliedMoveSpeedModifier = -1f;
		this.appliedAttackSpeedModifier = -1f;
		TownMng.kli.czg(this.targetGuid).bpt(a.le(), this.appliedMoveSpeedModifier, ch.Buff, this.buffId);
		TownMng.kli.czg(this.targetGuid).bpt(a.lf(), this.appliedAttackSpeedModifier, ch.Buff, this.buffId);
		MonsterManager component = TownMng.kli.czf(this.targetGuid).GetComponent<MonsterManager>();
		MonsterAction component2 = TownMng.kli.czf(this.targetGuid).GetComponent<MonsterAction>();
		if (component != null && component.monsterID == a.lg() && component2 != null)
		{
			component2.StopMoving();
		}
	}

	// Token: 0x060001E7 RID: 487 RVA: 0x0000F450 File Offset: 0x0000D650
	private bool xl(Animator a, string b)
	{
		if (a == null || a.runtimeAnimatorController == null)
		{
			return false;
		}
		AnimatorControllerParameter[] parameters = a.parameters;
		for (int i = 0; i < parameters.Length; i++)
		{
			if (parameters[i].name == b)
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x060001E8 RID: 488 RVA: 0x0000F4A0 File Offset: 0x0000D6A0
	private void edk()
	{
		if (TownMng.kli.czf(this.targetGuid) == null)
		{
			return;
		}
		if (this.appliedMoveSpeedModifier != -9086f)
		{
			TownMng.kli.czg(this.targetGuid).bpy(a.og(), this.appliedMoveSpeedModifier, ch.Buff, this.buffId);
			this.appliedMoveSpeedModifier = -9878f;
		}
		if (this.appliedAttackSpeedModifier != 1056f)
		{
			TownMng.kli.czg(this.targetGuid).bpy(a.oh(), this.appliedAttackSpeedModifier, ch.Buff, this.buffId);
			this.appliedAttackSpeedModifier = 1164f;
		}
	}

	// Token: 0x060001E9 RID: 489 RVA: 0x0000F544 File Offset: 0x0000D744
	public virtual void ksm(MemberUnit a)
	{
		GameObject gameObject = TownMng.kli.czf(this.targetGuid);
		if (gameObject != null)
		{
			Animator component = gameObject.GetComponent<Animator>();
			if (component != null)
			{
				component.speed = -6725f;
				this.xk(component, 5027f);
			}
			CreatureManager component2 = gameObject.GetComponent<CreatureManager>();
			if (this.stunEffectPrefab != null && component2 != null && this.buff_effect == null)
			{
				this.buff_effect = global::UnityEngine.Object.Instantiate<GameObject>(this.stunEffectPrefab, gameObject.transform.position, Quaternion.identity);
				this.buff_effect.transform.SetParent(gameObject.transform);
				this.buff_effect.transform.position = gameObject.transform.Find(a.oi()).position;
			}
		}
	}

	// Token: 0x060001EA RID: 490 RVA: 0x0000F620 File Offset: 0x0000D820
	public StunBuff(float duration, bool isStackable = false, int maxStacks = 1, GameObject stunEffectPrefab = null)
	{
		this.buffId = a.gu();
		this.buffName = a.oj();
		this.duration = duration;
		this.isPermanent = false;
		this.isPositive = false;
		this.isStackable = isStackable;
		this.maxStacks = maxStacks;
		this.stunEffectPrefab = stunEffectPrefab;
		if (stunEffectPrefab == null)
		{
			this.stunEffectPrefab = FXController.ntt.fx_buff_stun;
		}
	}

	// Token: 0x060001EB RID: 491 RVA: 0x0000F68E File Offset: 0x0000D88E
	public virtual void opy(MemberUnit a)
	{
		base.vr(a);
		this.xm();
	}

	// Token: 0x060001EC RID: 492 RVA: 0x0000F6A0 File Offset: 0x0000D8A0
	public virtual void nrz(MemberUnit a)
	{
		GameObject gameObject = TownMng.kli.czf(this.targetGuid);
		if (gameObject != null)
		{
			Animator component = gameObject.GetComponent<Animator>();
			if (component != null)
			{
				component.speed = 7829f;
				this.xk(component, -7856f);
			}
			CreatureManager component2 = gameObject.GetComponent<CreatureManager>();
			if (this.stunEffectPrefab != null && component2 != null && this.buff_effect == null)
			{
				this.buff_effect = global::UnityEngine.Object.Instantiate<GameObject>(this.stunEffectPrefab, gameObject.transform.position, Quaternion.identity);
				this.buff_effect.transform.SetParent(gameObject.transform);
				this.buff_effect.transform.position = gameObject.transform.Find(a.ok()).position;
			}
		}
	}

	// Token: 0x060001ED RID: 493 RVA: 0x0000F77C File Offset: 0x0000D97C
	public override void vs()
	{
		base.vs();
		if (TownMng.kli.czf(this.targetGuid) != null)
		{
			GameObject gameObject = TownMng.kli.czf(this.targetGuid);
			if (gameObject != null)
			{
				CreatureManager component = gameObject.GetComponent<CreatureManager>();
				if (component != null && this.buff_effect != null)
				{
					global::UnityEngine.Object.Destroy(this.buff_effect);
				}
				Animator component2 = gameObject.GetComponent<Animator>();
				if (component2 != null)
				{
					component2.speed = 1f;
					if (component != null)
					{
						if (component is HeroManager)
						{
							HeroManager heroManager = (HeroManager)component;
							float num = heroManager.heroUnit.bps(a.lf()) * 1.8f;
							this.xk(component2, num);
							heroManager.bod();
						}
						else if (component is MonsterManager)
						{
							float num2 = ((MonsterManager)component).monsterUnit.bps(a.lf()) * 1.8f;
							this.xk(component2, num2);
						}
					}
					else
					{
						this.xk(component2, 1f);
					}
				}
			}
			this.xn();
		}
	}

	// Token: 0x060001EE RID: 494 RVA: 0x0000F68E File Offset: 0x0000D88E
	public override void vr(MemberUnit a)
	{
		base.vr(a);
		this.xm();
	}

	// Token: 0x060001EF RID: 495 RVA: 0x0000F890 File Offset: 0x0000DA90
	public virtual void dju()
	{
		base.vs();
		if (TownMng.kli.czf(this.targetGuid) != null)
		{
			GameObject gameObject = TownMng.kli.czf(this.targetGuid);
			if (gameObject != null)
			{
				CreatureManager component = gameObject.GetComponent<CreatureManager>();
				if (component != null && this.buff_effect != null)
				{
					global::UnityEngine.Object.Destroy(this.buff_effect);
				}
				Animator component2 = gameObject.GetComponent<Animator>();
				if (component2 != null)
				{
					component2.speed = -2634f;
					if (component != null)
					{
						if (component is HeroManager)
						{
							HeroManager heroManager = (HeroManager)component;
							float num = heroManager.heroUnit.bps(a.ol()) * -7245f;
							this.xk(component2, num);
							heroManager.bod();
						}
						else if (component is MonsterManager)
						{
							float num2 = ((MonsterManager)component).monsterUnit.bps(a.om()) * 2649f;
							this.xk(component2, num2);
						}
					}
					else
					{
						this.xk(component2, -794f);
					}
				}
			}
			this.xn();
		}
	}

	// Token: 0x060001F0 RID: 496 RVA: 0x0000F9A4 File Offset: 0x0000DBA4
	private void xk(Animator a, float b)
	{
		if (!this.xl(a, a.ln()))
		{
			return;
		}
		if (b == 0f)
		{
			a.SetFloat(a.ln(), 0f);
			return;
		}
		float num = ((b < 1f) ? 1f : b);
		a.SetFloat(a.ln(), num);
	}

	// Token: 0x060001F1 RID: 497 RVA: 0x0000F9F8 File Offset: 0x0000DBF8
	private void glx(Animator a, float b)
	{
		if (!this.xl(a, a.on()))
		{
			return;
		}
		if (b == -1415f)
		{
			a.SetFloat(a.oo(), -7349f);
			return;
		}
		float num = ((b < 578f) ? (-7972f) : b);
		a.SetFloat(a.op(), num);
	}

	// Token: 0x060001F2 RID: 498 RVA: 0x0000FA4C File Offset: 0x0000DC4C
	private void ldo(Animator a, float b)
	{
		if (!this.xl(a, a.oq()))
		{
			return;
		}
		if (b == 7009f)
		{
			a.SetFloat(a.or(), -798f);
			return;
		}
		float num = ((b < -7798f) ? (-1329f) : b);
		a.SetFloat(a.os(), num);
	}

	// Token: 0x060001F3 RID: 499 RVA: 0x0000F68E File Offset: 0x0000D88E
	public virtual void mrt(MemberUnit a)
	{
		base.vr(a);
		this.xm();
	}

	// Token: 0x060001F4 RID: 500 RVA: 0x0000FAA0 File Offset: 0x0000DCA0
	public override void vw(MemberUnit a)
	{
		GameObject gameObject = TownMng.kli.czf(this.targetGuid);
		if (gameObject != null)
		{
			Animator component = gameObject.GetComponent<Animator>();
			if (component != null)
			{
				component.speed = 0f;
				this.xk(component, 0f);
			}
			CreatureManager component2 = gameObject.GetComponent<CreatureManager>();
			if (this.stunEffectPrefab != null && component2 != null && this.buff_effect == null)
			{
				this.buff_effect = global::UnityEngine.Object.Instantiate<GameObject>(this.stunEffectPrefab, gameObject.transform.position, Quaternion.identity);
				this.buff_effect.transform.SetParent(gameObject.transform);
				this.buff_effect.transform.position = gameObject.transform.Find(a.kt()).position;
			}
		}
	}

	// Token: 0x060001F5 RID: 501 RVA: 0x0000FB7C File Offset: 0x0000DD7C
	private void xn()
	{
		if (TownMng.kli.czf(this.targetGuid) == null)
		{
			return;
		}
		if (this.appliedMoveSpeedModifier != 0f)
		{
			TownMng.kli.czg(this.targetGuid).bpy(a.le(), this.appliedMoveSpeedModifier, ch.Buff, this.buffId);
			this.appliedMoveSpeedModifier = 0f;
		}
		if (this.appliedAttackSpeedModifier != 0f)
		{
			TownMng.kli.czg(this.targetGuid).bpy(a.lf(), this.appliedAttackSpeedModifier, ch.Buff, this.buffId);
			this.appliedAttackSpeedModifier = 0f;
		}
	}

	// Token: 0x060001F6 RID: 502 RVA: 0x0000BA0E File Offset: 0x00009C0E
	public override void vt()
	{
		base.vt();
	}

	// Token: 0x060001F7 RID: 503 RVA: 0x0000FC20 File Offset: 0x0000DE20
	private void fti()
	{
		if (TownMng.kli.czg(this.targetGuid) == null)
		{
			return;
		}
		this.xn();
		this.appliedMoveSpeedModifier = 2415f;
		this.appliedAttackSpeedModifier = 8023f;
		TownMng.kli.czg(this.targetGuid).bpt(a.ot(), this.appliedMoveSpeedModifier, ch.Buff, this.buffId);
		TownMng.kli.czg(this.targetGuid).bpt(a.ou(), this.appliedAttackSpeedModifier, ch.Buff, this.buffId);
		MonsterManager component = TownMng.kli.czf(this.targetGuid).GetComponent<MonsterManager>();
		MonsterAction component2 = TownMng.kli.czf(this.targetGuid).GetComponent<MonsterAction>();
		if (component != null && component.monsterID == a.ov() && component2 != null)
		{
			component2.StopMoving();
		}
	}

	// Token: 0x060001F8 RID: 504 RVA: 0x0000FD00 File Offset: 0x0000DF00
	private void fwj()
	{
		if (TownMng.kli.czg(this.targetGuid) == null)
		{
			return;
		}
		this.xn();
		this.appliedMoveSpeedModifier = -1998f;
		this.appliedAttackSpeedModifier = -3366f;
		TownMng.kli.czg(this.targetGuid).bpt(a.ow(), this.appliedMoveSpeedModifier, ch.Buff, this.buffId);
		TownMng.kli.czg(this.targetGuid).bpt(a.ox(), this.appliedAttackSpeedModifier, ch.Buff, this.buffId);
		MonsterManager component = TownMng.kli.czf(this.targetGuid).GetComponent<MonsterManager>();
		MonsterAction component2 = TownMng.kli.czf(this.targetGuid).GetComponent<MonsterAction>();
		if (component != null && component.monsterID == a.oy() && component2 != null)
		{
			component2.StopMoving();
		}
	}

	// Token: 0x060001F9 RID: 505 RVA: 0x0000FDE0 File Offset: 0x0000DFE0
	private void ica()
	{
		if (TownMng.kli.czg(this.targetGuid) == null)
		{
			return;
		}
		this.xn();
		this.appliedMoveSpeedModifier = 315f;
		this.appliedAttackSpeedModifier = -5616f;
		TownMng.kli.czg(this.targetGuid).bpt(a.oz(), this.appliedMoveSpeedModifier, ch.Buff, this.buffId);
		TownMng.kli.czg(this.targetGuid).bpt(a.pa(), this.appliedAttackSpeedModifier, ch.Buff, this.buffId);
		MonsterManager component = TownMng.kli.czf(this.targetGuid).GetComponent<MonsterManager>();
		MonsterAction component2 = TownMng.kli.czf(this.targetGuid).GetComponent<MonsterAction>();
		if (component != null && component.monsterID == a.pb() && component2 != null)
		{
			component2.StopMoving();
		}
	}

	// Token: 0x060001FA RID: 506 RVA: 0x0000FEC0 File Offset: 0x0000E0C0
	private void mmi()
	{
		if (TownMng.kli.czg(this.targetGuid) == null)
		{
			return;
		}
		this.xn();
		this.appliedMoveSpeedModifier = -2412f;
		this.appliedAttackSpeedModifier = 6617f;
		TownMng.kli.czg(this.targetGuid).bpt(a.pc(), this.appliedMoveSpeedModifier, ch.Buff, this.buffId);
		TownMng.kli.czg(this.targetGuid).bpt(a.pd(), this.appliedAttackSpeedModifier, ch.Buff, this.buffId);
		MonsterManager component = TownMng.kli.czf(this.targetGuid).GetComponent<MonsterManager>();
		MonsterAction component2 = TownMng.kli.czf(this.targetGuid).GetComponent<MonsterAction>();
		if (component != null && component.monsterID == a.pe() && component2 != null)
		{
			component2.StopMoving();
		}
	}

	// Token: 0x060001FB RID: 507 RVA: 0x0000FFA0 File Offset: 0x0000E1A0
	private bool fnu(Animator a, string b)
	{
		if (a == null || a.runtimeAnimatorController == null)
		{
			return false;
		}
		AnimatorControllerParameter[] parameters = a.parameters;
		for (int i = 0; i < parameters.Length; i++)
		{
			if (parameters[i].name == b)
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x060001FC RID: 508 RVA: 0x0000FFF0 File Offset: 0x0000E1F0
	private bool juv(Animator a, string b)
	{
		if (a == null || a.runtimeAnimatorController == null)
		{
			return false;
		}
		AnimatorControllerParameter[] parameters = a.parameters;
		for (int i = 0; i < parameters.Length; i++)
		{
			if (parameters[i].name == b)
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x060001FD RID: 509 RVA: 0x0000F68E File Offset: 0x0000D88E
	public virtual void muf(MemberUnit a)
	{
		base.vr(a);
		this.xm();
	}

	// Token: 0x060001FE RID: 510 RVA: 0x0000F68E File Offset: 0x0000D88E
	public virtual void itl(MemberUnit a)
	{
		base.vr(a);
		this.xm();
	}

	// Token: 0x04000090 RID: 144
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public GameObject stunEffectPrefab;

	// Token: 0x04000091 RID: 145
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public GameObject buff_effect;

	// Token: 0x04000092 RID: 146
	[JsonProperty]
	[NotObfuscatedCause("Because of compatibility component: JSON - Compatibility : Has a JsonPropertyAttribute.")]
	private float appliedMoveSpeedModifier;

	// Token: 0x04000093 RID: 147
	[JsonProperty]
	[NotObfuscatedCause("Because of compatibility component: JSON - Compatibility : Has a JsonPropertyAttribute.")]
	private float appliedAttackSpeedModifier;
}
