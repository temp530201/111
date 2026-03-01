using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

// Token: 0x02000021 RID: 33
[NotObfuscatedCause("Class: Because of compatibility component: .Net Framework - Compatibility : Because of the 'Do not obfuscate serializable classes' settings.")]
[NotObfuscatedCause("Namespace: Because of compatibility component: .Net Framework - Compatibility : Because of the 'Do not obfuscate serializable classes' settings.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[Serializable]
public class LoveBuff : Buff
{
	// Token: 0x06000141 RID: 321 RVA: 0x0000BDB0 File Offset: 0x00009FB0
	public override void vs()
	{
		if (TownMng.kli.czf(this.targetGuid) != null)
		{
			GameObject gameObject = TownMng.kli.czf(this.targetGuid);
			if (gameObject != null)
			{
				MonsterManager component = gameObject.GetComponent<MonsterManager>();
				HeroManager component2 = gameObject.GetComponent<HeroManager>();
				if (component != null)
				{
					component.monsterUnit.isCharm = false;
					component.target = null;
					component.fsm.bhy(bn.patrol);
				}
				else
				{
					component2 != null;
				}
			}
			if (this.jcj != null)
			{
				global::UnityEngine.Object.Destroy(this.jcj);
				this.jcj = null;
			}
		}
	}

	// Token: 0x06000142 RID: 322 RVA: 0x0000BE54 File Offset: 0x0000A054
	public override void vr(MemberUnit a)
	{
		base.vr(a);
		GameObject gameObject = TownMng.kli.czf(this.targetGuid);
		if (gameObject != null)
		{
			MonsterManager component = gameObject.GetComponent<MonsterManager>();
			HeroManager component2 = gameObject.GetComponent<HeroManager>();
			if (component != null)
			{
				if (component.monsterUnit.isBoss)
				{
					return;
				}
				component.monsterUnit.isCharm = true;
				component.target = null;
				if (!this.jcd)
				{
					component.fsm.bhy(bn.patrol);
					return;
				}
			}
			else
			{
				component2 != null;
			}
		}
	}

	// Token: 0x06000143 RID: 323 RVA: 0x0000BED8 File Offset: 0x0000A0D8
	public override void vw(MemberUnit a)
	{
		GameObject gameObject = TownMng.kli.czf(a.guid);
		if (gameObject != null && this.loveEffectPrefab != null && this.jcj == null)
		{
			this.jcj = global::UnityEngine.Object.Instantiate<GameObject>(this.loveEffectPrefab, gameObject.transform.position, Quaternion.identity);
			this.jcj.transform.SetParent(gameObject.transform);
			this.jcj.transform.position = gameObject.transform.Find(a.kt()).position;
		}
	}

	// Token: 0x06000144 RID: 324 RVA: 0x0000BF78 File Offset: 0x0000A178
	public virtual void lqv(MemberUnit a)
	{
		base.vr(a);
		GameObject gameObject = TownMng.kli.czf(this.targetGuid);
		if (gameObject != null)
		{
			MonsterManager component = gameObject.GetComponent<MonsterManager>();
			HeroManager component2 = gameObject.GetComponent<HeroManager>();
			if (component != null)
			{
				if (component.monsterUnit.isBoss)
				{
					return;
				}
				component.monsterUnit.isCharm = true;
				component.target = null;
				if (!this.jcd)
				{
					component.fsm.bhy(bn.patrol);
					return;
				}
			}
			else
			{
				component2 != null;
			}
		}
	}

	// Token: 0x06000145 RID: 325 RVA: 0x0000BFFC File Offset: 0x0000A1FC
	public virtual void evp(MemberUnit a)
	{
		base.vr(a);
		GameObject gameObject = TownMng.kli.czf(this.targetGuid);
		if (gameObject != null)
		{
			MonsterManager component = gameObject.GetComponent<MonsterManager>();
			HeroManager component2 = gameObject.GetComponent<HeroManager>();
			if (component != null)
			{
				if (component.monsterUnit.isBoss)
				{
					return;
				}
				component.monsterUnit.isCharm = true;
				component.target = null;
				if (!this.jcd)
				{
					component.fsm.bhy(bn.patrol);
					return;
				}
			}
			else
			{
				component2 != null;
			}
		}
	}

	// Token: 0x06000146 RID: 326 RVA: 0x0000A604 File Offset: 0x00008804
	public override void vv()
	{
		base.vv();
		TownMng.kli.czf(this.targetGuid) != null;
	}

	// Token: 0x06000147 RID: 327 RVA: 0x0000C080 File Offset: 0x0000A280
	public LoveBuff(float duration, GameObject loveEffectPrefab = null)
	{
		this.buffId = a.gq();
		this.buffName = a.ly();
		this.duration = duration;
		this.isPermanent = false;
		this.isPositive = false;
		this.loveEffectPrefab = loveEffectPrefab;
		if (loveEffectPrefab == null)
		{
			this.loveEffectPrefab = FXController.ntt.fx_buff_love;
		}
	}

	// Token: 0x06000148 RID: 328 RVA: 0x0000A604 File Offset: 0x00008804
	public virtual void kny()
	{
		base.vv();
		TownMng.kli.czf(this.targetGuid) != null;
	}

	// Token: 0x04000072 RID: 114
	private GameObject jcj;

	// Token: 0x04000073 RID: 115
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public GameObject loveEffectPrefab;
}
