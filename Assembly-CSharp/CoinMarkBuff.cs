using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

// Token: 0x0200001E RID: 30
[NotObfuscatedCause("Class: Because of compatibility component: .Net Framework - Compatibility : Because of the 'Do not obfuscate serializable classes' settings.")]
[NotObfuscatedCause("Namespace: Because of compatibility component: .Net Framework - Compatibility : Because of the 'Do not obfuscate serializable classes' settings.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[Serializable]
public class CoinMarkBuff : Buff
{
	// Token: 0x06000114 RID: 276 RVA: 0x0000A548 File Offset: 0x00008748
	public virtual void ojr()
	{
		MonsterManager component = TownMng.kli.czf(this.targetGuid).GetComponent<MonsterManager>();
		if (TownMng.kli.czf(this.targetGuid) != null && component != null && component.monsterType != fi.theif)
		{
			TownMng.kli.cze(a.kq(), (int)((float)this.coinCount * this.coinMarkMult * this.coinBonusMult), TownMng.kli.czf(this.targetGuid).transform.position, component.monsterUnit.id, a.kr());
		}
		if (this.jch != null)
		{
			global::UnityEngine.Object.Destroy(this.jch);
			this.jch = null;
		}
	}

	// Token: 0x06000115 RID: 277 RVA: 0x0000A604 File Offset: 0x00008804
	public virtual void fdi()
	{
		base.vv();
		TownMng.kli.czf(this.targetGuid) != null;
	}

	// Token: 0x06000116 RID: 278 RVA: 0x0000A623 File Offset: 0x00008823
	public override void vr(MemberUnit a)
	{
		base.vr(a);
	}

	// Token: 0x06000117 RID: 279 RVA: 0x0000A62C File Offset: 0x0000882C
	public virtual void lb(MemberUnit a)
	{
		if (this.coinMarkEffectPrefab != null && this.jch == null)
		{
			GameObject gameObject = TownMng.kli.czf(a.guid);
			if (gameObject != null)
			{
				this.jch = global::UnityEngine.Object.Instantiate<GameObject>(this.coinMarkEffectPrefab, gameObject.transform.position, Quaternion.identity);
				this.jch.transform.SetParent(gameObject.transform.Find(a.ks()));
				this.jch.transform.localPosition = Vector3.zero;
			}
		}
	}

	// Token: 0x06000118 RID: 280 RVA: 0x0000A6C8 File Offset: 0x000088C8
	public override void vw(MemberUnit a)
	{
		if (this.coinMarkEffectPrefab != null && this.jch == null)
		{
			GameObject gameObject = TownMng.kli.czf(a.guid);
			if (gameObject != null)
			{
				this.jch = global::UnityEngine.Object.Instantiate<GameObject>(this.coinMarkEffectPrefab, gameObject.transform.position, Quaternion.identity);
				this.jch.transform.SetParent(gameObject.transform.Find(a.kt()));
				this.jch.transform.localPosition = Vector3.zero;
			}
		}
	}

	// Token: 0x06000119 RID: 281 RVA: 0x0000A764 File Offset: 0x00008964
	public override void vs()
	{
		MonsterManager component = TownMng.kli.czf(this.targetGuid).GetComponent<MonsterManager>();
		if (TownMng.kli.czf(this.targetGuid) != null && component != null && component.monsterType != fi.theif)
		{
			TownMng.kli.cze(a.ku(), (int)((float)this.coinCount * this.coinMarkMult * this.coinBonusMult), TownMng.kli.czf(this.targetGuid).transform.position, component.monsterUnit.id, a.s());
		}
		if (this.jch != null)
		{
			global::UnityEngine.Object.Destroy(this.jch);
			this.jch = null;
		}
	}

	// Token: 0x0600011A RID: 282 RVA: 0x0000A820 File Offset: 0x00008A20
	public virtual void lot()
	{
		MonsterManager component = TownMng.kli.czf(this.targetGuid).GetComponent<MonsterManager>();
		if (TownMng.kli.czf(this.targetGuid) != null && component != null && component.monsterType != fi.theif)
		{
			TownMng.kli.cze(a.kv(), (int)((float)this.coinCount * this.coinMarkMult * this.coinBonusMult), TownMng.kli.czf(this.targetGuid).transform.position, component.monsterUnit.id, a.kw());
		}
		if (this.jch != null)
		{
			global::UnityEngine.Object.Destroy(this.jch);
			this.jch = null;
		}
	}

	// Token: 0x0600011B RID: 283 RVA: 0x0000A623 File Offset: 0x00008823
	public virtual void niu(MemberUnit a)
	{
		base.vr(a);
	}

	// Token: 0x0600011C RID: 284 RVA: 0x0000A604 File Offset: 0x00008804
	public override void vv()
	{
		base.vv();
		TownMng.kli.czf(this.targetGuid) != null;
	}

	// Token: 0x0600011D RID: 285 RVA: 0x0000A8DC File Offset: 0x00008ADC
	public virtual void lbf()
	{
		MonsterManager component = TownMng.kli.czf(this.targetGuid).GetComponent<MonsterManager>();
		if (TownMng.kli.czf(this.targetGuid) != null && component != null && component.monsterType != fi.theif)
		{
			TownMng.kli.cze(a.kx(), (int)((float)this.coinCount * this.coinMarkMult * this.coinBonusMult), TownMng.kli.czf(this.targetGuid).transform.position, component.monsterUnit.id, a.ky());
		}
		if (this.jch != null)
		{
			global::UnityEngine.Object.Destroy(this.jch);
			this.jch = null;
		}
	}

	// Token: 0x0600011E RID: 286 RVA: 0x0000A998 File Offset: 0x00008B98
	public virtual void kcb()
	{
		MonsterManager component = TownMng.kli.czf(this.targetGuid).GetComponent<MonsterManager>();
		if (TownMng.kli.czf(this.targetGuid) != null && component != null && component.monsterType != fi.theif)
		{
			TownMng.kli.cze(a.kz(), (int)((float)this.coinCount * this.coinMarkMult * this.coinBonusMult), TownMng.kli.czf(this.targetGuid).transform.position, component.monsterUnit.id, a.la());
		}
		if (this.jch != null)
		{
			global::UnityEngine.Object.Destroy(this.jch);
			this.jch = null;
		}
	}

	// Token: 0x0600011F RID: 287 RVA: 0x0000AA54 File Offset: 0x00008C54
	public virtual void kkr(MemberUnit a)
	{
		if (this.coinMarkEffectPrefab != null && this.jch == null)
		{
			GameObject gameObject = TownMng.kli.czf(a.guid);
			if (gameObject != null)
			{
				this.jch = global::UnityEngine.Object.Instantiate<GameObject>(this.coinMarkEffectPrefab, gameObject.transform.position, Quaternion.identity);
				this.jch.transform.SetParent(gameObject.transform.Find(a.lb()));
				this.jch.transform.localPosition = Vector3.zero;
			}
		}
	}

	// Token: 0x06000120 RID: 288 RVA: 0x0000A623 File Offset: 0x00008823
	public virtual void dtq(MemberUnit a)
	{
		base.vr(a);
	}

	// Token: 0x06000121 RID: 289 RVA: 0x0000AAF0 File Offset: 0x00008CF0
	public CoinMarkBuff(int coinCount, float coinMarkMult, GameObject coinMarkEffectPrefab = null)
	{
		this.buffId = a.gt();
		this.buffName = a.lc();
		this.isPositive = false;
		this.coinCount = coinCount;
		this.coinMarkMult = coinMarkMult;
		this.isPermanent = true;
		this.isStackable = false;
		this.maxStacks = 1;
		this.coinMarkEffectPrefab = coinMarkEffectPrefab;
		if (coinMarkEffectPrefab == null)
		{
			this.coinMarkEffectPrefab = FXController.ntt.fx_buff_coin_mark;
		}
	}

	// Token: 0x04000067 RID: 103
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public int coinCount;

	// Token: 0x04000068 RID: 104
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public float coinBonusMult = 1f;

	// Token: 0x04000069 RID: 105
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public float coinMarkMult;

	// Token: 0x0400006A RID: 106
	private GameObject jch;

	// Token: 0x0400006B RID: 107
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public GameObject coinMarkEffectPrefab;
}
