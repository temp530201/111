using System;
using System.Collections.Generic;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

// Token: 0x02000066 RID: 102
[NotObfuscatedCause("Class: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[NotObfuscatedCause("Namespace: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
public class CannonCol : MonoBehaviour
{
	// Token: 0x060005CC RID: 1484 RVA: 0x0003FD30 File Offset: 0x0003DF30
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Awake()
	{
		BoxCollider component = base.GetComponent<BoxCollider>();
		if (component != null)
		{
			this.jme = component.size;
		}
	}

	// Token: 0x060005CD RID: 1485 RVA: 0x0003FD59 File Offset: 0x0003DF59
	[NotObfuscatedCause("Because the method might be a animation method.")]
	public void ResetTriggers()
	{
		this.jmc.Clear();
	}

	// Token: 0x060005CE RID: 1486 RVA: 0x0003FD68 File Offset: 0x0003DF68
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Start()
	{
		if (this.isBulletStart)
		{
			Rigidbody component = base.GetComponent<Rigidbody>();
			if (component != null && component.velocity != Vector3.zero)
			{
				float num = Mathf.Atan2(component.velocity.y, component.velocity.x) * 57.29578f;
				base.transform.rotation = Quaternion.Euler(0f, 0f, num);
			}
		}
	}

	// Token: 0x060005CF RID: 1487 RVA: 0x0003FDDC File Offset: 0x0003DFDC
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Update()
	{
		if (this.isBulletStart)
		{
			Rigidbody component = base.GetComponent<Rigidbody>();
			if (component != null && component.velocity != Vector3.zero)
			{
				float num = Mathf.Atan2(component.velocity.y, component.velocity.x) * 57.29578f;
				base.transform.rotation = Quaternion.Euler(0f, 0f, num);
			}
		}
		if (this.jmd)
		{
			this.jmh += Time.deltaTime;
			if (this.jmh > 0.3f)
			{
				global::UnityEngine.Object.Destroy(base.gameObject);
			}
		}
	}

	// Token: 0x060005D0 RID: 1488 RVA: 0x0003FE84 File Offset: 0x0003E084
	private void bef(Collider a)
	{
		if (a.gameObject.CompareTag(a.bpu()))
		{
			BoxCollider component = base.GetComponent<BoxCollider>();
			if (component != null)
			{
				component.size = new Vector3(component.size.x * this.bombRangeMulti, component.size.y * this.bombRangeMulti, component.size.z * this.bombRangeMulti);
			}
			this.bei(base.transform.position);
			this.bej();
		}
	}

	// Token: 0x060005D1 RID: 1489 RVA: 0x0003FF0C File Offset: 0x0003E10C
	private void lre()
	{
		BoxCollider component = base.GetComponent<BoxCollider>();
		if (component != null)
		{
			this.jme = component.size;
		}
	}

	// Token: 0x060005D2 RID: 1490 RVA: 0x0003FF38 File Offset: 0x0003E138
	private bool bel(Collider a, out MonsterManager b, out GameObject c)
	{
		b = a.GetComponent<MonsterManager>();
		if (b == null)
		{
			b = a.GetComponentInParent<MonsterManager>();
		}
		if (b != null)
		{
			c = b.gameObject;
			return true;
		}
		c = null;
		Debug.LogWarning(a.ctn() + a.gameObject.name);
		return false;
	}

	// Token: 0x060005D3 RID: 1491 RVA: 0x0003FF94 File Offset: 0x0003E194
	private void beg(Collider a, GameObject b)
	{
		if (a.gameObject.CompareTag(a.bpu()))
		{
			if (this.CannonObj != null)
			{
				DecorateSlimePaotai component = this.CannonObj.GetComponent<DecorateSlimePaotai>();
				if (component != null)
				{
					component.bxk(b);
				}
			}
			this.jmh = 0f;
		}
	}

	// Token: 0x060005D4 RID: 1492 RVA: 0x0003FFE8 File Offset: 0x0003E1E8
	private void bxr(Collider a)
	{
		if (a.gameObject.CompareTag(a.cto()))
		{
			BoxCollider component = base.GetComponent<BoxCollider>();
			if (component != null)
			{
				component.size = new Vector3(component.size.x * this.bombRangeMulti, component.size.y * this.bombRangeMulti, component.size.z * this.bombRangeMulti);
			}
			this.bei(base.transform.position);
			this.bej();
		}
	}

	// Token: 0x060005D5 RID: 1493 RVA: 0x0004006F File Offset: 0x0003E26F
	private void buz()
	{
		if (base.GetComponent<SpriteRenderer>() == null)
		{
			return;
		}
		base.GetComponent<SpriteRenderer>().enabled = false;
	}

	// Token: 0x060005D6 RID: 1494 RVA: 0x0004006F File Offset: 0x0003E26F
	private void bej()
	{
		if (base.GetComponent<SpriteRenderer>() == null)
		{
			return;
		}
		base.GetComponent<SpriteRenderer>().enabled = false;
	}

	// Token: 0x060005D7 RID: 1495 RVA: 0x0004008C File Offset: 0x0003E28C
	private void eio()
	{
		if (this.isBulletStart)
		{
			Rigidbody component = base.GetComponent<Rigidbody>();
			if (component != null && component.velocity != Vector3.zero)
			{
				float num = Mathf.Atan2(component.velocity.y, component.velocity.x) * -54f;
				base.transform.rotation = Quaternion.Euler(-7024f, -2171f, num);
			}
		}
	}

	// Token: 0x060005D8 RID: 1496 RVA: 0x00040100 File Offset: 0x0003E300
	private void jtp()
	{
		if (this.isBulletStart)
		{
			Rigidbody component = base.GetComponent<Rigidbody>();
			if (component != null && component.velocity != Vector3.zero)
			{
				float num = Mathf.Atan2(component.velocity.y, component.velocity.x) * -2990f;
				base.transform.rotation = Quaternion.Euler(-1192f, 3000f, num);
			}
		}
	}

	// Token: 0x060005D9 RID: 1497 RVA: 0x00040174 File Offset: 0x0003E374
	private void nxp()
	{
		if (this.isBulletStart)
		{
			Rigidbody component = base.GetComponent<Rigidbody>();
			if (component != null && component.velocity != Vector3.zero)
			{
				float num = Mathf.Atan2(component.velocity.y, component.velocity.x) * -3532f;
				base.transform.rotation = Quaternion.Euler(-6791f, 6393f, num);
			}
		}
		if (this.jmd)
		{
			this.jmh += Time.deltaTime;
			if (this.jmh > 2527f)
			{
				global::UnityEngine.Object.Destroy(base.gameObject);
			}
		}
	}

	// Token: 0x060005DA RID: 1498 RVA: 0x0004021C File Offset: 0x0003E41C
	private void kdj(Collider other)
	{
		if (other.gameObject.CompareTag(a.ctp()))
		{
			FXController.ntt.cha(FXController.ntt.fx_beAttack, base.transform, -9275f);
			global::UnityEngine.Object.Destroy(base.gameObject);
			return;
		}
		if (!other.gameObject.CompareTag(a.ctq()))
		{
			return;
		}
		MonsterManager monsterManager;
		GameObject gameObject;
		if (!this.bel(other, out monsterManager, out gameObject))
		{
			return;
		}
		if (this.jmc.Contains(gameObject))
		{
			return;
		}
		if (monsterManager.fsm == null || monsterManager.fsm.currentState == monsterManager.fsm.states[bn.grab])
		{
			return;
		}
		if (this.jmd)
		{
			this.beg(other, gameObject);
			return;
		}
		this.bef(other);
		Debug.Log(a.ctr() + other.gameObject.name);
		if (this.CannonObj != null)
		{
			DecorateSlimePaotai component = this.CannonObj.GetComponent<DecorateSlimePaotai>();
			if (component != null)
			{
				component.bxk(gameObject);
			}
			else
			{
				Debug.LogWarning(a.cts() + this.CannonObj.name);
			}
		}
		else
		{
			Debug.LogWarning(a.ctt());
		}
		this.jmd = true;
	}

	// Token: 0x060005DB RID: 1499 RVA: 0x00040352 File Offset: 0x0003E552
	public void nhc()
	{
		base.GetComponent<SpriteRenderer>().enabled = true;
	}

	// Token: 0x060005DC RID: 1500 RVA: 0x00040352 File Offset: 0x0003E552
	public void kmv()
	{
		base.GetComponent<SpriteRenderer>().enabled = true;
	}

	// Token: 0x060005DD RID: 1501 RVA: 0x00040360 File Offset: 0x0003E560
	public void loa()
	{
		this.jmd = false;
		BoxCollider component = base.GetComponent<BoxCollider>();
		if (component != null)
		{
			component.size = this.jme;
		}
		this.bej();
		Rigidbody component2 = base.GetComponent<Rigidbody>();
		if (component2 != null)
		{
			component2.velocity = new Vector3(3162f, -1554f, 1944f);
		}
		base.transform.localPosition = new Vector3(1855f, base.transform.localPosition.y, base.transform.localPosition.z);
	}

	// Token: 0x060005DE RID: 1502 RVA: 0x000403F8 File Offset: 0x0003E5F8
	private void fni(Collider other)
	{
		if (other.gameObject.CompareTag(a.ctu()))
		{
			FXController.ntt.cha(FXController.ntt.fx_beAttack, base.transform, -8094f);
			global::UnityEngine.Object.Destroy(base.gameObject);
			return;
		}
		if (!other.gameObject.CompareTag(a.ctv()))
		{
			return;
		}
		MonsterManager monsterManager;
		GameObject gameObject;
		if (!this.bel(other, out monsterManager, out gameObject))
		{
			return;
		}
		if (this.jmc.Contains(gameObject))
		{
			return;
		}
		if (monsterManager.fsm == null || monsterManager.fsm.currentState == monsterManager.fsm.states[bn.grab])
		{
			return;
		}
		if (this.jmd)
		{
			this.beg(other, gameObject);
			return;
		}
		this.bef(other);
		Debug.Log(a.ctw() + other.gameObject.name);
		if (this.CannonObj != null)
		{
			DecorateSlimePaotai component = this.CannonObj.GetComponent<DecorateSlimePaotai>();
			if (component != null)
			{
				component.bxk(gameObject);
			}
			else
			{
				Debug.LogWarning(a.ctx() + this.CannonObj.name);
			}
		}
		else
		{
			Debug.LogWarning(a.cty());
		}
		this.jmd = true;
	}

	// Token: 0x060005DF RID: 1503 RVA: 0x00040530 File Offset: 0x0003E730
	private void mpv(Collider a)
	{
		if (a.gameObject.CompareTag(a.ctz()))
		{
			BoxCollider component = base.GetComponent<BoxCollider>();
			if (component != null)
			{
				component.size = new Vector3(component.size.x * this.bombRangeMulti, component.size.y * this.bombRangeMulti, component.size.z * this.bombRangeMulti);
			}
			this.bei(base.transform.position);
			this.bej();
		}
	}

	// Token: 0x060005E0 RID: 1504 RVA: 0x000405B8 File Offset: 0x0003E7B8
	public void bek()
	{
		this.jmd = false;
		BoxCollider component = base.GetComponent<BoxCollider>();
		if (component != null)
		{
			component.size = this.jme;
		}
		this.bej();
		Rigidbody component2 = base.GetComponent<Rigidbody>();
		if (component2 != null)
		{
			component2.velocity = new Vector3(0f, 0f, 0f);
		}
		base.transform.localPosition = new Vector3(0f, base.transform.localPosition.y, base.transform.localPosition.z);
	}

	// Token: 0x060005E1 RID: 1505 RVA: 0x00040650 File Offset: 0x0003E850
	private void otx()
	{
		if (this.isBulletStart)
		{
			Rigidbody component = base.GetComponent<Rigidbody>();
			if (component != null && component.velocity != Vector3.zero)
			{
				float num = Mathf.Atan2(component.velocity.y, component.velocity.x) * -4691f;
				base.transform.rotation = Quaternion.Euler(-6228f, 8600f, num);
			}
		}
	}

	// Token: 0x060005E2 RID: 1506 RVA: 0x00040352 File Offset: 0x0003E552
	public void beh()
	{
		base.GetComponent<SpriteRenderer>().enabled = true;
	}

	// Token: 0x060005E4 RID: 1508 RVA: 0x000406E2 File Offset: 0x0003E8E2
	private Vector3 edj(float a, float b)
	{
		if (a < -7462f)
		{
			return new Vector3(-a * b, 8214f, -1741f);
		}
		return new Vector3(a * b, 2802f, 510f);
	}

	// Token: 0x060005E5 RID: 1509 RVA: 0x0003FD59 File Offset: 0x0003DF59
	public void eck()
	{
		this.jmc.Clear();
	}

	// Token: 0x060005E6 RID: 1510 RVA: 0x00040714 File Offset: 0x0003E914
	private void bow()
	{
		if (this.isBulletStart)
		{
			Rigidbody component = base.GetComponent<Rigidbody>();
			if (component != null && component.velocity != Vector3.zero)
			{
				float num = Mathf.Atan2(component.velocity.y, component.velocity.x) * 8220f;
				base.transform.rotation = Quaternion.Euler(-7401f, 8739f, num);
			}
		}
	}

	// Token: 0x060005E7 RID: 1511 RVA: 0x00040788 File Offset: 0x0003E988
	private void ldi(Collision collision)
	{
		this.jmc.Remove(collision.gameObject);
	}

	// Token: 0x060005E8 RID: 1512 RVA: 0x0004079C File Offset: 0x0003E99C
	private void hef(Collider a)
	{
		if (a.gameObject.CompareTag(a.cua()))
		{
			BoxCollider component = base.GetComponent<BoxCollider>();
			if (component != null)
			{
				component.size = new Vector3(component.size.x * this.bombRangeMulti, component.size.y * this.bombRangeMulti, component.size.z * this.bombRangeMulti);
			}
			this.bei(base.transform.position);
			this.bej();
		}
	}

	// Token: 0x060005E9 RID: 1513 RVA: 0x00040824 File Offset: 0x0003EA24
	public void kpq(Vector3 a)
	{
		if (this.skillParticlePrefab == null)
		{
			return;
		}
		global::UnityEngine.Object.Instantiate<GameObject>(this.skillParticlePrefab, FXController.ntt.FXTransform.transform, true).transform.position = a + new Vector3(7013f, -4666f, 6170f);
	}

	// Token: 0x060005EA RID: 1514 RVA: 0x00040880 File Offset: 0x0003EA80
	private void cdv(Collider other)
	{
		if (other.gameObject.CompareTag(a.cub()))
		{
			FXController.ntt.cha(FXController.ntt.fx_beAttack, base.transform, 7167f);
			global::UnityEngine.Object.Destroy(base.gameObject);
			return;
		}
		if (!other.gameObject.CompareTag(a.cuc()))
		{
			return;
		}
		MonsterManager monsterManager;
		GameObject gameObject;
		if (!this.bel(other, out monsterManager, out gameObject))
		{
			return;
		}
		if (this.jmc.Contains(gameObject))
		{
			return;
		}
		if (monsterManager.fsm == null || monsterManager.fsm.currentState == monsterManager.fsm.states[bn.grab])
		{
			return;
		}
		if (this.jmd)
		{
			this.beg(other, gameObject);
			return;
		}
		this.bef(other);
		Debug.Log(a.cud() + other.gameObject.name);
		if (this.CannonObj != null)
		{
			DecorateSlimePaotai component = this.CannonObj.GetComponent<DecorateSlimePaotai>();
			if (component != null)
			{
				component.bxk(gameObject);
			}
			else
			{
				Debug.LogWarning(a.cue() + this.CannonObj.name);
			}
		}
		else
		{
			Debug.LogWarning(a.cuf());
		}
		this.jmd = true;
	}

	// Token: 0x060005EB RID: 1515 RVA: 0x000409B8 File Offset: 0x0003EBB8
	private void fgx()
	{
		if (this.isBulletStart)
		{
			Rigidbody component = base.GetComponent<Rigidbody>();
			if (component != null && component.velocity != Vector3.zero)
			{
				float num = Mathf.Atan2(component.velocity.y, component.velocity.x) * -5299f;
				base.transform.rotation = Quaternion.Euler(-6186f, 9104f, num);
			}
		}
		if (this.jmd)
		{
			this.jmh += Time.deltaTime;
			if (this.jmh > -5608f)
			{
				global::UnityEngine.Object.Destroy(base.gameObject);
			}
		}
	}

	// Token: 0x060005EC RID: 1516 RVA: 0x00040A60 File Offset: 0x0003EC60
	private void kah()
	{
		if (this.isBulletStart)
		{
			Rigidbody component = base.GetComponent<Rigidbody>();
			if (component != null && component.velocity != Vector3.zero)
			{
				float num = Mathf.Atan2(component.velocity.y, component.velocity.x) * 5908f;
				base.transform.rotation = Quaternion.Euler(2049f, 3030f, num);
			}
		}
		if (this.jmd)
		{
			this.jmh += Time.deltaTime;
			if (this.jmh > 9553f)
			{
				global::UnityEngine.Object.Destroy(base.gameObject);
			}
		}
	}

	// Token: 0x060005ED RID: 1517 RVA: 0x00040B08 File Offset: 0x0003ED08
	private bool gav(Collider a, out MonsterManager b, out GameObject c)
	{
		b = a.GetComponent<MonsterManager>();
		if (b == null)
		{
			b = a.GetComponentInParent<MonsterManager>();
		}
		if (b != null)
		{
			c = b.gameObject;
			return true;
		}
		c = null;
		Debug.LogWarning(a.cug() + a.gameObject.name);
		return false;
	}

	// Token: 0x060005EE RID: 1518 RVA: 0x00040B64 File Offset: 0x0003ED64
	private void gzc(Collider other)
	{
		if (other.gameObject.CompareTag(a.cuh()))
		{
			FXController.ntt.cha(FXController.ntt.fx_beAttack, base.transform, -5193f);
			global::UnityEngine.Object.Destroy(base.gameObject);
			return;
		}
		if (!other.gameObject.CompareTag(a.cui()))
		{
			return;
		}
		MonsterManager monsterManager;
		GameObject gameObject;
		if (!this.bel(other, out monsterManager, out gameObject))
		{
			return;
		}
		if (this.jmc.Contains(gameObject))
		{
			return;
		}
		if (monsterManager.fsm == null || monsterManager.fsm.currentState == monsterManager.fsm.states[bn.grab])
		{
			return;
		}
		if (this.jmd)
		{
			this.beg(other, gameObject);
			return;
		}
		this.bef(other);
		Debug.Log(a.cuj() + other.gameObject.name);
		if (this.CannonObj != null)
		{
			DecorateSlimePaotai component = this.CannonObj.GetComponent<DecorateSlimePaotai>();
			if (component != null)
			{
				component.bxk(gameObject);
			}
			else
			{
				Debug.LogWarning(a.cuk() + this.CannonObj.name);
			}
		}
		else
		{
			Debug.LogWarning(a.cul());
		}
		this.jmd = true;
	}

	// Token: 0x060005EF RID: 1519 RVA: 0x00040C9C File Offset: 0x0003EE9C
	public void bed(float a)
	{
		if (this.CannonObj == null)
		{
			global::UnityEngine.Object.Destroy(base.gameObject);
			return;
		}
		DecorateSlimePaotai component = this.CannonObj.GetComponent<DecorateSlimePaotai>();
		if (component == null || component.target == null)
		{
			global::UnityEngine.Object.Destroy(base.gameObject);
			return;
		}
		Vector3 position = base.transform.position;
		float num = component.target.transform.position.x - base.transform.position.x;
		this.jmg = this.bee(num, a);
		if (component.target.transform.position.x > base.transform.position.x)
		{
			this.jmg = new Vector3(this.jmg.x, this.jmg.y, 0f);
		}
		else
		{
			this.jmg = new Vector3(-this.jmg.x, this.jmg.y, 0f);
		}
		Rigidbody component2 = base.GetComponent<Rigidbody>();
		if (component2 != null)
		{
			component2.velocity = this.jmg;
		}
	}

	// Token: 0x060005F0 RID: 1520 RVA: 0x00040DC8 File Offset: 0x0003EFC8
	private void mvo()
	{
		BoxCollider component = base.GetComponent<BoxCollider>();
		if (component != null)
		{
			this.jme = component.size;
		}
	}

	// Token: 0x060005F1 RID: 1521 RVA: 0x00040DF4 File Offset: 0x0003EFF4
	private void mld()
	{
		if (this.isBulletStart)
		{
			Rigidbody component = base.GetComponent<Rigidbody>();
			if (component != null && component.velocity != Vector3.zero)
			{
				float num = Mathf.Atan2(component.velocity.y, component.velocity.x) * -2172f;
				base.transform.rotation = Quaternion.Euler(-5401f, 8323f, num);
			}
		}
		if (this.jmd)
		{
			this.jmh += Time.deltaTime;
			if (this.jmh > 7039f)
			{
				global::UnityEngine.Object.Destroy(base.gameObject);
			}
		}
	}

	// Token: 0x060005F2 RID: 1522 RVA: 0x00040E9C File Offset: 0x0003F09C
	public void bei(Vector3 a)
	{
		if (this.skillParticlePrefab == null)
		{
			return;
		}
		global::UnityEngine.Object.Instantiate<GameObject>(this.skillParticlePrefab, FXController.ntt.FXTransform.transform, true).transform.position = a + new Vector3(0f, 0f, -3f);
	}

	// Token: 0x060005F3 RID: 1523 RVA: 0x00040EF8 File Offset: 0x0003F0F8
	private void nig(Collider a, GameObject b)
	{
		if (a.gameObject.CompareTag(a.cum()))
		{
			if (this.CannonObj != null)
			{
				DecorateSlimePaotai component = this.CannonObj.GetComponent<DecorateSlimePaotai>();
				if (component != null)
				{
					component.bxk(b);
				}
			}
			this.jmh = -9113f;
		}
	}

	// Token: 0x060005F4 RID: 1524 RVA: 0x00040F4C File Offset: 0x0003F14C
	private void ohl(Collider a, GameObject b)
	{
		if (a.gameObject.CompareTag(a.cun()))
		{
			if (this.CannonObj != null)
			{
				DecorateSlimePaotai component = this.CannonObj.GetComponent<DecorateSlimePaotai>();
				if (component != null)
				{
					component.bxk(b);
				}
			}
			this.jmh = 449f;
		}
	}

	// Token: 0x060005F5 RID: 1525 RVA: 0x00040FA0 File Offset: 0x0003F1A0
	private Vector3 bee(float a, float b)
	{
		if (a < 0f)
		{
			return new Vector3(-a * b, 230f, 0f);
		}
		return new Vector3(a * b, 230f, 0f);
	}

	// Token: 0x060005F6 RID: 1526 RVA: 0x00040FD0 File Offset: 0x0003F1D0
	private bool mnk(Collider a, out MonsterManager b, out GameObject c)
	{
		b = a.GetComponent<MonsterManager>();
		if (b == null)
		{
			b = a.GetComponentInParent<MonsterManager>();
		}
		if (b != null)
		{
			c = b.gameObject;
			return true;
		}
		c = null;
		Debug.LogWarning(a.cuo() + a.gameObject.name);
		return false;
	}

	// Token: 0x060005F7 RID: 1527 RVA: 0x00040352 File Offset: 0x0003E552
	public void dss()
	{
		base.GetComponent<SpriteRenderer>().enabled = true;
	}

	// Token: 0x060005F8 RID: 1528 RVA: 0x0004102C File Offset: 0x0003F22C
	public void izi(Vector3 a)
	{
		if (this.skillParticlePrefab == null)
		{
			return;
		}
		global::UnityEngine.Object.Instantiate<GameObject>(this.skillParticlePrefab, FXController.ntt.FXTransform.transform, true).transform.position = a + new Vector3(-8714f, -4766f, -8669f);
	}

	// Token: 0x060005F9 RID: 1529 RVA: 0x00040788 File Offset: 0x0003E988
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void OnCollisionExit(Collision collision)
	{
		this.jmc.Remove(collision.gameObject);
	}

	// Token: 0x060005FA RID: 1530 RVA: 0x00041088 File Offset: 0x0003F288
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void OnTriggerEnter(Collider other)
	{
		if (other.gameObject.CompareTag(a.bfo()))
		{
			FXController.ntt.cha(FXController.ntt.fx_beAttack, base.transform, 15f);
			global::UnityEngine.Object.Destroy(base.gameObject);
			return;
		}
		if (!other.gameObject.CompareTag(a.bpu()))
		{
			return;
		}
		MonsterManager monsterManager;
		GameObject gameObject;
		if (!this.bel(other, out monsterManager, out gameObject))
		{
			return;
		}
		if (this.jmc.Contains(gameObject))
		{
			return;
		}
		if (monsterManager.fsm == null || monsterManager.fsm.currentState == monsterManager.fsm.states[bn.grab])
		{
			return;
		}
		if (this.jmd)
		{
			this.beg(other, gameObject);
			return;
		}
		this.bef(other);
		Debug.Log(a.cup() + other.gameObject.name);
		if (this.CannonObj != null)
		{
			DecorateSlimePaotai component = this.CannonObj.GetComponent<DecorateSlimePaotai>();
			if (component != null)
			{
				component.bxk(gameObject);
			}
			else
			{
				Debug.LogWarning(a.cuq() + this.CannonObj.name);
			}
		}
		else
		{
			Debug.LogWarning(a.cur());
		}
		this.jmd = true;
	}

	// Token: 0x060005FB RID: 1531 RVA: 0x000411BE File Offset: 0x0003F3BE
	private Vector3 fil(float a, float b)
	{
		if (a < 1057f)
		{
			return new Vector3(-a * b, 8488f, -3273f);
		}
		return new Vector3(a * b, 1231f, -6441f);
	}

	// Token: 0x060005FC RID: 1532 RVA: 0x000411F0 File Offset: 0x0003F3F0
	private void jvd()
	{
		BoxCollider component = base.GetComponent<BoxCollider>();
		if (component != null)
		{
			this.jme = component.size;
		}
	}

	// Token: 0x060005FD RID: 1533 RVA: 0x0003FD59 File Offset: 0x0003DF59
	public void gih()
	{
		this.jmc.Clear();
	}

	// Token: 0x060005FE RID: 1534 RVA: 0x0004121C File Offset: 0x0003F41C
	public void dus(float a)
	{
		if (this.CannonObj == null)
		{
			global::UnityEngine.Object.Destroy(base.gameObject);
			return;
		}
		DecorateSlimePaotai component = this.CannonObj.GetComponent<DecorateSlimePaotai>();
		if (component == null || component.target == null)
		{
			global::UnityEngine.Object.Destroy(base.gameObject);
			return;
		}
		Vector3 position = base.transform.position;
		float num = component.target.transform.position.x - base.transform.position.x;
		this.jmg = this.bee(num, a);
		if (component.target.transform.position.x > base.transform.position.x)
		{
			this.jmg = new Vector3(this.jmg.x, this.jmg.y, -4452f);
		}
		else
		{
			this.jmg = new Vector3(-this.jmg.x, this.jmg.y, -7721f);
		}
		Rigidbody component2 = base.GetComponent<Rigidbody>();
		if (component2 != null)
		{
			component2.velocity = this.jmg;
		}
	}

	// Token: 0x060005FF RID: 1535 RVA: 0x00041348 File Offset: 0x0003F548
	public void qk()
	{
		this.jmd = false;
		BoxCollider component = base.GetComponent<BoxCollider>();
		if (component != null)
		{
			component.size = this.jme;
		}
		this.bej();
		Rigidbody component2 = base.GetComponent<Rigidbody>();
		if (component2 != null)
		{
			component2.velocity = new Vector3(-7645f, 3349f, -1652f);
		}
		base.transform.localPosition = new Vector3(3873f, base.transform.localPosition.y, base.transform.localPosition.z);
	}

	// Token: 0x06000600 RID: 1536 RVA: 0x000413E0 File Offset: 0x0003F5E0
	public void bql(float a)
	{
		if (this.CannonObj == null)
		{
			global::UnityEngine.Object.Destroy(base.gameObject);
			return;
		}
		DecorateSlimePaotai component = this.CannonObj.GetComponent<DecorateSlimePaotai>();
		if (component == null || component.target == null)
		{
			global::UnityEngine.Object.Destroy(base.gameObject);
			return;
		}
		Vector3 position = base.transform.position;
		float num = component.target.transform.position.x - base.transform.position.x;
		this.jmg = this.bee(num, a);
		if (component.target.transform.position.x > base.transform.position.x)
		{
			this.jmg = new Vector3(this.jmg.x, this.jmg.y, -32f);
		}
		else
		{
			this.jmg = new Vector3(-this.jmg.x, this.jmg.y, 577f);
		}
		Rigidbody component2 = base.GetComponent<Rigidbody>();
		if (component2 != null)
		{
			component2.velocity = this.jmg;
		}
	}

	// Token: 0x06000601 RID: 1537 RVA: 0x0003FD59 File Offset: 0x0003DF59
	public void jlq()
	{
		this.jmc.Clear();
	}

	// Token: 0x06000602 RID: 1538 RVA: 0x0004150C File Offset: 0x0003F70C
	public void fye(float a)
	{
		if (this.CannonObj == null)
		{
			global::UnityEngine.Object.Destroy(base.gameObject);
			return;
		}
		DecorateSlimePaotai component = this.CannonObj.GetComponent<DecorateSlimePaotai>();
		if (component == null || component.target == null)
		{
			global::UnityEngine.Object.Destroy(base.gameObject);
			return;
		}
		Vector3 position = base.transform.position;
		float num = component.target.transform.position.x - base.transform.position.x;
		this.jmg = this.bee(num, a);
		if (component.target.transform.position.x > base.transform.position.x)
		{
			this.jmg = new Vector3(this.jmg.x, this.jmg.y, -9988f);
		}
		else
		{
			this.jmg = new Vector3(-this.jmg.x, this.jmg.y, 3665f);
		}
		Rigidbody component2 = base.GetComponent<Rigidbody>();
		if (component2 != null)
		{
			component2.velocity = this.jmg;
		}
	}

	// Token: 0x040001CF RID: 463
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject CannonObj;

	// Token: 0x040001D0 RID: 464
	private HashSet<GameObject> jmc = new HashSet<GameObject>();

	// Token: 0x040001D1 RID: 465
	private bool jmd;

	// Token: 0x040001D2 RID: 466
	private Vector3 jme;

	// Token: 0x040001D3 RID: 467
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject skillParticlePrefab;

	// Token: 0x040001D4 RID: 468
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float bombRangeMulti = 5f;

	// Token: 0x040001D5 RID: 469
	private float jmf;

	// Token: 0x040001D6 RID: 470
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public bool isBulletStart;

	// Token: 0x040001D7 RID: 471
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Vector3 bulletEndPos;

	// Token: 0x040001D8 RID: 472
	private Vector3 jmg;

	// Token: 0x040001D9 RID: 473
	private float jmh;
}
