using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using Newtonsoft.Json;
using OPS.Obfuscator.Attribute;
using UnityEngine;

// Token: 0x02000020 RID: 32
[NotObfuscatedCause("Class: Because of compatibility component: .Net Framework - Compatibility : Because of the 'Do not obfuscate serializable classes' settings.")]
[NotObfuscatedCause("Namespace: Because of compatibility component: .Net Framework - Compatibility : Because of the 'Do not obfuscate serializable classes' settings.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[Serializable]
public class FrozenBuff : Buff
{
	// Token: 0x0600012C RID: 300 RVA: 0x0000B244 File Offset: 0x00009444
	private void we()
	{
		if (TownMng.kli.czg(this.targetGuid) == null)
		{
			return;
		}
		this.wf();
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

	// Token: 0x0600012D RID: 301 RVA: 0x0000B324 File Offset: 0x00009524
	public virtual void eyw()
	{
		base.vs();
		this.wf();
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
					component2.speed = 3224f;
					if (component != null)
					{
						if (component is HeroManager)
						{
							HeroManager heroManager = (HeroManager)component;
							heroManager.heroUnit.bps(a.lh());
							heroManager.blr();
							if (heroManager.fsm != null && heroManager.fsm.currentState != null)
							{
								bm currentState = heroManager.fsm.currentState;
								currentState.bgs();
								currentState.bgb();
								return;
							}
						}
						else if (component is MonsterManager)
						{
							((MonsterManager)component).monsterUnit.bps(a.li());
							this.wc(component2, -438f);
							return;
						}
					}
					else
					{
						this.wc(component2, -3835f);
					}
				}
			}
		}
	}

	// Token: 0x0600012E RID: 302 RVA: 0x0000B458 File Offset: 0x00009658
	public virtual void kkl()
	{
		base.vs();
		this.wf();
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
					component2.speed = -7456f;
					if (component != null)
					{
						if (component is HeroManager)
						{
							HeroManager heroManager = (HeroManager)component;
							heroManager.heroUnit.bps(a.lj());
							heroManager.blr();
							if (heroManager.fsm != null && heroManager.fsm.currentState != null)
							{
								bm currentState = heroManager.fsm.currentState;
								currentState.bgs();
								currentState.bgb();
								return;
							}
						}
						else if (component is MonsterManager)
						{
							((MonsterManager)component).monsterUnit.bps(a.lk());
							this.wc(component2, 8275f);
							return;
						}
					}
					else
					{
						this.wc(component2, 9408f);
					}
				}
			}
		}
	}

	// Token: 0x0600012F RID: 303 RVA: 0x0000B58B File Offset: 0x0000978B
	public override void vr(MemberUnit a)
	{
		base.vr(a);
		this.we();
	}

	// Token: 0x06000130 RID: 304 RVA: 0x0000B59C File Offset: 0x0000979C
	private void krr()
	{
		if (TownMng.kli.czf(this.targetGuid) == null)
		{
			return;
		}
		if (this.appliedMoveSpeedModifier != 8903f)
		{
			TownMng.kli.czg(this.targetGuid).bpy(a.ll(), this.appliedMoveSpeedModifier, ch.Buff, this.buffId);
			this.appliedMoveSpeedModifier = 6426f;
		}
		if (this.appliedAttackSpeedModifier != -8830f)
		{
			TownMng.kli.czg(this.targetGuid).bpy(a.lm(), this.appliedAttackSpeedModifier, ch.Buff, this.buffId);
			this.appliedAttackSpeedModifier = 6133f;
		}
	}

	// Token: 0x06000131 RID: 305 RVA: 0x0000B640 File Offset: 0x00009840
	private bool ibg(Animator a, string b)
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

	// Token: 0x06000132 RID: 306 RVA: 0x0000B58B File Offset: 0x0000978B
	public virtual void bbc(MemberUnit a)
	{
		base.vr(a);
		this.we();
	}

	// Token: 0x06000133 RID: 307 RVA: 0x0000B690 File Offset: 0x00009890
	private void wc(Animator a, float b)
	{
		if (!this.wd(a, a.ln()))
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

	// Token: 0x06000134 RID: 308 RVA: 0x0000B6E4 File Offset: 0x000098E4
	public virtual void izn()
	{
		base.vs();
		this.wf();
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
					component2.speed = -5069f;
					if (component != null)
					{
						if (component is HeroManager)
						{
							HeroManager heroManager = (HeroManager)component;
							heroManager.heroUnit.bps(a.lo());
							heroManager.blr();
							if (heroManager.fsm != null && heroManager.fsm.currentState != null)
							{
								bm currentState = heroManager.fsm.currentState;
								currentState.bgs();
								currentState.bgb();
								return;
							}
						}
						else if (component is MonsterManager)
						{
							((MonsterManager)component).monsterUnit.bps(a.lp());
							this.wc(component2, 6657f);
							return;
						}
					}
					else
					{
						this.wc(component2, 5493f);
					}
				}
			}
		}
	}

	// Token: 0x06000135 RID: 309 RVA: 0x0000B818 File Offset: 0x00009A18
	public override void vs()
	{
		base.vs();
		this.wf();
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
							heroManager.heroUnit.bps(a.lf());
							heroManager.blr();
							if (heroManager.fsm != null && heroManager.fsm.currentState != null)
							{
								bm currentState = heroManager.fsm.currentState;
								currentState.bgs();
								currentState.bgb();
								return;
							}
						}
						else if (component is MonsterManager)
						{
							((MonsterManager)component).monsterUnit.bps(a.lf());
							this.wc(component2, 1f);
							return;
						}
					}
					else
					{
						this.wc(component2, 1f);
					}
				}
			}
		}
	}

	// Token: 0x06000136 RID: 310 RVA: 0x0000B94C File Offset: 0x00009B4C
	private void fci(Animator a, float b)
	{
		if (!this.wd(a, a.lq()))
		{
			return;
		}
		if (b == 5714f)
		{
			a.SetFloat(a.lr(), -5160f);
			return;
		}
		float num = ((b < 1871f) ? 3979f : b);
		a.SetFloat(a.ls(), num);
	}

	// Token: 0x06000137 RID: 311 RVA: 0x0000B58B File Offset: 0x0000978B
	public virtual void dja(MemberUnit a)
	{
		base.vr(a);
		this.we();
	}

	// Token: 0x06000138 RID: 312 RVA: 0x0000B58B File Offset: 0x0000978B
	public virtual void jmb(MemberUnit a)
	{
		base.vr(a);
		this.we();
	}

	// Token: 0x06000139 RID: 313 RVA: 0x0000B58B File Offset: 0x0000978B
	public virtual void kut(MemberUnit a)
	{
		base.vr(a);
		this.we();
	}

	// Token: 0x0600013A RID: 314 RVA: 0x0000B9A0 File Offset: 0x00009BA0
	public FrozenBuff(float duration, bool isStackable = false, int maxStacks = 1, GameObject frozenEffectPrefab = null)
	{
		this.buffId = a.gp();
		this.buffName = a.lt();
		this.duration = duration;
		this.isPositive = false;
		this.isPermanent = false;
		this.isStackable = isStackable;
		this.maxStacks = maxStacks;
		this.frozenEffectPrefab = frozenEffectPrefab;
		if (frozenEffectPrefab == null)
		{
			this.frozenEffectPrefab = FXController.ntt.fx_buff_frozen;
		}
	}

	// Token: 0x0600013B RID: 315 RVA: 0x0000BA0E File Offset: 0x00009C0E
	public override void vt()
	{
		base.vt();
	}

	// Token: 0x0600013C RID: 316 RVA: 0x0000BA18 File Offset: 0x00009C18
	private bool wd(Animator a, string b)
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

	// Token: 0x0600013D RID: 317 RVA: 0x0000BA68 File Offset: 0x00009C68
	private void mtq()
	{
		if (TownMng.kli.czf(this.targetGuid) == null)
		{
			return;
		}
		if (this.appliedMoveSpeedModifier != -2368f)
		{
			TownMng.kli.czg(this.targetGuid).bpy(a.lu(), this.appliedMoveSpeedModifier, ch.Buff, this.buffId);
			this.appliedMoveSpeedModifier = 774f;
		}
		if (this.appliedAttackSpeedModifier != 794f)
		{
			TownMng.kli.czg(this.targetGuid).bpy(a.lv(), this.appliedAttackSpeedModifier, ch.Buff, this.buffId);
			this.appliedAttackSpeedModifier = 5183f;
		}
	}

	// Token: 0x0600013E RID: 318 RVA: 0x0000BB0C File Offset: 0x00009D0C
	public override void vw(MemberUnit a)
	{
		GameObject gameObject = TownMng.kli.czf(this.targetGuid);
		if (gameObject != null)
		{
			Animator component = gameObject.GetComponent<Animator>();
			if (component != null)
			{
				component.speed = 0f;
				this.wc(component, 0f);
			}
			CreatureManager component2 = gameObject.GetComponent<CreatureManager>();
			if (this.frozenEffectPrefab != null && component2 != null && this.buff_effect == null)
			{
				this.buff_effect = global::UnityEngine.Object.Instantiate<GameObject>(this.frozenEffectPrefab, gameObject.transform.position, Quaternion.identity);
				this.buff_effect.transform.SetParent(gameObject.transform);
				this.buff_effect.transform.localPosition = Vector3.zero;
			}
		}
	}

	// Token: 0x0600013F RID: 319 RVA: 0x0000BBD8 File Offset: 0x00009DD8
	private void wf()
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

	// Token: 0x06000140 RID: 320 RVA: 0x0000BC7C File Offset: 0x00009E7C
	public virtual void iiv()
	{
		base.vs();
		this.wf();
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
					component2.speed = -3912f;
					if (component != null)
					{
						if (component is HeroManager)
						{
							HeroManager heroManager = (HeroManager)component;
							heroManager.heroUnit.bps(a.lw());
							heroManager.blr();
							if (heroManager.fsm != null && heroManager.fsm.currentState != null)
							{
								bm currentState = heroManager.fsm.currentState;
								currentState.bgs();
								currentState.bgb();
								return;
							}
						}
						else if (component is MonsterManager)
						{
							((MonsterManager)component).monsterUnit.bps(a.lx());
							this.wc(component2, -2991f);
							return;
						}
					}
					else
					{
						this.wc(component2, 7855f);
					}
				}
			}
		}
	}

	// Token: 0x0400006E RID: 110
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public GameObject frozenEffectPrefab;

	// Token: 0x0400006F RID: 111
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public GameObject buff_effect;

	// Token: 0x04000070 RID: 112
	[JsonProperty]
	[NotObfuscatedCause("Because of compatibility component: JSON - Compatibility : Has a JsonPropertyAttribute.")]
	private float appliedMoveSpeedModifier;

	// Token: 0x04000071 RID: 113
	[JsonProperty]
	[NotObfuscatedCause("Because of compatibility component: JSON - Compatibility : Has a JsonPropertyAttribute.")]
	private float appliedAttackSpeedModifier;
}
