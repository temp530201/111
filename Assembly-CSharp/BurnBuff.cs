using System;
using System.Linq;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using Newtonsoft.Json;
using OPS.Obfuscator.Attribute;
using UnityEngine;

// Token: 0x0200001D RID: 29
[NotObfuscatedCause("Class: Because of compatibility component: .Net Framework - Compatibility : Because of the 'Do not obfuscate serializable classes' settings.")]
[NotObfuscatedCause("Namespace: Because of compatibility component: .Net Framework - Compatibility : Because of the 'Do not obfuscate serializable classes' settings.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[Serializable]
public class BurnBuff : Buff
{
	// Token: 0x06000102 RID: 258 RVA: 0x00009D96 File Offset: 0x00007F96
	public virtual void fcg(MemberUnit a)
	{
		base.vr(a);
		this.nextDamageTime = GameTime.kek + this.damageInterval * (double)GameTime.GameTimeScale;
	}

	// Token: 0x06000103 RID: 259 RVA: 0x00009DB8 File Offset: 0x00007FB8
	public BurnBuff(float duration, float damagePerTick, bool isStackable = false, int maxStacks = 1, GameObject burnEffectPrefab = null)
	{
		this.buffId = a.gm();
		this.buffName = a.kn();
		this.isPositive = false;
		this.baseDuration = duration;
		this.duration = duration;
		this.isPermanent = false;
		this.isStackable = isStackable;
		this.maxStacks = maxStacks;
		this.damagePerTick = damagePerTick;
		this.burnEffectPrefab = burnEffectPrefab;
		if (burnEffectPrefab == null)
		{
			this.burnEffectPrefab = FXController.ntt.fx_buff_burn;
		}
	}

	// Token: 0x06000104 RID: 260 RVA: 0x00009E44 File Offset: 0x00008044
	public virtual void bjm(MemberUnit a)
	{
		GameObject gameObject = TownMng.kli.czf(a.guid);
		if (this.burnEffectPrefab != null && this.jcg == null && gameObject != null)
		{
			this.jcg = global::UnityEngine.Object.Instantiate<GameObject>(this.burnEffectPrefab, gameObject.transform.position, Quaternion.identity);
			this.jcg.transform.SetParent(gameObject.transform);
			cc cc = gameObject.GetComponents<MonoBehaviour>().OfType<cc>().FirstOrDefault<cc>();
			if (cc != null)
			{
				float num = cc.nqd;
				this.jcg.transform.localPosition = Vector3.zero;
				this.jcg.transform.position += new Vector3(3908f, num / 6628f, -5999f);
			}
		}
	}

	// Token: 0x06000105 RID: 261 RVA: 0x00009D96 File Offset: 0x00007F96
	public virtual void isr(MemberUnit a)
	{
		base.vr(a);
		this.nextDamageTime = GameTime.kek + this.damageInterval * (double)GameTime.GameTimeScale;
	}

	// Token: 0x06000106 RID: 262 RVA: 0x00009F28 File Offset: 0x00008128
	public virtual void ort()
	{
		base.vs();
		if (this.jcg != null)
		{
			global::UnityEngine.Object.Destroy(this.jcg);
			this.jcg = null;
		}
	}

	// Token: 0x06000107 RID: 263 RVA: 0x00009D96 File Offset: 0x00007F96
	public virtual void kuq(MemberUnit a)
	{
		base.vr(a);
		this.nextDamageTime = GameTime.kek + this.damageInterval * (double)GameTime.GameTimeScale;
	}

	// Token: 0x06000108 RID: 264 RVA: 0x00009D96 File Offset: 0x00007F96
	public virtual void dak(MemberUnit a)
	{
		base.vr(a);
		this.nextDamageTime = GameTime.kek + this.damageInterval * (double)GameTime.GameTimeScale;
	}

	// Token: 0x06000109 RID: 265 RVA: 0x00009F50 File Offset: 0x00008150
	public override void vv()
	{
		if (this.currentStacks < this.maxStacks)
		{
			this.currentStacks++;
			this.duration = this.baseDuration * (float)(35 - this.currentStacks + 1) / 35f;
			if (this.duration < 0.4f)
			{
				this.duration = 0.4f;
			}
			if (!this.isPermanent)
			{
				this.remainingTime = this.duration;
			}
		}
		GameObject gameObject = TownMng.kli.czf(this.targetGuid);
		if (gameObject != null)
		{
			if (gameObject.GetComponent<HeroManager>() != null)
			{
				gameObject.GetComponent<HeroManager>().bet(this.damagePerTick * (float)this.currentStacks * 2f, 0f, 0f, default(Vector3));
			}
			else if (gameObject.GetComponent<MonsterManager>() != null)
			{
				gameObject.GetComponent<MonsterManager>().dec(this.damagePerTick * (float)this.currentStacks * 3f, null, 0f, 0f, default(Vector3), a.es(), false);
			}
		}
		this.nextDamageTime = GameTime.kek + this.damageInterval * (double)GameTime.GameTimeScale;
	}

	// Token: 0x0600010A RID: 266 RVA: 0x0000A084 File Offset: 0x00008284
	public override void vw(MemberUnit a)
	{
		GameObject gameObject = TownMng.kli.czf(a.guid);
		if (this.burnEffectPrefab != null && this.jcg == null && gameObject != null)
		{
			this.jcg = global::UnityEngine.Object.Instantiate<GameObject>(this.burnEffectPrefab, gameObject.transform.position, Quaternion.identity);
			this.jcg.transform.SetParent(gameObject.transform);
			cc cc = gameObject.GetComponents<MonoBehaviour>().OfType<cc>().FirstOrDefault<cc>();
			if (cc != null)
			{
				float num = cc.nqd;
				this.jcg.transform.localPosition = Vector3.zero;
				this.jcg.transform.position += new Vector3(0f, num / 5f, 0f);
			}
		}
	}

	// Token: 0x0600010B RID: 267 RVA: 0x0000A168 File Offset: 0x00008368
	public override void vt()
	{
		base.vt();
		if (GameTime.kek >= this.nextDamageTime)
		{
			GameObject gameObject = TownMng.kli.czf(this.targetGuid);
			if (gameObject != null)
			{
				if (gameObject.GetComponent<HeroManager>() != null)
				{
					gameObject.GetComponent<HeroManager>().bet(this.damagePerTick * (float)this.currentStacks * 2f, 0f, 0f, default(Vector3));
				}
				else if (gameObject.GetComponent<MonsterManager>() != null)
				{
					gameObject.GetComponent<MonsterManager>().dec(this.damagePerTick * (float)this.currentStacks * 3f, null, 0f, 0f, default(Vector3), a.es(), false);
				}
			}
			this.nextDamageTime = GameTime.kek + this.damageInterval * (double)GameTime.GameTimeScale;
		}
	}

	// Token: 0x0600010C RID: 268 RVA: 0x0000A24C File Offset: 0x0000844C
	public virtual void ele()
	{
		if (this.currentStacks < this.maxStacks)
		{
			this.currentStacks++;
			this.duration = this.baseDuration * (float)(57 - this.currentStacks + 1) / -6289f;
			if (this.duration < 4475f)
			{
				this.duration = -653f;
			}
			if (!this.isPermanent)
			{
				this.remainingTime = this.duration;
			}
		}
		GameObject gameObject = TownMng.kli.czf(this.targetGuid);
		if (gameObject != null)
		{
			if (gameObject.GetComponent<HeroManager>() != null)
			{
				gameObject.GetComponent<HeroManager>().bet(this.damagePerTick * (float)this.currentStacks * 8840f, 1999f, 3991f, default(Vector3));
			}
			else if (gameObject.GetComponent<MonsterManager>() != null)
			{
				gameObject.GetComponent<MonsterManager>().dec(this.damagePerTick * (float)this.currentStacks * -9337f, null, 355f, 499f, default(Vector3), a.ko(), false);
			}
		}
		this.nextDamageTime = GameTime.kek + this.damageInterval * (double)GameTime.GameTimeScale;
	}

	// Token: 0x0600010D RID: 269 RVA: 0x00009D96 File Offset: 0x00007F96
	public override void vr(MemberUnit a)
	{
		base.vr(a);
		this.nextDamageTime = GameTime.kek + this.damageInterval * (double)GameTime.GameTimeScale;
	}

	// Token: 0x0600010E RID: 270 RVA: 0x00009F28 File Offset: 0x00008128
	public virtual void mqi()
	{
		base.vs();
		if (this.jcg != null)
		{
			global::UnityEngine.Object.Destroy(this.jcg);
			this.jcg = null;
		}
	}

	// Token: 0x0600010F RID: 271 RVA: 0x00009F28 File Offset: 0x00008128
	public virtual void hnm()
	{
		base.vs();
		if (this.jcg != null)
		{
			global::UnityEngine.Object.Destroy(this.jcg);
			this.jcg = null;
		}
	}

	// Token: 0x06000110 RID: 272 RVA: 0x00009F28 File Offset: 0x00008128
	public override void vs()
	{
		base.vs();
		if (this.jcg != null)
		{
			global::UnityEngine.Object.Destroy(this.jcg);
			this.jcg = null;
		}
	}

	// Token: 0x06000111 RID: 273 RVA: 0x0000A380 File Offset: 0x00008580
	public virtual void dns()
	{
		base.vt();
		if (GameTime.kek >= this.nextDamageTime)
		{
			GameObject gameObject = TownMng.kli.czf(this.targetGuid);
			if (gameObject != null)
			{
				if (gameObject.GetComponent<HeroManager>() != null)
				{
					gameObject.GetComponent<HeroManager>().bet(this.damagePerTick * (float)this.currentStacks * 1821f, 7766f, -22f, default(Vector3));
				}
				else if (gameObject.GetComponent<MonsterManager>() != null)
				{
					gameObject.GetComponent<MonsterManager>().dec(this.damagePerTick * (float)this.currentStacks * 4083f, null, -1421f, 4393f, default(Vector3), a.kp(), false);
				}
			}
			this.nextDamageTime = GameTime.kek + this.damageInterval * (double)GameTime.GameTimeScale;
		}
	}

	// Token: 0x06000112 RID: 274 RVA: 0x00009F28 File Offset: 0x00008128
	public virtual void ham()
	{
		base.vs();
		if (this.jcg != null)
		{
			global::UnityEngine.Object.Destroy(this.jcg);
			this.jcg = null;
		}
	}

	// Token: 0x06000113 RID: 275 RVA: 0x0000A464 File Offset: 0x00008664
	public virtual void hif(MemberUnit a)
	{
		GameObject gameObject = TownMng.kli.czf(a.guid);
		if (this.burnEffectPrefab != null && this.jcg == null && gameObject != null)
		{
			this.jcg = global::UnityEngine.Object.Instantiate<GameObject>(this.burnEffectPrefab, gameObject.transform.position, Quaternion.identity);
			this.jcg.transform.SetParent(gameObject.transform);
			cc cc = gameObject.GetComponents<MonoBehaviour>().OfType<cc>().FirstOrDefault<cc>();
			if (cc != null)
			{
				float num = cc.nqd;
				this.jcg.transform.localPosition = Vector3.zero;
				this.jcg.transform.position += new Vector3(-9917f, num / 6214f, -1560f);
			}
		}
	}

	// Token: 0x04000061 RID: 97
	private GameObject jcg;

	// Token: 0x04000062 RID: 98
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public GameObject burnEffectPrefab;

	// Token: 0x04000063 RID: 99
	[JsonProperty]
	[NotObfuscatedCause("Because of compatibility component: JSON - Compatibility : Has a JsonPropertyAttribute.")]
	private double damageInterval = 1.0;

	// Token: 0x04000064 RID: 100
	[JsonProperty]
	[NotObfuscatedCause("Because of compatibility component: JSON - Compatibility : Has a JsonPropertyAttribute.")]
	private double nextDamageTime;

	// Token: 0x04000065 RID: 101
	[JsonProperty]
	[NotObfuscatedCause("Because of compatibility component: JSON - Compatibility : Has a JsonPropertyAttribute.")]
	private float damagePerTick;

	// Token: 0x04000066 RID: 102
	[JsonProperty]
	[NotObfuscatedCause("Because of compatibility component: JSON - Compatibility : Has a JsonPropertyAttribute.")]
	private float baseDuration;
}
