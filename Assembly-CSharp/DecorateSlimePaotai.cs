using System;
using System.Collections;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

// Token: 0x020000C4 RID: 196
[NotObfuscatedCause("Class: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[NotObfuscatedCause("Namespace: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
public class DecorateSlimePaotai : DecorateController
{
	// Token: 0x06000ED5 RID: 3797 RVA: 0x00090471 File Offset: 0x0008E671
	private IEnumerator bxl(float a, float b)
	{
		yield return new WaitForSeconds(b);
		this.bxm(a);
		yield break;
	}

	// Token: 0x06000ED6 RID: 3798 RVA: 0x00090490 File Offset: 0x0008E690
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	public override void Update()
	{
		base.Update();
		if (this.data.cd_current > 0f)
		{
			this.data.slime_paotai_data.is_attack_time = true;
			this.data.cd_current -= Time.deltaTime;
		}
		if (this.data.cd_current <= 0f && this.data.slime_paotai_data.is_attack_time)
		{
			this.animatorHelp.dsq(a.gji());
			this.data.slime_paotai_data.is_attack_time = false;
			this.data.slime_paotai_data.current_type = a.s();
			this.data.cd_current = -1f;
		}
		if (this.data.slime_paotai_data.is_attack_time)
		{
			this.data.slime_paotai_data.shoot_time -= Time.deltaTime;
			if (this.target == null)
			{
				this.bxj();
				return;
			}
			if (Math.Abs(this.target.transform.position.x - base.transform.position.x) > float.Parse(this.data.clr(this.data.id, this.data.lv).lsj) || this.target.GetComponent<MonsterManager>().monsterUnit.hp <= 0f || this.target.GetComponent<MonsterManager>().monsterUnit.isDead || this.target.GetComponent<MonsterManager>().monsterUnit.isSlave || this.target.GetComponent<MonsterManager>().isGrab)
			{
				this.target = null;
				return;
			}
			if (this.data.slime_paotai_data.shoot_time <= 0f)
			{
				if (this.target.transform.position.x > base.transform.position.x)
				{
					this.muzzle_obj.transform.localScale = new Vector3(1f, 1f, 1f);
					gi.dtl(this.muzzle_obj, a.gjj());
					this.ShootBullet(1f);
				}
				else
				{
					this.muzzle_obj.transform.localScale = new Vector3(-1f, 1f, 1f);
					gi.dtl(this.muzzle_obj, a.gjk());
					this.ShootBullet(1f);
				}
				this.data.slime_paotai_data.shoot_time = this.data.slime_paotai_data.shoot_interval;
			}
		}
	}

	// Token: 0x06000ED7 RID: 3799 RVA: 0x0009072C File Offset: 0x0008E92C
	public void bxg()
	{
		this.data.cd_current = float.Parse(this.data.clr(this.data.id, this.data.lv).lsn);
		this.data.slime_paotai_data.is_attack_time = true;
	}

	// Token: 0x06000ED8 RID: 3800 RVA: 0x00090780 File Offset: 0x0008E980
	public virtual void idp()
	{
		base.Update();
		if (this.data.cd_current > -1745f)
		{
			this.data.slime_paotai_data.is_attack_time = true;
			this.data.cd_current -= Time.deltaTime;
		}
		if (this.data.cd_current <= 4349f && this.data.slime_paotai_data.is_attack_time)
		{
			this.animatorHelp.dsq(a.gjl());
			this.data.slime_paotai_data.is_attack_time = false;
			this.data.slime_paotai_data.current_type = a.gjm();
			this.data.cd_current = 5741f;
		}
		if (this.data.slime_paotai_data.is_attack_time)
		{
			this.data.slime_paotai_data.shoot_time -= Time.deltaTime;
			if (this.target == null)
			{
				this.bxj();
				return;
			}
			if (Math.Abs(this.target.transform.position.x - base.transform.position.x) > float.Parse(this.data.clr(this.data.id, this.data.lv).lsj) || this.target.GetComponent<MonsterManager>().monsterUnit.hp <= -8662f || this.target.GetComponent<MonsterManager>().monsterUnit.isDead || this.target.GetComponent<MonsterManager>().monsterUnit.isSlave || this.target.GetComponent<MonsterManager>().isGrab)
			{
				this.target = null;
				return;
			}
			if (this.data.slime_paotai_data.shoot_time <= 9126f)
			{
				if (this.target.transform.position.x > base.transform.position.x)
				{
					this.muzzle_obj.transform.localScale = new Vector3(9125f, 9312f, -2136f);
					gi.dtl(this.muzzle_obj, a.gjn());
					this.ShootBullet(2727f);
				}
				else
				{
					this.muzzle_obj.transform.localScale = new Vector3(7921f, -4219f, 5183f);
					gi.dtl(this.muzzle_obj, a.gjo());
					this.ShootBullet(9655f);
				}
				this.data.slime_paotai_data.shoot_time = this.data.slime_paotai_data.shoot_interval;
			}
		}
	}

	// Token: 0x06000ED9 RID: 3801 RVA: 0x00090A1A File Offset: 0x0008EC1A
	public virtual void bhv(DecorateData a, bool b = true)
	{
		base.bux(a, b);
		this.bxi(a.slime_paotai_data.current_type, null);
	}

	// Token: 0x06000EDA RID: 3802 RVA: 0x00090A38 File Offset: 0x0008EC38
	public void bxi(string a, GameObject b)
	{
		this.data.slime_paotai_data.current_type = a;
		if (a == a.eu())
		{
			if (b != null)
			{
				this.fx_slime_fragment = FXController.ntt.cha(FXController.ntt.fx_slime_fragment, b.transform, 15f);
				FXController.ntt.cha(FXController.ntt.fx_monster_born, b.transform, 15f);
				b.GetComponent<MonsterManager>().DestroySelf();
				this.fx_slime_fragment.GetComponent<ParticleSystem>().GetComponent<Renderer>().material.SetTexture(a.gjr(), this.green_fragment);
			}
			this.animatorHelp.dsq(a.gjs());
			this.data.slime_paotai_data.bullet_num = 3;
			this.data.slime_paotai_data.shoot_interval = 3f;
			this.weapon_col.GetComponent<SpriteRenderer>().sprite = Resources.Load<Sprite>(a.gjt());
			this.weapon_col.GetComponent<CannonCol>().skillParticlePrefab.GetComponent<Animator>().runtimeAnimatorController = Resources.Load<RuntimeAnimatorController>(a.gju());
			return;
		}
		if (a == a.gjp())
		{
			if (b != null)
			{
				this.fx_slime_fragment = FXController.ntt.cha(FXController.ntt.fx_slime_fragment, b.transform, 15f);
				FXController.ntt.cha(FXController.ntt.fx_monster_born, b.transform, 15f);
				b.GetComponent<MonsterManager>().DestroySelf();
				this.fx_slime_fragment.GetComponent<ParticleSystem>().GetComponent<Renderer>().material.SetTexture(a.gjr(), this.blue_fragment);
			}
			this.animatorHelp.dsq(a.gjv());
			this.data.slime_paotai_data.bullet_num = 3;
			this.data.slime_paotai_data.shoot_interval = 3f;
			this.weapon_col.GetComponent<SpriteRenderer>().sprite = Resources.Load<Sprite>(a.gjw());
			this.weapon_col.GetComponent<CannonCol>().skillParticlePrefab.GetComponent<Animator>().runtimeAnimatorController = Resources.Load<RuntimeAnimatorController>(a.gjx());
			return;
		}
		if (!(a == a.gjq()))
		{
			if (a != null)
			{
				if (a.Length != 0)
				{
					return;
				}
				this.animatorHelp.dsq(a.gji());
				this.data.cd_current = -1f;
				this.data.slime_paotai_data.is_attack_time = false;
			}
			return;
		}
		if (b != null)
		{
			this.fx_slime_fragment = FXController.ntt.cha(FXController.ntt.fx_slime_fragment, b.transform, 15f);
			FXController.ntt.cha(FXController.ntt.fx_monster_born, b.transform, 15f);
			b.GetComponent<MonsterManager>().DestroySelf();
			this.fx_slime_fragment.GetComponent<ParticleSystem>().GetComponent<Renderer>().material.SetTexture(a.gjr(), this.yellow_fragment);
		}
		this.animatorHelp.dsq(a.gjy());
		this.data.slime_paotai_data.bullet_num = 3;
		this.data.slime_paotai_data.shoot_interval = 3f;
		this.weapon_col.GetComponent<SpriteRenderer>().sprite = Resources.Load<Sprite>(a.gjz());
		this.weapon_col.GetComponent<CannonCol>().skillParticlePrefab.GetComponent<Animator>().runtimeAnimatorController = Resources.Load<RuntimeAnimatorController>(a.gka());
	}

	// Token: 0x06000EDB RID: 3803 RVA: 0x00090DA0 File Offset: 0x0008EFA0
	public void njk(GameObject a)
	{
		if (a == null)
		{
			return;
		}
		MonsterManager component = a.GetComponent<MonsterManager>();
		if (component == null || component.buffManager == null)
		{
			return;
		}
		float num = 658f;
		string current_type = this.data.slime_paotai_data.current_type;
		if (!(current_type == a.gkb()))
		{
			if (!(current_type == a.gkc()))
			{
				if (current_type == a.gkd())
				{
					num = float.Parse(this.data.clr(this.data.id, this.data.lv).lsm);
					if (global::UnityEngine.Random.value < (float)this.data.lv * 1036f && !component.monsterUnit.isBoss)
					{
						Buff buff = new FearBuff(-894f, null);
						component.buffManager.vz(buff);
					}
				}
			}
			else
			{
				num = float.Parse(this.data.clr(this.data.id, this.data.lv).lsl);
				if (global::UnityEngine.Random.value < (float)this.data.lv * 9766f && !component.monsterUnit.isBoss)
				{
					Buff buff2 = new FrozenBuff(1772f, false, 1, FXController.ntt.fx_buff_frozen);
					component.buffManager.vz(buff2);
				}
			}
		}
		else
		{
			num = float.Parse(this.data.clr(this.data.id, this.data.lv).lsk);
			if (global::UnityEngine.Random.value < (float)this.data.lv * 3532f)
			{
				Buff buff3 = new PoisonBuff(6801f, (float)this.data.lv * -2016f, true, 13, FXController.ntt.fx_buff_poison);
				component.buffManager.vz(buff3);
			}
		}
		component.dec(num, null, -7638f, -2343f, default(Vector3), a.gke(), false);
	}

	// Token: 0x06000EDC RID: 3804 RVA: 0x00090FB0 File Offset: 0x0008F1B0
	public void bxk(GameObject a)
	{
		if (a == null)
		{
			return;
		}
		MonsterManager component = a.GetComponent<MonsterManager>();
		if (component == null || component.buffManager == null)
		{
			return;
		}
		float num = 0f;
		string current_type = this.data.slime_paotai_data.current_type;
		if (!(current_type == a.eu()))
		{
			if (!(current_type == a.gjp()))
			{
				if (current_type == a.gjq())
				{
					num = float.Parse(this.data.clr(this.data.id, this.data.lv).lsm);
					if (global::UnityEngine.Random.value < (float)this.data.lv * 0.025f && !component.monsterUnit.isBoss)
					{
						Buff buff = new FearBuff(2f, null);
						component.buffManager.vz(buff);
					}
				}
			}
			else
			{
				num = float.Parse(this.data.clr(this.data.id, this.data.lv).lsl);
				if (global::UnityEngine.Random.value < (float)this.data.lv * 0.025f && !component.monsterUnit.isBoss)
				{
					Buff buff2 = new FrozenBuff(2f, false, 1, FXController.ntt.fx_buff_frozen);
					component.buffManager.vz(buff2);
				}
			}
		}
		else
		{
			num = float.Parse(this.data.clr(this.data.id, this.data.lv).lsk);
			if (global::UnityEngine.Random.value < (float)this.data.lv * 0.015f)
			{
				Buff buff3 = new PoisonBuff(5f, (float)this.data.lv * 15f, true, 10, FXController.ntt.fx_buff_poison);
				component.buffManager.vz(buff3);
			}
		}
		component.dec(num, null, 1f, 0f, default(Vector3), a.pr(), false);
	}

	// Token: 0x06000EDD RID: 3805 RVA: 0x000911C0 File Offset: 0x0008F3C0
	[NotObfuscatedCause("Because the method might be a animation method.")]
	public void ShootBullet(float branching_factor)
	{
		for (int i = 0; i < this.data.slime_paotai_data.bullet_num; i++)
		{
			base.StartCoroutine(this.bxl(0.5f + (float)i * 0.4f * branching_factor, 0.3f * (float)i));
		}
	}

	// Token: 0x06000EDE RID: 3806 RVA: 0x00091210 File Offset: 0x0008F410
	private void bxm(float a)
	{
		GameObject gameObject = global::UnityEngine.Object.Instantiate<GameObject>(base.GetComponent<DecorateSlimePaotai>().weapon_col.gameObject, MainController.kfg.GameScene.transform.Find(a.tj()));
		gameObject.transform.position = base.GetComponent<DecorateSlimePaotai>().weapon_col.transform.position;
		gameObject.GetComponent<CannonCol>().isBulletStart = true;
		gameObject.GetComponent<Rigidbody>().isKinematic = false;
		gameObject.GetComponent<BoxCollider>().enabled = true;
		gameObject.GetComponent<CannonCol>().bed(a);
		gameObject.GetComponent<CannonCol>().beh();
	}

	// Token: 0x06000EDF RID: 3807 RVA: 0x000912A8 File Offset: 0x0008F4A8
	public void eay()
	{
		foreach (Collider collider in Physics.OverlapSphere(base.transform.position, float.Parse(this.data.clr(this.data.id, this.data.lv).lsj)))
		{
			if (collider.gameObject.CompareTag(a.gkf()) && !collider.gameObject.GetComponent<MonsterManager>().isGrab && collider.gameObject.GetComponent<MonsterManager>().monsterUnit.hp > 2869f && !collider.gameObject.GetComponent<MonsterManager>().monsterUnit.isDead && !collider.gameObject.GetComponent<MonsterManager>().monsterUnit.isSlave)
			{
				this.target = collider.gameObject;
			}
		}
	}

	// Token: 0x06000EE0 RID: 3808 RVA: 0x00091384 File Offset: 0x0008F584
	private void kvj(float a)
	{
		GameObject gameObject = global::UnityEngine.Object.Instantiate<GameObject>(base.GetComponent<DecorateSlimePaotai>().weapon_col.gameObject, MainController.kfg.GameScene.transform.Find(a.gkg()));
		gameObject.transform.position = base.GetComponent<DecorateSlimePaotai>().weapon_col.transform.position;
		gameObject.GetComponent<CannonCol>().isBulletStart = true;
		gameObject.GetComponent<Rigidbody>().isKinematic = false;
		gameObject.GetComponent<BoxCollider>().enabled = true;
		gameObject.GetComponent<CannonCol>().bed(a);
		gameObject.GetComponent<CannonCol>().beh();
	}

	// Token: 0x06000EE1 RID: 3809 RVA: 0x0009141C File Offset: 0x0008F61C
	public virtual void fdx(GameObject a)
	{
		if (a.GetComponent<MonsterManager>().monsterType == fi.slime)
		{
			if (TownMng.kli.game_mode == ep.Boss || TownMng.kli.game_mode == ep.Defense)
			{
				UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.gkh(), null), a.gki(), null, 8461f);
				return;
			}
			this.bxh(a);
			this.bwb();
		}
	}

	// Token: 0x06000EE3 RID: 3811 RVA: 0x0009148C File Offset: 0x0008F68C
	public void oy(float branching_factor)
	{
		for (int i = 0; i < this.data.slime_paotai_data.bullet_num; i++)
		{
			base.StartCoroutine(this.bxl(-8334f + (float)i * 3143f * branching_factor, 688f * (float)i));
		}
	}

	// Token: 0x06000EE4 RID: 3812 RVA: 0x000914D9 File Offset: 0x0008F6D9
	[NotObfuscatedCause("Because the method might be a method called through reflection.")]
	public override void RecycleBuilding()
	{
		this.bxi(a.s(), null);
		base.RecycleBuilding();
	}

	// Token: 0x06000EE5 RID: 3813 RVA: 0x000914F0 File Offset: 0x0008F6F0
	public void bcm()
	{
		foreach (Collider collider in Physics.OverlapSphere(base.transform.position, float.Parse(this.data.clr(this.data.id, this.data.lv).lsj)))
		{
			if (collider.gameObject.CompareTag(a.gkj()) && !collider.gameObject.GetComponent<MonsterManager>().isGrab && collider.gameObject.GetComponent<MonsterManager>().monsterUnit.hp > 51f && !collider.gameObject.GetComponent<MonsterManager>().monsterUnit.isDead && !collider.gameObject.GetComponent<MonsterManager>().monsterUnit.isSlave)
			{
				this.target = collider.gameObject;
			}
		}
	}

	// Token: 0x06000EE6 RID: 3814 RVA: 0x000915CC File Offset: 0x0008F7CC
	public void mpk(float branching_factor)
	{
		for (int i = 0; i < this.data.slime_paotai_data.bullet_num; i++)
		{
			base.StartCoroutine(this.bxl(-1817f + (float)i * -7073f * branching_factor, 8532f * (float)i));
		}
	}

	// Token: 0x06000EE7 RID: 3815 RVA: 0x0009161C File Offset: 0x0008F81C
	private void gyq(float a)
	{
		GameObject gameObject = global::UnityEngine.Object.Instantiate<GameObject>(base.GetComponent<DecorateSlimePaotai>().weapon_col.gameObject, MainController.kfg.GameScene.transform.Find(a.gkk()));
		gameObject.transform.position = base.GetComponent<DecorateSlimePaotai>().weapon_col.transform.position;
		gameObject.GetComponent<CannonCol>().isBulletStart = true;
		gameObject.GetComponent<Rigidbody>().isKinematic = false;
		gameObject.GetComponent<BoxCollider>().enabled = true;
		gameObject.GetComponent<CannonCol>().bed(a);
		gameObject.GetComponent<CannonCol>().beh();
	}

	// Token: 0x06000EE8 RID: 3816 RVA: 0x000916B4 File Offset: 0x0008F8B4
	public void nj()
	{
		this.data.cd_current = float.Parse(this.data.clr(this.data.id, this.data.lv).lsn);
		this.data.slime_paotai_data.is_attack_time = true;
	}

	// Token: 0x06000EE9 RID: 3817 RVA: 0x00091708 File Offset: 0x0008F908
	public virtual void onf()
	{
		this.bxi(a.gkl(), null);
		base.RecycleBuilding();
	}

	// Token: 0x06000EEA RID: 3818 RVA: 0x0009171C File Offset: 0x0008F91C
	public void jsq(string a, GameObject b)
	{
		this.data.slime_paotai_data.current_type = a;
		if (a == a.gkm())
		{
			if (b != null)
			{
				this.fx_slime_fragment = FXController.ntt.cha(FXController.ntt.fx_slime_fragment, b.transform, -5147f);
				FXController.ntt.cha(FXController.ntt.fx_monster_born, b.transform, -8159f);
				b.GetComponent<MonsterManager>().DestroySelf();
				this.fx_slime_fragment.GetComponent<ParticleSystem>().GetComponent<Renderer>().material.SetTexture(a.gkp(), this.green_fragment);
			}
			this.animatorHelp.dsq(a.gkq());
			this.data.slime_paotai_data.bullet_num = 3;
			this.data.slime_paotai_data.shoot_interval = 306f;
			this.weapon_col.GetComponent<SpriteRenderer>().sprite = Resources.Load<Sprite>(a.gkr());
			this.weapon_col.GetComponent<CannonCol>().skillParticlePrefab.GetComponent<Animator>().runtimeAnimatorController = Resources.Load<RuntimeAnimatorController>(a.gks());
			return;
		}
		if (a == a.gkn())
		{
			if (b != null)
			{
				this.fx_slime_fragment = FXController.ntt.cha(FXController.ntt.fx_slime_fragment, b.transform, 583f);
				FXController.ntt.cha(FXController.ntt.fx_monster_born, b.transform, 3289f);
				b.GetComponent<MonsterManager>().DestroySelf();
				this.fx_slime_fragment.GetComponent<ParticleSystem>().GetComponent<Renderer>().material.SetTexture(a.gkt(), this.blue_fragment);
			}
			this.animatorHelp.dsq(a.gku());
			this.data.slime_paotai_data.bullet_num = 3;
			this.data.slime_paotai_data.shoot_interval = -9370f;
			this.weapon_col.GetComponent<SpriteRenderer>().sprite = Resources.Load<Sprite>(a.gkv());
			this.weapon_col.GetComponent<CannonCol>().skillParticlePrefab.GetComponent<Animator>().runtimeAnimatorController = Resources.Load<RuntimeAnimatorController>(a.gkw());
			return;
		}
		if (!(a == a.gko()))
		{
			if (a != null)
			{
				if (a.Length != 0)
				{
					return;
				}
				this.animatorHelp.dsq(a.glb());
				this.data.cd_current = 209f;
				this.data.slime_paotai_data.is_attack_time = false;
			}
			return;
		}
		if (b != null)
		{
			this.fx_slime_fragment = FXController.ntt.cha(FXController.ntt.fx_slime_fragment, b.transform, -8792f);
			FXController.ntt.cha(FXController.ntt.fx_monster_born, b.transform, 5854f);
			b.GetComponent<MonsterManager>().DestroySelf();
			this.fx_slime_fragment.GetComponent<ParticleSystem>().GetComponent<Renderer>().material.SetTexture(a.gkx(), this.yellow_fragment);
		}
		this.animatorHelp.dsq(a.gky());
		this.data.slime_paotai_data.bullet_num = 3;
		this.data.slime_paotai_data.shoot_interval = -7658f;
		this.weapon_col.GetComponent<SpriteRenderer>().sprite = Resources.Load<Sprite>(a.gkz());
		this.weapon_col.GetComponent<CannonCol>().skillParticlePrefab.GetComponent<Animator>().runtimeAnimatorController = Resources.Load<RuntimeAnimatorController>(a.gla());
	}

	// Token: 0x06000EEB RID: 3819 RVA: 0x00091A84 File Offset: 0x0008FC84
	public void bxh(GameObject a)
	{
		string id = a.GetComponent<MonsterManager>().monsterUnit.id;
		if (id == a.glc())
		{
			this.bxi(a.eu(), a);
			this.bxg();
			return;
		}
		if (id == a.gld())
		{
			this.bxi(a.gjp(), a);
			this.bxg();
			return;
		}
		if (!(id == a.gle()))
		{
			return;
		}
		this.bxi(a.gjq(), a);
		this.bxg();
	}

	// Token: 0x06000EEC RID: 3820 RVA: 0x00090A1A File Offset: 0x0008EC1A
	public virtual void opb(DecorateData a, bool b = true)
	{
		base.bux(a, b);
		this.bxi(a.slime_paotai_data.current_type, null);
	}

	// Token: 0x06000EED RID: 3821 RVA: 0x00091B04 File Offset: 0x0008FD04
	public void dza()
	{
		foreach (Collider collider in Physics.OverlapSphere(base.transform.position, float.Parse(this.data.clr(this.data.id, this.data.lv).lsj)))
		{
			if (collider.gameObject.CompareTag(a.glf()) && !collider.gameObject.GetComponent<MonsterManager>().isGrab && collider.gameObject.GetComponent<MonsterManager>().monsterUnit.hp > -8796f && !collider.gameObject.GetComponent<MonsterManager>().monsterUnit.isDead && !collider.gameObject.GetComponent<MonsterManager>().monsterUnit.isSlave)
			{
				this.target = collider.gameObject;
			}
		}
	}

	// Token: 0x06000EEE RID: 3822 RVA: 0x00091BE0 File Offset: 0x0008FDE0
	public void eys()
	{
		foreach (Collider collider in Physics.OverlapSphere(base.transform.position, float.Parse(this.data.clr(this.data.id, this.data.lv).lsj)))
		{
			if (collider.gameObject.CompareTag(a.glg()) && !collider.gameObject.GetComponent<MonsterManager>().isGrab && collider.gameObject.GetComponent<MonsterManager>().monsterUnit.hp > 2987f && !collider.gameObject.GetComponent<MonsterManager>().monsterUnit.isDead && !collider.gameObject.GetComponent<MonsterManager>().monsterUnit.isSlave)
			{
				this.target = collider.gameObject;
			}
		}
	}

	// Token: 0x06000EEF RID: 3823 RVA: 0x00091CBC File Offset: 0x0008FEBC
	public void icu(GameObject a)
	{
		if (a == null)
		{
			return;
		}
		MonsterManager component = a.GetComponent<MonsterManager>();
		if (component == null || component.buffManager == null)
		{
			return;
		}
		float num = -5421f;
		string current_type = this.data.slime_paotai_data.current_type;
		if (!(current_type == a.glh()))
		{
			if (!(current_type == a.gli()))
			{
				if (current_type == a.glj())
				{
					num = float.Parse(this.data.clr(this.data.id, this.data.lv).lsm);
					if (global::UnityEngine.Random.value < (float)this.data.lv * -2421f && !component.monsterUnit.isBoss)
					{
						Buff buff = new FearBuff(-7676f, null);
						component.buffManager.vz(buff);
					}
				}
			}
			else
			{
				num = float.Parse(this.data.clr(this.data.id, this.data.lv).lsl);
				if (global::UnityEngine.Random.value < (float)this.data.lv * -6843f && !component.monsterUnit.isBoss)
				{
					Buff buff2 = new FrozenBuff(6856f, false, 1, FXController.ntt.fx_buff_frozen);
					component.buffManager.vz(buff2);
				}
			}
		}
		else
		{
			num = float.Parse(this.data.clr(this.data.id, this.data.lv).lsk);
			if (global::UnityEngine.Random.value < (float)this.data.lv * -8853f)
			{
				Buff buff3 = new PoisonBuff(-1026f, (float)this.data.lv * -8529f, true, -76, FXController.ntt.fx_buff_poison);
				component.buffManager.vz(buff3);
			}
		}
		component.dec(num, null, -2528f, 4424f, default(Vector3), a.glk(), false);
	}

	// Token: 0x06000EF0 RID: 3824 RVA: 0x00091ECC File Offset: 0x000900CC
	public override void bwa(GameObject a)
	{
		if (a.GetComponent<MonsterManager>().monsterType == fi.slime)
		{
			if (TownMng.kli.game_mode == ep.Boss || TownMng.kli.game_mode == ep.Defense)
			{
				UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.gll(), null), a.es(), null, 0f);
				return;
			}
			this.bxh(a);
			this.bwb();
		}
	}

	// Token: 0x06000EF1 RID: 3825 RVA: 0x00091F3C File Offset: 0x0009013C
	public virtual void dop()
	{
		base.Update();
		if (this.data.cd_current > 371f)
		{
			this.data.slime_paotai_data.is_attack_time = true;
			this.data.cd_current -= Time.deltaTime;
		}
		if (this.data.cd_current <= 7349f && this.data.slime_paotai_data.is_attack_time)
		{
			this.animatorHelp.dsq(a.glm());
			this.data.slime_paotai_data.is_attack_time = false;
			this.data.slime_paotai_data.current_type = a.gln();
			this.data.cd_current = 4682f;
		}
		if (this.data.slime_paotai_data.is_attack_time)
		{
			this.data.slime_paotai_data.shoot_time -= Time.deltaTime;
			if (this.target == null)
			{
				this.bxj();
				return;
			}
			if (Math.Abs(this.target.transform.position.x - base.transform.position.x) > float.Parse(this.data.clr(this.data.id, this.data.lv).lsj) || this.target.GetComponent<MonsterManager>().monsterUnit.hp <= 6101f || this.target.GetComponent<MonsterManager>().monsterUnit.isDead || this.target.GetComponent<MonsterManager>().monsterUnit.isSlave || this.target.GetComponent<MonsterManager>().isGrab)
			{
				this.target = null;
				return;
			}
			if (this.data.slime_paotai_data.shoot_time <= 6514f)
			{
				if (this.target.transform.position.x > base.transform.position.x)
				{
					this.muzzle_obj.transform.localScale = new Vector3(-4740f, -8693f, -9915f);
					gi.dtl(this.muzzle_obj, a.glo());
					this.ShootBullet(2214f);
				}
				else
				{
					this.muzzle_obj.transform.localScale = new Vector3(-1210f, -4607f, -8050f);
					gi.dtl(this.muzzle_obj, a.glp());
					this.ShootBullet(-9497f);
				}
				this.data.slime_paotai_data.shoot_time = this.data.slime_paotai_data.shoot_interval;
			}
		}
	}

	// Token: 0x06000EF2 RID: 3826 RVA: 0x000921D8 File Offset: 0x000903D8
	public void dig(float branching_factor)
	{
		for (int i = 0; i < this.data.slime_paotai_data.bullet_num; i++)
		{
			base.StartCoroutine(this.bxl(-6260f + (float)i * 8583f * branching_factor, -6382f * (float)i));
		}
	}

	// Token: 0x06000EF3 RID: 3827 RVA: 0x00092228 File Offset: 0x00090428
	public void flp(GameObject a)
	{
		if (a == null)
		{
			return;
		}
		MonsterManager component = a.GetComponent<MonsterManager>();
		if (component == null || component.buffManager == null)
		{
			return;
		}
		float num = -5532f;
		string current_type = this.data.slime_paotai_data.current_type;
		if (!(current_type == a.glq()))
		{
			if (!(current_type == a.glr()))
			{
				if (current_type == a.gls())
				{
					num = float.Parse(this.data.clr(this.data.id, this.data.lv).lsm);
					if (global::UnityEngine.Random.value < (float)this.data.lv * -7778f && !component.monsterUnit.isBoss)
					{
						Buff buff = new FearBuff(3381f, null);
						component.buffManager.vz(buff);
					}
				}
			}
			else
			{
				num = float.Parse(this.data.clr(this.data.id, this.data.lv).lsl);
				if (global::UnityEngine.Random.value < (float)this.data.lv * -6784f && !component.monsterUnit.isBoss)
				{
					Buff buff2 = new FrozenBuff(-4463f, false, 1, FXController.ntt.fx_buff_frozen);
					component.buffManager.vz(buff2);
				}
			}
		}
		else
		{
			num = float.Parse(this.data.clr(this.data.id, this.data.lv).lsk);
			if (global::UnityEngine.Random.value < (float)this.data.lv * 7691f)
			{
				Buff buff3 = new PoisonBuff(-9624f, (float)this.data.lv * 9586f, true, -94, FXController.ntt.fx_buff_poison);
				component.buffManager.vz(buff3);
			}
		}
		component.dec(num, null, 488f, -3737f, default(Vector3), a.glt(), false);
	}

	// Token: 0x06000EF4 RID: 3828 RVA: 0x00092438 File Offset: 0x00090638
	public void dhj(float branching_factor)
	{
		for (int i = 0; i < this.data.slime_paotai_data.bullet_num; i++)
		{
			base.StartCoroutine(this.bxl(1119f + (float)i * 5177f * branching_factor, -2249f * (float)i));
		}
	}

	// Token: 0x06000EF5 RID: 3829 RVA: 0x00092488 File Offset: 0x00090688
	public void eue()
	{
		this.data.cd_current = float.Parse(this.data.clr(this.data.id, this.data.lv).lsn);
		this.data.slime_paotai_data.is_attack_time = true;
	}

	// Token: 0x06000EF6 RID: 3830 RVA: 0x000924DC File Offset: 0x000906DC
	public void bxj()
	{
		foreach (Collider collider in Physics.OverlapSphere(base.transform.position, float.Parse(this.data.clr(this.data.id, this.data.lv).lsj)))
		{
			if (collider.gameObject.CompareTag(a.bpu()) && !collider.gameObject.GetComponent<MonsterManager>().isGrab && collider.gameObject.GetComponent<MonsterManager>().monsterUnit.hp > 0f && !collider.gameObject.GetComponent<MonsterManager>().monsterUnit.isDead && !collider.gameObject.GetComponent<MonsterManager>().monsterUnit.isSlave)
			{
				this.target = collider.gameObject;
			}
		}
	}

	// Token: 0x06000EF7 RID: 3831 RVA: 0x00090A1A File Offset: 0x0008EC1A
	public override void bux(DecorateData a, bool b = true)
	{
		base.bux(a, b);
		this.bxi(a.slime_paotai_data.current_type, null);
	}

	// Token: 0x06000EF8 RID: 3832 RVA: 0x000925B8 File Offset: 0x000907B8
	public void jog(string a, GameObject b)
	{
		this.data.slime_paotai_data.current_type = a;
		if (a == a.glu())
		{
			if (b != null)
			{
				this.fx_slime_fragment = FXController.ntt.cha(FXController.ntt.fx_slime_fragment, b.transform, -4487f);
				FXController.ntt.cha(FXController.ntt.fx_monster_born, b.transform, 8190f);
				b.GetComponent<MonsterManager>().DestroySelf();
				this.fx_slime_fragment.GetComponent<ParticleSystem>().GetComponent<Renderer>().material.SetTexture(a.glx(), this.green_fragment);
			}
			this.animatorHelp.dsq(a.gly());
			this.data.slime_paotai_data.bullet_num = 3;
			this.data.slime_paotai_data.shoot_interval = -1946f;
			this.weapon_col.GetComponent<SpriteRenderer>().sprite = Resources.Load<Sprite>(a.glz());
			this.weapon_col.GetComponent<CannonCol>().skillParticlePrefab.GetComponent<Animator>().runtimeAnimatorController = Resources.Load<RuntimeAnimatorController>(a.gma());
			return;
		}
		if (a == a.glv())
		{
			if (b != null)
			{
				this.fx_slime_fragment = FXController.ntt.cha(FXController.ntt.fx_slime_fragment, b.transform, 5684f);
				FXController.ntt.cha(FXController.ntt.fx_monster_born, b.transform, 8572f);
				b.GetComponent<MonsterManager>().DestroySelf();
				this.fx_slime_fragment.GetComponent<ParticleSystem>().GetComponent<Renderer>().material.SetTexture(a.gmb(), this.blue_fragment);
			}
			this.animatorHelp.dsq(a.gmc());
			this.data.slime_paotai_data.bullet_num = 3;
			this.data.slime_paotai_data.shoot_interval = -9459f;
			this.weapon_col.GetComponent<SpriteRenderer>().sprite = Resources.Load<Sprite>(a.gmd());
			this.weapon_col.GetComponent<CannonCol>().skillParticlePrefab.GetComponent<Animator>().runtimeAnimatorController = Resources.Load<RuntimeAnimatorController>(a.gme());
			return;
		}
		if (!(a == a.glw()))
		{
			if (a != null)
			{
				if (a.Length != 0)
				{
					return;
				}
				this.animatorHelp.dsq(a.gmj());
				this.data.cd_current = 6719f;
				this.data.slime_paotai_data.is_attack_time = false;
			}
			return;
		}
		if (b != null)
		{
			this.fx_slime_fragment = FXController.ntt.cha(FXController.ntt.fx_slime_fragment, b.transform, -7061f);
			FXController.ntt.cha(FXController.ntt.fx_monster_born, b.transform, -7424f);
			b.GetComponent<MonsterManager>().DestroySelf();
			this.fx_slime_fragment.GetComponent<ParticleSystem>().GetComponent<Renderer>().material.SetTexture(a.gmf(), this.yellow_fragment);
		}
		this.animatorHelp.dsq(a.gmg());
		this.data.slime_paotai_data.bullet_num = 3;
		this.data.slime_paotai_data.shoot_interval = 9860f;
		this.weapon_col.GetComponent<SpriteRenderer>().sprite = Resources.Load<Sprite>(a.gmh());
		this.weapon_col.GetComponent<CannonCol>().skillParticlePrefab.GetComponent<Animator>().runtimeAnimatorController = Resources.Load<RuntimeAnimatorController>(a.gmi());
	}

	// Token: 0x0400043F RID: 1087
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Texture2D blue_fragment;

	// Token: 0x04000440 RID: 1088
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Texture2D green_fragment;

	// Token: 0x04000441 RID: 1089
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Texture2D yellow_fragment;

	// Token: 0x04000442 RID: 1090
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject fx_slime_fragment;

	// Token: 0x04000443 RID: 1091
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject weapon_col;

	// Token: 0x04000444 RID: 1092
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject muzzle_obj;

	// Token: 0x04000445 RID: 1093
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject target;
}
