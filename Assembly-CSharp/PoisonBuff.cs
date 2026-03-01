using System;
using System.Linq;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using Newtonsoft.Json;
using OPS.Obfuscator.Attribute;
using UnityEngine;

// Token: 0x02000022 RID: 34
[NotObfuscatedCause("Class: Because of compatibility component: .Net Framework - Compatibility : Because of the 'Do not obfuscate serializable classes' settings.")]
[NotObfuscatedCause("Namespace: Because of compatibility component: .Net Framework - Compatibility : Because of the 'Do not obfuscate serializable classes' settings.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[Serializable]
public class PoisonBuff : Buff
{
	// Token: 0x06000149 RID: 329 RVA: 0x0000C0E0 File Offset: 0x0000A2E0
	public virtual void ccz(MemberUnit a)
	{
		GameObject gameObject = TownMng.kli.czf(this.targetGuid);
		if (this.poisonEffectPrefab != null && this.jck == null && gameObject != null)
		{
			this.jck = global::UnityEngine.Object.Instantiate<GameObject>(this.poisonEffectPrefab, gameObject.transform.position, Quaternion.identity);
			this.jck.transform.SetParent(gameObject.transform);
			cc cc = gameObject.GetComponents<MonoBehaviour>().OfType<cc>().FirstOrDefault<cc>();
			if (cc != null)
			{
				float num = cc.nqd;
				this.jck.transform.localPosition = Vector3.zero;
				this.jck.transform.position += new Vector3(5430f, num / -9803f, 4118f);
			}
		}
	}

	// Token: 0x0600014A RID: 330 RVA: 0x0000C1C4 File Offset: 0x0000A3C4
	public override void vv()
	{
		if (this.currentStacks < this.maxStacks)
		{
			this.currentStacks++;
			this.duration = this.baseDuration * (float)(80 - this.currentStacks + 1) / 80f;
			if (this.duration < 0.3f)
			{
				this.duration = 0.3f;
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
				gameObject.GetComponent<HeroManager>().bet(this.jcl * (float)this.currentStacks * 1.6f, 0f, 0f, default(Vector3));
				Debug.Log(string.Concat(new string[]
				{
					a.lz(),
					(this.jcl * (float)this.currentStacks * 1.6f).ToString(),
					a.ma(),
					this.currentStacks.ToString(),
					a.mb(),
					this.duration.ToString(a.mc()),
					a.md()
				}));
			}
			else if (gameObject.GetComponent<MonsterManager>() != null)
			{
				gameObject.GetComponent<MonsterManager>().dec(this.jcl * (float)this.currentStacks * 1.6f, null, 0f, 0f, default(Vector3), a.me(), false);
				Debug.Log(string.Concat(new string[]
				{
					a.lz(),
					(this.jcl * (float)this.currentStacks * 1.6f).ToString(),
					a.ma(),
					this.currentStacks.ToString(),
					a.mb(),
					this.duration.ToString(a.mc()),
					a.md()
				}));
			}
		}
		this.nextDamageTime = GameTime.kek + this.damageInterval * (double)GameTime.GameTimeScale;
	}

	// Token: 0x0600014B RID: 331 RVA: 0x0000C3E0 File Offset: 0x0000A5E0
	public virtual void hzw()
	{
		base.vs();
		if (this.jck != null)
		{
			global::UnityEngine.Object.Destroy(this.jck);
			this.jck = null;
		}
	}

	// Token: 0x0600014C RID: 332 RVA: 0x0000C408 File Offset: 0x0000A608
	public override void vr(MemberUnit a)
	{
		base.vr(a);
		this.nextDamageTime = GameTime.kek + this.damageInterval * (double)GameTime.GameTimeScale;
	}

	// Token: 0x0600014D RID: 333 RVA: 0x0000C42C File Offset: 0x0000A62C
	public override void vw(MemberUnit a)
	{
		GameObject gameObject = TownMng.kli.czf(this.targetGuid);
		if (this.poisonEffectPrefab != null && this.jck == null && gameObject != null)
		{
			this.jck = global::UnityEngine.Object.Instantiate<GameObject>(this.poisonEffectPrefab, gameObject.transform.position, Quaternion.identity);
			this.jck.transform.SetParent(gameObject.transform);
			cc cc = gameObject.GetComponents<MonoBehaviour>().OfType<cc>().FirstOrDefault<cc>();
			if (cc != null)
			{
				float num = cc.nqd;
				this.jck.transform.localPosition = Vector3.zero;
				this.jck.transform.position += new Vector3(0f, num / 5f, 0f);
			}
		}
	}

	// Token: 0x0600014E RID: 334 RVA: 0x0000C3E0 File Offset: 0x0000A5E0
	public override void vs()
	{
		base.vs();
		if (this.jck != null)
		{
			global::UnityEngine.Object.Destroy(this.jck);
			this.jck = null;
		}
	}

	// Token: 0x0600014F RID: 335 RVA: 0x0000C3E0 File Offset: 0x0000A5E0
	public virtual void hnu()
	{
		base.vs();
		if (this.jck != null)
		{
			global::UnityEngine.Object.Destroy(this.jck);
			this.jck = null;
		}
	}

	// Token: 0x06000150 RID: 336 RVA: 0x0000C510 File Offset: 0x0000A710
	public virtual void xz()
	{
		base.vt();
		if (GameTime.kek >= this.nextDamageTime)
		{
			GameObject gameObject = TownMng.kli.czf(this.targetGuid);
			if (gameObject != null)
			{
				if (gameObject.GetComponent<HeroManager>() != null)
				{
					gameObject.GetComponent<HeroManager>().bet(this.jcl * (float)this.currentStacks * 5928f, 7203f, -7603f, default(Vector3));
				}
				else if (gameObject.GetComponent<MonsterManager>() != null)
				{
					gameObject.GetComponent<MonsterManager>().dec(this.jcl * (float)this.currentStacks * -4624f, null, -5386f, 9572f, default(Vector3), a.mf(), false);
				}
			}
			this.nextDamageTime = GameTime.kek + this.damageInterval * (double)GameTime.GameTimeScale;
		}
	}

	// Token: 0x06000151 RID: 337 RVA: 0x0000C3E0 File Offset: 0x0000A5E0
	public virtual void brt()
	{
		base.vs();
		if (this.jck != null)
		{
			global::UnityEngine.Object.Destroy(this.jck);
			this.jck = null;
		}
	}

	// Token: 0x06000152 RID: 338 RVA: 0x0000C5F4 File Offset: 0x0000A7F4
	public PoisonBuff(float duration, float damagePerTick, bool isStackable = false, int maxStacks = 1, GameObject poisonEffectPrefab = null)
	{
		this.buffId = a.gn();
		this.buffName = a.mg();
		this.baseDuration = duration;
		this.duration = duration;
		this.isPermanent = false;
		this.isPositive = false;
		this.isStackable = isStackable;
		this.maxStacks = maxStacks;
		this.jcl = damagePerTick;
		this.poisonEffectPrefab = poisonEffectPrefab;
		if (poisonEffectPrefab == null)
		{
			this.poisonEffectPrefab = FXController.ntt.fx_buff_poison;
		}
	}

	// Token: 0x06000153 RID: 339 RVA: 0x0000C408 File Offset: 0x0000A608
	public virtual void ndl(MemberUnit a)
	{
		base.vr(a);
		this.nextDamageTime = GameTime.kek + this.damageInterval * (double)GameTime.GameTimeScale;
	}

	// Token: 0x06000154 RID: 340 RVA: 0x0000C680 File Offset: 0x0000A880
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
					gameObject.GetComponent<HeroManager>().bet(this.jcl * (float)this.currentStacks * 2f, 0f, 0f, default(Vector3));
				}
				else if (gameObject.GetComponent<MonsterManager>() != null)
				{
					gameObject.GetComponent<MonsterManager>().dec(this.jcl * (float)this.currentStacks * 2f, null, 0f, 0f, default(Vector3), a.me(), false);
				}
			}
			this.nextDamageTime = GameTime.kek + this.damageInterval * (double)GameTime.GameTimeScale;
		}
	}

	// Token: 0x04000074 RID: 116
	private GameObject jck;

	// Token: 0x04000075 RID: 117
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	public GameObject poisonEffectPrefab;

	// Token: 0x04000076 RID: 118
	[JsonProperty]
	[NotObfuscatedCause("Because of compatibility component: JSON - Compatibility : Has a JsonPropertyAttribute.")]
	private double damageInterval = 1.0;

	// Token: 0x04000077 RID: 119
	[JsonProperty]
	[NotObfuscatedCause("Because of compatibility component: JSON - Compatibility : Has a JsonPropertyAttribute.")]
	private double nextDamageTime;

	// Token: 0x04000078 RID: 120
	[JsonProperty]
	[NotObfuscatedCause("Because of compatibility component: JSON - Compatibility : Has a JsonPropertyAttribute.")]
	private float baseDuration;

	// Token: 0x04000079 RID: 121
	private float jcl;
}
