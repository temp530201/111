using System;
using System.Collections;
using System.Collections.Generic;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

// Token: 0x020000EA RID: 234
[NotObfuscatedCause("Class: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[NotObfuscatedCause("Namespace: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
public class WindMagic : MonoBehaviour
{
	// Token: 0x06001215 RID: 4629 RVA: 0x000A6AD4 File Offset: 0x000A4CD4
	private void kmb(HeroManager a, GameObject b)
	{
		a.bet(this.magic_unit.base_damage, this.magic_unit.base_hor_force, this.magic_unit.base_ver_force, b.transform.position);
		Debug.Log(string.Format(a.hss(), a.heroUnit.heroName, this.magic_unit.base_damage));
	}

	// Token: 0x06001216 RID: 4630 RVA: 0x000A6B3D File Offset: 0x000A4D3D
	private void eec()
	{
		Gizmos.color = Color.cyan;
		Gizmos.DrawWireSphere(base.transform.position, this.detectionRadius);
	}

	// Token: 0x06001217 RID: 4631 RVA: 0x000049F8 File Offset: 0x00002BF8
	private void bkx(Collision collision)
	{
	}

	// Token: 0x06001218 RID: 4632 RVA: 0x000A2F12 File Offset: 0x000A1112
	public void nkj()
	{
		global::UnityEngine.Object.Destroy(base.gameObject);
	}

	// Token: 0x06001219 RID: 4633 RVA: 0x000A6B60 File Offset: 0x000A4D60
	private void ceg()
	{
		float num = global::UnityEngine.Random.Range(3f, 6f) * this.magic_unit.param3;
		this.kds = Time.time + num;
		Debug.Log(string.Format(a.hst(), num));
	}

	// Token: 0x0600121A RID: 4634 RVA: 0x000A6BAC File Offset: 0x000A4DAC
	private void cee()
	{
		this.kdt = base.GetComponent<Rigidbody>();
		if (this.kdt == null)
		{
			this.kdt = base.gameObject.AddComponent<Rigidbody>();
		}
		this.kdt.useGravity = false;
		this.kdt.drag = 0f;
		this.kdt.freezeRotation = true;
		this.kdq = global::UnityEngine.Random.Range(5f, 15f) * this.magic_unit.param3;
		this.cef();
		this.ceg();
		Debug.Log(string.Format(a.hsu(), this.kdq, this.kdr));
	}

	// Token: 0x0600121B RID: 4635 RVA: 0x000A6C60 File Offset: 0x000A4E60
	private void nye()
	{
		Collider[] array = Physics.OverlapSphere(base.transform.position, this.detectionRadius, this.kdo);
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
					this.cel(component, base.gameObject);
				}
			}
		}
	}

	// Token: 0x0600121C RID: 4636 RVA: 0x000A6CEC File Offset: 0x000A4EEC
	private void dub()
	{
		if (Time.time >= this.kds)
		{
			this.cef();
			this.ceg();
			Debug.Log(string.Format(a.hsv(), this.kdr));
		}
		if (this.kdt != null)
		{
			Vector3 vector = this.kdr * this.kdq;
			vector.y = this.kdt.velocity.y;
			this.kdt.velocity = vector;
		}
	}

	// Token: 0x0600121D RID: 4637 RVA: 0x000A6D70 File Offset: 0x000A4F70
	private void cek(HeroManager a, GameObject b)
	{
		a.bet(this.magic_unit.base_damage, this.magic_unit.base_hor_force, this.magic_unit.base_ver_force, b.transform.position);
		Debug.Log(string.Format(a.hsw(), a.heroUnit.heroName, this.magic_unit.base_damage));
	}

	// Token: 0x0600121E RID: 4638 RVA: 0x000049F8 File Offset: 0x00002BF8
	private void izp(Collision collision)
	{
	}

	// Token: 0x0600121F RID: 4639 RVA: 0x000A2F12 File Offset: 0x000A1112
	[NotObfuscatedCause("Because the method might be a method called through reflection.")]
	public void DestroySelf()
	{
		global::UnityEngine.Object.Destroy(base.gameObject);
	}

	// Token: 0x06001220 RID: 4640 RVA: 0x000049F8 File Offset: 0x00002BF8
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void OnCollisionEnter(Collision collision)
	{
	}

	// Token: 0x06001221 RID: 4641 RVA: 0x000A6DDC File Offset: 0x000A4FDC
	private void haw()
	{
		float num = ((global::UnityEngine.Random.Range(6282f, -1992f) > 8584f) ? 5445f : (-8655f));
		this.kdr = new Vector3(num, 7216f, 1995f);
	}

	// Token: 0x06001223 RID: 4643 RVA: 0x000A6E58 File Offset: 0x000A5058
	public void mld(MagicUnit a)
	{
		this.magic_unit = a;
		this.detectionRadius = 2346f * a.cast_radius_mul;
		this.kdo = this.kdm | this.kdn;
		this.cee();
		this.cei();
		base.StartCoroutine(this.ced());
	}

	// Token: 0x06001224 RID: 4644 RVA: 0x000A6EBC File Offset: 0x000A50BC
	private void gan()
	{
		foreach (ParticleSystem particleSystem in base.GetComponentsInChildren<ParticleSystem>())
		{
			if (particleSystem != null)
			{
				ParticleSystem.ShapeModule shape = particleSystem.shape;
				Vector3 scale = shape.scale;
				scale.x = this.detectionRadius * 6856f;
				shape.scale = scale;
				Debug.Log(string.Format(a.hsx(), particleSystem.name, this.detectionRadius));
			}
		}
	}

	// Token: 0x06001225 RID: 4645 RVA: 0x000A6F38 File Offset: 0x000A5138
	private void cqq()
	{
		foreach (ParticleSystem particleSystem in base.GetComponentsInChildren<ParticleSystem>())
		{
			if (particleSystem != null)
			{
				ParticleSystem.ShapeModule shape = particleSystem.shape;
				Vector3 scale = shape.scale;
				scale.x = this.detectionRadius * 5836f;
				shape.scale = scale;
				Debug.Log(string.Format(a.hsy(), particleSystem.name, this.detectionRadius));
			}
		}
	}

	// Token: 0x06001226 RID: 4646 RVA: 0x000A6FB4 File Offset: 0x000A51B4
	private void ceh()
	{
		if (Time.time >= this.kds)
		{
			this.cef();
			this.ceg();
			Debug.Log(string.Format(a.hsz(), this.kdr));
		}
		if (this.kdt != null)
		{
			Vector3 vector = this.kdr * this.kdq;
			vector.y = this.kdt.velocity.y;
			this.kdt.velocity = vector;
		}
	}

	// Token: 0x06001227 RID: 4647 RVA: 0x000A7038 File Offset: 0x000A5238
	private void kmw()
	{
		if (Time.time >= this.kds)
		{
			this.cef();
			this.ceg();
			Debug.Log(string.Format(a.hta(), this.kdr));
		}
		if (this.kdt != null)
		{
			Vector3 vector = this.kdr * this.kdq;
			vector.y = this.kdt.velocity.y;
			this.kdt.velocity = vector;
		}
	}

	// Token: 0x06001228 RID: 4648 RVA: 0x000A70BC File Offset: 0x000A52BC
	private void bjt(MonsterManager a, GameObject b)
	{
		a.dec(this.magic_unit.base_damage, null, this.magic_unit.base_hor_force, this.magic_unit.base_ver_force, b.transform.position, a.htb(), false);
		Debug.Log(string.Format(a.htc(), a.monsterUnit.monsterName, this.magic_unit.base_damage));
	}

	// Token: 0x06001229 RID: 4649 RVA: 0x000A712C File Offset: 0x000A532C
	private IEnumerator ced()
	{
		float param = this.magic_unit.param1;
		float param2 = this.magic_unit.param2;
		float num = 0f;
		float num2 = 0f;
		Debug.Log(string.Format(a.hsq(), param, param2, this.kdq * this.magic_unit.param3));
		while (num < param)
		{
			num += Time.deltaTime;
			this.ceh();
			if (num - num2 >= param2)
			{
				this.cej();
				num2 = num;
			}
			yield return null;
		}
		Debug.Log(a.hsr());
		this.durGobj.SetActive(false);
		this.overGobj.SetActive(true);
		yield return new WaitForSeconds(1f);
		this.DestroySelf();
		yield break;
	}

	// Token: 0x0600122A RID: 4650 RVA: 0x000A713C File Offset: 0x000A533C
	public void iem(MagicUnit a)
	{
		this.magic_unit = a;
		this.detectionRadius = 5425f * a.cast_radius_mul;
		this.kdo = this.kdm | this.kdn;
		this.cee();
		this.cei();
		base.StartCoroutine(this.ced());
	}

	// Token: 0x0600122B RID: 4651 RVA: 0x000A712C File Offset: 0x000A532C
	private IEnumerator ve()
	{
		param = this.magic_unit.param1;
		param2 = this.magic_unit.param2;
		num = 0f;
		num2 = 0f;
		Debug.Log(string.Format(a.hsq(), param, param2, this.kdq * this.magic_unit.param3));
		while (num < param)
		{
			num += Time.deltaTime;
			this.ceh();
			if (num - num2 >= param2)
			{
				this.cej();
				num2 = num;
			}
			yield return null;
		}
		Debug.Log(a.hsr());
		this.durGobj.SetActive(false);
		this.overGobj.SetActive(true);
		yield return new WaitForSeconds(1f);
		this.DestroySelf();
		yield break;
	}

	// Token: 0x0600122C RID: 4652 RVA: 0x000A71A0 File Offset: 0x000A53A0
	private void ilr()
	{
		float num = global::UnityEngine.Random.Range(-6944f, 1189f) * this.magic_unit.param3;
		this.kds = Time.time + num;
		Debug.Log(string.Format(a.htd(), num));
	}

	// Token: 0x0600122D RID: 4653 RVA: 0x000A712C File Offset: 0x000A532C
	private IEnumerator njq()
	{
		param = this.magic_unit.param1;
		param2 = this.magic_unit.param2;
		num = 0f;
		num2 = 0f;
		Debug.Log(string.Format(a.hsq(), param, param2, this.kdq * this.magic_unit.param3));
		while (num < param)
		{
			num += Time.deltaTime;
			this.ceh();
			if (num - num2 >= param2)
			{
				this.cej();
				num2 = num;
			}
			yield return null;
		}
		Debug.Log(a.hsr());
		this.durGobj.SetActive(false);
		this.overGobj.SetActive(true);
		yield return new WaitForSeconds(1f);
		this.DestroySelf();
		yield break;
	}

	// Token: 0x0600122E RID: 4654 RVA: 0x000A71EC File Offset: 0x000A53EC
	private void csm()
	{
		foreach (ParticleSystem particleSystem in base.GetComponentsInChildren<ParticleSystem>())
		{
			if (particleSystem != null)
			{
				ParticleSystem.ShapeModule shape = particleSystem.shape;
				Vector3 scale = shape.scale;
				scale.x = this.detectionRadius * 2854f;
				shape.scale = scale;
				Debug.Log(string.Format(a.hte(), particleSystem.name, this.detectionRadius));
			}
		}
	}

	// Token: 0x0600122F RID: 4655 RVA: 0x000A7268 File Offset: 0x000A5468
	public void cec(MagicUnit a)
	{
		this.magic_unit = a;
		this.detectionRadius = 50f * a.cast_radius_mul;
		this.kdo = this.kdm | this.kdn;
		this.cee();
		this.cei();
		base.StartCoroutine(this.ced());
	}

	// Token: 0x06001230 RID: 4656 RVA: 0x000A6B3D File Offset: 0x000A4D3D
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void OnDrawGizmosSelected()
	{
		Gizmos.color = Color.cyan;
		Gizmos.DrawWireSphere(base.transform.position, this.detectionRadius);
	}

	// Token: 0x06001231 RID: 4657 RVA: 0x000A72CC File Offset: 0x000A54CC
	private void ccx()
	{
		if (Time.time >= this.kds)
		{
			this.cef();
			this.ceg();
			Debug.Log(string.Format(a.htf(), this.kdr));
		}
		if (this.kdt != null)
		{
			Vector3 vector = this.kdr * this.kdq;
			vector.y = this.kdt.velocity.y;
			this.kdt.velocity = vector;
		}
	}

	// Token: 0x06001232 RID: 4658 RVA: 0x000A7350 File Offset: 0x000A5550
	private void gkq()
	{
		this.kdt = base.GetComponent<Rigidbody>();
		if (this.kdt == null)
		{
			this.kdt = base.gameObject.AddComponent<Rigidbody>();
		}
		this.kdt.useGravity = false;
		this.kdt.drag = -9526f;
		this.kdt.freezeRotation = true;
		this.kdq = global::UnityEngine.Random.Range(-6915f, -1655f) * this.magic_unit.param3;
		this.cef();
		this.ceg();
		Debug.Log(string.Format(a.htg(), this.kdq, this.kdr));
	}

	// Token: 0x06001233 RID: 4659 RVA: 0x000A712C File Offset: 0x000A532C
	private IEnumerator dcp()
	{
		param = this.magic_unit.param1;
		param2 = this.magic_unit.param2;
		num = 0f;
		num2 = 0f;
		Debug.Log(string.Format(a.hsq(), param, param2, this.kdq * this.magic_unit.param3));
		while (num < param)
		{
			num += Time.deltaTime;
			this.ceh();
			if (num - num2 >= param2)
			{
				this.cej();
				num2 = num;
			}
			yield return null;
		}
		Debug.Log(a.hsr());
		this.durGobj.SetActive(false);
		this.overGobj.SetActive(true);
		yield return new WaitForSeconds(1f);
		this.DestroySelf();
		yield break;
	}

	// Token: 0x06001234 RID: 4660 RVA: 0x000A7404 File Offset: 0x000A5604
	private void cef()
	{
		float num = ((global::UnityEngine.Random.Range(0f, 1f) > 0.5f) ? 1f : (-1f));
		this.kdr = new Vector3(num, 0f, 0f);
	}

	// Token: 0x06001235 RID: 4661 RVA: 0x000A744C File Offset: 0x000A564C
	private void jsg(HeroManager a, GameObject b)
	{
		a.bet(this.magic_unit.base_damage, this.magic_unit.base_hor_force, this.magic_unit.base_ver_force, b.transform.position);
		Debug.Log(string.Format(a.hth(), a.heroUnit.heroName, this.magic_unit.base_damage));
	}

	// Token: 0x06001236 RID: 4662 RVA: 0x000A74B8 File Offset: 0x000A56B8
	private void eeb()
	{
		foreach (ParticleSystem particleSystem in base.GetComponentsInChildren<ParticleSystem>())
		{
			if (particleSystem != null)
			{
				ParticleSystem.ShapeModule shape = particleSystem.shape;
				Vector3 scale = shape.scale;
				scale.x = this.detectionRadius * -2956f;
				shape.scale = scale;
				Debug.Log(string.Format(a.hti(), particleSystem.name, this.detectionRadius));
			}
		}
	}

	// Token: 0x06001237 RID: 4663 RVA: 0x000A7534 File Offset: 0x000A5734
	private void dif()
	{
		Collider[] array = Physics.OverlapSphere(base.transform.position, this.detectionRadius, this.kdo);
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
					this.cel(component, base.gameObject);
				}
			}
		}
	}

	// Token: 0x06001238 RID: 4664 RVA: 0x000049F8 File Offset: 0x00002BF8
	private void hbb(Collision collision)
	{
	}

	// Token: 0x06001239 RID: 4665 RVA: 0x000A75C0 File Offset: 0x000A57C0
	private void dgr(MonsterManager a, GameObject b)
	{
		a.dec(this.magic_unit.base_damage, null, this.magic_unit.base_hor_force, this.magic_unit.base_ver_force, b.transform.position, a.htj(), false);
		Debug.Log(string.Format(a.htk(), a.monsterUnit.monsterName, this.magic_unit.base_damage));
	}

	// Token: 0x0600123A RID: 4666 RVA: 0x000A712C File Offset: 0x000A532C
	private IEnumerator bjf()
	{
		param = this.magic_unit.param1;
		param2 = this.magic_unit.param2;
		num = 0f;
		num2 = 0f;
		Debug.Log(string.Format(a.hsq(), param, param2, this.kdq * this.magic_unit.param3));
		while (num < param)
		{
			num += Time.deltaTime;
			this.ceh();
			if (num - num2 >= param2)
			{
				this.cej();
				num2 = num;
			}
			yield return null;
		}
		Debug.Log(a.hsr());
		this.durGobj.SetActive(false);
		this.overGobj.SetActive(true);
		yield return new WaitForSeconds(1f);
		this.DestroySelf();
		yield break;
	}

	// Token: 0x0600123B RID: 4667 RVA: 0x000A7630 File Offset: 0x000A5830
	private void cei()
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

	// Token: 0x0600123C RID: 4668 RVA: 0x000049F8 File Offset: 0x00002BF8
	private void euk(Collision collision)
	{
	}

	// Token: 0x0600123D RID: 4669 RVA: 0x000A76AC File Offset: 0x000A58AC
	private void cej()
	{
		Collider[] array = Physics.OverlapSphere(base.transform.position, this.detectionRadius, this.kdo);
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
					this.cel(component, base.gameObject);
				}
			}
		}
	}

	// Token: 0x0600123E RID: 4670 RVA: 0x000A7738 File Offset: 0x000A5938
	private void ktx()
	{
		float num = ((global::UnityEngine.Random.Range(-119f, 8442f) > -745f) ? (-8696f) : (-3272f));
		this.kdr = new Vector3(num, -7304f, -6243f);
	}

	// Token: 0x0600123F RID: 4671 RVA: 0x000A7780 File Offset: 0x000A5980
	private void cel(MonsterManager a, GameObject b)
	{
		a.dec(this.magic_unit.base_damage, null, this.magic_unit.base_hor_force, this.magic_unit.base_ver_force, b.transform.position, a.es(), false);
		Debug.Log(string.Format(a.htl(), a.monsterUnit.monsterName, this.magic_unit.base_damage));
	}

	// Token: 0x06001240 RID: 4672 RVA: 0x000A77F0 File Offset: 0x000A59F0
	public void gxl(MagicUnit a)
	{
		this.magic_unit = a;
		this.detectionRadius = 537f * a.cast_radius_mul;
		this.kdo = this.kdm | this.kdn;
		this.cee();
		this.cei();
		base.StartCoroutine(this.ced());
	}

	// Token: 0x06001241 RID: 4673 RVA: 0x000A6B3D File Offset: 0x000A4D3D
	private void cpz()
	{
		Gizmos.color = Color.cyan;
		Gizmos.DrawWireSphere(base.transform.position, this.detectionRadius);
	}

	// Token: 0x06001242 RID: 4674 RVA: 0x000A6B3D File Offset: 0x000A4D3D
	private void gbm()
	{
		Gizmos.color = Color.cyan;
		Gizmos.DrawWireSphere(base.transform.position, this.detectionRadius);
	}

	// Token: 0x0400053C RID: 1340
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public MagicUnit magic_unit;

	// Token: 0x0400053D RID: 1341
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float detectionRadius = 100f;

	// Token: 0x0400053E RID: 1342
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject durGobj;

	// Token: 0x0400053F RID: 1343
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject overGobj;

	// Token: 0x04000540 RID: 1344
	private LayerMask kdm = 256;

	// Token: 0x04000541 RID: 1345
	private LayerMask kdn = 512;

	// Token: 0x04000542 RID: 1346
	private LayerMask kdo;

	// Token: 0x04000543 RID: 1347
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject tornadoEffectPrefab;

	// Token: 0x04000544 RID: 1348
	private bool kdp;

	// Token: 0x04000545 RID: 1349
	private float kdq;

	// Token: 0x04000546 RID: 1350
	private Vector3 kdr;

	// Token: 0x04000547 RID: 1351
	private float kds;

	// Token: 0x04000548 RID: 1352
	private Rigidbody kdt;
}
