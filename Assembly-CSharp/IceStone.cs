using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

// Token: 0x020000DF RID: 223
[NotObfuscatedCause("Class: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[NotObfuscatedCause("Namespace: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
public class IceStone : MonoBehaviour
{
	// Token: 0x06001173 RID: 4467 RVA: 0x000A36E8 File Offset: 0x000A18E8
	private void ddq(Collider other)
	{
		if (other.gameObject.CompareTag(a.hpr()))
		{
			other.gameObject.GetComponent<MonsterManager>().dec(this.kcm, null, this.kcn, this.kco, default(Vector3), a.hps(), false);
			this.ccm(other.gameObject, a.hpt(), this.kcp);
		}
	}

	// Token: 0x06001174 RID: 4468 RVA: 0x000A3750 File Offset: 0x000A1950
	private void ccm(GameObject a, string b, float c)
	{
		MonsterManager component = a.GetComponent<MonsterManager>();
		if (component != null && component.monsterUnit.isDead)
		{
			return;
		}
		HeroManager component2 = a.GetComponent<HeroManager>();
		if (component2 != null && component2.heroUnit.isDead)
		{
			return;
		}
		if (global::UnityEngine.Random.value < c)
		{
			Buff buff = Buff.vq(b, a.gz(), null, a, 1, null);
			if (buff != null)
			{
				a.GetComponent<CreatureManager>().buffManager.vz(buff);
			}
		}
	}

	// Token: 0x06001175 RID: 4469 RVA: 0x000A37C0 File Offset: 0x000A19C0
	private void jwf(GameObject a, string b, float c)
	{
		MonsterManager component = a.GetComponent<MonsterManager>();
		if (component != null && component.monsterUnit.isDead)
		{
			return;
		}
		HeroManager component2 = a.GetComponent<HeroManager>();
		if (component2 != null && component2.heroUnit.isDead)
		{
			return;
		}
		if (global::UnityEngine.Random.value < c)
		{
			Buff buff = Buff.vq(b, a.hpu(), null, a, 1, null);
			if (buff != null)
			{
				a.GetComponent<CreatureManager>().buffManager.vz(buff);
			}
		}
	}

	// Token: 0x06001176 RID: 4470 RVA: 0x000A3830 File Offset: 0x000A1A30
	private void eoa(Collider other)
	{
		if (other.gameObject.CompareTag(a.hpv()))
		{
			other.gameObject.GetComponent<MonsterManager>().dec(this.kcm, null, this.kcn, this.kco, default(Vector3), a.hpw(), false);
			this.ccm(other.gameObject, a.hpx(), this.kcp);
		}
	}

	// Token: 0x06001177 RID: 4471 RVA: 0x000A3898 File Offset: 0x000A1A98
	private void biw(GameObject a, string b, float c)
	{
		MonsterManager component = a.GetComponent<MonsterManager>();
		if (component != null && component.monsterUnit.isDead)
		{
			return;
		}
		HeroManager component2 = a.GetComponent<HeroManager>();
		if (component2 != null && component2.heroUnit.isDead)
		{
			return;
		}
		if (global::UnityEngine.Random.value < c)
		{
			Buff buff = Buff.vq(b, a.hpy(), null, a, 1, null);
			if (buff != null)
			{
				a.GetComponent<CreatureManager>().buffManager.vz(buff);
			}
		}
	}

	// Token: 0x06001178 RID: 4472 RVA: 0x000A3908 File Offset: 0x000A1B08
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void OnTriggerEnter(Collider other)
	{
		if (other.gameObject.CompareTag(a.bpu()))
		{
			other.gameObject.GetComponent<MonsterManager>().dec(this.kcm, null, this.kcn, this.kco, default(Vector3), a.pr(), false);
			this.ccm(other.gameObject, a.gp(), this.kcp);
		}
	}

	// Token: 0x06001179 RID: 4473 RVA: 0x000A3970 File Offset: 0x000A1B70
	private void npi(Collider other)
	{
		if (other.gameObject.CompareTag(a.hpz()))
		{
			other.gameObject.GetComponent<MonsterManager>().dec(this.kcm, null, this.kcn, this.kco, default(Vector3), a.hqa(), false);
			this.ccm(other.gameObject, a.hqb(), this.kcp);
		}
	}

	// Token: 0x0600117A RID: 4474 RVA: 0x000A39D8 File Offset: 0x000A1BD8
	private void dlv(GameObject a, string b, float c)
	{
		MonsterManager component = a.GetComponent<MonsterManager>();
		if (component != null && component.monsterUnit.isDead)
		{
			return;
		}
		HeroManager component2 = a.GetComponent<HeroManager>();
		if (component2 != null && component2.heroUnit.isDead)
		{
			return;
		}
		if (global::UnityEngine.Random.value < c)
		{
			Buff buff = Buff.vq(b, a.hqc(), null, a, 1, null);
			if (buff != null)
			{
				a.GetComponent<CreatureManager>().buffManager.vz(buff);
			}
		}
	}

	// Token: 0x0600117B RID: 4475 RVA: 0x000A3A48 File Offset: 0x000A1C48
	private void hxd(Collider other)
	{
		if (other.gameObject.CompareTag(a.hqd()))
		{
			other.gameObject.GetComponent<MonsterManager>().dec(this.kcm, null, this.kcn, this.kco, default(Vector3), a.hqe(), false);
			this.ccm(other.gameObject, a.hqf(), this.kcp);
		}
	}

	// Token: 0x0600117C RID: 4476 RVA: 0x000A3AB0 File Offset: 0x000A1CB0
	public void ccl(MagicUnit a)
	{
		this.kcm = a.base_damage;
		this.kcn = a.base_hor_force;
		this.kco = a.base_ver_force;
		this.kcp = a.param3;
	}

	// Token: 0x0600117E RID: 4478 RVA: 0x000A3AE4 File Offset: 0x000A1CE4
	private void iog(GameObject a, string b, float c)
	{
		MonsterManager component = a.GetComponent<MonsterManager>();
		if (component != null && component.monsterUnit.isDead)
		{
			return;
		}
		HeroManager component2 = a.GetComponent<HeroManager>();
		if (component2 != null && component2.heroUnit.isDead)
		{
			return;
		}
		if (global::UnityEngine.Random.value < c)
		{
			Buff buff = Buff.vq(b, a.hqg(), null, a, 1, null);
			if (buff != null)
			{
				a.GetComponent<CreatureManager>().buffManager.vz(buff);
			}
		}
	}

	// Token: 0x040004FA RID: 1274
	private float kcm;

	// Token: 0x040004FB RID: 1275
	private float kcn;

	// Token: 0x040004FC RID: 1276
	private float kco;

	// Token: 0x040004FD RID: 1277
	private float kcp;
}
