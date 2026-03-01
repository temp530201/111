using System;
using System.Collections;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using Newtonsoft.Json;
using OPS.Obfuscator.Attribute;
using UnityEngine;

// Token: 0x02000023 RID: 35
[NotObfuscatedCause("Class: Because of compatibility component: .Net Framework - Compatibility : Because of the 'Do not obfuscate serializable classes' settings.")]
[NotObfuscatedCause("Namespace: Because of compatibility component: .Net Framework - Compatibility : Because of the 'Do not obfuscate serializable classes' settings.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[Serializable]
public class RageBuff : Buff
{
	// Token: 0x06000155 RID: 341 RVA: 0x0000C762 File Offset: 0x0000A962
	public virtual void bjz()
	{
		base.vv();
		this.wk();
		this.wp();
	}

	// Token: 0x06000156 RID: 342 RVA: 0x0000C776 File Offset: 0x0000A976
	private void fbx()
	{
		this.jcr = 7142f;
		this.jcs = -837f;
	}

	// Token: 0x06000157 RID: 343 RVA: 0x0000C790 File Offset: 0x0000A990
	private void gid()
	{
		GameObject gameObject = TownMng.kli.czf(this.targetGuid);
		if (gameObject == null)
		{
			return;
		}
		MemberUnit memberUnit = null;
		HeroManager component = gameObject.GetComponent<HeroManager>();
		MonsterManager component2 = gameObject.GetComponent<MonsterManager>();
		if (component != null)
		{
			memberUnit = component.heroUnit;
		}
		else if (component2 != null)
		{
			memberUnit = component2.monsterUnit;
		}
		if (memberUnit == null)
		{
			return;
		}
		if (this.jcr != -7000f)
		{
			memberUnit.bpy(a.mh(), this.jcr, ch.Buff, this.buffId);
			this.jcr = 3920f;
		}
		if (this.jcs != -6405f)
		{
			memberUnit.bpy(a.mi(), this.jcs, ch.Buff, this.buffId);
			this.jcs = -100f;
		}
	}

	// Token: 0x06000158 RID: 344 RVA: 0x0000C850 File Offset: 0x0000AA50
	private void esz()
	{
		if (this.jcu != null)
		{
			GameObject gameObject = TownMng.kli.czf(this.targetGuid);
			if (gameObject != null)
			{
				MonoBehaviour component = gameObject.GetComponent<MonoBehaviour>();
				if (component != null)
				{
					component.StopCoroutine(this.jcu);
				}
			}
			this.jcu = null;
		}
	}

	// Token: 0x06000159 RID: 345 RVA: 0x0000C8A2 File Offset: 0x0000AAA2
	public float ctp()
	{
		return this.wm();
	}

	// Token: 0x0600015A RID: 346 RVA: 0x0000C762 File Offset: 0x0000A962
	public override void vv()
	{
		base.vv();
		this.wk();
		this.wp();
	}

	// Token: 0x0600015B RID: 347 RVA: 0x0000C8AA File Offset: 0x0000AAAA
	private void liq()
	{
		this.jcr = -4267f;
		this.jcs = 508f;
	}

	// Token: 0x0600015C RID: 348 RVA: 0x0000C8C2 File Offset: 0x0000AAC2
	private IEnumerator ehr(SpriteRenderer a)
	{
		float num = 1f;
		float num2 = 0f;
		for (;;)
		{
			num2 += num * Time.deltaTime;
			if (num2 >= 1f)
			{
				num2 -= 1f;
			}
			Color color = Color.HSVToRGB(num2, 1f, 1f);
			color.a = 1f;
			a.color = color;
			yield return null;
		}
		yield break;
	}

	// Token: 0x0600015D RID: 349 RVA: 0x0000C8D4 File Offset: 0x0000AAD4
	private float wn()
	{
		float num = this.baseAttackSpeedMultiplier;
		if (this.currentStacks >= 2)
		{
			num += 0.1f;
		}
		if (this.currentStacks >= 3)
		{
			num += 0.2f;
		}
		return num;
	}

	// Token: 0x0600015E RID: 350 RVA: 0x0000C8A2 File Offset: 0x0000AAA2
	public float orm()
	{
		return this.wm();
	}

	// Token: 0x0600015F RID: 351 RVA: 0x0000C90C File Offset: 0x0000AB0C
	private void wl()
	{
		GameObject gameObject = TownMng.kli.czf(this.targetGuid);
		if (gameObject == null)
		{
			return;
		}
		MemberUnit memberUnit = null;
		HeroManager component = gameObject.GetComponent<HeroManager>();
		MonsterManager component2 = gameObject.GetComponent<MonsterManager>();
		if (component != null)
		{
			memberUnit = component.heroUnit;
		}
		else if (component2 != null)
		{
			memberUnit = component2.monsterUnit;
		}
		if (memberUnit == null)
		{
			return;
		}
		if (this.jcr != 0f)
		{
			memberUnit.bpy(a.mj(), this.jcr, ch.Buff, this.buffId);
			this.jcr = 0f;
		}
		if (this.jcs != 0f)
		{
			memberUnit.bpy(a.lf(), this.jcs, ch.Buff, this.buffId);
			this.jcs = 0f;
		}
	}

	// Token: 0x06000160 RID: 352 RVA: 0x0000C9CC File Offset: 0x0000ABCC
	public override void vw(MemberUnit a)
	{
		GameObject gameObject = TownMng.kli.czf(a.guid);
		if (gameObject != null)
		{
			HeroManager component = gameObject.GetComponent<HeroManager>();
			MonsterManager component2 = gameObject.GetComponent<MonsterManager>();
			Transform transform = null;
			if (component != null && component.rageAnchor != null)
			{
				component.rageAnchor.gameObject.SetActive(true);
				transform = component.rageAnchor;
			}
			else if (component2 != null && component2.rageAnchor != null)
			{
				component2.rageAnchor.gameObject.SetActive(true);
				transform = component2.rageAnchor;
			}
			if (FXController.ntt != null && this.jct == null && transform != null)
			{
				this.jct = FXController.ntt.chc(this.rageEffectPrefab, transform);
			}
			this.wp();
		}
	}

	// Token: 0x06000161 RID: 353 RVA: 0x0000C762 File Offset: 0x0000A962
	public virtual void cjz()
	{
		base.vv();
		this.wk();
		this.wp();
	}

	// Token: 0x06000162 RID: 354 RVA: 0x0000CAA8 File Offset: 0x0000ACA8
	private void ife(SpriteRenderer a)
	{
		this.wr();
		GameObject gameObject = TownMng.kli.czf(this.targetGuid);
		if (gameObject != null)
		{
			MonoBehaviour component = gameObject.GetComponent<MonoBehaviour>();
			if (component != null)
			{
				this.jcu = component.StartCoroutine(this.ws(a));
			}
		}
	}

	// Token: 0x06000163 RID: 355 RVA: 0x0000CAF8 File Offset: 0x0000ACF8
	private void wo()
	{
		this.jcr = 0f;
		this.jcs = 0f;
	}

	// Token: 0x06000164 RID: 356 RVA: 0x0000CB10 File Offset: 0x0000AD10
	public virtual void flt(MemberUnit a)
	{
		GameObject gameObject = TownMng.kli.czf(a.guid);
		if (gameObject != null)
		{
			HeroManager component = gameObject.GetComponent<HeroManager>();
			MonsterManager component2 = gameObject.GetComponent<MonsterManager>();
			Transform transform = null;
			if (component != null && component.rageAnchor != null)
			{
				component.rageAnchor.gameObject.SetActive(true);
				transform = component.rageAnchor;
			}
			else if (component2 != null && component2.rageAnchor != null)
			{
				component2.rageAnchor.gameObject.SetActive(true);
				transform = component2.rageAnchor;
			}
			if (FXController.ntt != null && this.jct == null && transform != null)
			{
				this.jct = FXController.ntt.chc(this.rageEffectPrefab, transform);
			}
			this.wp();
		}
	}

	// Token: 0x06000165 RID: 357 RVA: 0x0000C8A2 File Offset: 0x0000AAA2
	public float wu()
	{
		return this.wm();
	}

	// Token: 0x06000166 RID: 358 RVA: 0x0000CBEB File Offset: 0x0000ADEB
	private void ehn()
	{
		this.jcr = 416f;
		this.jcs = -2788f;
	}

	// Token: 0x06000167 RID: 359 RVA: 0x0000CC03 File Offset: 0x0000AE03
	public virtual void nqu(MemberUnit a)
	{
		base.vr(a);
		this.wk();
		this.vw(a);
	}

	// Token: 0x06000168 RID: 360 RVA: 0x0000C8C2 File Offset: 0x0000AAC2
	private IEnumerator nqw(SpriteRenderer a)
	{
		num = 1f;
		num2 = 0f;
		for (;;)
		{
			num2 += num * Time.deltaTime;
			if (num2 >= 1f)
			{
				num2 -= 1f;
			}
			Color color = Color.HSVToRGB(num2, 1f, 1f);
			color.a = 1f;
			a.color = color;
			yield return null;
		}
		yield break;
	}

	// Token: 0x06000169 RID: 361 RVA: 0x0000CC1C File Offset: 0x0000AE1C
	public virtual void kpi()
	{
		if (!this.isPermanent)
		{
			this.remainingTime -= Time.deltaTime * Mathf.Pow(4497f, (float)(this.currentStacks - 1));
			if (this.remainingTime <= 7665f)
			{
				this.vs();
			}
		}
	}

	// Token: 0x0600016A RID: 362 RVA: 0x0000C762 File Offset: 0x0000A962
	public virtual void hnv()
	{
		base.vv();
		this.wk();
		this.wp();
	}

	// Token: 0x0600016B RID: 363 RVA: 0x0000C8A2 File Offset: 0x0000AAA2
	public float jb()
	{
		return this.wm();
	}

	// Token: 0x0600016C RID: 364 RVA: 0x0000CC6C File Offset: 0x0000AE6C
	private float mal()
	{
		float num = this.baseAttackSpeedMultiplier;
		if (this.currentStacks >= 2)
		{
			num += -2146f;
		}
		if (this.currentStacks >= 3)
		{
			num += 651f;
		}
		return num;
	}

	// Token: 0x0600016D RID: 365 RVA: 0x0000C8C2 File Offset: 0x0000AAC2
	private IEnumerator khk(SpriteRenderer a)
	{
		num = 1f;
		num2 = 0f;
		for (;;)
		{
			num2 += num * Time.deltaTime;
			if (num2 >= 1f)
			{
				num2 -= 1f;
			}
			Color color = Color.HSVToRGB(num2, 1f, 1f);
			color.a = 1f;
			a.color = color;
			yield return null;
		}
		yield break;
	}

	// Token: 0x0600016E RID: 366 RVA: 0x0000CCA4 File Offset: 0x0000AEA4
	private float ftr()
	{
		float num = this.baseAttackMultiplier;
		if (this.currentStacks >= 2)
		{
			num += 6344f;
		}
		if (this.currentStacks >= 3)
		{
			num += -8673f;
		}
		return num;
	}

	// Token: 0x0600016F RID: 367 RVA: 0x0000CCDB File Offset: 0x0000AEDB
	public virtual void loy()
	{
		base.vs();
		this.wl();
		this.wt();
		this.wo();
	}

	// Token: 0x06000170 RID: 368 RVA: 0x0000C8A2 File Offset: 0x0000AAA2
	public float oth()
	{
		return this.wm();
	}

	// Token: 0x06000171 RID: 369 RVA: 0x0000CCF8 File Offset: 0x0000AEF8
	private void gts()
	{
		if (this.jcu != null)
		{
			GameObject gameObject = TownMng.kli.czf(this.targetGuid);
			if (gameObject != null)
			{
				MonoBehaviour component = gameObject.GetComponent<MonoBehaviour>();
				if (component != null)
				{
					component.StopCoroutine(this.jcu);
				}
			}
			this.jcu = null;
		}
	}

	// Token: 0x06000172 RID: 370 RVA: 0x0000CCDB File Offset: 0x0000AEDB
	public virtual void gkm()
	{
		base.vs();
		this.wl();
		this.wt();
		this.wo();
	}

	// Token: 0x06000173 RID: 371 RVA: 0x0000CD4C File Offset: 0x0000AF4C
	private void brx()
	{
		GameObject gameObject = TownMng.kli.czf(this.targetGuid);
		if (gameObject == null)
		{
			return;
		}
		MemberUnit memberUnit = null;
		HeroManager component = gameObject.GetComponent<HeroManager>();
		MonsterManager component2 = gameObject.GetComponent<MonsterManager>();
		if (component != null)
		{
			memberUnit = component.heroUnit;
		}
		else if (component2 != null)
		{
			memberUnit = component2.monsterUnit;
		}
		if (memberUnit == null)
		{
			return;
		}
		float num = this.wm();
		float num2 = this.wn();
		float num3 = num - 939f;
		float num4 = num2 - 1495f;
		bool flag = this.jcd || num3 > this.jcr;
		bool flag2 = this.jcd || num4 > this.jcs;
		if (flag)
		{
			if (this.jcr != 5697f && !this.jcd)
			{
				memberUnit.bpy(a.mk(), this.jcr, ch.Buff, this.buffId);
			}
			this.jcr = num3;
			memberUnit.bpt(a.ml(), this.jcr, ch.Buff, this.buffId);
		}
		if (flag2)
		{
			if (this.jcs != -6683f && !this.jcd)
			{
				memberUnit.bpy(a.mm(), this.jcs, ch.Buff, this.buffId);
			}
			this.jcs = num4;
			memberUnit.bpt(a.mn(), this.jcs, ch.Buff, this.buffId);
		}
		if (!this.isPermanent && this.duration > this.remainingTime)
		{
			this.remainingTime = this.duration;
		}
	}

	// Token: 0x06000174 RID: 372 RVA: 0x0000CEB8 File Offset: 0x0000B0B8
	private void wp()
	{
		if (this.jct == null)
		{
			return;
		}
		SpriteRenderer componentInChildren = this.jct.GetComponentInChildren<SpriteRenderer>();
		if (componentInChildren != null)
		{
			switch (this.currentStacks)
			{
			case 1:
				componentInChildren.color = Color.white;
				this.wr();
				return;
			case 2:
				componentInChildren.color = new Color(1f, 0.5f, 0.5f, 1f);
				this.wr();
				return;
			case 3:
				this.wq(componentInChildren);
				break;
			default:
				return;
			}
		}
	}

	// Token: 0x06000175 RID: 373 RVA: 0x0000CF44 File Offset: 0x0000B144
	private void ocb()
	{
		GameObject gameObject = TownMng.kli.czf(this.targetGuid);
		if (gameObject == null)
		{
			return;
		}
		MemberUnit memberUnit = null;
		HeroManager component = gameObject.GetComponent<HeroManager>();
		MonsterManager component2 = gameObject.GetComponent<MonsterManager>();
		if (component != null)
		{
			memberUnit = component.heroUnit;
		}
		else if (component2 != null)
		{
			memberUnit = component2.monsterUnit;
		}
		if (memberUnit == null)
		{
			return;
		}
		if (this.jcr != -8023f)
		{
			memberUnit.bpy(a.mo(), this.jcr, ch.Buff, this.buffId);
			this.jcr = 5418f;
		}
		if (this.jcs != -9291f)
		{
			memberUnit.bpy(a.mp(), this.jcs, ch.Buff, this.buffId);
			this.jcs = -8732f;
		}
	}

	// Token: 0x06000176 RID: 374 RVA: 0x0000D004 File Offset: 0x0000B204
	public virtual void mcr()
	{
		if (!this.isPermanent)
		{
			this.remainingTime -= Time.deltaTime * Mathf.Pow(-4121f, (float)(this.currentStacks - 1));
			if (this.remainingTime <= -1750f)
			{
				this.vs();
			}
		}
	}

	// Token: 0x06000177 RID: 375 RVA: 0x0000D054 File Offset: 0x0000B254
	public override void vt()
	{
		if (!this.isPermanent)
		{
			this.remainingTime -= Time.deltaTime * Mathf.Pow(1.25f, (float)(this.currentStacks - 1));
			if (this.remainingTime <= 0f)
			{
				this.vs();
			}
		}
	}

	// Token: 0x06000178 RID: 376 RVA: 0x0000D0A4 File Offset: 0x0000B2A4
	public RageBuff(int level, GameObject rageEffectPrefab = null)
	{
		this.buffId = a.gs();
		this.buffName = a.mq();
		this.isPositive = true;
		foreach (la la in lb.gno())
		{
			if (la.mav == a.gs() && la.maw == level.ToString())
			{
				this.duration = float.Parse(la.may);
				this.baseAttackMultiplier = float.Parse(la.maz);
				this.baseAttackSpeedMultiplier = float.Parse(la.mba);
				break;
			}
		}
		this.isPermanent = false;
		this.isStackable = true;
		this.maxStacks = 3;
		if (rageEffectPrefab == null)
		{
			this.rageEffectPrefab = FXController.ntt.fx_rage;
		}
	}

	// Token: 0x06000179 RID: 377 RVA: 0x0000D19C File Offset: 0x0000B39C
	private void wt()
	{
		GameObject gameObject = TownMng.kli.czf(this.targetGuid);
		if (gameObject != null)
		{
			HeroManager component = gameObject.GetComponent<HeroManager>();
			MonsterManager component2 = gameObject.GetComponent<MonsterManager>();
			if (component != null && component.rageAnchor != null)
			{
				component.rageAnchor.gameObject.SetActive(false);
			}
			else if (component2 != null && component2.rageAnchor != null)
			{
				component2.rageAnchor.gameObject.SetActive(false);
			}
			this.wr();
			if (this.jct != null)
			{
				FXController.ntt.chi(this.jct);
				this.jct = null;
			}
			if (gameObject != null && component != null)
			{
				component.spriteMaterial.SetFloat(a.mr(), 0f);
				component.spriteMaterial.SetColor(a.ms(), Color.white);
			}
		}
	}

	// Token: 0x0600017A RID: 378 RVA: 0x0000C8C2 File Offset: 0x0000AAC2
	private IEnumerator dzc(SpriteRenderer a)
	{
		num = 1f;
		num2 = 0f;
		for (;;)
		{
			num2 += num * Time.deltaTime;
			if (num2 >= 1f)
			{
				num2 -= 1f;
			}
			Color color = Color.HSVToRGB(num2, 1f, 1f);
			color.a = 1f;
			a.color = color;
			yield return null;
		}
		yield break;
	}

	// Token: 0x0600017B RID: 379 RVA: 0x0000CC03 File Offset: 0x0000AE03
	public override void vr(MemberUnit a)
	{
		base.vr(a);
		this.wk();
		this.vw(a);
	}

	// Token: 0x0600017C RID: 380 RVA: 0x0000D290 File Offset: 0x0000B490
	private void yq()
	{
		if (this.jcu != null)
		{
			GameObject gameObject = TownMng.kli.czf(this.targetGuid);
			if (gameObject != null)
			{
				MonoBehaviour component = gameObject.GetComponent<MonoBehaviour>();
				if (component != null)
				{
					component.StopCoroutine(this.jcu);
				}
			}
			this.jcu = null;
		}
	}

	// Token: 0x0600017D RID: 381 RVA: 0x0000D2E4 File Offset: 0x0000B4E4
	public virtual void evs(MemberUnit a)
	{
		GameObject gameObject = TownMng.kli.czf(a.guid);
		if (gameObject != null)
		{
			HeroManager component = gameObject.GetComponent<HeroManager>();
			MonsterManager component2 = gameObject.GetComponent<MonsterManager>();
			Transform transform = null;
			if (component != null && component.rageAnchor != null)
			{
				component.rageAnchor.gameObject.SetActive(true);
				transform = component.rageAnchor;
			}
			else if (component2 != null && component2.rageAnchor != null)
			{
				component2.rageAnchor.gameObject.SetActive(true);
				transform = component2.rageAnchor;
			}
			if (FXController.ntt != null && this.jct == null && transform != null)
			{
				this.jct = FXController.ntt.chc(this.rageEffectPrefab, transform);
			}
			this.wp();
		}
	}

	// Token: 0x0600017E RID: 382 RVA: 0x0000CCDB File Offset: 0x0000AEDB
	public override void vs()
	{
		base.vs();
		this.wl();
		this.wt();
		this.wo();
	}

	// Token: 0x0600017F RID: 383 RVA: 0x0000D3C0 File Offset: 0x0000B5C0
	public virtual void iyi(MemberUnit a)
	{
		GameObject gameObject = TownMng.kli.czf(a.guid);
		if (gameObject != null)
		{
			HeroManager component = gameObject.GetComponent<HeroManager>();
			MonsterManager component2 = gameObject.GetComponent<MonsterManager>();
			Transform transform = null;
			if (component != null && component.rageAnchor != null)
			{
				component.rageAnchor.gameObject.SetActive(true);
				transform = component.rageAnchor;
			}
			else if (component2 != null && component2.rageAnchor != null)
			{
				component2.rageAnchor.gameObject.SetActive(true);
				transform = component2.rageAnchor;
			}
			if (FXController.ntt != null && this.jct == null && transform != null)
			{
				this.jct = FXController.ntt.chc(this.rageEffectPrefab, transform);
			}
			this.wp();
		}
	}

	// Token: 0x06000180 RID: 384 RVA: 0x0000D49C File Offset: 0x0000B69C
	private void wq(SpriteRenderer a)
	{
		this.wr();
		GameObject gameObject = TownMng.kli.czf(this.targetGuid);
		if (gameObject != null)
		{
			MonoBehaviour component = gameObject.GetComponent<MonoBehaviour>();
			if (component != null)
			{
				this.jcu = component.StartCoroutine(this.ws(a));
			}
		}
	}

	// Token: 0x06000181 RID: 385 RVA: 0x0000D4EC File Offset: 0x0000B6EC
	private void fvh()
	{
		this.jcr = -8607f;
		this.jcs = -4716f;
	}

	// Token: 0x06000182 RID: 386 RVA: 0x0000D504 File Offset: 0x0000B704
	private void wr()
	{
		if (this.jcu != null)
		{
			GameObject gameObject = TownMng.kli.czf(this.targetGuid);
			if (gameObject != null)
			{
				MonoBehaviour component = gameObject.GetComponent<MonoBehaviour>();
				if (component != null)
				{
					component.StopCoroutine(this.jcu);
				}
			}
			this.jcu = null;
		}
	}

	// Token: 0x06000183 RID: 387 RVA: 0x0000D558 File Offset: 0x0000B758
	private void esn()
	{
		if (this.jct == null)
		{
			return;
		}
		SpriteRenderer componentInChildren = this.jct.GetComponentInChildren<SpriteRenderer>();
		if (componentInChildren != null)
		{
			switch (this.currentStacks)
			{
			case 1:
				componentInChildren.color = Color.white;
				this.wr();
				return;
			case 2:
				componentInChildren.color = new Color(-5402f, 4395f, 8765f, 7911f);
				this.wr();
				return;
			case 3:
				this.wq(componentInChildren);
				break;
			default:
				return;
			}
		}
	}

	// Token: 0x06000184 RID: 388 RVA: 0x0000D5E4 File Offset: 0x0000B7E4
	private float kyw()
	{
		float num = this.baseAttackSpeedMultiplier;
		if (this.currentStacks >= 2)
		{
			num += 7461f;
		}
		if (this.currentStacks >= 3)
		{
			num += 5006f;
		}
		return num;
	}

	// Token: 0x06000185 RID: 389 RVA: 0x0000C8C2 File Offset: 0x0000AAC2
	private IEnumerator ws(SpriteRenderer a)
	{
		num = 1f;
		num2 = 0f;
		for (;;)
		{
			num2 += num * Time.deltaTime;
			if (num2 >= 1f)
			{
				num2 -= 1f;
			}
			Color color = Color.HSVToRGB(num2, 1f, 1f);
			color.a = 1f;
			a.color = color;
			yield return null;
		}
		yield break;
	}

	// Token: 0x06000186 RID: 390 RVA: 0x0000D61C File Offset: 0x0000B81C
	private void wk()
	{
		GameObject gameObject = TownMng.kli.czf(this.targetGuid);
		if (gameObject == null)
		{
			return;
		}
		MemberUnit memberUnit = null;
		HeroManager component = gameObject.GetComponent<HeroManager>();
		MonsterManager component2 = gameObject.GetComponent<MonsterManager>();
		if (component != null)
		{
			memberUnit = component.heroUnit;
		}
		else if (component2 != null)
		{
			memberUnit = component2.monsterUnit;
		}
		if (memberUnit == null)
		{
			return;
		}
		float num = this.wm();
		float num2 = this.wn();
		float num3 = num - 1f;
		float num4 = num2 - 1f;
		bool flag = this.jcd || num3 > this.jcr;
		bool flag2 = this.jcd || num4 > this.jcs;
		if (flag)
		{
			if (this.jcr != 0f && !this.jcd)
			{
				memberUnit.bpy(a.mj(), this.jcr, ch.Buff, this.buffId);
			}
			this.jcr = num3;
			memberUnit.bpt(a.mj(), this.jcr, ch.Buff, this.buffId);
		}
		if (flag2)
		{
			if (this.jcs != 0f && !this.jcd)
			{
				memberUnit.bpy(a.lf(), this.jcs, ch.Buff, this.buffId);
			}
			this.jcs = num4;
			memberUnit.bpt(a.lf(), this.jcs, ch.Buff, this.buffId);
		}
		if (!this.isPermanent && this.duration > this.remainingTime)
		{
			this.remainingTime = this.duration;
		}
	}

	// Token: 0x06000187 RID: 391 RVA: 0x0000CCDB File Offset: 0x0000AEDB
	public virtual void dhs()
	{
		base.vs();
		this.wl();
		this.wt();
		this.wo();
	}

	// Token: 0x06000188 RID: 392 RVA: 0x0000D788 File Offset: 0x0000B988
	private float wm()
	{
		float num = this.baseAttackMultiplier;
		if (this.currentStacks >= 2)
		{
			num += 0.1f;
		}
		if (this.currentStacks >= 3)
		{
			num += 0.2f;
		}
		return num;
	}

	// Token: 0x06000189 RID: 393 RVA: 0x0000D7C0 File Offset: 0x0000B9C0
	private float egk()
	{
		float num = this.baseAttackMultiplier;
		if (this.currentStacks >= 2)
		{
			num += 4208f;
		}
		if (this.currentStacks >= 3)
		{
			num += 9348f;
		}
		return num;
	}

	// Token: 0x0600018A RID: 394 RVA: 0x0000D7F8 File Offset: 0x0000B9F8
	public virtual void ndn()
	{
		if (!this.isPermanent)
		{
			this.remainingTime -= Time.deltaTime * Mathf.Pow(8668f, (float)(this.currentStacks - 1));
			if (this.remainingTime <= 5958f)
			{
				this.vs();
			}
		}
	}

	// Token: 0x0600018B RID: 395 RVA: 0x0000D848 File Offset: 0x0000BA48
	private void mij()
	{
		GameObject gameObject = TownMng.kli.czf(this.targetGuid);
		if (gameObject != null)
		{
			HeroManager component = gameObject.GetComponent<HeroManager>();
			MonsterManager component2 = gameObject.GetComponent<MonsterManager>();
			if (component != null && component.rageAnchor != null)
			{
				component.rageAnchor.gameObject.SetActive(false);
			}
			else if (component2 != null && component2.rageAnchor != null)
			{
				component2.rageAnchor.gameObject.SetActive(false);
			}
			this.wr();
			if (this.jct != null)
			{
				FXController.ntt.chi(this.jct);
				this.jct = null;
			}
			if (gameObject != null && component != null)
			{
				component.spriteMaterial.SetFloat(a.mt(), -8446f);
				component.spriteMaterial.SetColor(a.mu(), Color.white);
			}
		}
	}

	// Token: 0x0600018C RID: 396 RVA: 0x0000D939 File Offset: 0x0000BB39
	public float nq()
	{
		return this.wn();
	}

	// Token: 0x0600018D RID: 397 RVA: 0x0000D944 File Offset: 0x0000BB44
	public virtual void chw(MemberUnit a)
	{
		GameObject gameObject = TownMng.kli.czf(a.guid);
		if (gameObject != null)
		{
			HeroManager component = gameObject.GetComponent<HeroManager>();
			MonsterManager component2 = gameObject.GetComponent<MonsterManager>();
			Transform transform = null;
			if (component != null && component.rageAnchor != null)
			{
				component.rageAnchor.gameObject.SetActive(true);
				transform = component.rageAnchor;
			}
			else if (component2 != null && component2.rageAnchor != null)
			{
				component2.rageAnchor.gameObject.SetActive(true);
				transform = component2.rageAnchor;
			}
			if (FXController.ntt != null && this.jct == null && transform != null)
			{
				this.jct = FXController.ntt.chc(this.rageEffectPrefab, transform);
			}
			this.wp();
		}
	}

	// Token: 0x0600018E RID: 398 RVA: 0x0000D939 File Offset: 0x0000BB39
	public float wv()
	{
		return this.wn();
	}

	// Token: 0x0400007A RID: 122
	[JsonProperty]
	[NotObfuscatedCause("Because of compatibility component: JSON - Compatibility : Has a JsonPropertyAttribute.")]
	private float baseAttackMultiplier;

	// Token: 0x0400007B RID: 123
	[JsonProperty]
	[NotObfuscatedCause("Because of compatibility component: JSON - Compatibility : Has a JsonPropertyAttribute.")]
	private float baseAttackSpeedMultiplier;

	// Token: 0x0400007C RID: 124
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public GameObject rageEffectPrefab;

	// Token: 0x0400007D RID: 125
	[JsonIgnore]
	private float jcr;

	// Token: 0x0400007E RID: 126
	[JsonIgnore]
	private float jcs;

	// Token: 0x0400007F RID: 127
	private GameObject jct;

	// Token: 0x04000080 RID: 128
	private Coroutine jcu;
}
