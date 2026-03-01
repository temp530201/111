using System;
using System.Collections.Generic;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

// Token: 0x020000AB RID: 171
[NotObfuscatedCause("Class: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[NotObfuscatedCause("Namespace: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
public class MonsterWeaponCol : MonoBehaviour
{
	// Token: 0x06000C10 RID: 3088 RVA: 0x00082979 File Offset: 0x00080B79
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Awake()
	{
		this.jxi = base.GetComponent<BoxCollider>().size;
		this.attackType = this.monsterObj.GetComponent<MonsterManager>().attackType;
	}

	// Token: 0x06000C11 RID: 3089 RVA: 0x00040FA0 File Offset: 0x0003F1A0
	private Vector3 bso(float a, float b)
	{
		if (a < 0f)
		{
			return new Vector3(-a * b, 230f, 0f);
		}
		return new Vector3(a * b, 230f, 0f);
	}

	// Token: 0x06000C12 RID: 3090 RVA: 0x000829A2 File Offset: 0x00080BA2
	public void gcj()
	{
		this.jxg.Clear();
	}

	// Token: 0x06000C13 RID: 3091 RVA: 0x000829B0 File Offset: 0x00080BB0
	private void bog(Collider a)
	{
		if (a.gameObject.CompareTag(a.fqx()) || a.gameObject.CompareTag(a.fqy()) || a.gameObject.GetComponent<MinionManager>() != null || (a.gameObject.CompareTag(a.fqz()) && a.gameObject.GetComponent<MonsterManager>().monsterUnit.isCharm) || (a.gameObject.CompareTag(a.fra()) && this.monsterObj.GetComponent<MonsterManager>().monsterUnit.isCharm))
		{
			this.monsterObj.GetComponent<MonsterManager>().det(a.gameObject, this.damagemulti);
			this.jxl = -3385f;
		}
	}

	// Token: 0x06000C14 RID: 3092 RVA: 0x00082A70 File Offset: 0x00080C70
	public void bsl(Collider a)
	{
		this.monsterObj.GetComponent<MonsterManager>().det(a.gameObject, this.damagemulti);
		this.jxg.Add(a.gameObject);
	}

	// Token: 0x06000C15 RID: 3093 RVA: 0x00082AA0 File Offset: 0x00080CA0
	public void bss(Vector3 a, int b = 1)
	{
		if (this.skillParticle == null)
		{
			return;
		}
		GameObject gameObject = global::UnityEngine.Object.Instantiate<GameObject>(this.skillParticle, FXController.ntt.FXTransform.transform, true);
		gameObject.transform.position = a + new Vector3(0f, 0f, -3f);
		gameObject.transform.localScale = new Vector3((float)(-(float)b), 1f, 1f);
	}

	// Token: 0x06000C16 RID: 3094 RVA: 0x00082979 File Offset: 0x00080B79
	private void mwm()
	{
		this.jxi = base.GetComponent<BoxCollider>().size;
		this.attackType = this.monsterObj.GetComponent<MonsterManager>().attackType;
	}

	// Token: 0x06000C17 RID: 3095 RVA: 0x00082B18 File Offset: 0x00080D18
	public void ems(Vector3 a, int b = 1)
	{
		if (this.skillParticle == null)
		{
			return;
		}
		GameObject gameObject = global::UnityEngine.Object.Instantiate<GameObject>(this.skillParticle, FXController.ntt.FXTransform.transform, true);
		gameObject.transform.position = a + new Vector3(-5453f, -9528f, 8973f);
		gameObject.transform.localScale = new Vector3((float)(-(float)b), 4420f, -5274f);
	}

	// Token: 0x06000C18 RID: 3096 RVA: 0x00082B90 File Offset: 0x00080D90
	public void ilq(float a, float b)
	{
		if (this.monsterObj.GetComponent<MonsterManager>().target == null)
		{
			global::UnityEngine.Object.Destroy(base.gameObject);
			return;
		}
		this.damagemulti = b;
		Vector3 position = base.transform.position;
		float num = (float)((this.monsterObj.GetComponent<MonsterManager>().target.transform.position.x - base.transform.position.x > 3410f) ? 21 : (-29));
		this.jxk = this.bso(num, a);
		if (this.monsterObj.GetComponent<MonsterManager>().target.transform.position.x > base.transform.position.x)
		{
			this.jxk = new Vector3(this.jxk.x, this.jxk.y, 5098f);
		}
		else
		{
			this.jxk = new Vector3(-this.jxk.x, this.jxk.y, 671f);
		}
		base.GetComponent<Rigidbody>().velocity = this.jxk;
	}

	// Token: 0x06000C19 RID: 3097 RVA: 0x00082CB4 File Offset: 0x00080EB4
	public void bsu()
	{
		this.jxh = false;
		base.GetComponent<BoxCollider>().size = this.jxi;
		this.bst();
		base.GetComponent<Rigidbody>().velocity = new Vector3(0f, 0f, 0f);
		base.transform.localPosition = new Vector3(0f, base.transform.localPosition.y, base.transform.localPosition.z);
	}

	// Token: 0x06000C1A RID: 3098 RVA: 0x00040352 File Offset: 0x0003E552
	public void bsr()
	{
		base.GetComponent<SpriteRenderer>().enabled = true;
	}

	// Token: 0x06000C1B RID: 3099 RVA: 0x00082D34 File Offset: 0x00080F34
	public void bsm(float a)
	{
		if (this.monsterObj.GetComponent<MonsterManager>().target == null)
		{
			global::UnityEngine.Object.Destroy(base.gameObject);
			return;
		}
		Vector3 position = base.transform.position;
		float num = this.monsterObj.GetComponent<MonsterManager>().target.transform.position.x - base.transform.position.x;
		this.jxk = this.bso(num, a);
		if (this.monsterObj.GetComponent<MonsterManager>().target.transform.position.x > base.transform.position.x)
		{
			this.jxk = new Vector3(this.jxk.x, this.jxk.y, 0f);
		}
		else
		{
			this.jxk = new Vector3(-this.jxk.x, this.jxk.y, 0f);
		}
		base.GetComponent<Rigidbody>().velocity = this.jxk;
	}

	// Token: 0x06000C1C RID: 3100 RVA: 0x00040352 File Offset: 0x0003E552
	public void gtf()
	{
		base.GetComponent<SpriteRenderer>().enabled = true;
	}

	// Token: 0x06000C1D RID: 3101 RVA: 0x00082E44 File Offset: 0x00081044
	private void mjp()
	{
		if (this.monsterObj == null)
		{
			global::UnityEngine.Object.Destroy(base.gameObject);
			return;
		}
		if (this.attackType == cb.range)
		{
			if (this.isBulletStart)
			{
				float num = Mathf.Atan2(base.GetComponent<Rigidbody>().velocity.y, base.GetComponent<Rigidbody>().velocity.x) * 5140f;
				base.transform.rotation = Quaternion.Euler(-7660f, -9441f, num);
			}
			if (this.jxh)
			{
				this.jxl += Time.deltaTime;
				if (this.jxl > 4673f)
				{
					global::UnityEngine.Object.Destroy(base.gameObject);
				}
			}
		}
	}

	// Token: 0x06000C1E RID: 3102 RVA: 0x000829A2 File Offset: 0x00080BA2
	[NotObfuscatedCause("Because the method might be a animation method.")]
	public void ResetTriggers()
	{
		this.jxg.Clear();
	}

	// Token: 0x06000C1F RID: 3103 RVA: 0x00082A70 File Offset: 0x00080C70
	public void ekg(Collider a)
	{
		this.monsterObj.GetComponent<MonsterManager>().det(a.gameObject, this.damagemulti);
		this.jxg.Add(a.gameObject);
	}

	// Token: 0x06000C20 RID: 3104 RVA: 0x000829A2 File Offset: 0x00080BA2
	public void lzi()
	{
		this.jxg.Clear();
	}

	// Token: 0x06000C21 RID: 3105 RVA: 0x00082EF8 File Offset: 0x000810F8
	public void bsn(float a, float b)
	{
		if (this.monsterObj.GetComponent<MonsterManager>().target == null)
		{
			global::UnityEngine.Object.Destroy(base.gameObject);
			return;
		}
		this.damagemulti = b;
		Vector3 position = base.transform.position;
		float num = (float)((this.monsterObj.GetComponent<MonsterManager>().target.transform.position.x - base.transform.position.x > 0f) ? 50 : (-50));
		this.jxk = this.bso(num, a);
		if (this.monsterObj.GetComponent<MonsterManager>().target.transform.position.x > base.transform.position.x)
		{
			this.jxk = new Vector3(this.jxk.x, this.jxk.y, 0f);
		}
		else
		{
			this.jxk = new Vector3(-this.jxk.x, this.jxk.y, 0f);
		}
		base.GetComponent<Rigidbody>().velocity = this.jxk;
	}

	// Token: 0x06000C22 RID: 3106 RVA: 0x0008301C File Offset: 0x0008121C
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void OnTriggerEnter(Collider other)
	{
		if (other.gameObject.CompareTag(a.bfo()) && (this.attackType == cb.range || this.attackType == cb.point_range) && !this.jxh)
		{
			this.bsp(other);
			base.GetComponent<Rigidbody>().velocity = new Vector3(0f, 0f, 0f);
			this.jxh = true;
			return;
		}
		if (this.monsterObj == null)
		{
			global::UnityEngine.Object.Destroy(base.gameObject);
			return;
		}
		if (other.gameObject == this.monsterObj)
		{
			return;
		}
		MonsterManager component = this.monsterObj.GetComponent<MonsterManager>();
		if (other.gameObject.CompareTag(a.bfo()) && this.attackType == cb.range && !this.jxh)
		{
			global::UnityEngine.Object.Destroy(base.gameObject);
		}
		if (this.attackType == cb.heal && other.gameObject.CompareTag(a.bpu()))
		{
			Debug.Log(string.Concat(new string[]
			{
				a.frb(),
				other.gameObject.name,
				a.frc(),
				component.monsterUnit.attack.ToString(),
				a.fmk()
			}));
			component.des(other.gameObject);
			this.jxg.Add(other.gameObject);
			this.bss(other.gameObject.transform.position, 1);
			return;
		}
		bool flag = false;
		bool flag2 = false;
		if (this.attackType != cb.heal)
		{
			flag = true;
		}
		if (other.gameObject.CompareTag(a.boo()) || other.gameObject.CompareTag(a.frd()))
		{
			flag2 = true;
		}
		if (other.gameObject.GetComponent<MinionManager>() != null)
		{
			flag2 = true;
		}
		if (other.gameObject.CompareTag(a.bpu()) && other.gameObject.GetComponent<MonsterManager>().monsterUnit.isCharm)
		{
			flag2 = true;
		}
		if (other.gameObject.CompareTag(a.bpu()) && this.monsterObj.GetComponent<MonsterManager>().monsterUnit.isCharm)
		{
			flag2 = true;
		}
		if (flag && flag2 && !this.jxg.Contains(other.gameObject))
		{
			if (this.attackType == cb.point_magic)
			{
				this.bsl(other);
				return;
			}
			if (this.attackType == cb.range)
			{
				if (this.jxh)
				{
					this.bsq(other);
					return;
				}
				this.bsp(other);
				component.det(other.gameObject, this.damagemulti);
				this.jxg.Add(other.gameObject);
				base.GetComponent<Rigidbody>().velocity = new Vector3(0f, 0f, 0f);
				this.jxh = true;
				return;
			}
			else if (this.attackType == cb.melee)
			{
				component.det(other.gameObject, this.damagemulti);
				this.bsk(other);
				this.jxg.Add(other.gameObject);
			}
		}
	}

	// Token: 0x06000C23 RID: 3107 RVA: 0x0004006F File Offset: 0x0003E26F
	private void lcw()
	{
		if (base.GetComponent<SpriteRenderer>() == null)
		{
			return;
		}
		base.GetComponent<SpriteRenderer>().enabled = false;
	}

	// Token: 0x06000C24 RID: 3108 RVA: 0x000832F8 File Offset: 0x000814F8
	private void bsq(Collider a)
	{
		if (a.gameObject.CompareTag(a.boo()) || a.gameObject.CompareTag(a.frd()) || a.gameObject.GetComponent<MinionManager>() != null || (a.gameObject.CompareTag(a.bpu()) && a.gameObject.GetComponent<MonsterManager>().monsterUnit.isCharm) || (a.gameObject.CompareTag(a.bpu()) && this.monsterObj.GetComponent<MonsterManager>().monsterUnit.isCharm))
		{
			this.monsterObj.GetComponent<MonsterManager>().det(a.gameObject, this.damagemulti);
			this.jxl = 0f;
		}
	}

	// Token: 0x06000C25 RID: 3109 RVA: 0x000833B8 File Offset: 0x000815B8
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Update()
	{
		if (this.monsterObj == null)
		{
			global::UnityEngine.Object.Destroy(base.gameObject);
			return;
		}
		if (this.attackType == cb.range)
		{
			if (this.isBulletStart)
			{
				float num = Mathf.Atan2(base.GetComponent<Rigidbody>().velocity.y, base.GetComponent<Rigidbody>().velocity.x) * 57.29578f;
				base.transform.rotation = Quaternion.Euler(0f, 0f, num);
			}
			if (this.jxh)
			{
				this.jxl += Time.deltaTime;
				if (this.jxl > 0.3f)
				{
					global::UnityEngine.Object.Destroy(base.gameObject);
				}
			}
		}
	}

	// Token: 0x06000C26 RID: 3110 RVA: 0x0008346C File Offset: 0x0008166C
	private void dhf()
	{
		if (this.monsterObj == null)
		{
			global::UnityEngine.Object.Destroy(base.gameObject);
			return;
		}
		if (this.attackType == cb.range)
		{
			if (this.isBulletStart)
			{
				float num = Mathf.Atan2(base.GetComponent<Rigidbody>().velocity.y, base.GetComponent<Rigidbody>().velocity.x) * 9101f;
				base.transform.rotation = Quaternion.Euler(1249f, 6684f, num);
			}
			if (this.jxh)
			{
				this.jxl += Time.deltaTime;
				if (this.jxl > -274f)
				{
					global::UnityEngine.Object.Destroy(base.gameObject);
				}
			}
		}
	}

	// Token: 0x06000C27 RID: 3111 RVA: 0x00082979 File Offset: 0x00080B79
	private void bla()
	{
		this.jxi = base.GetComponent<BoxCollider>().size;
		this.attackType = this.monsterObj.GetComponent<MonsterManager>().attackType;
	}

	// Token: 0x06000C28 RID: 3112 RVA: 0x00083520 File Offset: 0x00081720
	public void fmx()
	{
		this.jxh = false;
		base.GetComponent<BoxCollider>().size = this.jxi;
		this.bst();
		base.GetComponent<Rigidbody>().velocity = new Vector3(-9802f, 3612f, -2935f);
		base.transform.localPosition = new Vector3(5103f, base.transform.localPosition.y, base.transform.localPosition.z);
	}

	// Token: 0x06000C29 RID: 3113 RVA: 0x00082A70 File Offset: 0x00080C70
	public void bjr(Collider a)
	{
		this.monsterObj.GetComponent<MonsterManager>().det(a.gameObject, this.damagemulti);
		this.jxg.Add(a.gameObject);
	}

	// Token: 0x06000C2A RID: 3114 RVA: 0x000835A0 File Offset: 0x000817A0
	public void sq(float a, float b)
	{
		if (this.monsterObj.GetComponent<MonsterManager>().target == null)
		{
			global::UnityEngine.Object.Destroy(base.gameObject);
			return;
		}
		this.damagemulti = b;
		Vector3 position = base.transform.position;
		float num = (float)((this.monsterObj.GetComponent<MonsterManager>().target.transform.position.x - base.transform.position.x > 8910f) ? (-18) : 2);
		this.jxk = this.bso(num, a);
		if (this.monsterObj.GetComponent<MonsterManager>().target.transform.position.x > base.transform.position.x)
		{
			this.jxk = new Vector3(this.jxk.x, this.jxk.y, 7556f);
		}
		else
		{
			this.jxk = new Vector3(-this.jxk.x, this.jxk.y, 4061f);
		}
		base.GetComponent<Rigidbody>().velocity = this.jxk;
	}

	// Token: 0x06000C2B RID: 3115 RVA: 0x0004006F File Offset: 0x0003E26F
	private void bzy()
	{
		if (base.GetComponent<SpriteRenderer>() == null)
		{
			return;
		}
		base.GetComponent<SpriteRenderer>().enabled = false;
	}

	// Token: 0x06000C2C RID: 3116 RVA: 0x000836C4 File Offset: 0x000818C4
	private void etw(Collider a)
	{
		if (a.gameObject.CompareTag(a.fre()) || a.gameObject.CompareTag(a.frf()) || a.gameObject.GetComponent<MinionManager>() != null || (a.gameObject.CompareTag(a.frg()) && a.gameObject.GetComponent<MonsterManager>().monsterUnit.isCharm) || (a.gameObject.CompareTag(a.frh()) && this.monsterObj.GetComponent<MonsterManager>().monsterUnit.isCharm))
		{
			this.monsterObj.GetComponent<MonsterManager>().det(a.gameObject, this.damagemulti);
			this.jxl = -5601f;
		}
	}

	// Token: 0x06000C2D RID: 3117 RVA: 0x0004006F File Offset: 0x0003E26F
	private void dvg()
	{
		if (base.GetComponent<SpriteRenderer>() == null)
		{
			return;
		}
		base.GetComponent<SpriteRenderer>().enabled = false;
	}

	// Token: 0x06000C2E RID: 3118 RVA: 0x00083784 File Offset: 0x00081984
	public void djy(float a, float b)
	{
		if (this.monsterObj.GetComponent<MonsterManager>().target == null)
		{
			global::UnityEngine.Object.Destroy(base.gameObject);
			return;
		}
		this.damagemulti = b;
		Vector3 position = base.transform.position;
		float num = (float)((this.monsterObj.GetComponent<MonsterManager>().target.transform.position.x - base.transform.position.x > 592f) ? 19 : 79);
		this.jxk = this.bso(num, a);
		if (this.monsterObj.GetComponent<MonsterManager>().target.transform.position.x > base.transform.position.x)
		{
			this.jxk = new Vector3(this.jxk.x, this.jxk.y, -2781f);
		}
		else
		{
			this.jxk = new Vector3(-this.jxk.x, this.jxk.y, 3669f);
		}
		base.GetComponent<Rigidbody>().velocity = this.jxk;
	}

	// Token: 0x06000C2F RID: 3119 RVA: 0x000838A6 File Offset: 0x00081AA6
	private Vector3 ehb(float a, float b)
	{
		if (a < 567f)
		{
			return new Vector3(-a * b, -416f, -3513f);
		}
		return new Vector3(a * b, -3566f, -7424f);
	}

	// Token: 0x06000C30 RID: 3120 RVA: 0x000838D8 File Offset: 0x00081AD8
	public void dyd(Vector3 a, int b = 1)
	{
		if (this.skillParticle == null)
		{
			return;
		}
		GameObject gameObject = global::UnityEngine.Object.Instantiate<GameObject>(this.skillParticle, FXController.ntt.FXTransform.transform, true);
		gameObject.transform.position = a + new Vector3(-3454f, 5231f, 5319f);
		gameObject.transform.localScale = new Vector3((float)(-(float)b), 6439f, 2406f);
	}

	// Token: 0x06000C31 RID: 3121 RVA: 0x00083950 File Offset: 0x00081B50
	private void htq(Collider a)
	{
		if (a.gameObject.CompareTag(a.fri()) || a.gameObject.CompareTag(a.frj()) || a.gameObject.GetComponent<MinionManager>() != null || (a.gameObject.CompareTag(a.frk()) && a.gameObject.GetComponent<MonsterManager>().monsterUnit.isCharm) || (a.gameObject.CompareTag(a.frl()) && this.monsterObj.GetComponent<MonsterManager>().monsterUnit.isCharm))
		{
			this.monsterObj.GetComponent<MonsterManager>().det(a.gameObject, this.damagemulti);
			this.jxl = -3912f;
		}
	}

	// Token: 0x06000C32 RID: 3122 RVA: 0x00083A10 File Offset: 0x00081C10
	private void nvr()
	{
		if (this.monsterObj == null)
		{
			global::UnityEngine.Object.Destroy(base.gameObject);
			return;
		}
		if (this.attackType == cb.range)
		{
			if (this.isBulletStart)
			{
				float num = Mathf.Atan2(base.GetComponent<Rigidbody>().velocity.y, base.GetComponent<Rigidbody>().velocity.x) * 3116f;
				base.transform.rotation = Quaternion.Euler(3159f, -3862f, num);
			}
			if (this.jxh)
			{
				this.jxl += Time.deltaTime;
				if (this.jxl > 4662f)
				{
					global::UnityEngine.Object.Destroy(base.gameObject);
				}
			}
		}
	}

	// Token: 0x06000C33 RID: 3123 RVA: 0x00083AC4 File Offset: 0x00081CC4
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void OnCollisionExit(Collision collision)
	{
		this.jxg.Remove(collision.gameObject);
	}

	// Token: 0x06000C34 RID: 3124 RVA: 0x00083AD8 File Offset: 0x00081CD8
	private void def(Collider other)
	{
		if (other.gameObject.CompareTag(a.frm()) && (this.attackType == cb.range || this.attackType == cb.point_range) && !this.jxh)
		{
			this.bsp(other);
			base.GetComponent<Rigidbody>().velocity = new Vector3(6599f, -8677f, 9215f);
			this.jxh = true;
			return;
		}
		if (this.monsterObj == null)
		{
			global::UnityEngine.Object.Destroy(base.gameObject);
			return;
		}
		if (other.gameObject == this.monsterObj)
		{
			return;
		}
		MonsterManager component = this.monsterObj.GetComponent<MonsterManager>();
		if (other.gameObject.CompareTag(a.frn()) && this.attackType == cb.range && !this.jxh)
		{
			global::UnityEngine.Object.Destroy(base.gameObject);
		}
		if (this.attackType == cb.heal && other.gameObject.CompareTag(a.fro()))
		{
			Debug.Log(string.Concat(new string[]
			{
				a.frp(),
				other.gameObject.name,
				a.frq(),
				component.monsterUnit.attack.ToString(),
				a.frr()
			}));
			component.des(other.gameObject);
			this.jxg.Add(other.gameObject);
			this.bss(other.gameObject.transform.position, 1);
			return;
		}
		bool flag = false;
		bool flag2 = false;
		if (this.attackType != cb.heal)
		{
			flag = true;
		}
		if (other.gameObject.CompareTag(a.frs()) || other.gameObject.CompareTag(a.frt()))
		{
			flag2 = true;
		}
		if (other.gameObject.GetComponent<MinionManager>() != null)
		{
			flag2 = true;
		}
		if (other.gameObject.CompareTag(a.fru()) && other.gameObject.GetComponent<MonsterManager>().monsterUnit.isCharm)
		{
			flag2 = true;
		}
		if (other.gameObject.CompareTag(a.frv()) && this.monsterObj.GetComponent<MonsterManager>().monsterUnit.isCharm)
		{
			flag2 = true;
		}
		if (flag && flag2 && !this.jxg.Contains(other.gameObject))
		{
			if (this.attackType == cb.point_magic)
			{
				this.bsl(other);
				return;
			}
			if (this.attackType == cb.range)
			{
				if (this.jxh)
				{
					this.bsq(other);
					return;
				}
				this.bsp(other);
				component.det(other.gameObject, this.damagemulti);
				this.jxg.Add(other.gameObject);
				base.GetComponent<Rigidbody>().velocity = new Vector3(3206f, -4016f, 2835f);
				this.jxh = true;
				return;
			}
			else if (this.attackType == cb.melee)
			{
				component.det(other.gameObject, this.damagemulti);
				this.bsk(other);
				this.jxg.Add(other.gameObject);
			}
		}
	}

	// Token: 0x06000C35 RID: 3125 RVA: 0x00083DB4 File Offset: 0x00081FB4
	public void bsk(Collider a)
	{
		if (this.skillParticle == null)
		{
			return;
		}
		GameObject gameObject = global::UnityEngine.Object.Instantiate<GameObject>(this.skillParticle, FXController.ntt.FXTransform.transform);
		Vector3 vector = base.GetComponent<Collider>().ClosestPoint(a.transform.position);
		Vector3 vector2 = a.ClosestPoint(base.transform.position);
		Vector3 vector3 = (vector + vector2) / 2f;
		gameObject.transform.position = vector3 + new Vector3(0f, 0f, -1f);
	}

	// Token: 0x06000C36 RID: 3126 RVA: 0x000829A2 File Offset: 0x00080BA2
	public void kpc()
	{
		this.jxg.Clear();
	}

	// Token: 0x06000C37 RID: 3127 RVA: 0x00083E48 File Offset: 0x00082048
	public void hop(float a, float b)
	{
		if (this.monsterObj.GetComponent<MonsterManager>().target == null)
		{
			global::UnityEngine.Object.Destroy(base.gameObject);
			return;
		}
		this.damagemulti = b;
		Vector3 position = base.transform.position;
		float num = (float)((this.monsterObj.GetComponent<MonsterManager>().target.transform.position.x - base.transform.position.x > 5379f) ? 88 : (-27));
		this.jxk = this.bso(num, a);
		if (this.monsterObj.GetComponent<MonsterManager>().target.transform.position.x > base.transform.position.x)
		{
			this.jxk = new Vector3(this.jxk.x, this.jxk.y, -5515f);
		}
		else
		{
			this.jxk = new Vector3(-this.jxk.x, this.jxk.y, -1767f);
		}
		base.GetComponent<Rigidbody>().velocity = this.jxk;
	}

	// Token: 0x06000C38 RID: 3128 RVA: 0x00083F6C File Offset: 0x0008216C
	public void osx(Vector3 a, int b = 1)
	{
		if (this.skillParticle == null)
		{
			return;
		}
		GameObject gameObject = global::UnityEngine.Object.Instantiate<GameObject>(this.skillParticle, FXController.ntt.FXTransform.transform, true);
		gameObject.transform.position = a + new Vector3(5901f, 9364f, -5783f);
		gameObject.transform.localScale = new Vector3((float)(-(float)b), -5531f, -9536f);
	}

	// Token: 0x06000C39 RID: 3129 RVA: 0x00083FE4 File Offset: 0x000821E4
	private void bsp(Collider a)
	{
		if (a.gameObject.CompareTag(a.boo()) || a.gameObject.CompareTag(a.bfo()) || a.gameObject.CompareTag(a.frd()) || a.gameObject.GetComponent<MinionManager>() != null || (a.gameObject.CompareTag(a.bpu()) && a.gameObject.GetComponent<MonsterManager>().monsterUnit.isCharm) || (a.gameObject.CompareTag(a.bpu()) && this.monsterObj.GetComponent<MonsterManager>().monsterUnit.isCharm))
		{
			base.GetComponent<BoxCollider>().size = new Vector3(base.GetComponent<BoxCollider>().size.x * this.bombRangeMulti, base.GetComponent<BoxCollider>().size.y * this.bombRangeMulti, base.GetComponent<BoxCollider>().size.z * this.bombRangeMulti);
			this.bss(base.transform.position, 1);
			this.bst();
		}
	}

	// Token: 0x06000C3A RID: 3130 RVA: 0x00084104 File Offset: 0x00082304
	private void enr()
	{
		if (this.monsterObj == null)
		{
			global::UnityEngine.Object.Destroy(base.gameObject);
			return;
		}
		if (this.attackType == cb.range)
		{
			if (this.isBulletStart)
			{
				float num = Mathf.Atan2(base.GetComponent<Rigidbody>().velocity.y, base.GetComponent<Rigidbody>().velocity.x) * -2568f;
				base.transform.rotation = Quaternion.Euler(5415f, -6748f, num);
			}
			if (this.jxh)
			{
				this.jxl += Time.deltaTime;
				if (this.jxl > 6517f)
				{
					global::UnityEngine.Object.Destroy(base.gameObject);
				}
			}
		}
	}

	// Token: 0x06000C3C RID: 3132 RVA: 0x000841E1 File Offset: 0x000823E1
	private Vector3 jtc(float a, float b)
	{
		if (a < -1263f)
		{
			return new Vector3(-a * b, 7299f, 9501f);
		}
		return new Vector3(a * b, -8656f, -2202f);
	}

	// Token: 0x06000C3D RID: 3133 RVA: 0x00040352 File Offset: 0x0003E552
	public void grn()
	{
		base.GetComponent<SpriteRenderer>().enabled = true;
	}

	// Token: 0x06000C3E RID: 3134 RVA: 0x00084214 File Offset: 0x00082414
	private void uq(Collider a)
	{
		if (a.gameObject.CompareTag(a.frw()) || a.gameObject.CompareTag(a.frx()) || a.gameObject.GetComponent<MinionManager>() != null || (a.gameObject.CompareTag(a.fry()) && a.gameObject.GetComponent<MonsterManager>().monsterUnit.isCharm) || (a.gameObject.CompareTag(a.frz()) && this.monsterObj.GetComponent<MonsterManager>().monsterUnit.isCharm))
		{
			this.monsterObj.GetComponent<MonsterManager>().det(a.gameObject, this.damagemulti);
			this.jxl = -9010f;
		}
	}

	// Token: 0x06000C3F RID: 3135 RVA: 0x000842D4 File Offset: 0x000824D4
	private void hwi(Collider other)
	{
		if (other.gameObject.CompareTag(a.fsa()) && (this.attackType == cb.range || this.attackType == cb.point_range) && !this.jxh)
		{
			this.bsp(other);
			base.GetComponent<Rigidbody>().velocity = new Vector3(-3095f, 3875f, 8988f);
			this.jxh = true;
			return;
		}
		if (this.monsterObj == null)
		{
			global::UnityEngine.Object.Destroy(base.gameObject);
			return;
		}
		if (other.gameObject == this.monsterObj)
		{
			return;
		}
		MonsterManager component = this.monsterObj.GetComponent<MonsterManager>();
		if (other.gameObject.CompareTag(a.fsb()) && this.attackType == cb.range && !this.jxh)
		{
			global::UnityEngine.Object.Destroy(base.gameObject);
		}
		if (this.attackType == cb.heal && other.gameObject.CompareTag(a.fsc()))
		{
			Debug.Log(string.Concat(new string[]
			{
				a.fsd(),
				other.gameObject.name,
				a.fse(),
				component.monsterUnit.attack.ToString(),
				a.fsf()
			}));
			component.des(other.gameObject);
			this.jxg.Add(other.gameObject);
			this.bss(other.gameObject.transform.position, 1);
			return;
		}
		bool flag = false;
		bool flag2 = false;
		if (this.attackType != cb.heal)
		{
			flag = true;
		}
		if (other.gameObject.CompareTag(a.fsg()) || other.gameObject.CompareTag(a.fsh()))
		{
			flag2 = true;
		}
		if (other.gameObject.GetComponent<MinionManager>() != null)
		{
			flag2 = true;
		}
		if (other.gameObject.CompareTag(a.fsi()) && other.gameObject.GetComponent<MonsterManager>().monsterUnit.isCharm)
		{
			flag2 = true;
		}
		if (other.gameObject.CompareTag(a.fsj()) && this.monsterObj.GetComponent<MonsterManager>().monsterUnit.isCharm)
		{
			flag2 = true;
		}
		if (flag && flag2 && !this.jxg.Contains(other.gameObject))
		{
			if (this.attackType == cb.point_magic)
			{
				this.bsl(other);
				return;
			}
			if (this.attackType == cb.range)
			{
				if (this.jxh)
				{
					this.bsq(other);
					return;
				}
				this.bsp(other);
				component.det(other.gameObject, this.damagemulti);
				this.jxg.Add(other.gameObject);
				base.GetComponent<Rigidbody>().velocity = new Vector3(-7583f, 1403f, -4316f);
				this.jxh = true;
				return;
			}
			else if (this.attackType == cb.melee)
			{
				component.det(other.gameObject, this.damagemulti);
				this.bsk(other);
				this.jxg.Add(other.gameObject);
			}
		}
	}

	// Token: 0x06000C40 RID: 3136 RVA: 0x000829A2 File Offset: 0x00080BA2
	public void fgc()
	{
		this.jxg.Clear();
	}

	// Token: 0x06000C41 RID: 3137 RVA: 0x0004006F File Offset: 0x0003E26F
	private void bst()
	{
		if (base.GetComponent<SpriteRenderer>() == null)
		{
			return;
		}
		base.GetComponent<SpriteRenderer>().enabled = false;
	}

	// Token: 0x06000C42 RID: 3138 RVA: 0x000845B0 File Offset: 0x000827B0
	public void bod(Vector3 a, int b = 1)
	{
		if (this.skillParticle == null)
		{
			return;
		}
		GameObject gameObject = global::UnityEngine.Object.Instantiate<GameObject>(this.skillParticle, FXController.ntt.FXTransform.transform, true);
		gameObject.transform.position = a + new Vector3(-6384f, 1208f, 9745f);
		gameObject.transform.localScale = new Vector3((float)(-(float)b), -1509f, -9284f);
	}

	// Token: 0x06000C43 RID: 3139 RVA: 0x00084628 File Offset: 0x00082828
	public void dal()
	{
		this.jxh = false;
		base.GetComponent<BoxCollider>().size = this.jxi;
		this.bst();
		base.GetComponent<Rigidbody>().velocity = new Vector3(-5709f, 8511f, -20f);
		base.transform.localPosition = new Vector3(-2800f, base.transform.localPosition.y, base.transform.localPosition.z);
	}

	// Token: 0x06000C44 RID: 3140 RVA: 0x0004006F File Offset: 0x0003E26F
	private void evt()
	{
		if (base.GetComponent<SpriteRenderer>() == null)
		{
			return;
		}
		base.GetComponent<SpriteRenderer>().enabled = false;
	}

	// Token: 0x040003E2 RID: 994
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject monsterObj;

	// Token: 0x040003E3 RID: 995
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public cb attackType;

	// Token: 0x040003E4 RID: 996
	private HashSet<GameObject> jxg = new HashSet<GameObject>();

	// Token: 0x040003E5 RID: 997
	private bool jxh;

	// Token: 0x040003E6 RID: 998
	private Vector3 jxi;

	// Token: 0x040003E7 RID: 999
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject skillParticle;

	// Token: 0x040003E8 RID: 1000
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float bombRangeMulti = 5f;

	// Token: 0x040003E9 RID: 1001
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float damagemulti = 1f;

	// Token: 0x040003EA RID: 1002
	private float jxj;

	// Token: 0x040003EB RID: 1003
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public bool isBulletStart;

	// Token: 0x040003EC RID: 1004
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Vector3 bulletEndPos;

	// Token: 0x040003ED RID: 1005
	private Vector3 jxk;

	// Token: 0x040003EE RID: 1006
	private float jxl;
}
