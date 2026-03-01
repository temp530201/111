using System;
using System.Collections;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using OPS.Obfuscator.Attribute;
using UnityEngine;

// Token: 0x02000167 RID: 359
[NotObfuscatedCause("Class: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[NotObfuscatedCause("Namespace: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
public class MonsterAction : MonoBehaviour
{
	// Token: 0x06001C3C RID: 7228 RVA: 0x000EA34A File Offset: 0x000E854A
	private IEnumerator ddx(float a, GameObject b)
	{
		yield return new WaitForSeconds(a);
		b.GetComponent<BoxCollider>().enabled = true;
		yield return new WaitForSeconds(1f);
		global::UnityEngine.Object.Destroy(b);
		yield break;
	}

	// Token: 0x06001C3E RID: 7230 RVA: 0x000EA374 File Offset: 0x000E8574
	public void eng(float branching_factor)
	{
		int num = 0;
		while ((float)num < this.bullet_num)
		{
			base.StartCoroutine(this.ddv(-3125f + (float)num * 4581f * branching_factor, 3766f * (float)num, 1783f));
			num++;
		}
	}

	// Token: 0x06001C3F RID: 7231 RVA: 0x000EA3C0 File Offset: 0x000E85C0
	public void ddo(float a)
	{
		if (base.GetComponent<MonsterManager>().target == null)
		{
			return;
		}
		GameObject target = base.GetComponent<MonsterManager>().target;
		Vector3 position = target.transform.position;
		Vector3 vector;
		if (this.ddq(target))
		{
			vector = position + new Vector3(-30f, 0f, 0f);
		}
		else
		{
			vector = position + new Vector3(30f, 0f, 0f);
		}
		this.ddn(a, vector);
	}

	// Token: 0x06001C40 RID: 7232 RVA: 0x000EA442 File Offset: 0x000E8642
	private IEnumerator ddt(float a, float b)
	{
		yield return new WaitForSeconds(b);
		this.ddu(a);
		yield break;
	}

	// Token: 0x06001C41 RID: 7233 RVA: 0x000EA45F File Offset: 0x000E865F
	public void gsg(Vector3 a)
	{
		base.transform.position = a;
		base.GetComponent<MonsterManager>().target = this.teleportObj;
		this.teleportObj = null;
	}

	// Token: 0x06001C42 RID: 7234 RVA: 0x000EA488 File Offset: 0x000E8688
	public void cs(float time)
	{
		if (base.GetComponent<MonsterManager>().target == null)
		{
			return;
		}
		this.kmv = global::UnityEngine.Object.Instantiate<GameObject>(base.GetComponent<MonsterManager>().weapon_col.gameObject, FXController.ntt.FXTransform.transform);
		this.kmv.transform.position = base.GetComponent<MonsterManager>().weapon_col.transform.position;
		this.kmv.GetComponent<MonsterWeaponCol>().bss(this.kmv.transform.position, 1);
		base.StartCoroutine(this.ddy(time, this.kmv));
	}

	// Token: 0x06001C43 RID: 7235 RVA: 0x000EA530 File Offset: 0x000E8730
	private void hgq(float a)
	{
		if (base.GetComponent<MonsterManager>().weapon_col == null || base.GetComponent<MonsterManager>() == null)
		{
			return;
		}
		GameObject gameObject = global::UnityEngine.Object.Instantiate<GameObject>(base.GetComponent<MonsterManager>().weapon_col.gameObject, MainController.kfg.GameScene.transform.Find(a.mop()));
		gameObject.transform.position = base.GetComponent<MonsterManager>().weapon_col.transform.position;
		gameObject.GetComponent<MonsterWeaponCol>().isBulletStart = true;
		gameObject.GetComponent<Rigidbody>().isKinematic = false;
		gameObject.GetComponent<BoxCollider>().enabled = true;
		gameObject.GetComponent<MonsterWeaponCol>().bsm(a);
		gameObject.GetComponent<MonsterWeaponCol>().bsr();
	}

	// Token: 0x06001C44 RID: 7236 RVA: 0x000EA5E8 File Offset: 0x000E87E8
	public void ces(float time)
	{
		if (base.GetComponent<MonsterManager>().target == null)
		{
			return;
		}
		this.kmv = global::UnityEngine.Object.Instantiate<GameObject>(base.GetComponent<MonsterManager>().weapon_col.gameObject, FXController.ntt.FXTransform.transform);
		this.kmv.transform.position = base.GetComponent<MonsterManager>().weapon_col.transform.position;
		this.kmv.GetComponent<MonsterWeaponCol>().bss(this.kmv.transform.position, 1);
		base.StartCoroutine(this.ddy(time, this.kmv));
	}

	// Token: 0x06001C45 RID: 7237 RVA: 0x000EA690 File Offset: 0x000E8890
	public void ddn(float a, Vector3 b)
	{
		base.transform.DOMove(new Vector3(b.x, base.transform.position.y, base.transform.position.z), a, false).SetEase(Ease.InOutSine);
	}

	// Token: 0x06001C46 RID: 7238 RVA: 0x000EA45F File Offset: 0x000E865F
	public void ddp(Vector3 a)
	{
		base.transform.position = a;
		base.GetComponent<MonsterManager>().target = this.teleportObj;
		this.teleportObj = null;
	}

	// Token: 0x06001C47 RID: 7239 RVA: 0x000EA6DC File Offset: 0x000E88DC
	public void ivj(float time)
	{
		if (base.GetComponent<MonsterManager>().target == null)
		{
			return;
		}
		this.kmu = global::UnityEngine.Object.Instantiate<GameObject>(base.GetComponent<MonsterManager>().weapon_col.gameObject, FXController.ntt.FXTransform.transform);
		Debug.Log(a.moq());
		this.kmu.transform.position = base.GetComponent<MonsterManager>().weapon_col.transform.position;
		int num = ((base.GetComponent<MonsterManager>().target.transform.position.x > base.GetComponent<MonsterManager>().weapon_col.transform.position.x) ? 1 : (-1));
		foreach (object obj in this.kmu.transform)
		{
			((Transform)obj).localScale = new Vector3((float)num, 2353f, -4685f);
		}
		this.kmu.GetComponent<MonsterWeaponCol>().bss(this.kmu.transform.position, -num);
		base.StartCoroutine(this.ddx(time, this.kmu));
	}

	// Token: 0x06001C48 RID: 7240 RVA: 0x000EA828 File Offset: 0x000E8A28
	[NotObfuscatedCause("Because the method might be a animation method.")]
	public void TeleportToBack()
	{
		if (this.teleportObj == null)
		{
			return;
		}
		Vector3 position = this.teleportObj.transform.position;
		Vector3 vector;
		if (this.ddq(this.teleportObj))
		{
			vector = position + new Vector3(-30f, 0f, 0f);
		}
		else
		{
			vector = position + new Vector3(30f, 0f, 0f);
		}
		this.ddp(vector);
	}

	// Token: 0x06001C49 RID: 7241 RVA: 0x000EA8A4 File Offset: 0x000E8AA4
	public void lez(float branching_factor)
	{
		int num = 0;
		while ((float)num < this.bullet_num)
		{
			base.StartCoroutine(this.ddv(-6461f + (float)num * 4768f * branching_factor, 3632f * (float)num, 9769f));
			num++;
		}
	}

	// Token: 0x06001C4A RID: 7242 RVA: 0x000EA8F0 File Offset: 0x000E8AF0
	[NotObfuscatedCause("Because the method might be a animation method.")]
	public void PlayPointMagic(float time)
	{
		if (base.GetComponent<MonsterManager>().target == null)
		{
			return;
		}
		this.kmt = global::UnityEngine.Object.Instantiate<GameObject>(base.GetComponent<MonsterManager>().weapon_col.gameObject, FXController.ntt.FXTransform.transform);
		this.kmt.transform.position = new Vector3(base.GetComponent<MonsterManager>().target.transform.position.x, base.GetComponent<MonsterManager>().transform.position.y, base.GetComponent<MonsterManager>().target.transform.position.z);
		this.kmt.GetComponent<MonsterWeaponCol>().bss(this.kmt.transform.position, 1);
		base.StartCoroutine(this.ddy(time, this.kmt));
	}

	// Token: 0x06001C4B RID: 7243 RVA: 0x000EA9D0 File Offset: 0x000E8BD0
	[NotObfuscatedCause("Because the method might be a animation method.")]
	public void PlayDirectionMagic(float time)
	{
		if (base.GetComponent<MonsterManager>().target == null)
		{
			return;
		}
		this.kmu = global::UnityEngine.Object.Instantiate<GameObject>(base.GetComponent<MonsterManager>().weapon_col.gameObject, FXController.ntt.FXTransform.transform);
		Debug.Log(a.mor());
		this.kmu.transform.position = base.GetComponent<MonsterManager>().weapon_col.transform.position;
		int num = ((base.GetComponent<MonsterManager>().target.transform.position.x > base.GetComponent<MonsterManager>().weapon_col.transform.position.x) ? 1 : (-1));
		foreach (object obj in this.kmu.transform)
		{
			((Transform)obj).localScale = new Vector3((float)num, 1f, 1f);
		}
		this.kmu.GetComponent<MonsterWeaponCol>().bss(this.kmu.transform.position, -num);
		base.StartCoroutine(this.ddx(time, this.kmu));
	}

	// Token: 0x06001C4C RID: 7244 RVA: 0x000EAB1C File Offset: 0x000E8D1C
	private void ddu(float a)
	{
		if (base.GetComponent<MonsterManager>().weapon_col == null || base.GetComponent<MonsterManager>() == null)
		{
			return;
		}
		GameObject gameObject = global::UnityEngine.Object.Instantiate<GameObject>(base.GetComponent<MonsterManager>().weapon_col.gameObject, MainController.kfg.GameScene.transform.Find(a.tj()));
		gameObject.transform.position = base.GetComponent<MonsterManager>().weapon_col.transform.position;
		gameObject.GetComponent<MonsterWeaponCol>().isBulletStart = true;
		gameObject.GetComponent<Rigidbody>().isKinematic = false;
		gameObject.GetComponent<BoxCollider>().enabled = true;
		gameObject.GetComponent<MonsterWeaponCol>().bsm(a);
		gameObject.GetComponent<MonsterWeaponCol>().bsr();
	}

	// Token: 0x06001C4D RID: 7245 RVA: 0x000EABD4 File Offset: 0x000E8DD4
	[NotObfuscatedCause("Because the method might be a animation method.")]
	public void PlayLaserMoveMagic(float time)
	{
		if (base.GetComponent<MonsterManager>().target == null)
		{
			return;
		}
		this.kmv = global::UnityEngine.Object.Instantiate<GameObject>(base.GetComponent<MonsterManager>().weapon_col.gameObject, FXController.ntt.FXTransform.transform);
		this.kmv.transform.position = base.GetComponent<MonsterManager>().weapon_col.transform.position;
		this.kmv.GetComponent<MonsterWeaponCol>().bss(this.kmv.transform.position, 1);
		base.StartCoroutine(this.ddy(time, this.kmv));
	}

	// Token: 0x06001C4E RID: 7246 RVA: 0x000EAC79 File Offset: 0x000E8E79
	private IEnumerator bx(float a, GameObject b)
	{
		yield return new WaitForSeconds(a);
		b.GetComponent<BoxCollider>().enabled = true;
		yield return new WaitForSeconds(1f);
		global::UnityEngine.Object.Destroy(b);
		yield break;
	}

	// Token: 0x06001C4F RID: 7247 RVA: 0x000EAC90 File Offset: 0x000E8E90
	public void cok(float branching_factor)
	{
		int num = 0;
		while ((float)num < this.bullet_num)
		{
			base.StartCoroutine(this.ddt(1427f + (float)num * 8239f * branching_factor, 165f * (float)num));
			num++;
		}
	}

	// Token: 0x06001C50 RID: 7248 RVA: 0x000EACD4 File Offset: 0x000E8ED4
	public void jvp()
	{
		this.kmq.drag = this.kmr;
		this.kmq.useGravity = true;
		this.kmq.angularDrag = this.kms;
		this.kmq.constraints = (RigidbodyConstraints)(-94);
	}

	// Token: 0x06001C51 RID: 7249 RVA: 0x000EAC79 File Offset: 0x000E8E79
	private IEnumerator ddy(float a, GameObject b)
	{
		yield return new WaitForSeconds(a);
		b.GetComponent<BoxCollider>().enabled = true;
		yield return new WaitForSeconds(1f);
		global::UnityEngine.Object.Destroy(b);
		yield break;
	}

	// Token: 0x06001C52 RID: 7250 RVA: 0x000EAD14 File Offset: 0x000E8F14
	public void cei()
	{
		if (base.GetComponent<MonsterManager>().target != null)
		{
			if (base.transform.position.x > base.GetComponent<MonsterManager>().target.transform.position.x)
			{
				this.ddn(-3584f, base.GetComponent<MonsterManager>().target.transform.position + new Vector3(7209f, 7926f, -3446f));
				return;
			}
			this.ddn(3888f, base.GetComponent<MonsterManager>().target.transform.position - new Vector3(-9180f, -9548f, 6189f));
		}
	}

	// Token: 0x06001C53 RID: 7251 RVA: 0x000EADD8 File Offset: 0x000E8FD8
	[NotObfuscatedCause("Because the method might be a animation method.")]
	public void RunToHero(float run_time)
	{
		MonsterManager component = base.GetComponent<MonsterManager>();
		if (component.target == null)
		{
			return;
		}
		if (component.monsterUnit.bpz(a.gp()) || component.monsterUnit.bpz(a.gu()))
		{
			this.StopMoving();
			return;
		}
		if (component.target.transform.position.x > base.transform.position.x)
		{
			this.ddr(run_time, 160f, component.target.transform.position + new Vector3(200f, 0f, 0f));
			return;
		}
		this.ddr(run_time, 160f, component.target.transform.position - new Vector3(200f, 0f, 0f));
	}

	// Token: 0x06001C54 RID: 7252 RVA: 0x000EAEB8 File Offset: 0x000E90B8
	public void oba(float a, float b, Vector3 c)
	{
		Debug.Log(a.mos() + (c - base.transform.position).normalized.ToString());
		this.kmq.velocity = (new Vector3(c.x, -9482f, -8580f) - new Vector3(base.transform.position.x, 6533f, 148f)).normalized * b;
		Debug.Log(a.mot() + this.kmq.velocity.ToString());
		this.kmq.drag = -4388f;
		this.kmq.angularDrag = -2612f;
		this.kmq.useGravity = false;
		this.kmq.constraints = (RigidbodyConstraints)80;
		base.Invoke(a.mou(), a);
	}

	// Token: 0x06001C55 RID: 7253 RVA: 0x000EAFBA File Offset: 0x000E91BA
	private IEnumerator ddv(float a, float b, float c)
	{
		yield return new WaitForSeconds(b);
		this.ddw(a, c);
		yield break;
	}

	// Token: 0x06001C56 RID: 7254 RVA: 0x000EAFE0 File Offset: 0x000E91E0
	[NotObfuscatedCause("Because the method might be a animation method.")]
	public void ShootBullet(float branching_factor)
	{
		int num = 0;
		while ((float)num < this.bullet_num)
		{
			base.StartCoroutine(this.ddt(1f + (float)num * 0.4f * branching_factor, 0.1f * (float)num));
			num++;
		}
	}

	// Token: 0x06001C57 RID: 7255 RVA: 0x000EAC79 File Offset: 0x000E8E79
	private IEnumerator lpp(float a, GameObject b)
	{
		yield return new WaitForSeconds(a);
		b.GetComponent<BoxCollider>().enabled = true;
		yield return new WaitForSeconds(1f);
		global::UnityEngine.Object.Destroy(b);
		yield break;
	}

	// Token: 0x06001C58 RID: 7256 RVA: 0x000EB024 File Offset: 0x000E9224
	[NotObfuscatedCause("Because the method might be a animation method.")]
	public void JumpToHero()
	{
		if (base.GetComponent<MonsterManager>().target != null)
		{
			if (base.transform.position.x > base.GetComponent<MonsterManager>().target.transform.position.x)
			{
				this.ddn(0.2f, base.GetComponent<MonsterManager>().target.transform.position + new Vector3(30f, 0f, 0f));
				return;
			}
			this.ddn(0.2f, base.GetComponent<MonsterManager>().target.transform.position - new Vector3(30f, 0f, 0f));
		}
	}

	// Token: 0x06001C59 RID: 7257 RVA: 0x000EA442 File Offset: 0x000E8642
	private IEnumerator dyi(float a, float b)
	{
		yield return new WaitForSeconds(b);
		this.ddu(a);
		yield break;
	}

	// Token: 0x06001C5A RID: 7258 RVA: 0x000EA45F File Offset: 0x000E865F
	public void dyo(Vector3 a)
	{
		base.transform.position = a;
		base.GetComponent<MonsterManager>().target = this.teleportObj;
		this.teleportObj = null;
	}

	// Token: 0x06001C5B RID: 7259 RVA: 0x000EA442 File Offset: 0x000E8642
	private IEnumerator esj(float a, float b)
	{
		yield return new WaitForSeconds(b);
		this.ddu(a);
		yield break;
	}

	// Token: 0x06001C5C RID: 7260 RVA: 0x000EB0E8 File Offset: 0x000E92E8
	public void lpd(float a)
	{
		if (base.GetComponent<MonsterManager>().target == null)
		{
			return;
		}
		GameObject target = base.GetComponent<MonsterManager>().target;
		Vector3 position = target.transform.position;
		Vector3 vector;
		if (this.ddq(target))
		{
			vector = position + new Vector3(-6608f, -386f, 7461f);
		}
		else
		{
			vector = position + new Vector3(3866f, 4574f, 1878f);
		}
		this.ddn(a, vector);
	}

	// Token: 0x06001C5D RID: 7261 RVA: 0x000EB16C File Offset: 0x000E936C
	public void gqh()
	{
		if (this.teleportObj == null)
		{
			return;
		}
		Vector3 position = this.teleportObj.transform.position;
		Vector3 vector;
		if (this.ddq(this.teleportObj))
		{
			vector = position + new Vector3(3468f, 8909f, -7465f);
		}
		else
		{
			vector = position + new Vector3(-9445f, -5711f, 6565f);
		}
		this.ddp(vector);
	}

	// Token: 0x06001C5E RID: 7262 RVA: 0x000049F8 File Offset: 0x00002BF8
	public void cun()
	{
	}

	// Token: 0x06001C5F RID: 7263 RVA: 0x000EB1E8 File Offset: 0x000E93E8
	public void bft()
	{
		if (this.teleportObj == null)
		{
			return;
		}
		Vector3 position = this.teleportObj.transform.position;
		Vector3 vector;
		if (this.ddq(this.teleportObj))
		{
			vector = position + new Vector3(2144f, 8352f, -9576f);
		}
		else
		{
			vector = position + new Vector3(-8590f, 972f, 9387f);
		}
		this.ddp(vector);
	}

	// Token: 0x06001C60 RID: 7264 RVA: 0x000049F8 File Offset: 0x00002BF8
	public void dds()
	{
	}

	// Token: 0x06001C61 RID: 7265 RVA: 0x000EB264 File Offset: 0x000E9464
	public void cpb(float time)
	{
		if (base.GetComponent<MonsterManager>().target == null)
		{
			return;
		}
		this.kmu = global::UnityEngine.Object.Instantiate<GameObject>(base.GetComponent<MonsterManager>().weapon_col.gameObject, FXController.ntt.FXTransform.transform);
		Debug.Log(a.mov());
		this.kmu.transform.position = base.GetComponent<MonsterManager>().weapon_col.transform.position;
		int num = ((base.GetComponent<MonsterManager>().target.transform.position.x > base.GetComponent<MonsterManager>().weapon_col.transform.position.x) ? 1 : (-1));
		foreach (object obj in this.kmu.transform)
		{
			((Transform)obj).localScale = new Vector3((float)num, -8051f, -5017f);
		}
		this.kmu.GetComponent<MonsterWeaponCol>().bss(this.kmu.transform.position, -num);
		base.StartCoroutine(this.ddx(time, this.kmu));
	}

	// Token: 0x06001C62 RID: 7266 RVA: 0x000EB3B0 File Offset: 0x000E95B0
	[NotObfuscatedCause("Because the method might be a animation method.")]
	public void ShootExtraBullet(float branching_factor)
	{
		int num = 0;
		while ((float)num < this.bullet_num)
		{
			base.StartCoroutine(this.ddv(1f + (float)num * 0.4f * branching_factor, 0.1f * (float)num, 0.1f));
			num++;
		}
	}

	// Token: 0x06001C63 RID: 7267 RVA: 0x000EB3FC File Offset: 0x000E95FC
	public void eis(float a, float b, Vector3 c)
	{
		Debug.Log(a.mow() + (c - base.transform.position).normalized.ToString());
		this.kmq.velocity = (new Vector3(c.x, -7199f, -1418f) - new Vector3(base.transform.position.x, 4897f, 4124f)).normalized * b;
		Debug.Log(a.mox() + this.kmq.velocity.ToString());
		this.kmq.drag = 3135f;
		this.kmq.angularDrag = -4011f;
		this.kmq.useGravity = false;
		this.kmq.constraints = RigidbodyConstraints.FreezeRotationZ;
		base.Invoke(a.moy(), a);
	}

	// Token: 0x06001C64 RID: 7268 RVA: 0x000EB500 File Offset: 0x000E9700
	private void ddw(float a, float b)
	{
		if (base.GetComponent<MonsterManager>().extra_weapon_col == null || base.GetComponent<MonsterManager>() == null)
		{
			return;
		}
		GameObject gameObject = global::UnityEngine.Object.Instantiate<GameObject>(base.GetComponent<MonsterManager>().extra_weapon_col.gameObject, MainController.kfg.GameScene.transform.Find(a.tj()));
		gameObject.transform.position = base.GetComponent<MonsterManager>().extra_weapon_col.transform.position;
		gameObject.GetComponent<MonsterWeaponCol>().isBulletStart = true;
		gameObject.GetComponent<Rigidbody>().isKinematic = false;
		gameObject.GetComponent<BoxCollider>().enabled = true;
		gameObject.GetComponent<MonsterWeaponCol>().bsn(a, b);
		gameObject.GetComponent<MonsterWeaponCol>().bsr();
	}

	// Token: 0x06001C65 RID: 7269 RVA: 0x000EB5B8 File Offset: 0x000E97B8
	public void gzz(float a, Vector3 b)
	{
		base.transform.DOMove(new Vector3(b.x, base.transform.position.y, base.transform.position.z), a, false).SetEase(Ease.InOutSine);
	}

	// Token: 0x06001C66 RID: 7270 RVA: 0x000EB604 File Offset: 0x000E9804
	public void ddz(float time)
	{
		if (base.GetComponent<MonsterManager>().target == null)
		{
			return;
		}
		this.kmu = global::UnityEngine.Object.Instantiate<GameObject>(base.GetComponent<MonsterManager>().weapon_col.gameObject, FXController.ntt.FXTransform.transform);
		Debug.Log(a.moz());
		this.kmu.transform.position = base.GetComponent<MonsterManager>().weapon_col.transform.position;
		int num = ((base.GetComponent<MonsterManager>().target.transform.position.x > base.GetComponent<MonsterManager>().weapon_col.transform.position.x) ? 1 : (-1));
		foreach (object obj in this.kmu.transform)
		{
			((Transform)obj).localScale = new Vector3((float)num, -481f, -6524f);
		}
		this.kmu.GetComponent<MonsterWeaponCol>().bss(this.kmu.transform.position, -num);
		base.StartCoroutine(this.ddx(time, this.kmu));
	}

	// Token: 0x06001C67 RID: 7271 RVA: 0x000EB750 File Offset: 0x000E9950
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Awake()
	{
		this.kmq = base.GetComponent<Rigidbody>();
		this.kmr = this.kmq.drag;
		this.kms = this.kmq.angularDrag;
	}

	// Token: 0x06001C68 RID: 7272 RVA: 0x000EB780 File Offset: 0x000E9980
	public void oud()
	{
		if (base.GetComponent<MonsterManager>().target != null)
		{
			if (base.transform.position.x > base.GetComponent<MonsterManager>().target.transform.position.x)
			{
				this.ddn(4163f, base.GetComponent<MonsterManager>().target.transform.position + new Vector3(-7806f, -3217f, 2583f));
				return;
			}
			this.ddn(-8975f, base.GetComponent<MonsterManager>().target.transform.position - new Vector3(-8709f, -4114f, -8892f));
		}
	}

	// Token: 0x06001C69 RID: 7273 RVA: 0x000EB844 File Offset: 0x000E9A44
	public void ddr(float a, float b, Vector3 c)
	{
		Debug.Log(a.mpa() + (c - base.transform.position).normalized.ToString());
		this.kmq.velocity = (new Vector3(c.x, 0f, 0f) - new Vector3(base.transform.position.x, 0f, 0f)).normalized * b;
		Debug.Log(a.mpb() + this.kmq.velocity.ToString());
		this.kmq.drag = 0f;
		this.kmq.angularDrag = 0f;
		this.kmq.useGravity = false;
		this.kmq.constraints = (RigidbodyConstraints)124;
		base.Invoke(a.eoy(), a);
	}

	// Token: 0x06001C6A RID: 7274 RVA: 0x000EB948 File Offset: 0x000E9B48
	public void ltq(float a, float b, Vector3 c)
	{
		Debug.Log(a.mpc() + (c - base.transform.position).normalized.ToString());
		this.kmq.velocity = (new Vector3(c.x, -6528f, 3473f) - new Vector3(base.transform.position.x, 9451f, 4707f)).normalized * b;
		Debug.Log(a.mpd() + this.kmq.velocity.ToString());
		this.kmq.drag = 4776f;
		this.kmq.angularDrag = -1662f;
		this.kmq.useGravity = false;
		this.kmq.constraints = (RigidbodyConstraints)31;
		base.Invoke(a.mpe(), a);
	}

	// Token: 0x06001C6B RID: 7275 RVA: 0x000EBA4C File Offset: 0x000E9C4C
	public void lyb(float run_time)
	{
		MonsterManager component = base.GetComponent<MonsterManager>();
		if (component.target == null)
		{
			return;
		}
		if (component.monsterUnit.bpz(a.mpf()) || component.monsterUnit.bpz(a.mpg()))
		{
			this.StopMoving();
			return;
		}
		if (component.target.transform.position.x > base.transform.position.x)
		{
			this.ddr(run_time, -3876f, component.target.transform.position + new Vector3(-3612f, -8993f, -8950f));
			return;
		}
		this.ddr(run_time, -6126f, component.target.transform.position - new Vector3(-6362f, -8850f, 9585f));
	}

	// Token: 0x06001C6C RID: 7276 RVA: 0x000EBB2C File Offset: 0x000E9D2C
	public void gzp()
	{
		if (this.teleportObj == null)
		{
			return;
		}
		Vector3 position = this.teleportObj.transform.position;
		Vector3 vector;
		if (this.ddq(this.teleportObj))
		{
			vector = position + new Vector3(-7377f, -3465f, -4666f);
		}
		else
		{
			vector = position + new Vector3(7168f, 9428f, 2310f);
		}
		this.ddp(vector);
	}

	// Token: 0x06001C6D RID: 7277 RVA: 0x000049F8 File Offset: 0x00002BF8
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Update()
	{
	}

	// Token: 0x06001C6E RID: 7278 RVA: 0x000EBBA8 File Offset: 0x000E9DA8
	public void mwr(float time)
	{
		if (base.GetComponent<MonsterManager>().target == null)
		{
			return;
		}
		this.kmv = global::UnityEngine.Object.Instantiate<GameObject>(base.GetComponent<MonsterManager>().weapon_col.gameObject, FXController.ntt.FXTransform.transform);
		this.kmv.transform.position = base.GetComponent<MonsterManager>().weapon_col.transform.position;
		this.kmv.GetComponent<MonsterWeaponCol>().bss(this.kmv.transform.position, 1);
		base.StartCoroutine(this.ddy(time, this.kmv));
	}

	// Token: 0x06001C6F RID: 7279 RVA: 0x000EBC50 File Offset: 0x000E9E50
	public void cxq()
	{
		if (this.teleportObj == null)
		{
			return;
		}
		Vector3 position = this.teleportObj.transform.position;
		Vector3 vector;
		if (this.ddq(this.teleportObj))
		{
			vector = position + new Vector3(-9739f, -1563f, 6786f);
		}
		else
		{
			vector = position + new Vector3(-2857f, -4636f, 7897f);
		}
		this.ddp(vector);
	}

	// Token: 0x06001C70 RID: 7280 RVA: 0x000EBCCC File Offset: 0x000E9ECC
	public void jdj(float branching_factor)
	{
		int num = 0;
		while ((float)num < this.bullet_num)
		{
			base.StartCoroutine(this.ddv(-6433f + (float)num * -479f * branching_factor, 1243f * (float)num, -2526f));
			num++;
		}
	}

	// Token: 0x06001C71 RID: 7281 RVA: 0x000EA442 File Offset: 0x000E8642
	private IEnumerator jta(float a, float b)
	{
		yield return new WaitForSeconds(b);
		this.ddu(a);
		yield break;
	}

	// Token: 0x06001C72 RID: 7282 RVA: 0x000EBD15 File Offset: 0x000E9F15
	public void flx()
	{
		this.kmq.drag = this.kmr;
		this.kmq.useGravity = true;
		this.kmq.angularDrag = this.kms;
		this.kmq.constraints = (RigidbodyConstraints)(-50);
	}

	// Token: 0x06001C73 RID: 7283 RVA: 0x000EBD54 File Offset: 0x000E9F54
	private void lso(float a)
	{
		if (base.GetComponent<MonsterManager>().weapon_col == null || base.GetComponent<MonsterManager>() == null)
		{
			return;
		}
		GameObject gameObject = global::UnityEngine.Object.Instantiate<GameObject>(base.GetComponent<MonsterManager>().weapon_col.gameObject, MainController.kfg.GameScene.transform.Find(a.mph()));
		gameObject.transform.position = base.GetComponent<MonsterManager>().weapon_col.transform.position;
		gameObject.GetComponent<MonsterWeaponCol>().isBulletStart = true;
		gameObject.GetComponent<Rigidbody>().isKinematic = false;
		gameObject.GetComponent<BoxCollider>().enabled = true;
		gameObject.GetComponent<MonsterWeaponCol>().bsm(a);
		gameObject.GetComponent<MonsterWeaponCol>().bsr();
	}

	// Token: 0x06001C74 RID: 7284 RVA: 0x000EAFBA File Offset: 0x000E91BA
	private IEnumerator idp(float a, float b, float c)
	{
		yield return new WaitForSeconds(b);
		this.ddw(a, c);
		yield break;
	}

	// Token: 0x06001C75 RID: 7285 RVA: 0x000EBE0B File Offset: 0x000EA00B
	[NotObfuscatedCause("Because the method might be a method called through reflection.")]
	public void StopMoving()
	{
		this.kmq.drag = this.kmr;
		this.kmq.useGravity = true;
		this.kmq.angularDrag = this.kms;
		this.kmq.constraints = (RigidbodyConstraints)120;
	}

	// Token: 0x06001C76 RID: 7286 RVA: 0x000EBE48 File Offset: 0x000EA048
	public void mvt()
	{
		if (base.GetComponent<MonsterManager>().target != null)
		{
			if (base.transform.position.x > base.GetComponent<MonsterManager>().target.transform.position.x)
			{
				this.ddn(8864f, base.GetComponent<MonsterManager>().target.transform.position + new Vector3(5537f, 2963f, 8803f));
				return;
			}
			this.ddn(6612f, base.GetComponent<MonsterManager>().target.transform.position - new Vector3(1930f, 1683f, -3855f));
		}
	}

	// Token: 0x06001C77 RID: 7287 RVA: 0x000EBF0C File Offset: 0x000EA10C
	public void nel(float branching_factor)
	{
		int num = 0;
		while ((float)num < this.bullet_num)
		{
			base.StartCoroutine(this.ddv(8609f + (float)num * -4242f * branching_factor, -4827f * (float)num, -5351f));
			num++;
		}
	}

	// Token: 0x06001C78 RID: 7288 RVA: 0x000EBF58 File Offset: 0x000EA158
	public void ctt(float a, Vector3 b)
	{
		base.transform.DOMove(new Vector3(b.x, base.transform.position.y, base.transform.position.z), a, false).SetEase(Ease.InOutSine);
	}

	// Token: 0x06001C79 RID: 7289 RVA: 0x000EBFA4 File Offset: 0x000EA1A4
	public void ic(float a, float b, Vector3 c)
	{
		Debug.Log(a.mpi() + (c - base.transform.position).normalized.ToString());
		this.kmq.velocity = (new Vector3(c.x, 4716f, -8770f) - new Vector3(base.transform.position.x, 234f, -9564f)).normalized * b;
		Debug.Log(a.mpj() + this.kmq.velocity.ToString());
		this.kmq.drag = -2765f;
		this.kmq.angularDrag = 8672f;
		this.kmq.useGravity = false;
		this.kmq.constraints = (RigidbodyConstraints)(-14);
		base.Invoke(a.mpk(), a);
	}

	// Token: 0x06001C7A RID: 7290 RVA: 0x000EC0A8 File Offset: 0x000EA2A8
	private bool ddq(GameObject a)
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
						return component2.flipX;
					}
					return !component2.flipX;
				}
			}
		}
		return base.transform.position.x < a.transform.position.x;
	}

	// Token: 0x06001C7B RID: 7291 RVA: 0x000EC16C File Offset: 0x000EA36C
	private void mdf(float a, float b)
	{
		if (base.GetComponent<MonsterManager>().extra_weapon_col == null || base.GetComponent<MonsterManager>() == null)
		{
			return;
		}
		GameObject gameObject = global::UnityEngine.Object.Instantiate<GameObject>(base.GetComponent<MonsterManager>().extra_weapon_col.gameObject, MainController.kfg.GameScene.transform.Find(a.mpl()));
		gameObject.transform.position = base.GetComponent<MonsterManager>().extra_weapon_col.transform.position;
		gameObject.GetComponent<MonsterWeaponCol>().isBulletStart = true;
		gameObject.GetComponent<Rigidbody>().isKinematic = false;
		gameObject.GetComponent<BoxCollider>().enabled = true;
		gameObject.GetComponent<MonsterWeaponCol>().bsn(a, b);
		gameObject.GetComponent<MonsterWeaponCol>().bsr();
	}

	// Token: 0x06001C7C RID: 7292 RVA: 0x000EB750 File Offset: 0x000E9950
	private void nfj()
	{
		this.kmq = base.GetComponent<Rigidbody>();
		this.kmr = this.kmq.drag;
		this.kms = this.kmq.angularDrag;
	}

	// Token: 0x06001C7D RID: 7293 RVA: 0x000EC224 File Offset: 0x000EA424
	public void kth()
	{
		this.kmq.drag = this.kmr;
		this.kmq.useGravity = true;
		this.kmq.angularDrag = this.kms;
		this.kmq.constraints = (RigidbodyConstraints)75;
	}

	// Token: 0x06001C7E RID: 7294 RVA: 0x000EA45F File Offset: 0x000E865F
	public void csc(Vector3 a)
	{
		base.transform.position = a;
		base.GetComponent<MonsterManager>().target = this.teleportObj;
		this.teleportObj = null;
	}

	// Token: 0x06001C7F RID: 7295 RVA: 0x000049F8 File Offset: 0x00002BF8
	public void bvy()
	{
	}

	// Token: 0x06001C80 RID: 7296 RVA: 0x000EC264 File Offset: 0x000EA464
	public void bed(float time)
	{
		if (base.GetComponent<MonsterManager>().target == null)
		{
			return;
		}
		this.kmu = global::UnityEngine.Object.Instantiate<GameObject>(base.GetComponent<MonsterManager>().weapon_col.gameObject, FXController.ntt.FXTransform.transform);
		Debug.Log(a.mpm());
		this.kmu.transform.position = base.GetComponent<MonsterManager>().weapon_col.transform.position;
		int num = ((base.GetComponent<MonsterManager>().target.transform.position.x > base.GetComponent<MonsterManager>().weapon_col.transform.position.x) ? 1 : (-1));
		foreach (object obj in this.kmu.transform)
		{
			((Transform)obj).localScale = new Vector3((float)num, -4134f, 663f);
		}
		this.kmu.GetComponent<MonsterWeaponCol>().bss(this.kmu.transform.position, -num);
		base.StartCoroutine(this.ddx(time, this.kmu));
	}

	// Token: 0x06001C81 RID: 7297 RVA: 0x000EC3B0 File Offset: 0x000EA5B0
	public void ns(float a)
	{
		if (base.GetComponent<MonsterManager>().target == null)
		{
			return;
		}
		GameObject target = base.GetComponent<MonsterManager>().target;
		Vector3 position = target.transform.position;
		Vector3 vector;
		if (this.ddq(target))
		{
			vector = position + new Vector3(-3243f, 6045f, 3903f);
		}
		else
		{
			vector = position + new Vector3(3756f, -5f, -4559f);
		}
		this.ddn(a, vector);
	}

	// Token: 0x06001C82 RID: 7298 RVA: 0x000EA45F File Offset: 0x000E865F
	public void its(Vector3 a)
	{
		base.transform.position = a;
		base.GetComponent<MonsterManager>().target = this.teleportObj;
		this.teleportObj = null;
	}

	// Token: 0x06001C83 RID: 7299 RVA: 0x000EC434 File Offset: 0x000EA634
	public void lue(float branching_factor)
	{
		int num = 0;
		while ((float)num < this.bullet_num)
		{
			base.StartCoroutine(this.ddt(-7826f + (float)num * 5211f * branching_factor, 5062f * (float)num));
			num++;
		}
	}

	// Token: 0x06001C84 RID: 7300 RVA: 0x000EC478 File Offset: 0x000EA678
	public void irz(float a, Vector3 b)
	{
		base.transform.DOMove(new Vector3(b.x, base.transform.position.y, base.transform.position.z), a, false).SetEase(Ease.InOutSine);
	}

	// Token: 0x06001C85 RID: 7301 RVA: 0x000049F8 File Offset: 0x00002BF8
	private void lxf()
	{
	}

	// Token: 0x0400084A RID: 2122
	private Rigidbody kmq;

	// Token: 0x0400084B RID: 2123
	private float kmr;

	// Token: 0x0400084C RID: 2124
	private float kms;

	// Token: 0x0400084D RID: 2125
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject teleportObj;

	// Token: 0x0400084E RID: 2126
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float bullet_num = 1f;

	// Token: 0x0400084F RID: 2127
	private GameObject kmt;

	// Token: 0x04000850 RID: 2128
	private GameObject kmu;

	// Token: 0x04000851 RID: 2129
	private GameObject kmv;
}
