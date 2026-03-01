using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

// Token: 0x0200001F RID: 31
[NotObfuscatedCause("Class: Because of compatibility component: .Net Framework - Compatibility : Because of the 'Do not obfuscate serializable classes' settings.")]
[NotObfuscatedCause("Namespace: Because of compatibility component: .Net Framework - Compatibility : Because of the 'Do not obfuscate serializable classes' settings.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[Serializable]
public class FearBuff : Buff
{
	// Token: 0x06000122 RID: 290 RVA: 0x0000AB70 File Offset: 0x00008D70
	public virtual void bpn(MemberUnit a)
	{
		if (a == null)
		{
			return;
		}
		GameObject gameObject = TownMng.kli.czf(a.guid);
		if (gameObject == null)
		{
			return;
		}
		if (this.fearEffectPrefab != null && this.jci == null)
		{
			this.jci = global::UnityEngine.Object.Instantiate<GameObject>(this.fearEffectPrefab, gameObject.transform.position, Quaternion.identity);
			this.jci.transform.SetParent(gameObject.transform);
			this.jci.transform.localPosition = Vector3.zero;
		}
		if (gameObject.GetComponent<HeroManager>() != null)
		{
			gameObject.GetComponent<HeroManager>().bmj(FXController.ntt.fx_emoji_fear);
		}
		if (gameObject.GetComponent<MonsterManager>() != null)
		{
			gameObject.GetComponent<MonsterManager>().dfd(FXController.ntt.fx_emoji_fear);
		}
	}

	// Token: 0x06000123 RID: 291 RVA: 0x0000AC4C File Offset: 0x00008E4C
	public override void vr(MemberUnit a)
	{
		base.vr(a);
		if (this.jcd)
		{
			return;
		}
		if (a == null)
		{
			return;
		}
		GameObject gameObject = TownMng.kli.czf(a.guid);
		if (gameObject == null)
		{
			return;
		}
		if (gameObject.GetComponent<HeroManager>() != null)
		{
			gameObject.GetComponent<HeroManager>().fsm.bga(m.fear);
		}
		if (gameObject.GetComponent<MonsterManager>() != null && !gameObject.GetComponent<MonsterManager>().monsterUnit.isBoss)
		{
			gameObject.GetComponent<MonsterManager>().fsm.bhy(bn.fear);
		}
	}

	// Token: 0x06000124 RID: 292 RVA: 0x0000ACDC File Offset: 0x00008EDC
	public FearBuff(float duration, GameObject fearEffectPrefab = null)
	{
		this.buffId = a.go();
		this.buffName = a.ld();
		this.duration = duration;
		this.isPermanent = false;
		this.isPositive = false;
		this.maxStacks = 1;
		this.fearEffectPrefab = fearEffectPrefab;
		fearEffectPrefab == null;
	}

	// Token: 0x06000125 RID: 293 RVA: 0x0000AD30 File Offset: 0x00008F30
	public virtual void liz(MemberUnit a)
	{
		if (a == null)
		{
			return;
		}
		GameObject gameObject = TownMng.kli.czf(a.guid);
		if (gameObject == null)
		{
			return;
		}
		if (this.fearEffectPrefab != null && this.jci == null)
		{
			this.jci = global::UnityEngine.Object.Instantiate<GameObject>(this.fearEffectPrefab, gameObject.transform.position, Quaternion.identity);
			this.jci.transform.SetParent(gameObject.transform);
			this.jci.transform.localPosition = Vector3.zero;
		}
		if (gameObject.GetComponent<HeroManager>() != null)
		{
			gameObject.GetComponent<HeroManager>().bmj(FXController.ntt.fx_emoji_fear);
		}
		if (gameObject.GetComponent<MonsterManager>() != null)
		{
			gameObject.GetComponent<MonsterManager>().dfd(FXController.ntt.fx_emoji_fear);
		}
	}

	// Token: 0x06000126 RID: 294 RVA: 0x0000AE0C File Offset: 0x0000900C
	public virtual void mkn()
	{
		base.vs();
		GameObject gameObject = TownMng.kli.czf(this.targetGuid);
		if (gameObject != null)
		{
			if (gameObject.GetComponent<HeroManager>() != null && gameObject.GetComponent<HeroManager>().emoji != null)
			{
				global::UnityEngine.Object.Destroy(gameObject.GetComponent<HeroManager>().emoji);
			}
			if (gameObject.GetComponent<MonsterManager>() != null && gameObject.GetComponent<MonsterManager>().emoji != null)
			{
				global::UnityEngine.Object.Destroy(gameObject.GetComponent<MonsterManager>().emoji);
			}
		}
		if (this.jci != null)
		{
			global::UnityEngine.Object.Destroy(this.jci);
			this.jci = null;
		}
	}

	// Token: 0x06000127 RID: 295 RVA: 0x0000AEBC File Offset: 0x000090BC
	public override void vs()
	{
		base.vs();
		GameObject gameObject = TownMng.kli.czf(this.targetGuid);
		if (gameObject != null)
		{
			if (gameObject.GetComponent<HeroManager>() != null && gameObject.GetComponent<HeroManager>().emoji != null)
			{
				global::UnityEngine.Object.Destroy(gameObject.GetComponent<HeroManager>().emoji);
			}
			if (gameObject.GetComponent<MonsterManager>() != null && gameObject.GetComponent<MonsterManager>().emoji != null)
			{
				global::UnityEngine.Object.Destroy(gameObject.GetComponent<MonsterManager>().emoji);
			}
		}
		if (this.jci != null)
		{
			global::UnityEngine.Object.Destroy(this.jci);
			this.jci = null;
		}
	}

	// Token: 0x06000128 RID: 296 RVA: 0x0000AF6C File Offset: 0x0000916C
	public virtual void oqp(MemberUnit a)
	{
		base.vr(a);
		if (this.jcd)
		{
			return;
		}
		if (a == null)
		{
			return;
		}
		GameObject gameObject = TownMng.kli.czf(a.guid);
		if (gameObject == null)
		{
			return;
		}
		if (gameObject.GetComponent<HeroManager>() != null)
		{
			gameObject.GetComponent<HeroManager>().fsm.bga((m)91);
		}
		if (gameObject.GetComponent<MonsterManager>() != null && !gameObject.GetComponent<MonsterManager>().monsterUnit.isBoss)
		{
			gameObject.GetComponent<MonsterManager>().fsm.bhy(bn.fear);
		}
	}

	// Token: 0x06000129 RID: 297 RVA: 0x0000AFFC File Offset: 0x000091FC
	public virtual void jfx(MemberUnit a)
	{
		if (a == null)
		{
			return;
		}
		GameObject gameObject = TownMng.kli.czf(a.guid);
		if (gameObject == null)
		{
			return;
		}
		if (this.fearEffectPrefab != null && this.jci == null)
		{
			this.jci = global::UnityEngine.Object.Instantiate<GameObject>(this.fearEffectPrefab, gameObject.transform.position, Quaternion.identity);
			this.jci.transform.SetParent(gameObject.transform);
			this.jci.transform.localPosition = Vector3.zero;
		}
		if (gameObject.GetComponent<HeroManager>() != null)
		{
			gameObject.GetComponent<HeroManager>().bmj(FXController.ntt.fx_emoji_fear);
		}
		if (gameObject.GetComponent<MonsterManager>() != null)
		{
			gameObject.GetComponent<MonsterManager>().dfd(FXController.ntt.fx_emoji_fear);
		}
	}

	// Token: 0x0600012A RID: 298 RVA: 0x0000B0D8 File Offset: 0x000092D8
	public virtual void hly(MemberUnit a)
	{
		base.vr(a);
		if (this.jcd)
		{
			return;
		}
		if (a == null)
		{
			return;
		}
		GameObject gameObject = TownMng.kli.czf(a.guid);
		if (gameObject == null)
		{
			return;
		}
		if (gameObject.GetComponent<HeroManager>() != null)
		{
			gameObject.GetComponent<HeroManager>().fsm.bga((m)(-12));
		}
		if (gameObject.GetComponent<MonsterManager>() != null && !gameObject.GetComponent<MonsterManager>().monsterUnit.isBoss)
		{
			gameObject.GetComponent<MonsterManager>().fsm.bhy(bn.fear);
		}
	}

	// Token: 0x0600012B RID: 299 RVA: 0x0000B168 File Offset: 0x00009368
	public override void vw(MemberUnit a)
	{
		if (a == null)
		{
			return;
		}
		GameObject gameObject = TownMng.kli.czf(a.guid);
		if (gameObject == null)
		{
			return;
		}
		if (this.fearEffectPrefab != null && this.jci == null)
		{
			this.jci = global::UnityEngine.Object.Instantiate<GameObject>(this.fearEffectPrefab, gameObject.transform.position, Quaternion.identity);
			this.jci.transform.SetParent(gameObject.transform);
			this.jci.transform.localPosition = Vector3.zero;
		}
		if (gameObject.GetComponent<HeroManager>() != null)
		{
			gameObject.GetComponent<HeroManager>().bmj(FXController.ntt.fx_emoji_fear);
		}
		if (gameObject.GetComponent<MonsterManager>() != null)
		{
			gameObject.GetComponent<MonsterManager>().dfd(FXController.ntt.fx_emoji_fear);
		}
	}

	// Token: 0x0400006C RID: 108
	private GameObject jci;

	// Token: 0x0400006D RID: 109
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public GameObject fearEffectPrefab;
}
