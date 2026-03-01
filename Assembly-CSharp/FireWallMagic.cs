using System;
using System.Collections;
using System.Collections.Generic;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

// Token: 0x020000DD RID: 221
[NotObfuscatedCause("Class: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[NotObfuscatedCause("Namespace: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
public class FireWallMagic : MonoBehaviour
{
	// Token: 0x06001148 RID: 4424 RVA: 0x000A2774 File Offset: 0x000A0974
	private void fyr(MonsterManager a)
	{
		if (a.buffManager != null)
		{
			Buff buff = Buff.vq(a.hon(), a.hoo(), base.gameObject, a.gameObject, 1, null);
			if (buff != null)
			{
				a.buffManager.vz(buff);
				Debug.Log(a.hop() + a.monsterUnit.monsterName + a.hoq());
			}
		}
	}

	// Token: 0x06001149 RID: 4425 RVA: 0x000A27DC File Offset: 0x000A09DC
	private void ccg()
	{
		Collider[] array = Physics.OverlapSphere(base.transform.position, this.detectionRadius, this.kck);
		HashSet<GameObject> hashSet = new HashSet<GameObject>();
		Collider[] array2 = array;
		for (int i = 0; i < array2.Length; i++)
		{
			GameObject gameObject = array2[i].gameObject;
			if (!hashSet.Contains(gameObject))
			{
				hashSet.Add(gameObject);
				MonsterManager component = gameObject.GetComponent<MonsterManager>();
				if (component != null && !component.monsterUnit.isDead)
				{
					this.cci(component, gameObject);
				}
			}
		}
	}

	// Token: 0x0600114A RID: 4426 RVA: 0x000A2864 File Offset: 0x000A0A64
	private void npp()
	{
		foreach (ParticleSystem particleSystem in base.GetComponentsInChildren<ParticleSystem>())
		{
			if (particleSystem != null)
			{
				ParticleSystem.ShapeModule shape = particleSystem.shape;
				Vector3 scale = shape.scale;
				scale.x = this.detectionRadius * 4694f;
				shape.scale = scale;
				Debug.Log(string.Format(a.hor(), particleSystem.name, this.detectionRadius));
			}
		}
	}

	// Token: 0x0600114B RID: 4427 RVA: 0x000A28E0 File Offset: 0x000A0AE0
	private void kih()
	{
		Collider[] array = Physics.OverlapSphere(base.transform.position, this.detectionRadius, this.kck);
		HashSet<GameObject> hashSet = new HashSet<GameObject>();
		Collider[] array2 = array;
		for (int i = 0; i < array2.Length; i++)
		{
			GameObject gameObject = array2[i].gameObject;
			if (!hashSet.Contains(gameObject))
			{
				hashSet.Add(gameObject);
				MonsterManager component = gameObject.GetComponent<MonsterManager>();
				if (component != null && !component.monsterUnit.isDead)
				{
					this.cci(component, gameObject);
				}
			}
		}
	}

	// Token: 0x0600114C RID: 4428 RVA: 0x000A2968 File Offset: 0x000A0B68
	public void ccd(MagicUnit a)
	{
		this.magic_unit = a;
		this.detectionRadius = 50f * a.cast_radius_mul;
		this.kck = this.kci | this.kcj;
		this.fireWallBuffPrefab = FXController.ntt.fx_buff_burn;
		this.ccf();
		base.StartCoroutine(this.cce());
	}

	// Token: 0x0600114D RID: 4429 RVA: 0x000A29D4 File Offset: 0x000A0BD4
	private void cci(MonsterManager a, GameObject b)
	{
		a.dec(this.magic_unit.base_damage, null, this.magic_unit.base_hor_force, this.magic_unit.base_ver_force, b.transform.position, a.es(), false);
		float param = this.magic_unit.param3;
		if (global::UnityEngine.Random.Range(0f, 1f) < param)
		{
			this.cck(a);
		}
		Debug.Log(string.Format(a.hos(), a.monsterUnit.monsterName, this.magic_unit.base_damage));
	}

	// Token: 0x0600114E RID: 4430 RVA: 0x000A2A6C File Offset: 0x000A0C6C
	public void del(MagicUnit a)
	{
		this.magic_unit = a;
		this.detectionRadius = 1418f * a.cast_radius_mul;
		this.kck = this.kci | this.kcj;
		this.fireWallBuffPrefab = FXController.ntt.fx_buff_burn;
		this.ccf();
		base.StartCoroutine(this.cce());
	}

	// Token: 0x0600114F RID: 4431 RVA: 0x000A2AD8 File Offset: 0x000A0CD8
	private void ccj(HeroManager a)
	{
		if (a.buffManager != null)
		{
			Buff buff = Buff.vq(a.gm(), a.gz(), base.gameObject, a.gameObject, 1, null);
			if (buff != null)
			{
				a.buffManager.vz(buff);
				Debug.Log(a.dtr() + a.heroUnit.heroName + a.hot());
			}
		}
	}

	// Token: 0x06001150 RID: 4432 RVA: 0x000A2B3F File Offset: 0x000A0D3F
	private IEnumerator cce()
	{
		float param = this.magic_unit.param1;
		float param2 = this.magic_unit.param2;
		float param3 = this.magic_unit.param3;
		float num = 0f;
		float num2 = 0f;
		Debug.Log(string.Format(a.hol(), param, param2, param3 * 100f));
		while (num < param)
		{
			num += Time.deltaTime;
			if (num - num2 >= param2)
			{
				this.ccg();
				num2 = num;
			}
			yield return null;
		}
		Debug.Log(a.hom());
		this.DestroySelf();
		yield break;
	}

	// Token: 0x06001151 RID: 4433 RVA: 0x000A2B50 File Offset: 0x000A0D50
	private void cck(MonsterManager a)
	{
		if (a.buffManager != null)
		{
			Buff buff = Buff.vq(a.gm(), a.gz(), base.gameObject, a.gameObject, 1, null);
			if (buff != null)
			{
				a.buffManager.vz(buff);
				Debug.Log(a.hou() + a.monsterUnit.monsterName + a.hot());
			}
		}
	}

	// Token: 0x06001152 RID: 4434 RVA: 0x000A2BB8 File Offset: 0x000A0DB8
	private void omp(MonsterManager a, GameObject b)
	{
		a.dec(this.magic_unit.base_damage, null, this.magic_unit.base_hor_force, this.magic_unit.base_ver_force, b.transform.position, a.hov(), false);
		float param = this.magic_unit.param3;
		if (global::UnityEngine.Random.Range(2344f, 6172f) < param)
		{
			this.cck(a);
		}
		Debug.Log(string.Format(a.how(), a.monsterUnit.monsterName, this.magic_unit.base_damage));
	}

	// Token: 0x06001154 RID: 4436 RVA: 0x000A2C80 File Offset: 0x000A0E80
	private void cnt()
	{
		Collider[] array = Physics.OverlapSphere(base.transform.position, this.detectionRadius, this.kck);
		HashSet<GameObject> hashSet = new HashSet<GameObject>();
		Collider[] array2 = array;
		for (int i = 0; i < array2.Length; i++)
		{
			GameObject gameObject = array2[i].gameObject;
			if (!hashSet.Contains(gameObject))
			{
				hashSet.Add(gameObject);
				MonsterManager component = gameObject.GetComponent<MonsterManager>();
				if (component != null && !component.monsterUnit.isDead)
				{
					this.cci(component, gameObject);
				}
			}
		}
	}

	// Token: 0x06001155 RID: 4437 RVA: 0x000049F8 File Offset: 0x00002BF8
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void OnCollisionEnter(Collision collision)
	{
	}

	// Token: 0x06001156 RID: 4438 RVA: 0x000A2D06 File Offset: 0x000A0F06
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void OnDrawGizmosSelected()
	{
		Gizmos.color = Color.red;
		Gizmos.DrawWireSphere(base.transform.position, this.detectionRadius);
	}

	// Token: 0x06001157 RID: 4439 RVA: 0x000A2D28 File Offset: 0x000A0F28
	private void fwk(MonsterManager a)
	{
		if (a.buffManager != null)
		{
			Buff buff = Buff.vq(a.hox(), a.hoy(), base.gameObject, a.gameObject, 1, null);
			if (buff != null)
			{
				a.buffManager.vz(buff);
				Debug.Log(a.hoz() + a.monsterUnit.monsterName + a.hpa());
			}
		}
	}

	// Token: 0x06001158 RID: 4440 RVA: 0x000A2D90 File Offset: 0x000A0F90
	public void bqw(MagicUnit a)
	{
		this.magic_unit = a;
		this.detectionRadius = 7990f * a.cast_radius_mul;
		this.kck = this.kci | this.kcj;
		this.fireWallBuffPrefab = FXController.ntt.fx_buff_burn;
		this.ccf();
		base.StartCoroutine(this.cce());
	}

	// Token: 0x06001159 RID: 4441 RVA: 0x000A2DFC File Offset: 0x000A0FFC
	private void cch(HeroManager a, GameObject b)
	{
		a.bet(this.magic_unit.base_damage, this.magic_unit.base_hor_force, this.magic_unit.base_ver_force, b.transform.position);
		float param = this.magic_unit.param3;
		if (global::UnityEngine.Random.Range(0f, 1f) < param)
		{
			this.ccj(a);
		}
		Debug.Log(string.Format(a.hpb(), a.heroUnit.heroName, this.magic_unit.base_damage));
	}

	// Token: 0x0600115A RID: 4442 RVA: 0x000A2E8C File Offset: 0x000A108C
	private void fjj()
	{
		Collider[] array = Physics.OverlapSphere(base.transform.position, this.detectionRadius, this.kck);
		HashSet<GameObject> hashSet = new HashSet<GameObject>();
		Collider[] array2 = array;
		for (int i = 0; i < array2.Length; i++)
		{
			GameObject gameObject = array2[i].gameObject;
			if (!hashSet.Contains(gameObject))
			{
				hashSet.Add(gameObject);
				MonsterManager component = gameObject.GetComponent<MonsterManager>();
				if (component != null && !component.monsterUnit.isDead)
				{
					this.cci(component, gameObject);
				}
			}
		}
	}

	// Token: 0x0600115B RID: 4443 RVA: 0x000A2F12 File Offset: 0x000A1112
	[NotObfuscatedCause("Because the method might be a method called through reflection.")]
	public void DestroySelf()
	{
		global::UnityEngine.Object.Destroy(base.gameObject);
	}

	// Token: 0x0600115C RID: 4444 RVA: 0x000A2F20 File Offset: 0x000A1120
	private void nfr()
	{
		Collider[] array = Physics.OverlapSphere(base.transform.position, this.detectionRadius, this.kck);
		HashSet<GameObject> hashSet = new HashSet<GameObject>();
		Collider[] array2 = array;
		for (int i = 0; i < array2.Length; i++)
		{
			GameObject gameObject = array2[i].gameObject;
			if (!hashSet.Contains(gameObject))
			{
				hashSet.Add(gameObject);
				MonsterManager component = gameObject.GetComponent<MonsterManager>();
				if (component != null && !component.monsterUnit.isDead)
				{
					this.cci(component, gameObject);
				}
			}
		}
	}

	// Token: 0x0600115D RID: 4445 RVA: 0x000A2FA8 File Offset: 0x000A11A8
	private void dti(MonsterManager a, GameObject b)
	{
		a.dec(this.magic_unit.base_damage, null, this.magic_unit.base_hor_force, this.magic_unit.base_ver_force, b.transform.position, a.hpc(), false);
		float param = this.magic_unit.param3;
		if (global::UnityEngine.Random.Range(2648f, -4335f) < param)
		{
			this.cck(a);
		}
		Debug.Log(string.Format(a.hpd(), a.monsterUnit.monsterName, this.magic_unit.base_damage));
	}

	// Token: 0x0600115E RID: 4446 RVA: 0x000A3040 File Offset: 0x000A1240
	private void fqz(MonsterManager a, GameObject b)
	{
		a.dec(this.magic_unit.base_damage, null, this.magic_unit.base_hor_force, this.magic_unit.base_ver_force, b.transform.position, a.hpe(), false);
		float param = this.magic_unit.param3;
		if (global::UnityEngine.Random.Range(2387f, -2592f) < param)
		{
			this.cck(a);
		}
		Debug.Log(string.Format(a.hpf(), a.monsterUnit.monsterName, this.magic_unit.base_damage));
	}

	// Token: 0x0600115F RID: 4447 RVA: 0x000A30D8 File Offset: 0x000A12D8
	private void ilb(MonsterManager a, GameObject b)
	{
		a.dec(this.magic_unit.base_damage, null, this.magic_unit.base_hor_force, this.magic_unit.base_ver_force, b.transform.position, a.hpg(), false);
		float param = this.magic_unit.param3;
		if (global::UnityEngine.Random.Range(-4324f, 8003f) < param)
		{
			this.cck(a);
		}
		Debug.Log(string.Format(a.hph(), a.monsterUnit.monsterName, this.magic_unit.base_damage));
	}

	// Token: 0x06001160 RID: 4448 RVA: 0x000A2F12 File Offset: 0x000A1112
	public void elw()
	{
		global::UnityEngine.Object.Destroy(base.gameObject);
	}

	// Token: 0x06001161 RID: 4449 RVA: 0x000A3170 File Offset: 0x000A1370
	private void hta(MonsterManager a)
	{
		if (a.buffManager != null)
		{
			Buff buff = Buff.vq(a.hpi(), a.hpj(), base.gameObject, a.gameObject, 1, null);
			if (buff != null)
			{
				a.buffManager.vz(buff);
				Debug.Log(a.hpk() + a.monsterUnit.monsterName + a.hpl());
			}
		}
	}

	// Token: 0x06001162 RID: 4450 RVA: 0x000A31D8 File Offset: 0x000A13D8
	private void bkz(MonsterManager a)
	{
		if (a.buffManager != null)
		{
			Buff buff = Buff.vq(a.hpm(), a.hpn(), base.gameObject, a.gameObject, 1, null);
			if (buff != null)
			{
				a.buffManager.vz(buff);
				Debug.Log(a.hpo() + a.monsterUnit.monsterName + a.hpp());
			}
		}
	}

	// Token: 0x06001163 RID: 4451 RVA: 0x000A3240 File Offset: 0x000A1440
	public void mgs(MagicUnit a)
	{
		this.magic_unit = a;
		this.detectionRadius = -235f * a.cast_radius_mul;
		this.kck = this.kci | this.kcj;
		this.fireWallBuffPrefab = FXController.ntt.fx_buff_burn;
		this.ccf();
		base.StartCoroutine(this.cce());
	}

	// Token: 0x06001164 RID: 4452 RVA: 0x000A32AC File Offset: 0x000A14AC
	public void fys(MagicUnit a)
	{
		this.magic_unit = a;
		this.detectionRadius = 9196f * a.cast_radius_mul;
		this.kck = this.kci | this.kcj;
		this.fireWallBuffPrefab = FXController.ntt.fx_buff_burn;
		this.ccf();
		base.StartCoroutine(this.cce());
	}

	// Token: 0x06001165 RID: 4453 RVA: 0x000A3318 File Offset: 0x000A1518
	private void ccf()
	{
		foreach (ParticleSystem particleSystem in base.GetComponentsInChildren<ParticleSystem>())
		{
			if (particleSystem != null)
			{
				ParticleSystem.ShapeModule shape = particleSystem.shape;
				Vector3 scale = shape.scale;
				scale.x = this.detectionRadius * 1.75f;
				shape.scale = scale;
				Debug.Log(string.Format(a.hpq(), particleSystem.name, this.detectionRadius));
			}
		}
	}

	// Token: 0x040004EC RID: 1260
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public MagicUnit magic_unit;

	// Token: 0x040004ED RID: 1261
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float detectionRadius = 100f;

	// Token: 0x040004EE RID: 1262
	private LayerMask kci = 256;

	// Token: 0x040004EF RID: 1263
	private LayerMask kcj = 512;

	// Token: 0x040004F0 RID: 1264
	private LayerMask kck;

	// Token: 0x040004F1 RID: 1265
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject fireWallBuffPrefab;

	// Token: 0x040004F2 RID: 1266
	private bool kcl;
}
