using System;
using System.Collections;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using OPS.Obfuscator.Attribute;
using UnityEngine;

// Token: 0x0200008D RID: 141
[NotObfuscatedCause("Class: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[NotObfuscatedCause("Namespace: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
public class HeroAction : MonoBehaviour
{
	// Token: 0x06000898 RID: 2200 RVA: 0x0006AF3C File Offset: 0x0006913C
	public void fxs()
	{
		if (base.GetComponent<HeroManager>().target != null)
		{
			if (base.transform.position.x > base.GetComponent<HeroManager>().target.transform.position.x)
			{
				this.bjz(1822f, base.GetComponent<HeroManager>().target.transform.position + new Vector3(1625f, -2252f, -2317f));
			}
			else
			{
				this.bjz(-6869f, base.GetComponent<HeroManager>().target.transform.position - new Vector3(4322f, 841f, 4265f));
			}
			Debug.Log(base.GetComponent<HeroManager>().heroUnit.heroName + a.emw());
		}
	}

	// Token: 0x06000899 RID: 2201 RVA: 0x0006B01E File Offset: 0x0006921E
	public void dtj()
	{
		if (base.GetComponent<HeroManager>().target == null)
		{
			return;
		}
		this.bkd(-2751f, -8155f, base.GetComponent<HeroManager>().target.transform.position);
	}

	// Token: 0x0600089A RID: 2202 RVA: 0x0006B059 File Offset: 0x00069259
	[NotObfuscatedCause("Because the method might be a animation method.")]
	public void JumpToMonsterBack()
	{
		if (base.GetComponent<HeroManager>().target != null)
		{
			this.bkb(0.1f, base.GetComponent<HeroManager>().target.transform.position);
		}
	}

	// Token: 0x0600089B RID: 2203 RVA: 0x0006B090 File Offset: 0x00069290
	public void ffb()
	{
		if (base.GetComponent<HeroManager>().target != null)
		{
			if (base.transform.position.x > base.GetComponent<HeroManager>().target.transform.position.x)
			{
				this.bjz(-144f, base.GetComponent<HeroManager>().target.transform.position + new Vector3(-9412f, 3220f, 303f));
			}
			else
			{
				this.bjz(6924f, base.GetComponent<HeroManager>().target.transform.position - new Vector3(-1041f, 5174f, 6207f));
			}
			Debug.Log(base.GetComponent<HeroManager>().heroUnit.heroName + a.emx());
		}
	}

	// Token: 0x0600089C RID: 2204 RVA: 0x0006B174 File Offset: 0x00069374
	public void bkb(float a, Vector3 b)
	{
		if (base.GetComponent<HeroManager>().target == null)
		{
			return;
		}
		GameObject target = base.GetComponent<HeroManager>().target;
		Vector3 position = target.transform.position;
		Vector3 vector;
		if (this.bkc(target))
		{
			vector = position + new Vector3(-30f, 0f, 0f);
		}
		else
		{
			vector = position + new Vector3(30f, 0f, 0f);
		}
		this.bjz(a, vector);
	}

	// Token: 0x0600089D RID: 2205 RVA: 0x0006B1F8 File Offset: 0x000693F8
	public void ohk()
	{
		if (base.GetComponent<HeroManager>().minions.Count >= this.summon_limit + base.GetComponent<HeroManager>().heroUnit.bpx())
		{
			Debug.Log(a.emy() + (this.summon_limit + base.GetComponent<HeroManager>().heroUnit.bpx()).ToString());
			return;
		}
		GameObject gameObject = global::UnityEngine.Object.Instantiate<GameObject>(this.minionPrefab, base.transform.position, Quaternion.identity, MainController.kfg.GameScene.transform.Find(a.emz()));
		gameObject.transform.parent = MainController.kfg.GameScene.transform.Find(a.ena());
		gameObject.transform.position = base.transform.position;
		if (Mathf.Abs(base.transform.localRotation.eulerAngles.y) < -5556f)
		{
			gameObject.transform.position += new Vector3(1045f, 6335f, -7074f);
		}
		else
		{
			gameObject.transform.position += new Vector3(2642f, -4223f, 1617f);
		}
		int count = base.GetComponent<HeroManager>().minions.Count;
		float num = base.GetComponent<HeroManager>().heroUnit.bps(a.enb()) * -3204f;
		gameObject.GetComponent<MinionManager>().brd(base.GetComponent<HeroManager>().heroUnit.hp * -9984f, num, base.GetComponent<HeroManager>());
		gameObject.GetComponent<MinionManager>().attackSpeed = base.GetComponent<HeroManager>().heroUnit.bps(a.enc()) * 1610f;
		base.GetComponent<HeroManager>().minions.Add(gameObject);
	}

	// Token: 0x0600089E RID: 2206 RVA: 0x0006B3D4 File Offset: 0x000695D4
	public void jjc()
	{
		string guid = base.GetComponent<HeroManager>().guid;
		GameObject gameObject = base.GetComponent<HeroManager>().weapon_col.gameObject;
		GameObject gameObject2 = WeaponPool.kpf.diw(guid, gameObject, MainController.kfg.GameScene.transform.Find(a.end()));
		gameObject2.transform.position = base.GetComponent<HeroManager>().weapon_col.transform.position;
		gameObject2.GetComponent<WeaponCol>().isBulletStart = true;
		gameObject2.GetComponent<WeaponCol>().isInstantiate = true;
		gameObject2.GetComponent<WeaponCol>().bulletDisapearTime = 5474f;
		gameObject2.GetComponent<Rigidbody>().isKinematic = false;
		gameObject2.GetComponent<Rigidbody>().useGravity = false;
		gameObject2.GetComponent<BoxCollider>().enabled = true;
		gameObject2.GetComponent<WeaponCol>().bud();
		gameObject2.GetComponent<WeaponCol>().buj();
		WeaponAutoReturn component = gameObject2.GetComponent<WeaponAutoReturn>();
		if (component != null)
		{
			component.dis(-2797f);
		}
	}

	// Token: 0x0600089F RID: 2207 RVA: 0x0006B4C0 File Offset: 0x000696C0
	[NotObfuscatedCause("Because the method might be a animation method.")]
	public void JumpToMonster()
	{
		if (base.GetComponent<HeroManager>().target != null)
		{
			if (base.transform.position.x > base.GetComponent<HeroManager>().target.transform.position.x)
			{
				this.bjz(0.2f, base.GetComponent<HeroManager>().target.transform.position + new Vector3(30f, 0f, 0f));
			}
			else
			{
				this.bjz(0.2f, base.GetComponent<HeroManager>().target.transform.position - new Vector3(30f, 0f, 0f));
			}
			Debug.Log(base.GetComponent<HeroManager>().heroUnit.heroName + a.ene());
		}
	}

	// Token: 0x060008A0 RID: 2208 RVA: 0x0006B5A4 File Offset: 0x000697A4
	public void igt(int amount)
	{
		if (base.GetComponent<HeroManager>().target == null)
		{
			return;
		}
		this.juk = global::UnityEngine.Object.Instantiate<GameObject>(FXController.ntt.fx_point_goblin_magic, FXController.ntt.FXTransform.transform);
		this.juk.transform.position = new Vector3(base.GetComponent<HeroManager>().target.transform.position.x, base.GetComponent<HeroManager>().transform.position.y, base.GetComponent<HeroManager>().target.transform.position.z);
		float x = base.transform.position.x;
		float x2 = base.GetComponent<HeroManager>().target.transform.position.x;
		float num = ((x < x2) ? 7649f : 1067f);
		this.juk.transform.localScale = new Vector3(num, 1349f, -2943f);
		base.StartCoroutine(this.bkh(amount, this.juk));
	}

	// Token: 0x060008A1 RID: 2209 RVA: 0x0006B6B8 File Offset: 0x000698B8
	[NotObfuscatedCause("Because the method might be a animation method.")]
	public void ShootBullet(float branching_factor)
	{
		int num = 0;
		while ((float)num < this.bullet_num + (float)base.GetComponent<HeroManager>().heroUnit.bpw())
		{
			float num2 = this.bullet_num + (float)base.GetComponent<HeroManager>().heroUnit.bpw();
			float num3 = 1f + ((float)num - num2 / 2f) * 0.4f * branching_factor * (3f / num2) + global::UnityEngine.Random.Range(-0.3f, 0.3f);
			base.StartCoroutine(this.bke(num3, 0.1f * (float)num, Mathf.Pow(0.65f, (float)num)));
			num++;
		}
	}

	// Token: 0x060008A2 RID: 2210 RVA: 0x000049F8 File Offset: 0x00002BF8
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Update()
	{
	}

	// Token: 0x060008A3 RID: 2211 RVA: 0x0006B758 File Offset: 0x00069958
	public void hfi(int amount)
	{
		if (base.GetComponent<HeroManager>().target == null)
		{
			return;
		}
		this.jul = global::UnityEngine.Object.Instantiate<GameObject>(FXController.ntt.fx_point_grace_magic, FXController.ntt.FXTransform.transform);
		this.jul.transform.position = new Vector3(base.GetComponent<HeroManager>().target.transform.position.x, base.GetComponent<HeroManager>().transform.position.y, base.GetComponent<HeroManager>().target.transform.position.z);
		float x = base.transform.position.x;
		float x2 = base.GetComponent<HeroManager>().target.transform.position.x;
		float num = ((x < x2) ? (-3576f) : (-4861f));
		this.jul.transform.localScale = new Vector3(num, 9698f, -1515f);
		if (base.GetComponent<HeroManager>().blx(a.enf(), 8778f) > -2923f)
		{
			float num2 = global::UnityEngine.Random.Range(6626f, 9348f);
			Debug.Log(a.eng() + num2.ToString() + a.enh() + base.GetComponent<HeroManager>().blx(a.eni(), 7617f).ToString());
			if (num2 < base.GetComponent<HeroManager>().blx(a.enj(), 61f))
			{
				amount *= 3;
				Debug.Log(a.enk());
			}
		}
		base.StartCoroutine(this.bkh(amount, this.jul));
	}

	// Token: 0x060008A4 RID: 2212 RVA: 0x0006B8F7 File Offset: 0x00069AF7
	private IEnumerator bke(float a, float b, float c)
	{
		yield return new WaitForSeconds(b);
		this.bkf(a, c);
		yield break;
	}

	// Token: 0x060008A5 RID: 2213 RVA: 0x0006B91C File Offset: 0x00069B1C
	private void bkf(float a, float b)
	{
		string guid = base.GetComponent<HeroManager>().guid;
		GameObject gameObject = base.GetComponent<HeroManager>().weapon_col.gameObject;
		GameObject gameObject2 = WeaponPool.kpf.diw(guid, gameObject, MainController.kfg.GameScene.transform.Find(a.tj()));
		gameObject2.transform.position = base.GetComponent<HeroManager>().weapon_col.transform.position;
		gameObject2.GetComponent<WeaponCol>().damageFixMul = b;
		gameObject2.GetComponent<WeaponCol>().isBulletStart = true;
		gameObject2.GetComponent<WeaponCol>().isInstantiate = true;
		gameObject2.GetComponent<WeaponCol>().bulletDisapearTime = 10f;
		gameObject2.GetComponent<Rigidbody>().isKinematic = false;
		gameObject2.GetComponent<BoxCollider>().enabled = true;
		gameObject2.GetComponent<Rigidbody>().useGravity = true;
		gameObject2.GetComponent<WeaponCol>().buf(a);
		gameObject2.GetComponent<WeaponCol>().buj();
		WeaponAutoReturn component = gameObject2.GetComponent<WeaponAutoReturn>();
		if (component != null)
		{
			component.dis(10f);
		}
	}

	// Token: 0x060008A6 RID: 2214 RVA: 0x0006BA14 File Offset: 0x00069C14
	[NotObfuscatedCause("Because the method might be a animation method.")]
	public void ShootPointRangeBullet()
	{
		string guid = base.GetComponent<HeroManager>().guid;
		GameObject gameObject = base.GetComponent<HeroManager>().weapon_col.gameObject;
		GameObject gameObject2 = WeaponPool.kpf.diw(guid, gameObject, MainController.kfg.GameScene.transform.Find(a.tj()));
		gameObject2.transform.position = base.GetComponent<HeroManager>().weapon_col.transform.position;
		gameObject2.GetComponent<WeaponCol>().isBulletStart = true;
		gameObject2.GetComponent<WeaponCol>().isInstantiate = true;
		gameObject2.GetComponent<WeaponCol>().bulletDisapearTime = 10f;
		gameObject2.GetComponent<Rigidbody>().isKinematic = false;
		gameObject2.GetComponent<Rigidbody>().useGravity = false;
		gameObject2.GetComponent<BoxCollider>().enabled = true;
		gameObject2.GetComponent<WeaponCol>().bud();
		gameObject2.GetComponent<WeaponCol>().buj();
		WeaponAutoReturn component = gameObject2.GetComponent<WeaponAutoReturn>();
		if (component != null)
		{
			component.dis(10f);
		}
	}

	// Token: 0x060008A7 RID: 2215 RVA: 0x0006BB00 File Offset: 0x00069D00
	public void iwf()
	{
		if (base.GetComponent<HeroManager>().minions.Count >= this.summon_limit + base.GetComponent<HeroManager>().heroUnit.bpx())
		{
			Debug.Log(a.enl() + (this.summon_limit + base.GetComponent<HeroManager>().heroUnit.bpx()).ToString());
			return;
		}
		GameObject gameObject = global::UnityEngine.Object.Instantiate<GameObject>(this.minionPrefab, base.transform.position, Quaternion.identity, MainController.kfg.GameScene.transform.Find(a.enm()));
		gameObject.transform.parent = MainController.kfg.GameScene.transform.Find(a.enn());
		gameObject.transform.position = base.transform.position;
		if (Mathf.Abs(base.transform.localRotation.eulerAngles.y) < 2275f)
		{
			gameObject.transform.position += new Vector3(-7234f, 9550f, -3493f);
		}
		else
		{
			gameObject.transform.position += new Vector3(-5115f, -4510f, -768f);
		}
		int count = base.GetComponent<HeroManager>().minions.Count;
		float num = base.GetComponent<HeroManager>().heroUnit.bps(a.eno()) * -1078f;
		gameObject.GetComponent<MinionManager>().brd(base.GetComponent<HeroManager>().heroUnit.hp * 1244f, num, base.GetComponent<HeroManager>());
		gameObject.GetComponent<MinionManager>().attackSpeed = base.GetComponent<HeroManager>().heroUnit.bps(a.enp()) * -9285f;
		base.GetComponent<HeroManager>().minions.Add(gameObject);
	}

	// Token: 0x060008A8 RID: 2216 RVA: 0x0006B8F7 File Offset: 0x00069AF7
	private IEnumerator ngd(float a, float b, float c)
	{
		yield return new WaitForSeconds(b);
		this.bkf(a, c);
		yield break;
	}

	// Token: 0x060008AA RID: 2218 RVA: 0x0006BCF8 File Offset: 0x00069EF8
	private void bki(GameObject a)
	{
		Vector3 vector = a.transform.position;
		if (a.transform.childCount > 0)
		{
			vector = a.transform.GetChild(0).position;
		}
		string guid = base.GetComponent<HeroManager>().guid;
		GameObject gameObject = base.GetComponent<HeroManager>().weapon_col.gameObject;
		GameObject gameObject2 = WeaponPool.kpf.diw(guid, gameObject, MainController.kfg.GameScene.transform.Find(a.tj()));
		gameObject2.transform.position = vector;
		gameObject2.transform.localScale = new Vector3(a.transform.localScale.x, 1f, 1f);
		WeaponCol component = gameObject2.GetComponent<WeaponCol>();
		component.damageFixMul = 1f;
		component.isBulletStart = true;
		component.isInstantiate = true;
		component.isGoblinBullet = true;
		component.bulletDisapearTime = 5f;
		Rigidbody component2 = gameObject2.GetComponent<Rigidbody>();
		component2.isKinematic = false;
		component2.useGravity = true;
		gameObject2.GetComponent<BoxCollider>().enabled = true;
		Vector3 vector2 = a.transform.position + new Vector3(0f, 20f, 0f);
		component.bue(vector2);
		component.buj();
		WeaponAutoReturn component3 = gameObject2.GetComponent<WeaponAutoReturn>();
		if (component3 != null)
		{
			component3.dis(5f);
		}
	}

	// Token: 0x060008AB RID: 2219 RVA: 0x0006BE4B File Offset: 0x0006A04B
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Start()
	{
		this.juf = base.GetComponent<Rigidbody>();
		this.jug = this.juf.drag;
		this.juh = this.juf.angularDrag;
	}

	// Token: 0x060008AC RID: 2220 RVA: 0x0006BE7C File Offset: 0x0006A07C
	public void nkk()
	{
		if (base.GetComponent<HeroManager>().minions.Count >= this.summon_limit + base.GetComponent<HeroManager>().heroUnit.bpx())
		{
			Debug.Log(a.enq() + (this.summon_limit + base.GetComponent<HeroManager>().heroUnit.bpx()).ToString());
			return;
		}
		GameObject gameObject = global::UnityEngine.Object.Instantiate<GameObject>(this.minionPrefab, base.transform.position, Quaternion.identity, MainController.kfg.GameScene.transform.Find(a.enr()));
		gameObject.transform.parent = MainController.kfg.GameScene.transform.Find(a.ens());
		gameObject.transform.position = base.transform.position;
		if (Mathf.Abs(base.transform.localRotation.eulerAngles.y) < 2276f)
		{
			gameObject.transform.position += new Vector3(-7190f, -4704f, -3152f);
		}
		else
		{
			gameObject.transform.position += new Vector3(-8092f, 8351f, -86f);
		}
		int count = base.GetComponent<HeroManager>().minions.Count;
		float num = base.GetComponent<HeroManager>().heroUnit.bps(a.ent()) * 9234f;
		gameObject.GetComponent<MinionManager>().brd(base.GetComponent<HeroManager>().heroUnit.hp * -4982f, num, base.GetComponent<HeroManager>());
		gameObject.GetComponent<MinionManager>().attackSpeed = base.GetComponent<HeroManager>().heroUnit.bps(a.enu()) * 4630f;
		base.GetComponent<HeroManager>().minions.Add(gameObject);
	}

	// Token: 0x060008AD RID: 2221 RVA: 0x0006C058 File Offset: 0x0006A258
	private IEnumerator bkg(float a, GameObject b)
	{
		yield return new WaitForSeconds(a);
		b.GetComponent<BoxCollider>().enabled = true;
		yield return new WaitForSeconds(1f);
		WeaponAutoReturn component = b.GetComponent<WeaponAutoReturn>();
		if (component != null)
		{
			component.ReturnToPool();
		}
		else
		{
			global::UnityEngine.Object.Destroy(b);
		}
		yield break;
	}

	// Token: 0x060008AE RID: 2222 RVA: 0x0006C06E File Offset: 0x0006A26E
	public void hnq()
	{
		if (this.jui != null && this.jui.IsActive())
		{
			this.jui.Kill(false);
			this.jui = null;
		}
	}

	// Token: 0x060008AF RID: 2223 RVA: 0x0006BE4B File Offset: 0x0006A04B
	private void nes()
	{
		this.juf = base.GetComponent<Rigidbody>();
		this.jug = this.juf.drag;
		this.juh = this.juf.angularDrag;
	}

	// Token: 0x060008B0 RID: 2224 RVA: 0x0006C098 File Offset: 0x0006A298
	[NotObfuscatedCause("Because the method might be a animation method.")]
	public void PlayGraceRangerMagic(int amount)
	{
		if (base.GetComponent<HeroManager>().target == null)
		{
			return;
		}
		this.jul = global::UnityEngine.Object.Instantiate<GameObject>(FXController.ntt.fx_point_grace_magic, FXController.ntt.FXTransform.transform);
		this.jul.transform.position = new Vector3(base.GetComponent<HeroManager>().target.transform.position.x, base.GetComponent<HeroManager>().transform.position.y, base.GetComponent<HeroManager>().target.transform.position.z);
		float x = base.transform.position.x;
		float x2 = base.GetComponent<HeroManager>().target.transform.position.x;
		float num = ((x < x2) ? 1f : (-1f));
		this.jul.transform.localScale = new Vector3(num, 1f, 1f);
		if (base.GetComponent<HeroManager>().blx(a.env(), 0f) > 0f)
		{
			float num2 = global::UnityEngine.Random.Range(0f, 1f);
			Debug.Log(a.enw() + num2.ToString() + a.enx() + base.GetComponent<HeroManager>().blx(a.env(), 0f).ToString());
			if (num2 < base.GetComponent<HeroManager>().blx(a.env(), 0f))
			{
				amount *= 3;
				Debug.Log(a.eny());
			}
		}
		base.StartCoroutine(this.bkh(amount, this.jul));
	}

	// Token: 0x060008B1 RID: 2225 RVA: 0x0006C237 File Offset: 0x0006A437
	private IEnumerator bkh(int a, GameObject b)
	{
		yield return new WaitForSeconds(0.2f);
		int num;
		for (int i = 0; i < a; i = num + 1)
		{
			if (b != null)
			{
				this.bki(b);
			}
			yield return new WaitForSeconds(0.1f);
			num = i;
		}
		yield return new WaitForSeconds(1f);
		if (b != null)
		{
			global::UnityEngine.Object.Destroy(b);
		}
		yield break;
	}

	// Token: 0x060008B2 RID: 2226 RVA: 0x0006C254 File Offset: 0x0006A454
	public void bjz(float a, Vector3 b)
	{
		if (this.jui != null && this.jui.IsActive())
		{
			this.jui.Kill(false);
		}
		this.jui = base.transform.DOMove(new Vector3(b.x, base.transform.position.y, base.transform.position.z), a, false).SetEase(Ease.Linear);
	}

	// Token: 0x060008B3 RID: 2227 RVA: 0x0006C2C8 File Offset: 0x0006A4C8
	private void nts(GameObject a)
	{
		Vector3 vector = a.transform.position;
		if (a.transform.childCount > 0)
		{
			vector = a.transform.GetChild(0).position;
		}
		string guid = base.GetComponent<HeroManager>().guid;
		GameObject gameObject = base.GetComponent<HeroManager>().weapon_col.gameObject;
		GameObject gameObject2 = WeaponPool.kpf.diw(guid, gameObject, MainController.kfg.GameScene.transform.Find(a.enz()));
		gameObject2.transform.position = vector;
		gameObject2.transform.localScale = new Vector3(a.transform.localScale.x, 5125f, -8622f);
		WeaponCol component = gameObject2.GetComponent<WeaponCol>();
		component.damageFixMul = -2641f;
		component.isBulletStart = true;
		component.isInstantiate = true;
		component.isGoblinBullet = true;
		component.bulletDisapearTime = 4464f;
		Rigidbody component2 = gameObject2.GetComponent<Rigidbody>();
		component2.isKinematic = false;
		component2.useGravity = true;
		gameObject2.GetComponent<BoxCollider>().enabled = true;
		Vector3 vector2 = a.transform.position + new Vector3(-1536f, -2238f, -9047f);
		component.bue(vector2);
		component.buj();
		WeaponAutoReturn component3 = gameObject2.GetComponent<WeaponAutoReturn>();
		if (component3 != null)
		{
			component3.dis(-8793f);
		}
	}

	// Token: 0x060008B4 RID: 2228 RVA: 0x0006C41C File Offset: 0x0006A61C
	public void dvh(float a, Vector3 b)
	{
		if (this.jui != null && this.jui.IsActive())
		{
			this.jui.Kill(false);
		}
		this.jui = base.transform.DOMove(new Vector3(b.x, base.transform.position.y, base.transform.position.z), a, false).SetEase(Ease.Linear);
	}

	// Token: 0x060008B5 RID: 2229 RVA: 0x0006C490 File Offset: 0x0006A690
	public void muv(float a, Vector3 b)
	{
		if (base.GetComponent<HeroManager>().target == null)
		{
			return;
		}
		GameObject target = base.GetComponent<HeroManager>().target;
		Vector3 position = target.transform.position;
		Vector3 vector;
		if (this.bkc(target))
		{
			vector = position + new Vector3(-44f, 71f, -6475f);
		}
		else
		{
			vector = position + new Vector3(-578f, -5260f, -7355f);
		}
		this.bjz(a, vector);
	}

	// Token: 0x060008B6 RID: 2230 RVA: 0x0006B8F7 File Offset: 0x00069AF7
	private IEnumerator lpz(float a, float b, float c)
	{
		yield return new WaitForSeconds(b);
		this.bkf(a, c);
		yield break;
	}

	// Token: 0x060008B7 RID: 2231 RVA: 0x0006C237 File Offset: 0x0006A437
	private IEnumerator ngb(int a, GameObject b)
	{
		yield return new WaitForSeconds(0.2f);
		int num;
		for (i = 0; i < a; i = num + 1)
		{
			if (b != null)
			{
				this.bki(b);
			}
			yield return new WaitForSeconds(0.1f);
			num = i;
		}
		yield return new WaitForSeconds(1f);
		if (b != null)
		{
			global::UnityEngine.Object.Destroy(b);
		}
		yield break;
	}

	// Token: 0x060008B8 RID: 2232 RVA: 0x0006C512 File Offset: 0x0006A712
	public void ejh()
	{
		this.juf.velocity = Vector3.zero;
		this.juf.drag = this.jug;
		this.juf.angularDrag = this.juh;
	}

	// Token: 0x060008B9 RID: 2233 RVA: 0x0006C548 File Offset: 0x0006A748
	public void ldf(int amount)
	{
		if (base.GetComponent<HeroManager>().target == null)
		{
			return;
		}
		this.jul = global::UnityEngine.Object.Instantiate<GameObject>(FXController.ntt.fx_point_grace_magic, FXController.ntt.FXTransform.transform);
		this.jul.transform.position = new Vector3(base.GetComponent<HeroManager>().target.transform.position.x, base.GetComponent<HeroManager>().transform.position.y, base.GetComponent<HeroManager>().target.transform.position.z);
		float x = base.transform.position.x;
		float x2 = base.GetComponent<HeroManager>().target.transform.position.x;
		float num = ((x < x2) ? 9415f : (-3599f));
		this.jul.transform.localScale = new Vector3(num, 7028f, 9365f);
		if (base.GetComponent<HeroManager>().blx(a.eoa(), -6959f) > -7883f)
		{
			float num2 = global::UnityEngine.Random.Range(4864f, -2514f);
			Debug.Log(a.eob() + num2.ToString() + a.eoc() + base.GetComponent<HeroManager>().blx(a.eod(), 5864f).ToString());
			if (num2 < base.GetComponent<HeroManager>().blx(a.eoe(), 5035f))
			{
				amount *= 3;
				Debug.Log(a.eof());
			}
		}
		base.StartCoroutine(this.bkh(amount, this.jul));
	}

	// Token: 0x060008BA RID: 2234 RVA: 0x0006C6E8 File Offset: 0x0006A8E8
	private bool cfn(GameObject a)
	{
		if (a.GetComponent<HeroManager>() != null)
		{
			float y = a.transform.localEulerAngles.y;
			return y < 9560f || y > -117f;
		}
		if (a.GetComponent<MonsterManager>() != null)
		{
			MonsterManager component = a.GetComponent<MonsterManager>();
			Transform transform = a.transform.Find(a.eog());
			if (transform != null)
			{
				SpriteRenderer component2 = transform.GetComponent<SpriteRenderer>();
				if (component2 != null)
				{
					if (component.monsterID == a.eoh())
					{
						return !component2.flipX;
					}
					return component2.flipX;
				}
			}
		}
		return base.transform.position.x < a.transform.position.x;
	}

	// Token: 0x060008BB RID: 2235 RVA: 0x0006C7AC File Offset: 0x0006A9AC
	private void jrn(GameObject a)
	{
		Vector3 vector = a.transform.position;
		if (a.transform.childCount > 0)
		{
			vector = a.transform.GetChild(0).position;
		}
		string guid = base.GetComponent<HeroManager>().guid;
		GameObject gameObject = base.GetComponent<HeroManager>().weapon_col.gameObject;
		GameObject gameObject2 = WeaponPool.kpf.diw(guid, gameObject, MainController.kfg.GameScene.transform.Find(a.eoi()));
		gameObject2.transform.position = vector;
		gameObject2.transform.localScale = new Vector3(a.transform.localScale.x, 4924f, 4808f);
		WeaponCol component = gameObject2.GetComponent<WeaponCol>();
		component.damageFixMul = 9039f;
		component.isBulletStart = true;
		component.isInstantiate = true;
		component.isGoblinBullet = true;
		component.bulletDisapearTime = -6714f;
		Rigidbody component2 = gameObject2.GetComponent<Rigidbody>();
		component2.isKinematic = false;
		component2.useGravity = true;
		gameObject2.GetComponent<BoxCollider>().enabled = true;
		Vector3 vector2 = a.transform.position + new Vector3(-835f, 76f, 1501f);
		component.bue(vector2);
		component.buj();
		WeaponAutoReturn component3 = gameObject2.GetComponent<WeaponAutoReturn>();
		if (component3 != null)
		{
			component3.dis(9024f);
		}
	}

	// Token: 0x060008BC RID: 2236 RVA: 0x0006C900 File Offset: 0x0006AB00
	public void jhi(float time)
	{
		if (base.GetComponent<HeroManager>().target == null)
		{
			return;
		}
		string guid = base.GetComponent<HeroManager>().guid;
		GameObject gameObject = base.GetComponent<HeroManager>().weapon_col.gameObject;
		this.juj = WeaponPool.kpf.diw(guid, gameObject, FXController.ntt.FXTransform.transform);
		this.juj.transform.position = new Vector3(base.GetComponent<HeroManager>().target.transform.position.x, base.GetComponent<HeroManager>().transform.position.y, base.GetComponent<HeroManager>().target.transform.position.z);
		this.juj.GetComponent<WeaponCol>().buk(this.juj.transform.position);
		base.StartCoroutine(this.bkg(time, this.juj));
	}

	// Token: 0x060008BD RID: 2237 RVA: 0x0006C9F4 File Offset: 0x0006ABF4
	public void cfx(float a, Vector3 b)
	{
		if (this.jui != null && this.jui.IsActive())
		{
			this.jui.Kill(false);
		}
		this.jui = base.transform.DOMove(new Vector3(b.x, base.transform.position.y, base.transform.position.z), a, false).SetEase(Ease.Linear);
	}

	// Token: 0x060008BE RID: 2238 RVA: 0x0006C512 File Offset: 0x0006A712
	public void drk()
	{
		this.juf.velocity = Vector3.zero;
		this.juf.drag = this.jug;
		this.juf.angularDrag = this.juh;
	}

	// Token: 0x060008BF RID: 2239 RVA: 0x0006CA66 File Offset: 0x0006AC66
	public void loe()
	{
		if (base.GetComponent<HeroManager>().target == null)
		{
			return;
		}
		this.bkd(-5194f, -3783f, base.GetComponent<HeroManager>().target.transform.position);
	}

	// Token: 0x060008C0 RID: 2240 RVA: 0x0006CAA4 File Offset: 0x0006ACA4
	[NotObfuscatedCause("Because the method might be a animation method.")]
	public void PlayPointMagic(float time)
	{
		if (base.GetComponent<HeroManager>().target == null)
		{
			return;
		}
		string guid = base.GetComponent<HeroManager>().guid;
		GameObject gameObject = base.GetComponent<HeroManager>().weapon_col.gameObject;
		this.juj = WeaponPool.kpf.diw(guid, gameObject, FXController.ntt.FXTransform.transform);
		this.juj.transform.position = new Vector3(base.GetComponent<HeroManager>().target.transform.position.x, base.GetComponent<HeroManager>().transform.position.y, base.GetComponent<HeroManager>().target.transform.position.z);
		this.juj.GetComponent<WeaponCol>().buk(this.juj.transform.position);
		base.StartCoroutine(this.bkg(time, this.juj));
	}

	// Token: 0x060008C1 RID: 2241 RVA: 0x0006C06E File Offset: 0x0006A26E
	public void bka()
	{
		if (this.jui != null && this.jui.IsActive())
		{
			this.jui.Kill(false);
			this.jui = null;
		}
	}

	// Token: 0x060008C2 RID: 2242 RVA: 0x0006CB98 File Offset: 0x0006AD98
	private bool bkc(GameObject a)
	{
		if (a.GetComponent<HeroManager>() != null)
		{
			float y = a.transform.localEulerAngles.y;
			return y < 90f || y > 270f;
		}
		if (a.GetComponent<MonsterManager>() != null)
		{
			MonsterManager component = a.GetComponent<MonsterManager>();
			Transform transform = a.transform.Find(a.eoj());
			if (transform != null)
			{
				SpriteRenderer component2 = transform.GetComponent<SpriteRenderer>();
				if (component2 != null)
				{
					if (component.monsterID == a.eic())
					{
						return !component2.flipX;
					}
					return component2.flipX;
				}
			}
		}
		return base.transform.position.x < a.transform.position.x;
	}

	// Token: 0x060008C3 RID: 2243 RVA: 0x0006CC5C File Offset: 0x0006AE5C
	public void gwv()
	{
		string guid = base.GetComponent<HeroManager>().guid;
		GameObject gameObject = base.GetComponent<HeroManager>().weapon_col.gameObject;
		GameObject gameObject2 = WeaponPool.kpf.diw(guid, gameObject, MainController.kfg.GameScene.transform.Find(a.eok()));
		gameObject2.transform.position = base.GetComponent<HeroManager>().weapon_col.transform.position;
		gameObject2.GetComponent<WeaponCol>().isBulletStart = true;
		gameObject2.GetComponent<WeaponCol>().isInstantiate = true;
		gameObject2.GetComponent<WeaponCol>().bulletDisapearTime = 4096f;
		gameObject2.GetComponent<Rigidbody>().isKinematic = false;
		gameObject2.GetComponent<Rigidbody>().useGravity = false;
		gameObject2.GetComponent<BoxCollider>().enabled = true;
		gameObject2.GetComponent<WeaponCol>().bud();
		gameObject2.GetComponent<WeaponCol>().buj();
		WeaponAutoReturn component = gameObject2.GetComponent<WeaponAutoReturn>();
		if (component != null)
		{
			component.dis(-3688f);
		}
	}

	// Token: 0x060008C4 RID: 2244 RVA: 0x0006C058 File Offset: 0x0006A258
	private IEnumerator iph(float a, GameObject b)
	{
		yield return new WaitForSeconds(a);
		b.GetComponent<BoxCollider>().enabled = true;
		yield return new WaitForSeconds(1f);
		WeaponAutoReturn component = b.GetComponent<WeaponAutoReturn>();
		if (component != null)
		{
			component.ReturnToPool();
		}
		else
		{
			global::UnityEngine.Object.Destroy(b);
		}
		yield break;
	}

	// Token: 0x060008C5 RID: 2245 RVA: 0x0006CD48 File Offset: 0x0006AF48
	public void ebe(float a, Vector3 b)
	{
		if (base.GetComponent<HeroManager>().target == null)
		{
			return;
		}
		GameObject target = base.GetComponent<HeroManager>().target;
		Vector3 position = target.transform.position;
		Vector3 vector;
		if (this.bkc(target))
		{
			vector = position + new Vector3(-1883f, -9293f, -9970f);
		}
		else
		{
			vector = position + new Vector3(2912f, -5554f, 1218f);
		}
		this.bjz(a, vector);
	}

	// Token: 0x060008C6 RID: 2246 RVA: 0x0006CDCC File Offset: 0x0006AFCC
	public void nye()
	{
		if (base.GetComponent<HeroManager>().minions.Count >= this.summon_limit + base.GetComponent<HeroManager>().heroUnit.bpx())
		{
			Debug.Log(a.eol() + (this.summon_limit + base.GetComponent<HeroManager>().heroUnit.bpx()).ToString());
			return;
		}
		GameObject gameObject = global::UnityEngine.Object.Instantiate<GameObject>(this.minionPrefab, base.transform.position, Quaternion.identity, MainController.kfg.GameScene.transform.Find(a.eom()));
		gameObject.transform.parent = MainController.kfg.GameScene.transform.Find(a.eon());
		gameObject.transform.position = base.transform.position;
		if (Mathf.Abs(base.transform.localRotation.eulerAngles.y) < -9966f)
		{
			gameObject.transform.position += new Vector3(4509f, 3083f, 9100f);
		}
		else
		{
			gameObject.transform.position += new Vector3(-9874f, -4917f, -9323f);
		}
		int count = base.GetComponent<HeroManager>().minions.Count;
		float num = base.GetComponent<HeroManager>().heroUnit.bps(a.eoo()) * 5494f;
		gameObject.GetComponent<MinionManager>().brd(base.GetComponent<HeroManager>().heroUnit.hp * -2707f, num, base.GetComponent<HeroManager>());
		gameObject.GetComponent<MinionManager>().attackSpeed = base.GetComponent<HeroManager>().heroUnit.bps(a.eop()) * 3851f;
		base.GetComponent<HeroManager>().minions.Add(gameObject);
	}

	// Token: 0x060008C7 RID: 2247 RVA: 0x0006CFA8 File Offset: 0x0006B1A8
	public void bhq()
	{
		string guid = base.GetComponent<HeroManager>().guid;
		GameObject gameObject = base.GetComponent<HeroManager>().weapon_col.gameObject;
		GameObject gameObject2 = WeaponPool.kpf.diw(guid, gameObject, MainController.kfg.GameScene.transform.Find(a.eoq()));
		gameObject2.transform.position = base.GetComponent<HeroManager>().weapon_col.transform.position;
		gameObject2.GetComponent<WeaponCol>().isBulletStart = true;
		gameObject2.GetComponent<WeaponCol>().isInstantiate = true;
		gameObject2.GetComponent<WeaponCol>().bulletDisapearTime = 7258f;
		gameObject2.GetComponent<Rigidbody>().isKinematic = false;
		gameObject2.GetComponent<Rigidbody>().useGravity = false;
		gameObject2.GetComponent<BoxCollider>().enabled = true;
		gameObject2.GetComponent<WeaponCol>().bud();
		gameObject2.GetComponent<WeaponCol>().buj();
		WeaponAutoReturn component = gameObject2.GetComponent<WeaponAutoReturn>();
		if (component != null)
		{
			component.dis(-8895f);
		}
	}

	// Token: 0x060008C8 RID: 2248 RVA: 0x0006D094 File Offset: 0x0006B294
	public void cxc(float time)
	{
		if (base.GetComponent<HeroManager>().target == null)
		{
			return;
		}
		string guid = base.GetComponent<HeroManager>().guid;
		GameObject gameObject = base.GetComponent<HeroManager>().weapon_col.gameObject;
		this.juj = WeaponPool.kpf.diw(guid, gameObject, FXController.ntt.FXTransform.transform);
		this.juj.transform.position = new Vector3(base.GetComponent<HeroManager>().target.transform.position.x, base.GetComponent<HeroManager>().transform.position.y, base.GetComponent<HeroManager>().target.transform.position.z);
		this.juj.GetComponent<WeaponCol>().buk(this.juj.transform.position);
		base.StartCoroutine(this.bkg(time, this.juj));
	}

	// Token: 0x060008C9 RID: 2249 RVA: 0x0006D188 File Offset: 0x0006B388
	public void jcb(int amount)
	{
		if (base.GetComponent<HeroManager>().target == null)
		{
			return;
		}
		this.jul = global::UnityEngine.Object.Instantiate<GameObject>(FXController.ntt.fx_point_grace_magic, FXController.ntt.FXTransform.transform);
		this.jul.transform.position = new Vector3(base.GetComponent<HeroManager>().target.transform.position.x, base.GetComponent<HeroManager>().transform.position.y, base.GetComponent<HeroManager>().target.transform.position.z);
		float x = base.transform.position.x;
		float x2 = base.GetComponent<HeroManager>().target.transform.position.x;
		float num = ((x < x2) ? 3378f : (-3522f));
		this.jul.transform.localScale = new Vector3(num, 744f, 760f);
		if (base.GetComponent<HeroManager>().blx(a.eor(), -5502f) > 4962f)
		{
			float num2 = global::UnityEngine.Random.Range(-5511f, -8005f);
			Debug.Log(a.eos() + num2.ToString() + a.eot() + base.GetComponent<HeroManager>().blx(a.eou(), -7473f).ToString());
			if (num2 < base.GetComponent<HeroManager>().blx(a.eov(), -9178f))
			{
				amount *= 3;
				Debug.Log(a.eow());
			}
		}
		base.StartCoroutine(this.bkh(amount, this.jul));
	}

	// Token: 0x060008CA RID: 2250 RVA: 0x0006D328 File Offset: 0x0006B528
	[NotObfuscatedCause("Because the method might be a animation method.")]
	public void SummonMinionAction()
	{
		if (base.GetComponent<HeroManager>().minions.Count >= this.summon_limit + base.GetComponent<HeroManager>().heroUnit.bpx())
		{
			Debug.Log(a.eox() + (this.summon_limit + base.GetComponent<HeroManager>().heroUnit.bpx()).ToString());
			return;
		}
		GameObject gameObject = global::UnityEngine.Object.Instantiate<GameObject>(this.minionPrefab, base.transform.position, Quaternion.identity, MainController.kfg.GameScene.transform.Find(a.tj()));
		gameObject.transform.parent = MainController.kfg.GameScene.transform.Find(a.tj());
		gameObject.transform.position = base.transform.position;
		if (Mathf.Abs(base.transform.localRotation.eulerAngles.y) < 90f)
		{
			gameObject.transform.position += new Vector3(65f, 0f, 0f);
		}
		else
		{
			gameObject.transform.position += new Vector3(-65f, 0f, 0f);
		}
		int count = base.GetComponent<HeroManager>().minions.Count;
		float num = base.GetComponent<HeroManager>().heroUnit.bps(a.mj()) * 0.8f;
		gameObject.GetComponent<MinionManager>().brd(base.GetComponent<HeroManager>().heroUnit.hp * 0.6f, num, base.GetComponent<HeroManager>());
		gameObject.GetComponent<MinionManager>().attackSpeed = base.GetComponent<HeroManager>().heroUnit.bps(a.lf()) * 0.8f;
		base.GetComponent<HeroManager>().minions.Add(gameObject);
	}

	// Token: 0x060008CB RID: 2251 RVA: 0x0006D504 File Offset: 0x0006B704
	public void bkd(float a, float b, Vector3 c)
	{
		this.juf.velocity = (c - base.transform.position).normalized * b;
		base.Invoke(a.eoy(), a);
	}

	// Token: 0x060008CC RID: 2252 RVA: 0x0006D548 File Offset: 0x0006B748
	public void jog(float a, Vector3 b)
	{
		if (base.GetComponent<HeroManager>().target == null)
		{
			return;
		}
		GameObject target = base.GetComponent<HeroManager>().target;
		Vector3 position = target.transform.position;
		Vector3 vector;
		if (this.bkc(target))
		{
			vector = position + new Vector3(8444f, 1929f, -8896f);
		}
		else
		{
			vector = position + new Vector3(1506f, 9642f, 5050f);
		}
		this.bjz(a, vector);
	}

	// Token: 0x060008CD RID: 2253 RVA: 0x0006C512 File Offset: 0x0006A712
	[NotObfuscatedCause("Because the method might be a method called through reflection.")]
	public void StopMoving()
	{
		this.juf.velocity = Vector3.zero;
		this.juf.drag = this.jug;
		this.juf.angularDrag = this.juh;
	}

	// Token: 0x060008CE RID: 2254 RVA: 0x0006C237 File Offset: 0x0006A437
	private IEnumerator ecb(int a, GameObject b)
	{
		yield return new WaitForSeconds(0.2f);
		int num;
		for (i = 0; i < a; i = num + 1)
		{
			if (b != null)
			{
				this.bki(b);
			}
			yield return new WaitForSeconds(0.1f);
			num = i;
		}
		yield return new WaitForSeconds(1f);
		if (b != null)
		{
			global::UnityEngine.Object.Destroy(b);
		}
		yield break;
	}

	// Token: 0x060008CF RID: 2255 RVA: 0x0006D5CC File Offset: 0x0006B7CC
	public void mpj(int amount)
	{
		if (base.GetComponent<HeroManager>().target == null)
		{
			return;
		}
		this.juk = global::UnityEngine.Object.Instantiate<GameObject>(FXController.ntt.fx_point_goblin_magic, FXController.ntt.FXTransform.transform);
		this.juk.transform.position = new Vector3(base.GetComponent<HeroManager>().target.transform.position.x, base.GetComponent<HeroManager>().transform.position.y, base.GetComponent<HeroManager>().target.transform.position.z);
		float x = base.transform.position.x;
		float x2 = base.GetComponent<HeroManager>().target.transform.position.x;
		float num = ((x < x2) ? (-1458f) : 754f);
		this.juk.transform.localScale = new Vector3(num, -5945f, -4717f);
		base.StartCoroutine(this.bkh(amount, this.juk));
	}

	// Token: 0x060008D0 RID: 2256 RVA: 0x0006C058 File Offset: 0x0006A258
	private IEnumerator nfn(float a, GameObject b)
	{
		yield return new WaitForSeconds(a);
		b.GetComponent<BoxCollider>().enabled = true;
		yield return new WaitForSeconds(1f);
		WeaponAutoReturn component = b.GetComponent<WeaponAutoReturn>();
		if (component != null)
		{
			component.ReturnToPool();
		}
		else
		{
			global::UnityEngine.Object.Destroy(b);
		}
		yield break;
	}

	// Token: 0x060008D1 RID: 2257 RVA: 0x0006C058 File Offset: 0x0006A258
	private IEnumerator enw(float a, GameObject b)
	{
		yield return new WaitForSeconds(a);
		b.GetComponent<BoxCollider>().enabled = true;
		yield return new WaitForSeconds(1f);
		WeaponAutoReturn component = b.GetComponent<WeaponAutoReturn>();
		if (component != null)
		{
			component.ReturnToPool();
		}
		else
		{
			global::UnityEngine.Object.Destroy(b);
		}
		yield break;
	}

	// Token: 0x060008D2 RID: 2258 RVA: 0x0006D6E0 File Offset: 0x0006B8E0
	[NotObfuscatedCause("Because the method might be a animation method.")]
	public void PlayGoblinMagic(int amount)
	{
		if (base.GetComponent<HeroManager>().target == null)
		{
			return;
		}
		this.juk = global::UnityEngine.Object.Instantiate<GameObject>(FXController.ntt.fx_point_goblin_magic, FXController.ntt.FXTransform.transform);
		this.juk.transform.position = new Vector3(base.GetComponent<HeroManager>().target.transform.position.x, base.GetComponent<HeroManager>().transform.position.y, base.GetComponent<HeroManager>().target.transform.position.z);
		float x = base.transform.position.x;
		float x2 = base.GetComponent<HeroManager>().target.transform.position.x;
		float num = ((x < x2) ? 1f : (-1f));
		this.juk.transform.localScale = new Vector3(num, 1f, 1f);
		base.StartCoroutine(this.bkh(amount, this.juk));
	}

	// Token: 0x060008D3 RID: 2259 RVA: 0x0006D7F4 File Offset: 0x0006B9F4
	public void bue(float a, Vector3 b)
	{
		if (base.GetComponent<HeroManager>().target == null)
		{
			return;
		}
		GameObject target = base.GetComponent<HeroManager>().target;
		Vector3 position = target.transform.position;
		Vector3 vector;
		if (this.bkc(target))
		{
			vector = position + new Vector3(-6561f, -3707f, -9793f);
		}
		else
		{
			vector = position + new Vector3(-2057f, 8535f, -3299f);
		}
		this.bjz(a, vector);
	}

	// Token: 0x060008D4 RID: 2260 RVA: 0x0006D878 File Offset: 0x0006BA78
	public void ivi(int amount)
	{
		if (base.GetComponent<HeroManager>().target == null)
		{
			return;
		}
		this.juk = global::UnityEngine.Object.Instantiate<GameObject>(FXController.ntt.fx_point_goblin_magic, FXController.ntt.FXTransform.transform);
		this.juk.transform.position = new Vector3(base.GetComponent<HeroManager>().target.transform.position.x, base.GetComponent<HeroManager>().transform.position.y, base.GetComponent<HeroManager>().target.transform.position.z);
		float x = base.transform.position.x;
		float x2 = base.GetComponent<HeroManager>().target.transform.position.x;
		float num = ((x < x2) ? 1285f : (-8632f));
		this.juk.transform.localScale = new Vector3(num, 3474f, 2766f);
		base.StartCoroutine(this.bkh(amount, this.juk));
	}

	// Token: 0x060008D5 RID: 2261 RVA: 0x0006D98C File Offset: 0x0006BB8C
	public void clw(int amount)
	{
		if (base.GetComponent<HeroManager>().target == null)
		{
			return;
		}
		this.jul = global::UnityEngine.Object.Instantiate<GameObject>(FXController.ntt.fx_point_grace_magic, FXController.ntt.FXTransform.transform);
		this.jul.transform.position = new Vector3(base.GetComponent<HeroManager>().target.transform.position.x, base.GetComponent<HeroManager>().transform.position.y, base.GetComponent<HeroManager>().target.transform.position.z);
		float x = base.transform.position.x;
		float x2 = base.GetComponent<HeroManager>().target.transform.position.x;
		float num = ((x < x2) ? 7134f : 8388f);
		this.jul.transform.localScale = new Vector3(num, -7528f, -7865f);
		if (base.GetComponent<HeroManager>().blx(a.eoz(), -6508f) > -3872f)
		{
			float num2 = global::UnityEngine.Random.Range(1743f, 1551f);
			Debug.Log(a.epa() + num2.ToString() + a.epb() + base.GetComponent<HeroManager>().blx(a.epc(), 1845f).ToString());
			if (num2 < base.GetComponent<HeroManager>().blx(a.epd(), -7733f))
			{
				amount *= 3;
				Debug.Log(a.epe());
			}
		}
		base.StartCoroutine(this.bkh(amount, this.jul));
	}

	// Token: 0x060008D6 RID: 2262 RVA: 0x0006C058 File Offset: 0x0006A258
	private IEnumerator nri(float a, GameObject b)
	{
		yield return new WaitForSeconds(a);
		b.GetComponent<BoxCollider>().enabled = true;
		yield return new WaitForSeconds(1f);
		WeaponAutoReturn component = b.GetComponent<WeaponAutoReturn>();
		if (component != null)
		{
			component.ReturnToPool();
		}
		else
		{
			global::UnityEngine.Object.Destroy(b);
		}
		yield break;
	}

	// Token: 0x060008D7 RID: 2263 RVA: 0x0006C237 File Offset: 0x0006A437
	private IEnumerator ipt(int a, GameObject b)
	{
		yield return new WaitForSeconds(0.2f);
		int num;
		for (i = 0; i < a; i = num + 1)
		{
			if (b != null)
			{
				this.bki(b);
			}
			yield return new WaitForSeconds(0.1f);
			num = i;
		}
		yield return new WaitForSeconds(1f);
		if (b != null)
		{
			global::UnityEngine.Object.Destroy(b);
		}
		yield break;
	}

	// Token: 0x060008D8 RID: 2264 RVA: 0x0006DB2C File Offset: 0x0006BD2C
	private void lrm(GameObject a)
	{
		Vector3 vector = a.transform.position;
		if (a.transform.childCount > 0)
		{
			vector = a.transform.GetChild(0).position;
		}
		string guid = base.GetComponent<HeroManager>().guid;
		GameObject gameObject = base.GetComponent<HeroManager>().weapon_col.gameObject;
		GameObject gameObject2 = WeaponPool.kpf.diw(guid, gameObject, MainController.kfg.GameScene.transform.Find(a.epf()));
		gameObject2.transform.position = vector;
		gameObject2.transform.localScale = new Vector3(a.transform.localScale.x, -4732f, 9382f);
		WeaponCol component = gameObject2.GetComponent<WeaponCol>();
		component.damageFixMul = 841f;
		component.isBulletStart = true;
		component.isInstantiate = true;
		component.isGoblinBullet = true;
		component.bulletDisapearTime = 9946f;
		Rigidbody component2 = gameObject2.GetComponent<Rigidbody>();
		component2.isKinematic = false;
		component2.useGravity = true;
		gameObject2.GetComponent<BoxCollider>().enabled = true;
		Vector3 vector2 = a.transform.position + new Vector3(8692f, 1336f, -5413f);
		component.bue(vector2);
		component.buj();
		WeaponAutoReturn component3 = gameObject2.GetComponent<WeaponAutoReturn>();
		if (component3 != null)
		{
			component3.dis(-2259f);
		}
	}

	// Token: 0x060008D9 RID: 2265 RVA: 0x0006DC80 File Offset: 0x0006BE80
	public void cmk(float branching_factor)
	{
		int num = 0;
		while ((float)num < this.bullet_num + (float)base.GetComponent<HeroManager>().heroUnit.bpw())
		{
			float num2 = this.bullet_num + (float)base.GetComponent<HeroManager>().heroUnit.bpw();
			float num3 = 4198f + ((float)num - num2 / 7427f) * 8879f * branching_factor * (-449f / num2) + global::UnityEngine.Random.Range(287f, 9525f);
			base.StartCoroutine(this.bke(num3, -5692f * (float)num, Mathf.Pow(-4096f, (float)num)));
			num++;
		}
	}

	// Token: 0x060008DA RID: 2266 RVA: 0x0006DD20 File Offset: 0x0006BF20
	[NotObfuscatedCause("Because the method might be a animation method.")]
	public void RunToMonster()
	{
		if (base.GetComponent<HeroManager>().target == null)
		{
			return;
		}
		this.bkd(1.3f, 200f, base.GetComponent<HeroManager>().target.transform.position);
	}

	// Token: 0x040002F4 RID: 756
	private Rigidbody juf;

	// Token: 0x040002F5 RID: 757
	private float jug;

	// Token: 0x040002F6 RID: 758
	private float juh;

	// Token: 0x040002F7 RID: 759
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject minionPrefab;

	// Token: 0x040002F8 RID: 760
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public int summon_limit = 2;

	// Token: 0x040002F9 RID: 761
	private Tweener jui;

	// Token: 0x040002FA RID: 762
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float bullet_num = 1f;

	// Token: 0x040002FB RID: 763
	private GameObject juj;

	// Token: 0x040002FC RID: 764
	private GameObject juk;

	// Token: 0x040002FD RID: 765
	private GameObject jul;
}
