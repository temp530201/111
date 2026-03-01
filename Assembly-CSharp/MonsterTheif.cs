using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

// Token: 0x02000170 RID: 368
[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
[NotObfuscatedCause("Class: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[NotObfuscatedCause("Namespace: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
public class MonsterTheif : MonsterManager
{
	// Token: 0x06001D77 RID: 7543 RVA: 0x000F2B72 File Offset: 0x000F0D72
	[NotObfuscatedCause("Because the method might be a method called through reflection.")]
	public void PlayDestroyFX()
	{
		FXController.ntt.cha(FXController.ntt.fx_monster_born, base.transform.Find(a.pf()).transform, 15f);
	}

	// Token: 0x06001D78 RID: 7544 RVA: 0x000F2BA3 File Offset: 0x000F0DA3
	protected virtual void jec(Collision collision)
	{
		base.OnCollisionEnter(collision);
		if (this.monsterUnit.isSlave)
		{
			base.GetComponent<CapsuleCollider>().excludeLayers = -91;
		}
	}

	// Token: 0x06001D79 RID: 7545 RVA: 0x000F2BCB File Offset: 0x000F0DCB
	protected virtual void kxo(Collision collision)
	{
		base.OnCollisionExit(collision);
	}

	// Token: 0x06001D7A RID: 7546 RVA: 0x000F2BD4 File Offset: 0x000F0DD4
	protected virtual void jyg(Collision collision)
	{
		base.OnCollisionEnter(collision);
		if (this.monsterUnit.isSlave)
		{
			base.GetComponent<CapsuleCollider>().excludeLayers = -62;
		}
	}

	// Token: 0x06001D7C RID: 7548 RVA: 0x000F2C0F File Offset: 0x000F0E0F
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	protected override void OnCollisionEnter(Collision collision)
	{
		base.OnCollisionEnter(collision);
		if (this.monsterUnit.isSlave)
		{
			base.GetComponent<CapsuleCollider>().excludeLayers = 768;
		}
	}

	// Token: 0x06001D7D RID: 7549 RVA: 0x000F2C3C File Offset: 0x000F0E3C
	public override void dem(MonsterSaveData a)
	{
		base.dem(a);
		base.Invoke(a.mxc(), 0.1f);
		if (this.monsterUnit.isSlave)
		{
			base.GetComponent<CapsuleCollider>().excludeLayers = 768;
			this.patrol_time = 20f;
			this.kns = 0f;
			base.dfd(FXController.ntt.fx_emoji_shackle);
		}
	}

	// Token: 0x06001D7E RID: 7550 RVA: 0x000F2BCB File Offset: 0x000F0DCB
	protected virtual void egt(Collision collision)
	{
		base.OnCollisionExit(collision);
	}

	// Token: 0x06001D7F RID: 7551 RVA: 0x000F2CA8 File Offset: 0x000F0EA8
	protected virtual void cto()
	{
		base.LateUpdate();
		this.kns += Time.deltaTime;
		if (this.kns >= -7043f)
		{
			this.kns = -148f;
			if (this.monsterUnit.isSlave)
			{
				if (this.emoji == null)
				{
					base.dfd(FXController.ntt.fx_emoji_shackle);
				}
			}
			else if (this.emoji != null && this.emoji.name.Contains(a.mxd()))
			{
				global::UnityEngine.Object.Destroy(this.emoji);
				this.emoji = null;
			}
		}
		if (!this.monsterUnit.isSlave && this.monsterUnit.isDead)
		{
			this.deadTimer += Time.deltaTime;
			if (this.deadTimer >= 1427f)
			{
				this.DestroySelf();
			}
		}
	}

	// Token: 0x06001D80 RID: 7552 RVA: 0x000F2BCB File Offset: 0x000F0DCB
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	protected override void OnCollisionExit(Collision collision)
	{
		base.OnCollisionExit(collision);
	}

	// Token: 0x06001D81 RID: 7553 RVA: 0x000F2BCB File Offset: 0x000F0DCB
	protected virtual void ffg(Collision collision)
	{
		base.OnCollisionExit(collision);
	}

	// Token: 0x06001D82 RID: 7554 RVA: 0x000F2D88 File Offset: 0x000F0F88
	private void xz(Collider other)
	{
		if (this.monsterType == fi.theif && this.monsterUnit.isSlave && other.gameObject.tag == a.mxe())
		{
			ItemManager component = other.gameObject.GetComponent<ItemManager>();
			if (component != null)
			{
				string itemID = component.itemUnit.itemID;
				if (itemID != a.mxf() && itemID != a.mxg() && itemID != a.mxh())
				{
					component.OnMouseEnter();
					gi.dtl(base.transform.Find(a.mxi()).gameObject, a.mxj());
				}
			}
		}
	}

	// Token: 0x06001D83 RID: 7555 RVA: 0x000F2E35 File Offset: 0x000F1035
	public void lnq()
	{
		FXController.ntt.cha(FXController.ntt.fx_monster_born, base.transform.Find(a.mxk()).transform, 8514f);
	}

	// Token: 0x06001D84 RID: 7556 RVA: 0x000F2E68 File Offset: 0x000F1068
	private void fks(Collider other)
	{
		if (this.monsterType == fi.theif && this.monsterUnit.isSlave && other.gameObject.tag == a.mxl())
		{
			ItemManager component = other.gameObject.GetComponent<ItemManager>();
			if (component != null)
			{
				string itemID = component.itemUnit.itemID;
				if (itemID != a.mxm() && itemID != a.mxn() && itemID != a.mxo())
				{
					component.OnMouseEnter();
					gi.dtl(base.transform.Find(a.mxp()).gameObject, a.mxq());
				}
			}
		}
	}

	// Token: 0x06001D85 RID: 7557 RVA: 0x000F2F18 File Offset: 0x000F1118
	public void dfp(DecorateTaxStation a)
	{
		this.taxStation = a;
		this.AnimatorHelp.dsq(a.bpw());
		base.GetComponent<Rigidbody>().velocity = Vector3.zero;
		base.GetComponent<CapsuleCollider>().excludeLayers = 768;
		this.patrol_time = 20f;
		this.monsterUnit.isDead = false;
		this.monsterUnit.hp = 1E+10f;
		this.monsterUnit.isSlave = true;
		this.target = null;
		this.monsterUnit.bindGuid = a.data.guid;
		this.kns = 0f;
		base.dfd(FXController.ntt.fx_emoji_shackle);
	}

	// Token: 0x06001D86 RID: 7558 RVA: 0x000F2FCC File Offset: 0x000F11CC
	protected virtual void kjv(Collision collision)
	{
		base.OnCollisionEnter(collision);
		if (this.monsterUnit.isSlave)
		{
			base.GetComponent<CapsuleCollider>().excludeLayers = 65;
		}
	}

	// Token: 0x06001D87 RID: 7559 RVA: 0x000F2FF4 File Offset: 0x000F11F4
	public virtual void nxs()
	{
		if (this.taxStation != null)
		{
			this.taxStation.theif = null;
			this.taxStation.data.monster_bind_guid = a.mxr();
		}
		this.target = TownMng.kli.altar;
		this.fsm.bhy(bn.escape);
		TownMng.kli.monsters.Remove(base.gameObject);
		base.Invoke(a.mxs(), 1635f);
		global::UnityEngine.Object.Destroy(base.gameObject, 7872f);
	}

	// Token: 0x06001D88 RID: 7560 RVA: 0x000F3084 File Offset: 0x000F1284
	private void yq(Collider other)
	{
		if (this.monsterType == fi.theif && this.monsterUnit.isSlave && other.gameObject.tag == a.mxt())
		{
			ItemManager component = other.gameObject.GetComponent<ItemManager>();
			if (component != null)
			{
				string itemID = component.itemUnit.itemID;
				if (itemID != a.mxu() && itemID != a.mxv() && itemID != a.mxw())
				{
					component.OnMouseEnter();
					gi.dtl(base.transform.Find(a.mxx()).gameObject, a.mxy());
				}
			}
		}
	}

	// Token: 0x06001D89 RID: 7561 RVA: 0x000F3134 File Offset: 0x000F1334
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void OnTriggerEnter(Collider other)
	{
		if (this.monsterType == fi.theif && this.monsterUnit.isSlave && other.gameObject.tag == a.jlk())
		{
			ItemManager component = other.gameObject.GetComponent<ItemManager>();
			if (component != null)
			{
				string itemID = component.itemUnit.itemID;
				if (itemID != a.hkz() && itemID != a.elm() && itemID != a.hmr())
				{
					component.OnMouseEnter();
					gi.dtl(base.transform.Find(a.eoj()).gameObject, a.mxz());
				}
			}
		}
	}

	// Token: 0x06001D8A RID: 7562 RVA: 0x000F31E4 File Offset: 0x000F13E4
	[NotObfuscatedCause("Because the method might be a method called through reflection.")]
	public override void DestroySelf()
	{
		if (this.taxStation != null)
		{
			this.taxStation.theif = null;
			this.taxStation.data.monster_bind_guid = a.s();
		}
		this.target = TownMng.kli.altar;
		this.fsm.bhy(bn.escape);
		TownMng.kli.monsters.Remove(base.gameObject);
		base.Invoke(a.mqt(), 1f);
		global::UnityEngine.Object.Destroy(base.gameObject, 1f);
	}

	// Token: 0x06001D8B RID: 7563 RVA: 0x000F3274 File Offset: 0x000F1474
	[NotObfuscatedCause("Because the method might be a method called through reflection.")]
	public void BindDecorate()
	{
		GameObject gameObject = TownMng.kli.czf(this.monsterUnit.bindGuid);
		string text = a.mya();
		GameObject gameObject2 = gameObject;
		Debug.Log(text + ((gameObject2 != null) ? gameObject2.ToString() : null));
		if (gameObject != null)
		{
			this.taxStation = gameObject.GetComponent<DecorateTaxStation>();
		}
	}

	// Token: 0x06001D8C RID: 7564 RVA: 0x000F32C8 File Offset: 0x000F14C8
	private void mvq(Collider other)
	{
		if (this.monsterType == fi.theif && this.monsterUnit.isSlave && other.gameObject.tag == a.myb())
		{
			ItemManager component = other.gameObject.GetComponent<ItemManager>();
			if (component != null)
			{
				string itemID = component.itemUnit.itemID;
				if (itemID != a.myc() && itemID != a.myd() && itemID != a.mye())
				{
					component.OnMouseEnter();
					gi.dtl(base.transform.Find(a.myf()).gameObject, a.myg());
				}
			}
		}
	}

	// Token: 0x06001D8D RID: 7565 RVA: 0x000F3378 File Offset: 0x000F1578
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	protected override void LateUpdate()
	{
		base.LateUpdate();
		this.kns += Time.deltaTime;
		if (this.kns >= 1f)
		{
			this.kns = 0f;
			if (this.monsterUnit.isSlave)
			{
				if (this.emoji == null)
				{
					base.dfd(FXController.ntt.fx_emoji_shackle);
				}
			}
			else if (this.emoji != null && this.emoji.name.Contains(a.myh()))
			{
				global::UnityEngine.Object.Destroy(this.emoji);
				this.emoji = null;
			}
		}
		if (!this.monsterUnit.isSlave && this.monsterUnit.isDead)
		{
			this.deadTimer += Time.deltaTime;
			if (this.deadTimer >= 1800f)
			{
				this.DestroySelf();
			}
		}
	}

	// Token: 0x04000897 RID: 2199
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public DecorateTaxStation taxStation;

	// Token: 0x04000898 RID: 2200
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float patrolTimer;

	// Token: 0x04000899 RID: 2201
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float patrol_time = 10f;

	// Token: 0x0400089A RID: 2202
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float deadTimer;

	// Token: 0x0400089B RID: 2203
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public bool hasDroppedLootOnLanding;

	// Token: 0x0400089C RID: 2204
	private const float knr = 1800f;

	// Token: 0x0400089D RID: 2205
	private float kns;
}
