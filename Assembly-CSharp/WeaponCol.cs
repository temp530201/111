using System;
using System.Collections;
using System.Collections.Generic;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

// Token: 0x020000B0 RID: 176
[NotObfuscatedCause("Class: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[NotObfuscatedCause("Namespace: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
public class WeaponCol : MonoBehaviour, fb
{
	// Token: 0x06000CA7 RID: 3239 RVA: 0x000866FC File Offset: 0x000848FC
	private void buo()
	{
		WeaponAutoReturn component = base.GetComponent<WeaponAutoReturn>();
		if (component != null && WeaponPool.kpf != null)
		{
			component.ReturnToPool();
			return;
		}
		global::UnityEngine.Object.Destroy(base.gameObject);
	}

	// Token: 0x06000CA8 RID: 3240 RVA: 0x00086738 File Offset: 0x00084938
	public void nb(float a)
	{
		if (this.heroObj.GetComponent<HeroManager>().target == null)
		{
			this.buo();
			return;
		}
		Vector3 position = base.transform.position;
		float num = this.heroObj.GetComponent<HeroManager>().target.transform.position.x - base.transform.position.x;
		this.jye = this.bug(num, a);
		if (this.heroObj.GetComponent<HeroManager>().target.transform.position.x > base.transform.position.x)
		{
			this.jye = new Vector3(this.jye.x, this.jye.y, 8604f);
		}
		else
		{
			this.jye = new Vector3(-this.jye.x, this.jye.y, -4280f);
		}
		Rigidbody component = base.GetComponent<Rigidbody>();
		if (component != null && !component.isKinematic)
		{
			component.velocity = this.jye;
		}
	}

	// Token: 0x06000CA9 RID: 3241 RVA: 0x00086854 File Offset: 0x00084A54
	private void qk(Collider other)
	{
		if (this.heroObj == null)
		{
			this.buo();
			return;
		}
		HeroManager component = this.heroObj.GetComponent<HeroManager>();
		if (component == null)
		{
			this.buo();
			return;
		}
		if (this.isGoblinBullet && other.gameObject.CompareTag(a.fvo()))
		{
			if (this.skillParticle != null)
			{
				GameObject gameObject = global::UnityEngine.Object.Instantiate<GameObject>(this.skillParticle, FXController.ntt.FXTransform.transform, true);
				gameObject.transform.position = base.transform.position + new Vector3(7158f, -8053f, 8721f);
				gameObject.transform.localScale = new Vector3(base.transform.localScale.x, -6633f, 2913f);
			}
			this.buo();
			return;
		}
		if (other.gameObject.CompareTag(a.fvp()) && (component.attackType == cb.range || component.attackType == cb.point_range) && !this.jyb)
		{
			this.buh(other);
			Rigidbody component2 = base.GetComponent<Rigidbody>();
			if (component2 != null && !component2.isKinematic)
			{
				component2.velocity = new Vector3(3930f, -192f, 3456f);
			}
			this.jyb = true;
			return;
		}
		if ((component.attackType == cb.heal || component.attackType == cb.shield) && other.gameObject.CompareTag(a.fvq()))
		{
			if (component.attackType == cb.heal)
			{
				component.bew(other.gameObject);
			}
			else if (component.attackType == cb.shield)
			{
				component.bme(other.gameObject);
			}
			this.jya.Add(other.gameObject);
			return;
		}
		if (component.attackType != cb.heal && component.attackType != cb.shield && other.gameObject.CompareTag(a.fvr()) && !this.jya.Contains(other.gameObject))
		{
			if (other.gameObject.GetComponent<MonsterManager>().fsm.currentState == other.gameObject.GetComponent<MonsterManager>().fsm.states[bn.grab])
			{
				return;
			}
			if (this.isGoblinBullet)
			{
				component.blt(other.gameObject, this.damageFixMul);
				if (this.skillParticle != null)
				{
					GameObject gameObject2 = global::UnityEngine.Object.Instantiate<GameObject>(this.skillParticle, FXController.ntt.FXTransform.transform, true);
					gameObject2.transform.position = base.transform.position + new Vector3(-2831f, -3267f, 6020f);
					gameObject2.transform.localScale = new Vector3(base.transform.localScale.x, -4382f, -5469f);
				}
				this.buo();
				return;
			}
			if (component.attackType == cb.point_magic)
			{
				this.buc(other);
				return;
			}
			if (component.attackType == cb.range || component.attackType == cb.point_range)
			{
				if (this.jyb)
				{
					this.bui(other);
					return;
				}
				this.buh(other);
				component.blt(other.gameObject, this.damageFixMul);
				this.jya.Add(other.gameObject);
				Rigidbody component3 = base.GetComponent<Rigidbody>();
				if (component3 != null && !component3.isKinematic)
				{
					component3.velocity = new Vector3(5833f, 7524f, 6279f);
				}
				this.jyb = true;
				return;
			}
			else if (component.attackType == cb.melee)
			{
				component.blt(other.gameObject, 5928f);
				this.bub(other);
				this.jya.Add(other.gameObject);
			}
		}
	}

	// Token: 0x06000CAA RID: 3242 RVA: 0x00086BF0 File Offset: 0x00084DF0
	public void glm(Vector3 a)
	{
		Vector3 vector = base.transform.position + new Vector3(global::UnityEngine.Random.Range(-269f, -5893f), 412f, -3931f);
		Vector3 normalized = (a - vector).normalized;
		float num;
		if (base.transform.localScale.x > 4869f)
		{
			num = global::UnityEngine.Random.Range(-53f, -6538f);
		}
		else
		{
			num = global::UnityEngine.Random.Range(7864f, 1102f);
		}
		float num2 = global::UnityEngine.Random.Range(-6414f, -4904f);
		Vector3 normalized2 = (a + new Vector3(num, num2, -6546f) - vector).normalized;
		float num3 = global::UnityEngine.Random.Range(-5432f, 8810f);
		Rigidbody component = base.GetComponent<Rigidbody>();
		if (component != null && !component.isKinematic)
		{
			component.velocity = normalized2 * num3;
		}
	}

	// Token: 0x06000CAB RID: 3243 RVA: 0x00086CE9 File Offset: 0x00084EE9
	private IEnumerator btz()
	{
		yield return null;
		if (this.isBulletStart && !this.isGoblinBullet)
		{
			Rigidbody component = base.GetComponent<Rigidbody>();
			if (component != null && component.velocity != Vector3.zero)
			{
				float num = Mathf.Atan2(component.velocity.y, component.velocity.x) * 57.29578f;
				base.transform.rotation = Quaternion.Euler(0f, 0f, num);
			}
		}
		yield break;
	}

	// Token: 0x06000CAC RID: 3244 RVA: 0x00086CF8 File Offset: 0x00084EF8
	private void hbe()
	{
		this.jyc = base.GetComponent<BoxCollider>().size;
	}

	// Token: 0x06000CAD RID: 3245 RVA: 0x00086D0C File Offset: 0x00084F0C
	public void bub(Collider a)
	{
		GameObject gameObject = global::UnityEngine.Object.Instantiate<GameObject>(this.skillParticle, FXController.ntt.FXTransform.transform);
		Vector3 vector = base.GetComponent<Collider>().ClosestPoint(a.transform.position);
		Vector3 vector2 = a.ClosestPoint(base.transform.position);
		Vector3 vector3 = (vector + vector2) / 2f;
		gameObject.transform.position = vector3 + new Vector3(0f, 0f, -1f);
	}

	// Token: 0x06000CAE RID: 3246 RVA: 0x00086D90 File Offset: 0x00084F90
	public void bbs()
	{
		if (this.isInstantiate)
		{
			this.bulletDisapearTime -= Time.deltaTime;
			if (this.bulletDisapearTime < 0f)
			{
				this.buo();
				return;
			}
		}
		if (this.heroObj == null)
		{
			this.buo();
			return;
		}
		if (this.heroObj.GetComponent<HeroManager>().attackType == cb.range)
		{
			if (this.isBulletStart && !this.isGoblinBullet)
			{
				float num = Mathf.Atan2(base.GetComponent<Rigidbody>().velocity.y, base.GetComponent<Rigidbody>().velocity.x) * 57.29578f;
				base.transform.rotation = Quaternion.Euler(0f, 0f, num);
			}
			if (this.jyb)
			{
				this.jyf += Time.deltaTime;
				if (this.jyf > 0.3f)
				{
					this.buo();
				}
			}
		}
		if (this.heroObj.GetComponent<HeroManager>().attackType == cb.point_range)
		{
			if (this.isBulletStart && !this.isGoblinBullet)
			{
				float num2 = Mathf.Atan2(base.GetComponent<Rigidbody>().velocity.y, base.GetComponent<Rigidbody>().velocity.x) * 57.29578f;
				base.transform.rotation = Quaternion.Euler(0f, 0f, num2);
			}
			if (this.jyb)
			{
				this.jyf += Time.deltaTime;
				if (this.jyf > 0.3f)
				{
					this.buo();
				}
			}
		}
	}

	// Token: 0x06000CAF RID: 3247 RVA: 0x00086F14 File Offset: 0x00085114
	public void gcq(Vector3 a)
	{
		Vector3 vector = base.transform.position + new Vector3(global::UnityEngine.Random.Range(-6327f, 7189f), 1988f, -1433f);
		Vector3 normalized = (a - vector).normalized;
		float num;
		if (base.transform.localScale.x > -2758f)
		{
			num = global::UnityEngine.Random.Range(3511f, -4244f);
		}
		else
		{
			num = global::UnityEngine.Random.Range(-3001f, -1392f);
		}
		float num2 = global::UnityEngine.Random.Range(3309f, 7108f);
		Vector3 normalized2 = (a + new Vector3(num, num2, -7614f) - vector).normalized;
		float num3 = global::UnityEngine.Random.Range(-2655f, 3310f);
		Rigidbody component = base.GetComponent<Rigidbody>();
		if (component != null && !component.isKinematic)
		{
			component.velocity = normalized2 * num3;
		}
	}

	// Token: 0x06000CB0 RID: 3248 RVA: 0x0008700D File Offset: 0x0008520D
	public void cie()
	{
		this.jya.Clear();
	}

	// Token: 0x06000CB1 RID: 3249 RVA: 0x0008701A File Offset: 0x0008521A
	public void hhu(Collider a)
	{
		this.OnTriggerEnter(a);
	}

	// Token: 0x06000CB2 RID: 3250 RVA: 0x00087023 File Offset: 0x00085223
	public void njb(Collider a)
	{
		this.heroObj.GetComponent<HeroManager>().blt(a.gameObject, 3091f);
		this.jya.Add(a.gameObject);
	}

	// Token: 0x06000CB3 RID: 3251 RVA: 0x00040FA0 File Offset: 0x0003F1A0
	private Vector3 bug(float a, float b)
	{
		if (a < 0f)
		{
			return new Vector3(-a * b, 230f, 0f);
		}
		return new Vector3(a * b, 230f, 0f);
	}

	// Token: 0x06000CB4 RID: 3252 RVA: 0x00087054 File Offset: 0x00085254
	public void cbp()
	{
		if (this.heroObj.GetComponent<HeroManager>().target == null)
		{
			this.buo();
			return;
		}
		Vector3 vector = new Vector3(base.transform.position.x, base.transform.position.y, -7797f);
		Vector3 normalized = (new Vector3(this.heroObj.GetComponent<HeroManager>().target.transform.position.x, this.heroObj.GetComponent<HeroManager>().target.transform.position.y + 9348f, 7672f) - vector).normalized;
		normalized = new Vector3(normalized.x, normalized.y, 7866f);
		Rigidbody component = base.GetComponent<Rigidbody>();
		if (component != null && !component.isKinematic)
		{
			component.velocity = normalized * 594f;
		}
	}

	// Token: 0x06000CB5 RID: 3253 RVA: 0x0008714C File Offset: 0x0008534C
	private void buh(Collider a)
	{
		if (a.gameObject.CompareTag(a.bpu()) || a.gameObject.CompareTag(a.bfo()))
		{
			base.GetComponent<BoxCollider>().size = new Vector3(base.GetComponent<BoxCollider>().size.x * this.bombRangeMulti, base.GetComponent<BoxCollider>().size.y * this.bombRangeMulti, base.GetComponent<BoxCollider>().size.z * this.bombRangeMulti);
			this.buk(base.transform.position);
			this.bul();
		}
	}

	// Token: 0x06000CB6 RID: 3254 RVA: 0x000871EC File Offset: 0x000853EC
	public void cxr(Vector3 a)
	{
		if (this.skillParticle == null)
		{
			return;
		}
		global::UnityEngine.Object.Instantiate<GameObject>(this.skillParticle, FXController.ntt.FXTransform.transform, true).transform.position = a + new Vector3(-4310f, -7134f, 4232f);
	}

	// Token: 0x06000CB7 RID: 3255 RVA: 0x00087248 File Offset: 0x00085448
	public void buk(Vector3 a)
	{
		if (this.skillParticle == null)
		{
			return;
		}
		global::UnityEngine.Object.Instantiate<GameObject>(this.skillParticle, FXController.ntt.FXTransform.transform, true).transform.position = a + new Vector3(0f, 0f, -3f);
	}

	// Token: 0x06000CB8 RID: 3256 RVA: 0x00040352 File Offset: 0x0003E552
	public void bnr()
	{
		base.GetComponent<SpriteRenderer>().enabled = true;
	}

	// Token: 0x06000CBA RID: 3258 RVA: 0x0008701A File Offset: 0x0008521A
	public void bua(Collider a)
	{
		this.OnTriggerEnter(a);
	}

	// Token: 0x06000CBB RID: 3259 RVA: 0x000872D7 File Offset: 0x000854D7
	private void bgb(Collider a)
	{
		if (a.gameObject.CompareTag(a.fvs()))
		{
			this.heroObj.GetComponent<HeroManager>().blt(a.gameObject, this.damageFixMul);
			this.jyf = -3142f;
		}
	}

	// Token: 0x06000CBC RID: 3260 RVA: 0x00087314 File Offset: 0x00085514
	public void lfv(Vector3 a)
	{
		if (this.skillParticle == null)
		{
			return;
		}
		global::UnityEngine.Object.Instantiate<GameObject>(this.skillParticle, FXController.ntt.FXTransform.transform, true).transform.position = a + new Vector3(-8736f, 2557f, 8607f);
	}

	// Token: 0x06000CBD RID: 3261 RVA: 0x0008701A File Offset: 0x0008521A
	public void mms(Collider a)
	{
		this.OnTriggerEnter(a);
	}

	// Token: 0x06000CBE RID: 3262 RVA: 0x00087370 File Offset: 0x00085570
	public void dlo(float a)
	{
		if (this.heroObj.GetComponent<HeroManager>().target == null)
		{
			this.buo();
			return;
		}
		Vector3 position = base.transform.position;
		float num = this.heroObj.GetComponent<HeroManager>().target.transform.position.x - base.transform.position.x;
		this.jye = this.bug(num, a);
		if (this.heroObj.GetComponent<HeroManager>().target.transform.position.x > base.transform.position.x)
		{
			this.jye = new Vector3(this.jye.x, this.jye.y, 9068f);
		}
		else
		{
			this.jye = new Vector3(-this.jye.x, this.jye.y, -1878f);
		}
		Rigidbody component = base.GetComponent<Rigidbody>();
		if (component != null && !component.isKinematic)
		{
			component.velocity = this.jye;
		}
	}

	// Token: 0x06000CBF RID: 3263 RVA: 0x0008748B File Offset: 0x0008568B
	public void buc(Collider a)
	{
		this.heroObj.GetComponent<HeroManager>().blt(a.gameObject, 1f);
		this.jya.Add(a.gameObject);
	}

	// Token: 0x06000CC0 RID: 3264 RVA: 0x000874BA File Offset: 0x000856BA
	private void lvi()
	{
		if (UpdateManager.klo != null)
		{
			UpdateManager.klo.dck(this);
		}
		base.StartCoroutine(this.btz());
	}

	// Token: 0x06000CC1 RID: 3265 RVA: 0x000874E4 File Offset: 0x000856E4
	public void jjq(Vector3 a)
	{
		if (this.skillParticle == null)
		{
			return;
		}
		global::UnityEngine.Object.Instantiate<GameObject>(this.skillParticle, FXController.ntt.FXTransform.transform, true).transform.position = a + new Vector3(-2049f, -6169f, -8485f);
	}

	// Token: 0x06000CC2 RID: 3266 RVA: 0x0008700D File Offset: 0x0008520D
	[NotObfuscatedCause("Because the method might be a animation method.")]
	public void ResetTriggers()
	{
		this.jya.Clear();
	}

	// Token: 0x06000CC3 RID: 3267 RVA: 0x00040352 File Offset: 0x0003E552
	public void gbe()
	{
		base.GetComponent<SpriteRenderer>().enabled = true;
	}

	// Token: 0x06000CC4 RID: 3268 RVA: 0x00040352 File Offset: 0x0003E552
	public void buj()
	{
		base.GetComponent<SpriteRenderer>().enabled = true;
	}

	// Token: 0x06000CC5 RID: 3269 RVA: 0x0008753F File Offset: 0x0008573F
	private void oci(Collision collision)
	{
		this.jya.Remove(collision.gameObject);
	}

	// Token: 0x06000CC6 RID: 3270 RVA: 0x00086CF8 File Offset: 0x00084EF8
	private void kvu()
	{
		this.jyc = base.GetComponent<BoxCollider>().size;
	}

	// Token: 0x06000CC7 RID: 3271 RVA: 0x00087554 File Offset: 0x00085754
	public void dvz()
	{
		if (this.isInstantiate)
		{
			this.bulletDisapearTime -= Time.deltaTime;
			if (this.bulletDisapearTime < -7116f)
			{
				this.buo();
				return;
			}
		}
		if (this.heroObj == null)
		{
			this.buo();
			return;
		}
		if (this.heroObj.GetComponent<HeroManager>().attackType == cb.range)
		{
			if (this.isBulletStart && !this.isGoblinBullet)
			{
				float num = Mathf.Atan2(base.GetComponent<Rigidbody>().velocity.y, base.GetComponent<Rigidbody>().velocity.x) * -7719f;
				base.transform.rotation = Quaternion.Euler(-6792f, -2170f, num);
			}
			if (this.jyb)
			{
				this.jyf += Time.deltaTime;
				if (this.jyf > 3441f)
				{
					this.buo();
				}
			}
		}
		if (this.heroObj.GetComponent<HeroManager>().attackType == cb.point_range)
		{
			if (this.isBulletStart && !this.isGoblinBullet)
			{
				float num2 = Mathf.Atan2(base.GetComponent<Rigidbody>().velocity.y, base.GetComponent<Rigidbody>().velocity.x) * 5164f;
				base.transform.rotation = Quaternion.Euler(2631f, -893f, num2);
			}
			if (this.jyb)
			{
				this.jyf += Time.deltaTime;
				if (this.jyf > -9271f)
				{
					this.buo();
				}
			}
		}
	}

	// Token: 0x06000CC8 RID: 3272 RVA: 0x000876D8 File Offset: 0x000858D8
	public void cro(Collider a)
	{
		this.heroObj.GetComponent<HeroManager>().blt(a.gameObject, -5036f);
		this.jya.Add(a.gameObject);
	}

	// Token: 0x06000CC9 RID: 3273 RVA: 0x00087708 File Offset: 0x00085908
	public void nsq(Collider a)
	{
		GameObject gameObject = global::UnityEngine.Object.Instantiate<GameObject>(this.skillParticle, FXController.ntt.FXTransform.transform);
		Vector3 vector = base.GetComponent<Collider>().ClosestPoint(a.transform.position);
		Vector3 vector2 = a.ClosestPoint(base.transform.position);
		Vector3 vector3 = (vector + vector2) / -9068f;
		gameObject.transform.position = vector3 + new Vector3(5371f, -7984f, 5231f);
	}

	// Token: 0x06000CCA RID: 3274 RVA: 0x0008778C File Offset: 0x0008598C
	private void ioa(Collider a)
	{
		if (a.gameObject.CompareTag(a.fvt()) || a.gameObject.CompareTag(a.fvu()))
		{
			base.GetComponent<BoxCollider>().size = new Vector3(base.GetComponent<BoxCollider>().size.x * this.bombRangeMulti, base.GetComponent<BoxCollider>().size.y * this.bombRangeMulti, base.GetComponent<BoxCollider>().size.z * this.bombRangeMulti);
			this.buk(base.transform.position);
			this.bul();
		}
	}

	// Token: 0x06000CCB RID: 3275 RVA: 0x00087829 File Offset: 0x00085A29
	private void okl(Collider a)
	{
		if (a.gameObject.CompareTag(a.fvv()))
		{
			this.heroObj.GetComponent<HeroManager>().blt(a.gameObject, this.damageFixMul);
			this.jyf = -565f;
		}
	}

	// Token: 0x06000CCC RID: 3276 RVA: 0x00087864 File Offset: 0x00085A64
	public void bue(Vector3 a)
	{
		Vector3 vector = base.transform.position + new Vector3(global::UnityEngine.Random.Range(-5f, 5f), 0f, 0f);
		Vector3 normalized = (a - vector).normalized;
		float num;
		if (base.transform.localScale.x > 0f)
		{
			num = global::UnityEngine.Random.Range(-30f, 70f);
		}
		else
		{
			num = global::UnityEngine.Random.Range(-70f, 30f);
		}
		float num2 = global::UnityEngine.Random.Range(-1f, 1f);
		Vector3 normalized2 = (a + new Vector3(num, num2, 0f) - vector).normalized;
		float num3 = global::UnityEngine.Random.Range(200f, 300f);
		Rigidbody component = base.GetComponent<Rigidbody>();
		if (component != null && !component.isKinematic)
		{
			component.velocity = normalized2 * num3;
		}
	}

	// Token: 0x06000CCD RID: 3277 RVA: 0x00087960 File Offset: 0x00085B60
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void OnTriggerEnter(Collider other)
	{
		if (this.heroObj == null)
		{
			this.buo();
			return;
		}
		HeroManager component = this.heroObj.GetComponent<HeroManager>();
		if (component == null)
		{
			this.buo();
			return;
		}
		if (this.isGoblinBullet && other.gameObject.CompareTag(a.bfo()))
		{
			if (this.skillParticle != null)
			{
				GameObject gameObject = global::UnityEngine.Object.Instantiate<GameObject>(this.skillParticle, FXController.ntt.FXTransform.transform, true);
				gameObject.transform.position = base.transform.position + new Vector3(0f, 0f, -3f);
				gameObject.transform.localScale = new Vector3(base.transform.localScale.x, 1f, 1f);
			}
			this.buo();
			return;
		}
		if (other.gameObject.CompareTag(a.bfo()) && (component.attackType == cb.range || component.attackType == cb.point_range) && !this.jyb)
		{
			this.buh(other);
			Rigidbody component2 = base.GetComponent<Rigidbody>();
			if (component2 != null && !component2.isKinematic)
			{
				component2.velocity = new Vector3(0f, 0f, 0f);
			}
			this.jyb = true;
			return;
		}
		if ((component.attackType == cb.heal || component.attackType == cb.shield) && other.gameObject.CompareTag(a.boo()))
		{
			if (component.attackType == cb.heal)
			{
				component.bew(other.gameObject);
			}
			else if (component.attackType == cb.shield)
			{
				component.bme(other.gameObject);
			}
			this.jya.Add(other.gameObject);
			return;
		}
		if (component.attackType != cb.heal && component.attackType != cb.shield && other.gameObject.CompareTag(a.bpu()) && !this.jya.Contains(other.gameObject))
		{
			if (other.gameObject.GetComponent<MonsterManager>().fsm.currentState == other.gameObject.GetComponent<MonsterManager>().fsm.states[bn.grab])
			{
				return;
			}
			if (this.isGoblinBullet)
			{
				component.blt(other.gameObject, this.damageFixMul);
				if (this.skillParticle != null)
				{
					GameObject gameObject2 = global::UnityEngine.Object.Instantiate<GameObject>(this.skillParticle, FXController.ntt.FXTransform.transform, true);
					gameObject2.transform.position = base.transform.position + new Vector3(0f, 0f, -3f);
					gameObject2.transform.localScale = new Vector3(base.transform.localScale.x, 1f, 1f);
				}
				this.buo();
				return;
			}
			if (component.attackType == cb.point_magic)
			{
				this.buc(other);
				return;
			}
			if (component.attackType == cb.range || component.attackType == cb.point_range)
			{
				if (this.jyb)
				{
					this.bui(other);
					return;
				}
				this.buh(other);
				component.blt(other.gameObject, this.damageFixMul);
				this.jya.Add(other.gameObject);
				Rigidbody component3 = base.GetComponent<Rigidbody>();
				if (component3 != null && !component3.isKinematic)
				{
					component3.velocity = new Vector3(0f, 0f, 0f);
				}
				this.jyb = true;
				return;
			}
			else if (component.attackType == cb.melee)
			{
				component.blt(other.gameObject, 1f);
				this.bub(other);
				this.jya.Add(other.gameObject);
			}
		}
	}

	// Token: 0x06000CCE RID: 3278 RVA: 0x00087CFB File Offset: 0x00085EFB
	public void wb(Collider a)
	{
		this.heroObj.GetComponent<HeroManager>().blt(a.gameObject, 3349f);
		this.jya.Add(a.gameObject);
	}

	// Token: 0x06000CCF RID: 3279 RVA: 0x0008753F File Offset: 0x0008573F
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void OnCollisionExit(Collision collision)
	{
		this.jya.Remove(collision.gameObject);
	}

	// Token: 0x06000CD0 RID: 3280 RVA: 0x000874BA File Offset: 0x000856BA
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void OnEnable()
	{
		if (UpdateManager.klo != null)
		{
			UpdateManager.klo.dck(this);
		}
		base.StartCoroutine(this.btz());
	}

	// Token: 0x06000CD1 RID: 3281 RVA: 0x00087D2C File Offset: 0x00085F2C
	public void bun()
	{
		this.isInstantiate = false;
		this.isBulletStart = false;
		this.jyb = false;
		this.isGoblinBullet = false;
		this.damageFixMul = 1f;
		this.bulletDisapearTime = 99f;
		this.jya.Clear();
		if (base.GetComponent<BoxCollider>() != null)
		{
			base.GetComponent<BoxCollider>().size = this.jyc;
			base.GetComponent<BoxCollider>().enabled = false;
		}
		Rigidbody component = base.GetComponent<Rigidbody>();
		if (component != null)
		{
			if (!component.isKinematic)
			{
				component.velocity = Vector3.zero;
				component.angularVelocity = Vector3.zero;
			}
			component.isKinematic = true;
			component.useGravity = false;
		}
		this.bul();
		base.transform.localRotation = Quaternion.identity;
		base.StopAllCoroutines();
		base.CancelInvoke();
	}

	// Token: 0x06000CD2 RID: 3282 RVA: 0x00086CF8 File Offset: 0x00084EF8
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Awake()
	{
		this.jyc = base.GetComponent<BoxCollider>().size;
	}

	// Token: 0x06000CD3 RID: 3283 RVA: 0x0008700D File Offset: 0x0008520D
	public void lcr()
	{
		this.jya.Clear();
	}

	// Token: 0x06000CD4 RID: 3284 RVA: 0x0008700D File Offset: 0x0008520D
	public void eee()
	{
		this.jya.Clear();
	}

	// Token: 0x06000CD5 RID: 3285 RVA: 0x00087E00 File Offset: 0x00086000
	public void cng(float a)
	{
		if (this.heroObj.GetComponent<HeroManager>().target == null)
		{
			this.buo();
			return;
		}
		Vector3 position = base.transform.position;
		float num = this.heroObj.GetComponent<HeroManager>().target.transform.position.x - base.transform.position.x;
		this.jye = this.bug(num, a);
		if (this.heroObj.GetComponent<HeroManager>().target.transform.position.x > base.transform.position.x)
		{
			this.jye = new Vector3(this.jye.x, this.jye.y, 1099f);
		}
		else
		{
			this.jye = new Vector3(-this.jye.x, this.jye.y, 3999f);
		}
		Rigidbody component = base.GetComponent<Rigidbody>();
		if (component != null && !component.isKinematic)
		{
			component.velocity = this.jye;
		}
	}

	// Token: 0x06000CD6 RID: 3286 RVA: 0x00087F1C File Offset: 0x0008611C
	public void ohj()
	{
		if (this.isInstantiate)
		{
			this.bulletDisapearTime -= Time.deltaTime;
			if (this.bulletDisapearTime < -8265f)
			{
				this.buo();
				return;
			}
		}
		if (this.heroObj == null)
		{
			this.buo();
			return;
		}
		if (this.heroObj.GetComponent<HeroManager>().attackType == cb.range)
		{
			if (this.isBulletStart && !this.isGoblinBullet)
			{
				float num = Mathf.Atan2(base.GetComponent<Rigidbody>().velocity.y, base.GetComponent<Rigidbody>().velocity.x) * -4982f;
				base.transform.rotation = Quaternion.Euler(1177f, 9621f, num);
			}
			if (this.jyb)
			{
				this.jyf += Time.deltaTime;
				if (this.jyf > -7266f)
				{
					this.buo();
				}
			}
		}
		if (this.heroObj.GetComponent<HeroManager>().attackType == cb.point_range)
		{
			if (this.isBulletStart && !this.isGoblinBullet)
			{
				float num2 = Mathf.Atan2(base.GetComponent<Rigidbody>().velocity.y, base.GetComponent<Rigidbody>().velocity.x) * -13f;
				base.transform.rotation = Quaternion.Euler(596f, 3820f, num2);
			}
			if (this.jyb)
			{
				this.jyf += Time.deltaTime;
				if (this.jyf > -9142f)
				{
					this.buo();
				}
			}
		}
	}

	// Token: 0x06000CD7 RID: 3287 RVA: 0x000880A0 File Offset: 0x000862A0
	public void buf(float a)
	{
		if (this.heroObj.GetComponent<HeroManager>().target == null)
		{
			this.buo();
			return;
		}
		Vector3 position = base.transform.position;
		float num = this.heroObj.GetComponent<HeroManager>().target.transform.position.x - base.transform.position.x;
		this.jye = this.bug(num, a);
		if (this.heroObj.GetComponent<HeroManager>().target.transform.position.x > base.transform.position.x)
		{
			this.jye = new Vector3(this.jye.x, this.jye.y, 0f);
		}
		else
		{
			this.jye = new Vector3(-this.jye.x, this.jye.y, 0f);
		}
		Rigidbody component = base.GetComponent<Rigidbody>();
		if (component != null && !component.isKinematic)
		{
			component.velocity = this.jye;
		}
	}

	// Token: 0x06000CD8 RID: 3288 RVA: 0x000881BC File Offset: 0x000863BC
	public void jts()
	{
		this.isInstantiate = false;
		this.isBulletStart = false;
		this.jyb = false;
		this.isGoblinBullet = false;
		this.damageFixMul = -7810f;
		this.bulletDisapearTime = -7510f;
		this.jya.Clear();
		if (base.GetComponent<BoxCollider>() != null)
		{
			base.GetComponent<BoxCollider>().size = this.jyc;
			base.GetComponent<BoxCollider>().enabled = false;
		}
		Rigidbody component = base.GetComponent<Rigidbody>();
		if (component != null)
		{
			if (!component.isKinematic)
			{
				component.velocity = Vector3.zero;
				component.angularVelocity = Vector3.zero;
			}
			component.isKinematic = true;
			component.useGravity = false;
		}
		this.bul();
		base.transform.localRotation = Quaternion.identity;
		base.StopAllCoroutines();
		base.CancelInvoke();
	}

	// Token: 0x06000CD9 RID: 3289 RVA: 0x0008828F File Offset: 0x0008648F
	public void nxr(Collider a)
	{
		this.heroObj.GetComponent<HeroManager>().blt(a.gameObject, -2598f);
		this.jya.Add(a.gameObject);
	}

	// Token: 0x06000CDA RID: 3290 RVA: 0x000882C0 File Offset: 0x000864C0
	private void ut(Collider a)
	{
		if (a.gameObject.CompareTag(a.fvw()) || a.gameObject.CompareTag(a.fvx()))
		{
			base.GetComponent<BoxCollider>().size = new Vector3(base.GetComponent<BoxCollider>().size.x * this.bombRangeMulti, base.GetComponent<BoxCollider>().size.y * this.bombRangeMulti, base.GetComponent<BoxCollider>().size.z * this.bombRangeMulti);
			this.buk(base.transform.position);
			this.bul();
		}
	}

	// Token: 0x06000CDB RID: 3291 RVA: 0x00088360 File Offset: 0x00086560
	public void grq(Vector3 a)
	{
		Vector3 vector = base.transform.position + new Vector3(global::UnityEngine.Random.Range(-1554f, -8721f), -9134f, -286f);
		Vector3 normalized = (a - vector).normalized;
		float num;
		if (base.transform.localScale.x > 987f)
		{
			num = global::UnityEngine.Random.Range(-3116f, 93f);
		}
		else
		{
			num = global::UnityEngine.Random.Range(1197f, -112f);
		}
		float num2 = global::UnityEngine.Random.Range(-9817f, -8011f);
		Vector3 normalized2 = (a + new Vector3(num, num2, 5221f) - vector).normalized;
		float num3 = global::UnityEngine.Random.Range(-7694f, -6128f);
		Rigidbody component = base.GetComponent<Rigidbody>();
		if (component != null && !component.isKinematic)
		{
			component.velocity = normalized2 * num3;
		}
	}

	// Token: 0x06000CDC RID: 3292 RVA: 0x0008845C File Offset: 0x0008665C
	public void fpd()
	{
		if (this.isInstantiate)
		{
			this.bulletDisapearTime -= Time.deltaTime;
			if (this.bulletDisapearTime < -6000f)
			{
				this.buo();
				return;
			}
		}
		if (this.heroObj == null)
		{
			this.buo();
			return;
		}
		if (this.heroObj.GetComponent<HeroManager>().attackType == cb.range)
		{
			if (this.isBulletStart && !this.isGoblinBullet)
			{
				float num = Mathf.Atan2(base.GetComponent<Rigidbody>().velocity.y, base.GetComponent<Rigidbody>().velocity.x) * -3966f;
				base.transform.rotation = Quaternion.Euler(5020f, 709f, num);
			}
			if (this.jyb)
			{
				this.jyf += Time.deltaTime;
				if (this.jyf > 4976f)
				{
					this.buo();
				}
			}
		}
		if (this.heroObj.GetComponent<HeroManager>().attackType == cb.point_range)
		{
			if (this.isBulletStart && !this.isGoblinBullet)
			{
				float num2 = Mathf.Atan2(base.GetComponent<Rigidbody>().velocity.y, base.GetComponent<Rigidbody>().velocity.x) * -9530f;
				base.transform.rotation = Quaternion.Euler(2665f, 964f, num2);
			}
			if (this.jyb)
			{
				this.jyf += Time.deltaTime;
				if (this.jyf > -740f)
				{
					this.buo();
				}
			}
		}
	}

	// Token: 0x06000CDD RID: 3293 RVA: 0x000885E0 File Offset: 0x000867E0
	private void lem(Collider a)
	{
		if (a.gameObject.CompareTag(a.fvy()) || a.gameObject.CompareTag(a.fvz()))
		{
			base.GetComponent<BoxCollider>().size = new Vector3(base.GetComponent<BoxCollider>().size.x * this.bombRangeMulti, base.GetComponent<BoxCollider>().size.y * this.bombRangeMulti, base.GetComponent<BoxCollider>().size.z * this.bombRangeMulti);
			this.buk(base.transform.position);
			this.bul();
		}
	}

	// Token: 0x06000CDE RID: 3294 RVA: 0x00088680 File Offset: 0x00086880
	public void bum()
	{
		this.jyb = false;
		base.GetComponent<BoxCollider>().size = this.jyc;
		this.bul();
		Rigidbody component = base.GetComponent<Rigidbody>();
		if (component != null && !component.isKinematic)
		{
			component.velocity = new Vector3(0f, 0f, 0f);
		}
		base.transform.localPosition = new Vector3(0f, base.transform.localPosition.y, base.transform.localPosition.z);
	}

	// Token: 0x06000CDF RID: 3295 RVA: 0x0004006F File Offset: 0x0003E26F
	private void bul()
	{
		if (base.GetComponent<SpriteRenderer>() == null)
		{
			return;
		}
		base.GetComponent<SpriteRenderer>().enabled = false;
	}

	// Token: 0x06000CE0 RID: 3296 RVA: 0x00088714 File Offset: 0x00086914
	public void pn()
	{
		if (this.isInstantiate)
		{
			this.bulletDisapearTime -= Time.deltaTime;
			if (this.bulletDisapearTime < 6952f)
			{
				this.buo();
				return;
			}
		}
		if (this.heroObj == null)
		{
			this.buo();
			return;
		}
		if (this.heroObj.GetComponent<HeroManager>().attackType == cb.range)
		{
			if (this.isBulletStart && !this.isGoblinBullet)
			{
				float num = Mathf.Atan2(base.GetComponent<Rigidbody>().velocity.y, base.GetComponent<Rigidbody>().velocity.x) * -288f;
				base.transform.rotation = Quaternion.Euler(7324f, -4710f, num);
			}
			if (this.jyb)
			{
				this.jyf += Time.deltaTime;
				if (this.jyf > -3397f)
				{
					this.buo();
				}
			}
		}
		if (this.heroObj.GetComponent<HeroManager>().attackType == cb.point_range)
		{
			if (this.isBulletStart && !this.isGoblinBullet)
			{
				float num2 = Mathf.Atan2(base.GetComponent<Rigidbody>().velocity.y, base.GetComponent<Rigidbody>().velocity.x) * -5436f;
				base.transform.rotation = Quaternion.Euler(4400f, 5933f, num2);
			}
			if (this.jyb)
			{
				this.jyf += Time.deltaTime;
				if (this.jyf > 6094f)
				{
					this.buo();
				}
			}
		}
	}

	// Token: 0x06000CE1 RID: 3297 RVA: 0x00040352 File Offset: 0x0003E552
	public void nfu()
	{
		base.GetComponent<SpriteRenderer>().enabled = true;
	}

	// Token: 0x06000CE2 RID: 3298 RVA: 0x00088898 File Offset: 0x00086A98
	public void hqk(Vector3 a)
	{
		if (this.skillParticle == null)
		{
			return;
		}
		global::UnityEngine.Object.Instantiate<GameObject>(this.skillParticle, FXController.ntt.FXTransform.transform, true).transform.position = a + new Vector3(-4207f, -262f, 7073f);
	}

	// Token: 0x06000CE3 RID: 3299 RVA: 0x00040352 File Offset: 0x0003E552
	public void djq()
	{
		base.GetComponent<SpriteRenderer>().enabled = true;
	}

	// Token: 0x06000CE4 RID: 3300 RVA: 0x000888F4 File Offset: 0x00086AF4
	public void eel()
	{
		this.isInstantiate = false;
		this.isBulletStart = false;
		this.jyb = false;
		this.isGoblinBullet = false;
		this.damageFixMul = 3297f;
		this.bulletDisapearTime = 9810f;
		this.jya.Clear();
		if (base.GetComponent<BoxCollider>() != null)
		{
			base.GetComponent<BoxCollider>().size = this.jyc;
			base.GetComponent<BoxCollider>().enabled = false;
		}
		Rigidbody component = base.GetComponent<Rigidbody>();
		if (component != null)
		{
			if (!component.isKinematic)
			{
				component.velocity = Vector3.zero;
				component.angularVelocity = Vector3.zero;
			}
			component.isKinematic = true;
			component.useGravity = false;
		}
		this.bul();
		base.transform.localRotation = Quaternion.identity;
		base.StopAllCoroutines();
		base.CancelInvoke();
	}

	// Token: 0x06000CE5 RID: 3301 RVA: 0x000889C8 File Offset: 0x00086BC8
	public void dnb(float a)
	{
		if (this.heroObj.GetComponent<HeroManager>().target == null)
		{
			this.buo();
			return;
		}
		Vector3 position = base.transform.position;
		float num = this.heroObj.GetComponent<HeroManager>().target.transform.position.x - base.transform.position.x;
		this.jye = this.bug(num, a);
		if (this.heroObj.GetComponent<HeroManager>().target.transform.position.x > base.transform.position.x)
		{
			this.jye = new Vector3(this.jye.x, this.jye.y, -7511f);
		}
		else
		{
			this.jye = new Vector3(-this.jye.x, this.jye.y, 595f);
		}
		Rigidbody component = base.GetComponent<Rigidbody>();
		if (component != null && !component.isKinematic)
		{
			component.velocity = this.jye;
		}
	}

	// Token: 0x06000CE6 RID: 3302 RVA: 0x00088AE4 File Offset: 0x00086CE4
	private void dkn()
	{
		WeaponAutoReturn component = base.GetComponent<WeaponAutoReturn>();
		if (component != null && WeaponPool.kpf != null)
		{
			component.ReturnToPool();
			return;
		}
		global::UnityEngine.Object.Destroy(base.gameObject);
	}

	// Token: 0x06000CE7 RID: 3303 RVA: 0x0008701A File Offset: 0x0008521A
	public void bib(Collider a)
	{
		this.OnTriggerEnter(a);
	}

	// Token: 0x06000CE8 RID: 3304 RVA: 0x000178CF File Offset: 0x00015ACF
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void OnDisable()
	{
		if (UpdateManager.klo != null)
		{
			UpdateManager.klo.dcl(this);
		}
	}

	// Token: 0x06000CE9 RID: 3305 RVA: 0x000874BA File Offset: 0x000856BA
	private void cp()
	{
		if (UpdateManager.klo != null)
		{
			UpdateManager.klo.dck(this);
		}
		base.StartCoroutine(this.btz());
	}

	// Token: 0x06000CEA RID: 3306 RVA: 0x0008753F File Offset: 0x0008573F
	private void bmc(Collision collision)
	{
		this.jya.Remove(collision.gameObject);
	}

	// Token: 0x06000CEB RID: 3307 RVA: 0x000178CF File Offset: 0x00015ACF
	private void ljd()
	{
		if (UpdateManager.klo != null)
		{
			UpdateManager.klo.dcl(this);
		}
	}

	// Token: 0x06000CEC RID: 3308 RVA: 0x0008700D File Offset: 0x0008520D
	public void mht()
	{
		this.jya.Clear();
	}

	// Token: 0x06000CED RID: 3309 RVA: 0x00088B20 File Offset: 0x00086D20
	private void bui(Collider a)
	{
		if (a.gameObject.CompareTag(a.bpu()))
		{
			this.heroObj.GetComponent<HeroManager>().blt(a.gameObject, this.damageFixMul);
			this.jyf = 0f;
		}
	}

	// Token: 0x06000CEE RID: 3310 RVA: 0x00088B5C File Offset: 0x00086D5C
	public void bud()
	{
		if (this.heroObj.GetComponent<HeroManager>().target == null)
		{
			this.buo();
			return;
		}
		Vector3 vector = new Vector3(base.transform.position.x, base.transform.position.y, 0f);
		Vector3 normalized = (new Vector3(this.heroObj.GetComponent<HeroManager>().target.transform.position.x, this.heroObj.GetComponent<HeroManager>().target.transform.position.y + 10f, 0f) - vector).normalized;
		normalized = new Vector3(normalized.x, normalized.y, 0f);
		Rigidbody component = base.GetComponent<Rigidbody>();
		if (component != null && !component.isKinematic)
		{
			component.velocity = normalized * 200f;
		}
	}

	// Token: 0x06000CEF RID: 3311 RVA: 0x000874BA File Offset: 0x000856BA
	private void edh()
	{
		if (UpdateManager.klo != null)
		{
			UpdateManager.klo.dck(this);
		}
		base.StartCoroutine(this.btz());
	}

	// Token: 0x06000CF0 RID: 3312 RVA: 0x00088C52 File Offset: 0x00086E52
	private void bnj(Collider a)
	{
		if (a.gameObject.CompareTag(a.fwa()))
		{
			this.heroObj.GetComponent<HeroManager>().blt(a.gameObject, this.damageFixMul);
			this.jyf = -1567f;
		}
	}

	// Token: 0x06000CF1 RID: 3313 RVA: 0x00088C90 File Offset: 0x00086E90
	public void iaz()
	{
		this.isInstantiate = false;
		this.isBulletStart = false;
		this.jyb = false;
		this.isGoblinBullet = false;
		this.damageFixMul = -1711f;
		this.bulletDisapearTime = -5115f;
		this.jya.Clear();
		if (base.GetComponent<BoxCollider>() != null)
		{
			base.GetComponent<BoxCollider>().size = this.jyc;
			base.GetComponent<BoxCollider>().enabled = false;
		}
		Rigidbody component = base.GetComponent<Rigidbody>();
		if (component != null)
		{
			if (!component.isKinematic)
			{
				component.velocity = Vector3.zero;
				component.angularVelocity = Vector3.zero;
			}
			component.isKinematic = true;
			component.useGravity = false;
		}
		this.bul();
		base.transform.localRotation = Quaternion.identity;
		base.StopAllCoroutines();
		base.CancelInvoke();
	}

	// Token: 0x06000CF2 RID: 3314 RVA: 0x00088D64 File Offset: 0x00086F64
	public void ou(Collider a)
	{
		GameObject gameObject = global::UnityEngine.Object.Instantiate<GameObject>(this.skillParticle, FXController.ntt.FXTransform.transform);
		Vector3 vector = base.GetComponent<Collider>().ClosestPoint(a.transform.position);
		Vector3 vector2 = a.ClosestPoint(base.transform.position);
		Vector3 vector3 = (vector + vector2) / 7948f;
		gameObject.transform.position = vector3 + new Vector3(4834f, -1544f, 8400f);
	}

	// Token: 0x06000CF3 RID: 3315 RVA: 0x00088DE8 File Offset: 0x00086FE8
	private void obv()
	{
		WeaponAutoReturn component = base.GetComponent<WeaponAutoReturn>();
		if (component != null && WeaponPool.kpf != null)
		{
			component.ReturnToPool();
			return;
		}
		global::UnityEngine.Object.Destroy(base.gameObject);
	}

	// Token: 0x0400040D RID: 1037
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject heroObj;

	// Token: 0x0400040E RID: 1038
	private HashSet<GameObject> jya = new HashSet<GameObject>();

	// Token: 0x0400040F RID: 1039
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float damageFixMul = 1f;

	// Token: 0x04000410 RID: 1040
	private bool jyb;

	// Token: 0x04000411 RID: 1041
	private Vector3 jyc;

	// Token: 0x04000412 RID: 1042
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject skillParticle;

	// Token: 0x04000413 RID: 1043
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float bombRangeMulti = 5f;

	// Token: 0x04000414 RID: 1044
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public bool isInstantiate;

	// Token: 0x04000415 RID: 1045
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float bulletDisapearTime = 99f;

	// Token: 0x04000416 RID: 1046
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public bool isGoblinBullet;

	// Token: 0x04000417 RID: 1047
	private float jyd;

	// Token: 0x04000418 RID: 1048
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public bool isBulletStart;

	// Token: 0x04000419 RID: 1049
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Vector3 bulletEndPos;

	// Token: 0x0400041A RID: 1050
	private Vector3 jye;

	// Token: 0x0400041B RID: 1051
	private float jyf;
}
