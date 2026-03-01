using System;
using System.Collections;
using System.Runtime.CompilerServices;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

// Token: 0x020000A7 RID: 167
[NotObfuscatedCause("Class: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[NotObfuscatedCause("Namespace: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
public class MinionManager : MonoBehaviour
{
	// Token: 0x06000B6B RID: 2923 RVA: 0x0007F694 File Offset: 0x0007D894
	private void oow()
	{
		if (this.AnimatorHelp != null)
		{
			this.AnimatorHelp.dsv(a.fob(), new Action(this.bsb), true);
			return;
		}
		this.brw(a.foc());
		base.Invoke(a.fod(), -5862f);
	}

	// Token: 0x06000B6C RID: 2924 RVA: 0x0007F6E8 File Offset: 0x0007D8E8
	public void brd(float a, float b, HeroManager c)
	{
		this.minionUnit = new MinionUnit();
		this.minionUnit.bqu(a, b);
		this.hero = c;
		this.jww = global::UnityEngine.Random.Range(30f, 60f);
		if (this.animator == null)
		{
			this.animator = base.GetComponent<Animator>();
		}
		if (this.AnimatorHelp == null)
		{
			this.AnimatorHelp = base.gameObject.dun<AnimatorUtil>();
		}
		if (this.AnimatorHelp.krl == null)
		{
			this.AnimatorHelp.krl = this.animator;
		}
		if (this.jwu == null)
		{
			Transform transform = base.transform.Find(a.foe());
			if (transform != null)
			{
				this.jwu = transform.GetComponent<SpriteRenderer>();
			}
		}
		if (this.weapon_col != null && this.weapon_col.GetComponent<MinionWeaponCol>() != null)
		{
			this.weapon_col.GetComponent<MinionWeaponCol>().minionObj = base.gameObject;
		}
		this.moveTimeoutTimer = this.moveTimeoutDuration;
		this.jwx = true;
		this.currentState = cm.Born;
		base.StartCoroutine(this.bre());
		base.StartCoroutine(this.brh());
	}

	// Token: 0x06000B6D RID: 2925 RVA: 0x0007F825 File Offset: 0x0007DA25
	private IEnumerator bre()
	{
		this.brf();
		yield return new WaitForSeconds(this.lifeTime);
		this.currentState = cm.Dead;
		yield return new WaitForSeconds(0.2f);
		this.brg();
		yield break;
	}

	// Token: 0x06000B6E RID: 2926 RVA: 0x0007F834 File Offset: 0x0007DA34
	[NotObfuscatedCause("Because the method might be a method called through reflection.")]
	private void OnBornAnimationComplete()
	{
		this.jwy = true;
		Debug.Log(a.fof());
	}

	// Token: 0x06000B6F RID: 2927 RVA: 0x0007F848 File Offset: 0x0007DA48
	private bool brr()
	{
		MonsterManager monsterManager;
		HeroManager heroManager;
		return !(this.target == null) && (!this.target.TryGetComponent<MonsterManager>(out monsterManager) || !monsterManager.monsterUnit.isDead) && (!this.target.TryGetComponent<HeroManager>(out heroManager) || (!heroManager.heroUnit.isInHouse && !heroManager.heroUnit.isDead && !heroManager.isGrab && !heroManager.heroUnit.isInAltar && !heroManager.heroUnit.isWaitToRegister && !heroManager.heroUnit.isChild));
	}

	// Token: 0x06000B70 RID: 2928 RVA: 0x0007F8DE File Offset: 0x0007DADE
	private void oiv()
	{
		this.jwy = true;
		Debug.Log(a.fog());
	}

	// Token: 0x06000B71 RID: 2929 RVA: 0x0007F8F4 File Offset: 0x0007DAF4
	private void orm()
	{
		if (!this.jwx)
		{
			Debug.LogWarning(a.foh());
		}
		if (this.minion_img == null)
		{
			this.minion_img = base.transform.Find(a.foi());
		}
		Transform transform = base.transform.Find(a.foj());
		if (transform != null)
		{
			this.jwu = transform.GetComponent<SpriteRenderer>();
		}
		if (this.AnimatorHelp == null)
		{
			this.AnimatorHelp = base.gameObject.dun<AnimatorUtil>();
			if (this.AnimatorHelp.krl == null)
			{
				this.AnimatorHelp.krl = base.GetComponent<Animator>();
			}
		}
		if (this.weapon_col == null)
		{
			this.weapon_col = base.GetComponentInChildren<Collider>();
		}
		if (this.jwz == null)
		{
			this.jwz = base.GetComponent<Rigidbody>();
		}
		this.attackRange = global::UnityEngine.Random.Range(-802f, -2778f);
		this.jwv = base.transform.Find(a.fok()).GetComponent<SpriteRenderer>().material;
	}

	// Token: 0x06000B72 RID: 2930 RVA: 0x0007FA09 File Offset: 0x0007DC09
	private IEnumerator brh()
	{
		while (this.currentState != cm.Dead)
		{
			yield return new WaitForSeconds(0.1f);
			if (this.hero == null)
			{
				this.currentState = cm.Dead;
				this.brg();
				yield break;
			}
			this.target = this.bri();
			if (this.target != null && this.currentState != cm.Dead)
			{
				this.brk();
			}
			else
			{
				this.brj();
			}
		}
		yield break;
	}

	// Token: 0x06000B73 RID: 2931 RVA: 0x0007FA18 File Offset: 0x0007DC18
	private void ocp()
	{
		if (this.weapon_col != null)
		{
			this.weapon_col.GetComponent<MinionWeaponCol>().ResetTriggers();
			this.weapon_col.enabled = true;
		}
		if (this.AnimatorHelp != null)
		{
			this.AnimatorHelp.dsq(a.fol());
			this.bro();
			return;
		}
		Debug.LogError(a.fom());
	}

	// Token: 0x06000B74 RID: 2932 RVA: 0x0007FA80 File Offset: 0x0007DC80
	private void brg()
	{
		if (this.AnimatorHelp != null)
		{
			this.AnimatorHelp.dsv(a.fon(), new Action(this.bsc), true);
			return;
		}
		this.brw(a.fon());
		base.Invoke(a.foo(), 1f);
	}

	// Token: 0x06000B75 RID: 2933 RVA: 0x0007FAD4 File Offset: 0x0007DCD4
	private void dzv(string a)
	{
		if (this.AnimatorHelp != null)
		{
			this.AnimatorHelp.dsq(a);
			return;
		}
		if (this.animator != null)
		{
			this.animator.Play(a);
		}
	}

	// Token: 0x06000B76 RID: 2934 RVA: 0x0007FB0B File Offset: 0x0007DD0B
	private void hsm()
	{
		if (this.currentState == cm.Born && !this.jwy)
		{
			return;
		}
		this.brw(a.fop());
	}

	// Token: 0x06000B77 RID: 2935 RVA: 0x0007FB2C File Offset: 0x0007DD2C
	private void iky(Vector3 a, float b, bool c, float d = 1f)
	{
		if (this.jwz == null || this.currentState == cm.Dead)
		{
			return;
		}
		if (this.moveTimeoutTimer <= 3738f)
		{
			this.moveTimeoutTimer = this.moveTimeoutDuration;
		}
		if (a.x > base.transform.position.x)
		{
			this.jxa = 1;
		}
		else
		{
			this.jxa = -1;
		}
		this.jwz.velocity = new Vector3((float)this.jxa * this.moveSpeed * Time.fixedDeltaTime * 596f * d, this.jwz.velocity.y, 5570f);
		this.brs(c);
	}

	// Token: 0x06000B78 RID: 2936 RVA: 0x0007FBDB File Offset: 0x0007DDDB
	public float brn(string a)
	{
		return this.AnimatorHelp.dsz(a);
	}

	// Token: 0x06000B79 RID: 2937 RVA: 0x0007FBE9 File Offset: 0x0007DDE9
	private void kzd()
	{
		this.bry();
	}

	// Token: 0x06000B7A RID: 2938 RVA: 0x0007FBDB File Offset: 0x0007DDDB
	public float djp(string a)
	{
		return this.AnimatorHelp.dsz(a);
	}

	// Token: 0x06000B7B RID: 2939 RVA: 0x0007FBF4 File Offset: 0x0007DDF4
	public void hje(float a, GameObject b, float c = 2f, float d = 0f, Vector3 e = default(Vector3))
	{
		if (this.currentState == cm.Dead)
		{
			return;
		}
		this.minionUnit.hp -= a;
		this.bsa();
		if (this.minionUnit.hp <= -4846f)
		{
			this.currentState = cm.Dead;
			this.brg();
			return;
		}
		if (this.jwz != null)
		{
			Vector3 normalized = (base.transform.position - e).normalized;
			this.jwz.AddForce(normalized * c + Vector3.up * d, ForceMode.Impulse);
		}
	}

	// Token: 0x06000B7C RID: 2940 RVA: 0x0007FBE9 File Offset: 0x0007DDE9
	private void brx()
	{
		this.bry();
	}

	// Token: 0x06000B7D RID: 2941 RVA: 0x0007FC91 File Offset: 0x0007DE91
	[CompilerGenerated]
	private void bsb()
	{
		this.jwy = true;
	}

	// Token: 0x06000B7E RID: 2942 RVA: 0x0007FC9A File Offset: 0x0007DE9A
	private void fix()
	{
		this.jwy = true;
		Debug.Log(a.foq());
	}

	// Token: 0x06000B7F RID: 2943 RVA: 0x0007FCB0 File Offset: 0x0007DEB0
	private void itx()
	{
		if (this.AnimatorHelp != null)
		{
			this.AnimatorHelp.dsv(a.@for(), new Action(this.bsb), true);
			return;
		}
		this.brw(a.fos());
		base.Invoke(a.fot(), -845f);
	}

	// Token: 0x06000B80 RID: 2944 RVA: 0x0007FD04 File Offset: 0x0007DF04
	private void fyj(bool a)
	{
		if (this.weapon_col == null)
		{
			return;
		}
		BoxCollider boxCollider = this.weapon_col as BoxCollider;
		if (boxCollider != null)
		{
			Vector3 center = boxCollider.center;
			center.x = Mathf.Abs(center.x) * (float)(a ? 1 : (-1));
			boxCollider.center = center;
			return;
		}
		CapsuleCollider capsuleCollider = this.weapon_col as CapsuleCollider;
		if (capsuleCollider != null)
		{
			Vector3 center2 = capsuleCollider.center;
			center2.x = Mathf.Abs(center2.x) * (float)(a ? 1 : (-1));
			capsuleCollider.center = center2;
		}
	}

	// Token: 0x06000B81 RID: 2945 RVA: 0x0007FD94 File Offset: 0x0007DF94
	private void lqx()
	{
		if (this.weapon_col != null)
		{
			this.weapon_col.GetComponent<MinionWeaponCol>().ResetTriggers();
			this.weapon_col.enabled = true;
		}
		if (this.AnimatorHelp != null)
		{
			this.AnimatorHelp.dsq(a.fou());
			this.bro();
			return;
		}
		Debug.LogError(a.fov());
	}

	// Token: 0x06000B82 RID: 2946 RVA: 0x0007FDFA File Offset: 0x0007DFFA
	[NotObfuscatedCause("Because the method might be a method called through reflection.")]
	private void OnDeathAnimationComplete()
	{
		if (this.hero != null)
		{
			this.hero.minions.Remove(base.gameObject);
		}
		global::UnityEngine.Object.Destroy(base.gameObject);
	}

	// Token: 0x06000B83 RID: 2947 RVA: 0x0007FE2C File Offset: 0x0007E02C
	private void brp()
	{
		if (this.weapon_col != null)
		{
			this.weapon_col.GetComponent<MinionWeaponCol>().ResetTriggers();
			this.weapon_col.enabled = true;
		}
		if (this.AnimatorHelp != null)
		{
			this.AnimatorHelp.dsq(a.fow());
			this.bro();
			return;
		}
		Debug.LogError(a.fox());
	}

	// Token: 0x06000B84 RID: 2948 RVA: 0x0007FE94 File Offset: 0x0007E094
	private void bfp()
	{
		if (this.AnimatorHelp != null)
		{
			this.AnimatorHelp.dsv(a.foy(), new Action(this.bsb), true);
			return;
		}
		this.brw(a.foz());
		base.Invoke(a.fpa(), 6675f);
	}

	// Token: 0x06000B85 RID: 2949 RVA: 0x0007FEE8 File Offset: 0x0007E0E8
	private GameObject bri()
	{
		if (this.hero != null && this.hero.target != null)
		{
			return this.hero.target;
		}
		return null;
	}

	// Token: 0x06000B86 RID: 2950 RVA: 0x0007FF18 File Offset: 0x0007E118
	private void bru(bool a)
	{
		if (this.weapon_col == null)
		{
			return;
		}
		BoxCollider boxCollider = this.weapon_col as BoxCollider;
		if (boxCollider != null)
		{
			Vector3 center = boxCollider.center;
			center.x = Mathf.Abs(center.x) * (float)(a ? 1 : (-1));
			boxCollider.center = center;
			return;
		}
		CapsuleCollider capsuleCollider = this.weapon_col as CapsuleCollider;
		if (capsuleCollider != null)
		{
			Vector3 center2 = capsuleCollider.center;
			center2.x = Mathf.Abs(center2.x) * (float)(a ? 1 : (-1));
			capsuleCollider.center = center2;
		}
	}

	// Token: 0x06000B87 RID: 2951 RVA: 0x0007FFA8 File Offset: 0x0007E1A8
	private void mve()
	{
		if ((this.currentState == cm.Born && !this.jwy) || this.currentState == cm.Dead)
		{
			return;
		}
		this.currentState = cm.Following;
		if (Vector3.Distance(new Vector3(base.transform.position.x, -8905f, -575f), new Vector3(this.hero.transform.position.x, -7067f, -4369f)) > this.jww)
		{
			this.brl(this.hero.transform.position, this.jww, false, 4479f);
			this.brw(a.fpb());
			return;
		}
		this.brm();
		this.bry();
	}

	// Token: 0x06000B88 RID: 2952 RVA: 0x00080060 File Offset: 0x0007E260
	private void brq()
	{
		if (this.weapon_col != null)
		{
			this.weapon_col.enabled = false;
			this.weapon_col.GetComponent<MinionWeaponCol>().ResetTriggers();
		}
	}

	// Token: 0x06000B89 RID: 2953 RVA: 0x0008008C File Offset: 0x0007E28C
	public void lgs()
	{
		float num = this.brn(a.fpc());
		if (num > 1531f / this.attackSpeed)
		{
			this.AnimatorHelp.dss(num * this.attackSpeed * -884f, false);
			return;
		}
		this.AnimatorHelp.dss(-6918f, false);
	}

	// Token: 0x06000B8A RID: 2954 RVA: 0x000800E0 File Offset: 0x0007E2E0
	private void oui()
	{
		this.jwv.SetFloat(a.fpd(), 1852f);
	}

	// Token: 0x06000B8B RID: 2955 RVA: 0x000800F8 File Offset: 0x0007E2F8
	private void gll()
	{
		if (this.jwz != null && this.currentState != cm.Dead)
		{
			this.jwz.velocity = new Vector3(-2774f, this.jwz.velocity.y, 3349f);
		}
	}

	// Token: 0x06000B8C RID: 2956 RVA: 0x0007F825 File Offset: 0x0007DA25
	private IEnumerator mjn()
	{
		this.brf();
		yield return new WaitForSeconds(this.lifeTime);
		this.currentState = cm.Dead;
		yield return new WaitForSeconds(0.2f);
		this.brg();
		yield break;
	}

	// Token: 0x06000B8D RID: 2957 RVA: 0x00080148 File Offset: 0x0007E348
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void OnDrawGizmosSelected()
	{
		if (this.hero != null)
		{
			Gizmos.color = Color.green;
			Gizmos.DrawWireSphere(this.hero.transform.position, this.jww);
		}
		if (this.target != null)
		{
			Gizmos.color = Color.red;
			Gizmos.DrawWireSphere(this.target.transform.position, this.attackRange);
		}
	}

	// Token: 0x06000B8E RID: 2958 RVA: 0x000801BC File Offset: 0x0007E3BC
	private void bue()
	{
		if (this.AnimatorHelp != null)
		{
			this.AnimatorHelp.dsv(a.fpe(), new Action(this.bsb), true);
			return;
		}
		this.brw(a.fpf());
		base.Invoke(a.fpg(), -6994f);
	}

	// Token: 0x06000B8F RID: 2959 RVA: 0x00080210 File Offset: 0x0007E410
	[CompilerGenerated]
	private void bsc()
	{
		this.OnDeathAnimationComplete();
	}

	// Token: 0x06000B90 RID: 2960 RVA: 0x00080218 File Offset: 0x0007E418
	private void bbc()
	{
		if ((this.currentState == cm.Born && !this.jwy) || this.currentState == cm.Dead)
		{
			return;
		}
		if (!this.brr())
		{
			this.target = null;
			this.brm();
			this.bry();
			return;
		}
		this.moveTimeoutTimer -= Time.deltaTime;
		if (this.moveTimeoutTimer <= -2193f && this.currentState != cm.Attacking)
		{
			Debug.Log(a.fph());
			this.moveTimeoutTimer = this.moveTimeoutDuration;
		}
		if (this.brv() >= this.attackRange && this.AnimatorHelp.dst() != a.fpi())
		{
			this.currentState = cm.Following;
			this.brl(this.target.transform.position, this.attackRange, true, -5357f);
			this.brw(a.fpj());
			return;
		}
		this.currentState = cm.Attacking;
		this.brm();
		this.brt();
		if (Time.time - this.lastAttackTime >= 1182f / this.attackSpeed)
		{
			this.brp();
			this.lastAttackTime = Time.time;
		}
	}

	// Token: 0x06000B91 RID: 2961 RVA: 0x00080334 File Offset: 0x0007E534
	private void jom()
	{
		if (this.weapon_col != null)
		{
			this.weapon_col.GetComponent<MinionWeaponCol>().ResetTriggers();
			this.weapon_col.enabled = true;
		}
		if (this.AnimatorHelp != null)
		{
			this.AnimatorHelp.dsq(a.fpk());
			this.bro();
			return;
		}
		Debug.LogError(a.fpl());
	}

	// Token: 0x06000B92 RID: 2962 RVA: 0x0008039A File Offset: 0x0007E59A
	[NotObfuscatedCause("Because the method might be a method called through reflection.")]
	private void ResetTakeDamageAnim()
	{
		this.jwv.SetFloat(a.evn(), 0f);
	}

	// Token: 0x06000B93 RID: 2963 RVA: 0x000803B4 File Offset: 0x0007E5B4
	private void nww()
	{
		if ((this.currentState == cm.Born && !this.jwy) || this.currentState == cm.Dead)
		{
			return;
		}
		this.currentState = cm.Following;
		if (Vector3.Distance(new Vector3(base.transform.position.x, -9417f, -6122f), new Vector3(this.hero.transform.position.x, 3561f, -2480f)) > this.jww)
		{
			this.brl(this.hero.transform.position, this.jww, false, 9298f);
			this.brw(a.fpm());
			return;
		}
		this.brm();
		this.bry();
	}

	// Token: 0x06000B94 RID: 2964 RVA: 0x0008046C File Offset: 0x0007E66C
	public void brz(float a, GameObject b, float c = 2f, float d = 0f, Vector3 e = default(Vector3))
	{
		if (this.currentState == cm.Dead)
		{
			return;
		}
		this.minionUnit.hp -= a;
		this.bsa();
		if (this.minionUnit.hp <= 0f)
		{
			this.currentState = cm.Dead;
			this.brg();
			return;
		}
		if (this.jwz != null)
		{
			Vector3 normalized = (base.transform.position - e).normalized;
			this.jwz.AddForce(normalized * c + Vector3.up * d, ForceMode.Impulse);
		}
	}

	// Token: 0x06000B95 RID: 2965 RVA: 0x0007FAD4 File Offset: 0x0007DCD4
	private void brw(string a)
	{
		if (this.AnimatorHelp != null)
		{
			this.AnimatorHelp.dsq(a);
			return;
		}
		if (this.animator != null)
		{
			this.animator.Play(a);
		}
	}

	// Token: 0x06000B96 RID: 2966 RVA: 0x0008050C File Offset: 0x0007E70C
	private void ega()
	{
		if (this.hero != null)
		{
			Gizmos.color = Color.green;
			Gizmos.DrawWireSphere(this.hero.transform.position, this.jww);
		}
		if (this.target != null)
		{
			Gizmos.color = Color.red;
			Gizmos.DrawWireSphere(this.target.transform.position, this.attackRange);
		}
	}

	// Token: 0x06000B97 RID: 2967 RVA: 0x00080580 File Offset: 0x0007E780
	public void lez(float a, GameObject b, float c = 2f, float d = 0f, Vector3 e = default(Vector3))
	{
		if (this.currentState == cm.Dead)
		{
			return;
		}
		this.minionUnit.hp -= a;
		this.bsa();
		if (this.minionUnit.hp <= -710f)
		{
			this.currentState = cm.Dead;
			this.brg();
			return;
		}
		if (this.jwz != null)
		{
			Vector3 normalized = (base.transform.position - e).normalized;
			this.jwz.AddForce(normalized * c + Vector3.up * d, ForceMode.Impulse);
		}
	}

	// Token: 0x06000B98 RID: 2968 RVA: 0x00080620 File Offset: 0x0007E820
	private bool nya()
	{
		MonsterManager monsterManager;
		HeroManager heroManager;
		return !(this.target == null) && (!this.target.TryGetComponent<MonsterManager>(out monsterManager) || !monsterManager.monsterUnit.isDead) && (!this.target.TryGetComponent<HeroManager>(out heroManager) || (!heroManager.heroUnit.isInHouse && !heroManager.heroUnit.isDead && !heroManager.isGrab && !heroManager.heroUnit.isInAltar && !heroManager.heroUnit.isWaitToRegister && !heroManager.heroUnit.isChild));
	}

	// Token: 0x06000B99 RID: 2969 RVA: 0x000806B8 File Offset: 0x0007E8B8
	public void ibw(float a, float b, HeroManager c)
	{
		this.minionUnit = new MinionUnit();
		this.minionUnit.bqu(a, b);
		this.hero = c;
		this.jww = global::UnityEngine.Random.Range(5396f, 3388f);
		if (this.animator == null)
		{
			this.animator = base.GetComponent<Animator>();
		}
		if (this.AnimatorHelp == null)
		{
			this.AnimatorHelp = base.gameObject.dun<AnimatorUtil>();
		}
		if (this.AnimatorHelp.krl == null)
		{
			this.AnimatorHelp.krl = this.animator;
		}
		if (this.jwu == null)
		{
			Transform transform = base.transform.Find(a.fpn());
			if (transform != null)
			{
				this.jwu = transform.GetComponent<SpriteRenderer>();
			}
		}
		if (this.weapon_col != null && this.weapon_col.GetComponent<MinionWeaponCol>() != null)
		{
			this.weapon_col.GetComponent<MinionWeaponCol>().minionObj = base.gameObject;
		}
		this.moveTimeoutTimer = this.moveTimeoutDuration;
		this.jwx = true;
		this.currentState = cm.Born;
		base.StartCoroutine(this.bre());
		base.StartCoroutine(this.brh());
	}

	// Token: 0x06000B9A RID: 2970 RVA: 0x000807F5 File Offset: 0x0007E9F5
	private void htc()
	{
		this.jwy = true;
		Debug.Log(a.fpo());
	}

	// Token: 0x06000B9B RID: 2971 RVA: 0x00080808 File Offset: 0x0007EA08
	private void brf()
	{
		if (this.AnimatorHelp != null)
		{
			this.AnimatorHelp.dsv(a.fpp(), new Action(this.bsb), true);
			return;
		}
		this.brw(a.fpp());
		base.Invoke(a.fpq(), 1f);
	}

	// Token: 0x06000B9C RID: 2972 RVA: 0x0008085C File Offset: 0x0007EA5C
	private void brl(Vector3 a, float b, bool c, float d = 1f)
	{
		if (this.jwz == null || this.currentState == cm.Dead)
		{
			return;
		}
		if (this.moveTimeoutTimer <= 0f)
		{
			this.moveTimeoutTimer = this.moveTimeoutDuration;
		}
		if (a.x > base.transform.position.x)
		{
			this.jxa = 1;
		}
		else
		{
			this.jxa = -1;
		}
		this.jwz.velocity = new Vector3((float)this.jxa * this.moveSpeed * Time.fixedDeltaTime * 800f * d, this.jwz.velocity.y, 0f);
		this.brs(c);
	}

	// Token: 0x06000B9D RID: 2973 RVA: 0x0008090C File Offset: 0x0007EB0C
	private void brk()
	{
		if ((this.currentState == cm.Born && !this.jwy) || this.currentState == cm.Dead)
		{
			return;
		}
		if (!this.brr())
		{
			this.target = null;
			this.brm();
			this.bry();
			return;
		}
		this.moveTimeoutTimer -= Time.deltaTime;
		if (this.moveTimeoutTimer <= 0f && this.currentState != cm.Attacking)
		{
			Debug.Log(a.fpr());
			this.moveTimeoutTimer = this.moveTimeoutDuration;
		}
		if (this.brv() >= this.attackRange && this.AnimatorHelp.dst() != a.fow())
		{
			this.currentState = cm.Following;
			this.brl(this.target.transform.position, this.attackRange, true, 1.5f);
			this.brw(a.fps());
			return;
		}
		this.currentState = cm.Attacking;
		this.brm();
		this.brt();
		if (Time.time - this.lastAttackTime >= 1f / this.attackSpeed)
		{
			this.brp();
			this.lastAttackTime = Time.time;
		}
	}

	// Token: 0x06000B9E RID: 2974 RVA: 0x00080A28 File Offset: 0x0007EC28
	private void olw()
	{
		if ((this.currentState == cm.Born && !this.jwy) || this.currentState == cm.Dead)
		{
			return;
		}
		this.currentState = cm.Following;
		if (Vector3.Distance(new Vector3(base.transform.position.x, 864f, 3197f), new Vector3(this.hero.transform.position.x, 7171f, -8589f)) > this.jww)
		{
			this.brl(this.hero.transform.position, this.jww, false, 4723f);
			this.brw(a.fpt());
			return;
		}
		this.brm();
		this.bry();
	}

	// Token: 0x06000B9F RID: 2975 RVA: 0x00080AE0 File Offset: 0x0007ECE0
	private void brs(bool a)
	{
		if (this.jwu == null)
		{
			return;
		}
		bool flag;
		if (a)
		{
			flag = base.transform.position.x < this.target.transform.position.x;
		}
		else
		{
			flag = this.jxa > 0;
		}
		this.jwu.flipX = !flag;
		this.bru(flag);
	}

	// Token: 0x06000BA0 RID: 2976 RVA: 0x0007FEE8 File Offset: 0x0007E0E8
	private GameObject ogb()
	{
		if (this.hero != null && this.hero.target != null)
		{
			return this.hero.target;
		}
		return null;
	}

	// Token: 0x06000BA1 RID: 2977 RVA: 0x00080B49 File Offset: 0x0007ED49
	private void bry()
	{
		if (this.currentState == cm.Born && !this.jwy)
		{
			return;
		}
		this.brw(a.fpu());
	}

	// Token: 0x06000BA2 RID: 2978 RVA: 0x00080B68 File Offset: 0x0007ED68
	private void cky()
	{
		if ((this.currentState == cm.Born && !this.jwy) || this.currentState == cm.Dead)
		{
			return;
		}
		if (!this.brr())
		{
			this.target = null;
			this.brm();
			this.bry();
			return;
		}
		this.moveTimeoutTimer -= Time.deltaTime;
		if (this.moveTimeoutTimer <= -102f && this.currentState != cm.Attacking)
		{
			Debug.Log(a.fpv());
			this.moveTimeoutTimer = this.moveTimeoutDuration;
		}
		if (this.brv() >= this.attackRange && this.AnimatorHelp.dst() != a.fpw())
		{
			this.currentState = cm.Following;
			this.brl(this.target.transform.position, this.attackRange, true, -4539f);
			this.brw(a.fpx());
			return;
		}
		this.currentState = cm.Attacking;
		this.brm();
		this.brt();
		if (Time.time - this.lastAttackTime >= -6871f / this.attackSpeed)
		{
			this.brp();
			this.lastAttackTime = Time.time;
		}
	}

	// Token: 0x06000BA3 RID: 2979 RVA: 0x00080C84 File Offset: 0x0007EE84
	private void jpg()
	{
		if ((this.currentState == cm.Born && !this.jwy) || this.currentState == cm.Dead)
		{
			return;
		}
		if (!this.brr())
		{
			this.target = null;
			this.brm();
			this.bry();
			return;
		}
		this.moveTimeoutTimer -= Time.deltaTime;
		if (this.moveTimeoutTimer <= 4209f && this.currentState != cm.Attacking)
		{
			Debug.Log(a.fpy());
			this.moveTimeoutTimer = this.moveTimeoutDuration;
		}
		if (this.brv() >= this.attackRange && this.AnimatorHelp.dst() != a.fpz())
		{
			this.currentState = cm.Following;
			this.brl(this.target.transform.position, this.attackRange, true, 3823f);
			this.brw(a.fqa());
			return;
		}
		this.currentState = cm.Attacking;
		this.brm();
		this.brt();
		if (Time.time - this.lastAttackTime >= -9763f / this.attackSpeed)
		{
			this.brp();
			this.lastAttackTime = Time.time;
		}
	}

	// Token: 0x06000BA4 RID: 2980 RVA: 0x00080DA0 File Offset: 0x0007EFA0
	private void brj()
	{
		if ((this.currentState == cm.Born && !this.jwy) || this.currentState == cm.Dead)
		{
			return;
		}
		this.currentState = cm.Following;
		if (Vector3.Distance(new Vector3(base.transform.position.x, 0f, 0f), new Vector3(this.hero.transform.position.x, 0f, 0f)) > this.jww)
		{
			this.brl(this.hero.transform.position, this.jww, false, 1f);
			this.brw(a.fps());
			return;
		}
		this.brm();
		this.bry();
	}

	// Token: 0x06000BA5 RID: 2981 RVA: 0x00080E58 File Offset: 0x0007F058
	private void noz()
	{
		this.jwv.SetFloat(a.fqb(), 6965f);
	}

	// Token: 0x06000BA6 RID: 2982 RVA: 0x0007FBE9 File Offset: 0x0007DDE9
	private void cpn()
	{
		this.bry();
	}

	// Token: 0x06000BA7 RID: 2983 RVA: 0x00080E70 File Offset: 0x0007F070
	private void exd()
	{
		if (this.jwz != null && this.currentState != cm.Dead)
		{
			this.jwz.velocity = new Vector3(6920f, this.jwz.velocity.y, 378f);
		}
	}

	// Token: 0x06000BA8 RID: 2984 RVA: 0x00080EC0 File Offset: 0x0007F0C0
	private void hgr()
	{
		if ((this.currentState == cm.Born && !this.jwy) || this.currentState == cm.Dead)
		{
			return;
		}
		if (!this.brr())
		{
			this.target = null;
			this.brm();
			this.bry();
			return;
		}
		this.moveTimeoutTimer -= Time.deltaTime;
		if (this.moveTimeoutTimer <= -8457f && this.currentState != cm.Attacking)
		{
			Debug.Log(a.fqc());
			this.moveTimeoutTimer = this.moveTimeoutDuration;
		}
		if (this.brv() >= this.attackRange && this.AnimatorHelp.dst() != a.fqd())
		{
			this.currentState = cm.Following;
			this.brl(this.target.transform.position, this.attackRange, true, -5556f);
			this.brw(a.fqe());
			return;
		}
		this.currentState = cm.Attacking;
		this.brm();
		this.brt();
		if (Time.time - this.lastAttackTime >= 6603f / this.attackSpeed)
		{
			this.brp();
			this.lastAttackTime = Time.time;
		}
	}

	// Token: 0x06000BA9 RID: 2985 RVA: 0x0007FBDB File Offset: 0x0007DDDB
	public float gpg(string a)
	{
		return this.AnimatorHelp.dsz(a);
	}

	// Token: 0x06000BAA RID: 2986 RVA: 0x00080FDC File Offset: 0x0007F1DC
	private void mrh(bool a)
	{
		if (this.weapon_col == null)
		{
			return;
		}
		BoxCollider boxCollider = this.weapon_col as BoxCollider;
		if (boxCollider != null)
		{
			Vector3 center = boxCollider.center;
			center.x = Mathf.Abs(center.x) * (float)(a ? 1 : (-1));
			boxCollider.center = center;
			return;
		}
		CapsuleCollider capsuleCollider = this.weapon_col as CapsuleCollider;
		if (capsuleCollider != null)
		{
			Vector3 center2 = capsuleCollider.center;
			center2.x = Mathf.Abs(center2.x) * (float)(a ? 1 : (-1));
			capsuleCollider.center = center2;
		}
	}

	// Token: 0x06000BAB RID: 2987 RVA: 0x0008106C File Offset: 0x0007F26C
	public void ixy(float a, GameObject b, float c = 2f, float d = 0f, Vector3 e = default(Vector3))
	{
		if (this.currentState == cm.Dead)
		{
			return;
		}
		this.minionUnit.hp -= a;
		this.bsa();
		if (this.minionUnit.hp <= -379f)
		{
			this.currentState = cm.Dead;
			this.brg();
			return;
		}
		if (this.jwz != null)
		{
			Vector3 normalized = (base.transform.position - e).normalized;
			this.jwz.AddForce(normalized * c + Vector3.up * d, ForceMode.Impulse);
		}
	}

	// Token: 0x06000BAC RID: 2988 RVA: 0x00081109 File Offset: 0x0007F309
	private void bsa()
	{
		this.jwv.SetFloat(a.evn(), 0.8f);
		base.Invoke(a.fei(), 0.1f);
	}

	// Token: 0x06000BAD RID: 2989 RVA: 0x00081130 File Offset: 0x0007F330
	private void bvc()
	{
		if (!this.jwx)
		{
			Debug.LogWarning(a.fqf());
		}
		if (this.minion_img == null)
		{
			this.minion_img = base.transform.Find(a.fqg());
		}
		Transform transform = base.transform.Find(a.fqh());
		if (transform != null)
		{
			this.jwu = transform.GetComponent<SpriteRenderer>();
		}
		if (this.AnimatorHelp == null)
		{
			this.AnimatorHelp = base.gameObject.dun<AnimatorUtil>();
			if (this.AnimatorHelp.krl == null)
			{
				this.AnimatorHelp.krl = base.GetComponent<Animator>();
			}
		}
		if (this.weapon_col == null)
		{
			this.weapon_col = base.GetComponentInChildren<Collider>();
		}
		if (this.jwz == null)
		{
			this.jwz = base.GetComponent<Rigidbody>();
		}
		this.attackRange = global::UnityEngine.Random.Range(5243f, -3696f);
		this.jwv = base.transform.Find(a.fqi()).GetComponent<SpriteRenderer>().material;
	}

	// Token: 0x06000BAE RID: 2990 RVA: 0x00081248 File Offset: 0x0007F448
	private bool hcp()
	{
		MonsterManager monsterManager;
		HeroManager heroManager;
		return !(this.target == null) && (!this.target.TryGetComponent<MonsterManager>(out monsterManager) || !monsterManager.monsterUnit.isDead) && (!this.target.TryGetComponent<HeroManager>(out heroManager) || (!heroManager.heroUnit.isInHouse && !heroManager.heroUnit.isDead && !heroManager.isGrab && !heroManager.heroUnit.isInAltar && !heroManager.heroUnit.isWaitToRegister && !heroManager.heroUnit.isChild));
	}

	// Token: 0x06000BAF RID: 2991 RVA: 0x000812E0 File Offset: 0x0007F4E0
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Start()
	{
		if (!this.jwx)
		{
			Debug.LogWarning(a.fqj());
		}
		if (this.minion_img == null)
		{
			this.minion_img = base.transform.Find(a.fqk());
		}
		Transform transform = base.transform.Find(a.foe());
		if (transform != null)
		{
			this.jwu = transform.GetComponent<SpriteRenderer>();
		}
		if (this.AnimatorHelp == null)
		{
			this.AnimatorHelp = base.gameObject.dun<AnimatorUtil>();
			if (this.AnimatorHelp.krl == null)
			{
				this.AnimatorHelp.krl = base.GetComponent<Animator>();
			}
		}
		if (this.weapon_col == null)
		{
			this.weapon_col = base.GetComponentInChildren<Collider>();
		}
		if (this.jwz == null)
		{
			this.jwz = base.GetComponent<Rigidbody>();
		}
		this.attackRange = global::UnityEngine.Random.Range(20f, 45f);
		this.jwv = base.transform.Find(a.foe()).GetComponent<SpriteRenderer>().material;
	}

	// Token: 0x06000BB0 RID: 2992 RVA: 0x000813F8 File Offset: 0x0007F5F8
	private bool ncy()
	{
		MonsterManager monsterManager;
		HeroManager heroManager;
		return !(this.target == null) && (!this.target.TryGetComponent<MonsterManager>(out monsterManager) || !monsterManager.monsterUnit.isDead) && (!this.target.TryGetComponent<HeroManager>(out heroManager) || (!heroManager.heroUnit.isInHouse && !heroManager.heroUnit.isDead && !heroManager.isGrab && !heroManager.heroUnit.isInAltar && !heroManager.heroUnit.isWaitToRegister && !heroManager.heroUnit.isChild));
	}

	// Token: 0x06000BB1 RID: 2993 RVA: 0x00081490 File Offset: 0x0007F690
	private bool nrp()
	{
		MonsterManager monsterManager;
		HeroManager heroManager;
		return !(this.target == null) && (!this.target.TryGetComponent<MonsterManager>(out monsterManager) || !monsterManager.monsterUnit.isDead) && (!this.target.TryGetComponent<HeroManager>(out heroManager) || (!heroManager.heroUnit.isInHouse && !heroManager.heroUnit.isDead && !heroManager.isGrab && !heroManager.heroUnit.isInAltar && !heroManager.heroUnit.isWaitToRegister && !heroManager.heroUnit.isChild));
	}

	// Token: 0x06000BB2 RID: 2994 RVA: 0x00081528 File Offset: 0x0007F728
	private void brm()
	{
		if (this.jwz != null && this.currentState != cm.Dead)
		{
			this.jwz.velocity = new Vector3(0f, this.jwz.velocity.y, 0f);
		}
	}

	// Token: 0x06000BB3 RID: 2995 RVA: 0x00081576 File Offset: 0x0007F776
	private void ehi()
	{
		this.jwv.SetFloat(a.fql(), 3641f);
	}

	// Token: 0x06000BB4 RID: 2996 RVA: 0x0007FA09 File Offset: 0x0007DC09
	private IEnumerator bgb()
	{
		while (this.currentState != cm.Dead)
		{
			yield return new WaitForSeconds(0.1f);
			if (this.hero == null)
			{
				this.currentState = cm.Dead;
				this.brg();
				yield break;
			}
			this.target = this.bri();
			if (this.target != null && this.currentState != cm.Dead)
			{
				this.brk();
			}
			else
			{
				this.brj();
			}
		}
		yield break;
	}

	// Token: 0x06000BB5 RID: 2997 RVA: 0x00081590 File Offset: 0x0007F790
	public void oue(float a, float b, HeroManager c)
	{
		this.minionUnit = new MinionUnit();
		this.minionUnit.bqu(a, b);
		this.hero = c;
		this.jww = global::UnityEngine.Random.Range(-8859f, 7786f);
		if (this.animator == null)
		{
			this.animator = base.GetComponent<Animator>();
		}
		if (this.AnimatorHelp == null)
		{
			this.AnimatorHelp = base.gameObject.dun<AnimatorUtil>();
		}
		if (this.AnimatorHelp.krl == null)
		{
			this.AnimatorHelp.krl = this.animator;
		}
		if (this.jwu == null)
		{
			Transform transform = base.transform.Find(a.fqm());
			if (transform != null)
			{
				this.jwu = transform.GetComponent<SpriteRenderer>();
			}
		}
		if (this.weapon_col != null && this.weapon_col.GetComponent<MinionWeaponCol>() != null)
		{
			this.weapon_col.GetComponent<MinionWeaponCol>().minionObj = base.gameObject;
		}
		this.moveTimeoutTimer = this.moveTimeoutDuration;
		this.jwx = true;
		this.currentState = cm.Born;
		base.StartCoroutine(this.bre());
		base.StartCoroutine(this.brh());
	}

	// Token: 0x06000BB7 RID: 2999 RVA: 0x0008172C File Offset: 0x0007F92C
	private void ewv()
	{
		this.jwy = true;
		Debug.Log(a.fqn());
	}

	// Token: 0x06000BB8 RID: 3000 RVA: 0x0008173F File Offset: 0x0007F93F
	private void dbe()
	{
		if (this.currentState == cm.Born && !this.jwy)
		{
			return;
		}
		this.brw(a.fqo());
	}

	// Token: 0x06000BB9 RID: 3001 RVA: 0x00081760 File Offset: 0x0007F960
	private float brv()
	{
		if (this.target == null)
		{
			return float.MaxValue;
		}
		Vector3 vector = new Vector3(this.target.transform.position.x, this.target.transform.position.y, base.transform.position.z);
		float num = Vector3.Distance(new Vector3(base.transform.position.x, 0f, 0f), new Vector3(vector.x, 0f, 0f));
		CapsuleCollider capsuleCollider;
		if (this.target.TryGetComponent<CapsuleCollider>(out capsuleCollider))
		{
			num = num - capsuleCollider.radius + 4f;
		}
		else
		{
			num += 4f;
		}
		return num;
	}

	// Token: 0x06000BBA RID: 3002 RVA: 0x00081828 File Offset: 0x0007FA28
	public void bro()
	{
		float num = this.brn(a.fow());
		if (num > 1f / this.attackSpeed)
		{
			this.AnimatorHelp.dss(num * this.attackSpeed * 1.2f, false);
			return;
		}
		this.AnimatorHelp.dss(1f, false);
	}

	// Token: 0x06000BBB RID: 3003 RVA: 0x0007FA09 File Offset: 0x0007DC09
	private IEnumerator css()
	{
		while (this.currentState != cm.Dead)
		{
			yield return new WaitForSeconds(0.1f);
			if (this.hero == null)
			{
				this.currentState = cm.Dead;
				this.brg();
				yield break;
			}
			this.target = this.bri();
			if (this.target != null && this.currentState != cm.Dead)
			{
				this.brk();
			}
			else
			{
				this.brj();
			}
		}
		yield break;
	}

	// Token: 0x06000BBC RID: 3004 RVA: 0x0008187C File Offset: 0x0007FA7C
	public void cd(float a, float b, HeroManager c)
	{
		this.minionUnit = new MinionUnit();
		this.minionUnit.bqu(a, b);
		this.hero = c;
		this.jww = global::UnityEngine.Random.Range(-3581f, 5600f);
		if (this.animator == null)
		{
			this.animator = base.GetComponent<Animator>();
		}
		if (this.AnimatorHelp == null)
		{
			this.AnimatorHelp = base.gameObject.dun<AnimatorUtil>();
		}
		if (this.AnimatorHelp.krl == null)
		{
			this.AnimatorHelp.krl = this.animator;
		}
		if (this.jwu == null)
		{
			Transform transform = base.transform.Find(a.fqp());
			if (transform != null)
			{
				this.jwu = transform.GetComponent<SpriteRenderer>();
			}
		}
		if (this.weapon_col != null && this.weapon_col.GetComponent<MinionWeaponCol>() != null)
		{
			this.weapon_col.GetComponent<MinionWeaponCol>().minionObj = base.gameObject;
		}
		this.moveTimeoutTimer = this.moveTimeoutDuration;
		this.jwx = true;
		this.currentState = cm.Born;
		base.StartCoroutine(this.bre());
		base.StartCoroutine(this.brh());
	}

	// Token: 0x06000BBD RID: 3005 RVA: 0x000819BC File Offset: 0x0007FBBC
	public void gjf(float a, float b, HeroManager c)
	{
		this.minionUnit = new MinionUnit();
		this.minionUnit.bqu(a, b);
		this.hero = c;
		this.jww = global::UnityEngine.Random.Range(-3288f, 643f);
		if (this.animator == null)
		{
			this.animator = base.GetComponent<Animator>();
		}
		if (this.AnimatorHelp == null)
		{
			this.AnimatorHelp = base.gameObject.dun<AnimatorUtil>();
		}
		if (this.AnimatorHelp.krl == null)
		{
			this.AnimatorHelp.krl = this.animator;
		}
		if (this.jwu == null)
		{
			Transform transform = base.transform.Find(a.fqq());
			if (transform != null)
			{
				this.jwu = transform.GetComponent<SpriteRenderer>();
			}
		}
		if (this.weapon_col != null && this.weapon_col.GetComponent<MinionWeaponCol>() != null)
		{
			this.weapon_col.GetComponent<MinionWeaponCol>().minionObj = base.gameObject;
		}
		this.moveTimeoutTimer = this.moveTimeoutDuration;
		this.jwx = true;
		this.currentState = cm.Born;
		base.StartCoroutine(this.bre());
		base.StartCoroutine(this.brh());
	}

	// Token: 0x06000BBE RID: 3006 RVA: 0x00081AFC File Offset: 0x0007FCFC
	private void brt()
	{
		if (this.target != null && this.jwu != null)
		{
			bool flag = base.transform.position.x < this.target.transform.position.x;
			this.jwu.flipX = !flag;
			this.bru(flag);
		}
	}

	// Token: 0x06000BBF RID: 3007 RVA: 0x0007F825 File Offset: 0x0007DA25
	private IEnumerator zw()
	{
		this.brf();
		yield return new WaitForSeconds(this.lifeTime);
		this.currentState = cm.Dead;
		yield return new WaitForSeconds(0.2f);
		this.brg();
		yield break;
	}

	// Token: 0x06000BC0 RID: 3008 RVA: 0x00081B64 File Offset: 0x0007FD64
	private void ggu()
	{
		if (this.hero != null)
		{
			Gizmos.color = Color.green;
			Gizmos.DrawWireSphere(this.hero.transform.position, this.jww);
		}
		if (this.target != null)
		{
			Gizmos.color = Color.red;
			Gizmos.DrawWireSphere(this.target.transform.position, this.attackRange);
		}
	}

	// Token: 0x06000BC1 RID: 3009 RVA: 0x00081BD8 File Offset: 0x0007FDD8
	private void gpl()
	{
		if (this.hero != null)
		{
			Gizmos.color = Color.green;
			Gizmos.DrawWireSphere(this.hero.transform.position, this.jww);
		}
		if (this.target != null)
		{
			Gizmos.color = Color.red;
			Gizmos.DrawWireSphere(this.target.transform.position, this.attackRange);
		}
	}

	// Token: 0x040003B8 RID: 952
	[Header("Minion Settings")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public MinionUnit minionUnit;

	// Token: 0x040003B9 RID: 953
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public HeroManager hero;

	// Token: 0x040003BA RID: 954
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public cm currentState;

	// Token: 0x040003BB RID: 955
	[Header("Movement Settings")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float moveSpeed = 18f;

	// Token: 0x040003BC RID: 956
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float followDistance = 45f;

	// Token: 0x040003BD RID: 957
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float attackRange = 40f;

	// Token: 0x040003BE RID: 958
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float attackSpeed = 1f;

	// Token: 0x040003BF RID: 959
	[Header("Timing")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float lifeTime = 8f;

	// Token: 0x040003C0 RID: 960
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float lastAttackTime;

	// Token: 0x040003C1 RID: 961
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float moveTimeoutTimer;

	// Token: 0x040003C2 RID: 962
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float moveTimeoutDuration = 3f;

	// Token: 0x040003C3 RID: 963
	[Header("Animation")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Animator animator;

	// Token: 0x040003C4 RID: 964
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public AnimatorUtil AnimatorHelp;

	// Token: 0x040003C5 RID: 965
	[Header("Combat")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Collider weapon_col;

	// Token: 0x040003C6 RID: 966
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Transform minion_img;

	// Token: 0x040003C7 RID: 967
	private SpriteRenderer jwu;

	// Token: 0x040003C8 RID: 968
	private Material jwv;

	// Token: 0x040003C9 RID: 969
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject target;

	// Token: 0x040003CA RID: 970
	private float jww;

	// Token: 0x040003CB RID: 971
	private bool jwx;

	// Token: 0x040003CC RID: 972
	private bool jwy;

	// Token: 0x040003CD RID: 973
	private Rigidbody jwz;

	// Token: 0x040003CE RID: 974
	private int jxa = 1;
}
