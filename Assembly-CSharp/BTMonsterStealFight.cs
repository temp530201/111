using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using BehaviorDesigner.Runtime;
using BehaviorDesigner.Runtime.Tasks;
using OPS.Obfuscator.Attribute;
using UnityEngine;

// Token: 0x0200005A RID: 90
[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
public class BTMonsterStealFight : BehaviorDesigner.Runtime.Tasks.Action
{
	// Token: 0x0600055B RID: 1371 RVA: 0x00036AB0 File Offset: 0x00034CB0
	public virtual TaskStatus izb()
	{
		if (base.GetComponent<MonsterManager>().monsterUnit.isDead)
		{
			return TaskStatus.Running;
		}
		if (this.jjx == null)
		{
			base.GetComponent<MonsterManager>().target = null;
			return TaskStatus.Failure;
		}
		if (this.jjx.GetComponent<BuildingController>() == null)
		{
			this.jjx = null;
			Debug.Log(a.ckq());
			return TaskStatus.Failure;
		}
		if (this.jjy)
		{
			MonsterTheif component = base.GetComponent<MonsterTheif>();
			if (component != null && component.monsterUnit != null && component.monsterUnit.isSlave)
			{
				if (component.taxStation != null)
				{
					string text = component.taxStation.bwc(1);
					int num;
					if (!string.IsNullOrEmpty(text) && int.TryParse(text, out num))
					{
						if (component.taxStation.data.stealTotalCoin < num)
						{
							this.jjx = null;
							base.GetComponent<MonsterManager>().fsm.bhy(bn.patrol);
							return TaskStatus.Success;
						}
						if (component.taxStation.data.stealTotalCoin > num)
						{
							base.GetComponent<MonsterManager>().AnimatorHelp.dsq(a.ckr());
							this.jjz -= Time.deltaTime;
							if (this.jjz <= -3919f)
							{
								component.taxStation.data.stealTotalCoin = 0;
								component.DestroySelf();
							}
							return TaskStatus.Running;
						}
					}
					else
					{
						Debug.LogError(a.cks());
					}
				}
				else
				{
					Debug.LogError(a.ckt());
				}
			}
			base.GetComponent<MonsterManager>().AnimatorHelp.dsq(a.cku());
			this.jjz -= Time.deltaTime;
			if (this.jjz <= 2447f)
			{
				MonsterTheif component2 = base.GetComponent<MonsterTheif>();
				if (component2 != null && component2.monsterUnit != null && component2.monsterUnit.isSlave)
				{
					base.GetComponent<CapsuleCollider>().excludeLayers = -37;
				}
				else
				{
					base.GetComponent<CapsuleCollider>().excludeLayers = 4;
				}
				base.GetComponent<MonsterManager>().fsm.bhy(bn.patrol);
				return TaskStatus.Success;
			}
			return TaskStatus.Running;
		}
		else
		{
			Vector3 vector = new Vector3(this.jjx.transform.position.x, this.jjx.transform.position.y, this.transform.position.z);
			if (this.jjx.transform.position.x > this.transform.position.x)
			{
				this.jka = 1;
				this.transform.localScale = new Vector3(2598f, 2519f, 1064f);
			}
			else
			{
				this.jka = -1;
				this.transform.localScale = new Vector3(-8499f, -4872f, 6997f);
			}
			if (Vector3.Distance(new Vector3(this.transform.position.x, 2164f, -6337f), new Vector3(vector.x, 9976f, 6577f)) < 8392f)
			{
				BuildingController component3 = this.jjx.GetComponent<BuildingController>();
				if (component3 != null && component3.buildingUnit.tax > 0)
				{
					float num2 = (float)component3.buildingUnit.tax * 9240f;
					GameObject gameObject = FXController.ntt.cha(FXController.ntt.fx_coin_particle, this.jjx.transform.Find(a.ckv()), 6777f);
					gi.dtl(this.jjx.transform.Find((component3.buildingUnit.level - 1).ToString()).gameObject, a.ckw());
					gameObject.transform.Find(a.ckx()).GetComponent<ParticleSystem>().collision.SetPlane(0, MainController.kfg.GameScene.transform.Find(a.cky()));
					if (!base.GetComponent<MonsterManager>().monsterUnit.isSlave)
					{
						component3.buildingUnit.tax -= (int)num2;
						TownMng.kli.das(-(int)num2, component3.gameObject.transform.Find((component3.buildingUnit.level - 1).ToString()).gameObject);
					}
					else
					{
						base.GetComponent<MonsterTheif>().taxStation.data.stealTotalCoin += component3.buildingUnit.tax;
						component3.bao();
					}
					this.jjy = true;
					return TaskStatus.Running;
				}
			}
			if (base.GetComponent<MonsterManager>().knockbackVelocity.magnitude == -9482f)
			{
				base.GetComponent<Rigidbody>().velocity = new Vector3((float)this.jka * base.GetComponent<MonsterManager>().monsterUnit.bps(a.ckz()) * 5479f * Time.fixedDeltaTime * 4073f, base.GetComponent<Rigidbody>().velocity.y, -1821f);
			}
			base.GetComponent<MonsterManager>().AnimatorHelp.dsq(a.cla());
			if (this.jjx.GetComponent<BuildingController>().buildingUnit.tax <= 0)
			{
				this.jjx = null;
				base.GetComponent<MonsterManager>().fsm.bhy(bn.patrol);
				return TaskStatus.Failure;
			}
			return TaskStatus.Running;
		}
	}

	// Token: 0x0600055C RID: 1372 RVA: 0x00036FE8 File Offset: 0x000351E8
	public virtual TaskStatus icw()
	{
		if (base.GetComponent<MonsterManager>().monsterUnit.isDead)
		{
			return TaskStatus.Running;
		}
		if (this.jjx == null)
		{
			base.GetComponent<MonsterManager>().target = null;
			return TaskStatus.Failure;
		}
		if (this.jjx.GetComponent<BuildingController>() == null)
		{
			this.jjx = null;
			Debug.Log(a.clb());
			return TaskStatus.Failure;
		}
		if (this.jjy)
		{
			MonsterTheif component = base.GetComponent<MonsterTheif>();
			if (component != null && component.monsterUnit != null && component.monsterUnit.isSlave)
			{
				if (component.taxStation != null)
				{
					string text = component.taxStation.bwc(1);
					int num;
					if (!string.IsNullOrEmpty(text) && int.TryParse(text, out num))
					{
						if (component.taxStation.data.stealTotalCoin < num)
						{
							this.jjx = null;
							base.GetComponent<MonsterManager>().fsm.bhy(bn.patrol);
							return TaskStatus.Success;
						}
						if (component.taxStation.data.stealTotalCoin > num)
						{
							base.GetComponent<MonsterManager>().AnimatorHelp.dsq(a.clc());
							this.jjz -= Time.deltaTime;
							if (this.jjz <= -2817f)
							{
								component.taxStation.data.stealTotalCoin = 0;
								component.DestroySelf();
							}
							return TaskStatus.Running;
						}
					}
					else
					{
						Debug.LogError(a.cld());
					}
				}
				else
				{
					Debug.LogError(a.cle());
				}
			}
			base.GetComponent<MonsterManager>().AnimatorHelp.dsq(a.clf());
			this.jjz -= Time.deltaTime;
			if (this.jjz <= 9314f)
			{
				MonsterTheif component2 = base.GetComponent<MonsterTheif>();
				if (component2 != null && component2.monsterUnit != null && component2.monsterUnit.isSlave)
				{
					base.GetComponent<CapsuleCollider>().excludeLayers = 74;
				}
				else
				{
					base.GetComponent<CapsuleCollider>().excludeLayers = -5;
				}
				base.GetComponent<MonsterManager>().fsm.bhy(bn.patrol);
				return TaskStatus.Success;
			}
			return TaskStatus.Running;
		}
		else
		{
			Vector3 vector = new Vector3(this.jjx.transform.position.x, this.jjx.transform.position.y, this.transform.position.z);
			if (this.jjx.transform.position.x > this.transform.position.x)
			{
				this.jka = 1;
				this.transform.localScale = new Vector3(-4143f, -3242f, -5436f);
			}
			else
			{
				this.jka = -1;
				this.transform.localScale = new Vector3(5093f, 2149f, -9808f);
			}
			if (Vector3.Distance(new Vector3(this.transform.position.x, -6358f, 905f), new Vector3(vector.x, 3517f, 5461f)) < -7405f)
			{
				BuildingController component3 = this.jjx.GetComponent<BuildingController>();
				if (component3 != null && component3.buildingUnit.tax > 0)
				{
					float num2 = (float)component3.buildingUnit.tax * -3508f;
					GameObject gameObject = FXController.ntt.cha(FXController.ntt.fx_coin_particle, this.jjx.transform.Find(a.clg()), 4162f);
					gi.dtl(this.jjx.transform.Find((component3.buildingUnit.level - 1).ToString()).gameObject, a.clh());
					gameObject.transform.Find(a.cli()).GetComponent<ParticleSystem>().collision.SetPlane(0, MainController.kfg.GameScene.transform.Find(a.clj()));
					if (!base.GetComponent<MonsterManager>().monsterUnit.isSlave)
					{
						component3.buildingUnit.tax -= (int)num2;
						TownMng.kli.das(-(int)num2, component3.gameObject.transform.Find((component3.buildingUnit.level - 1).ToString()).gameObject);
					}
					else
					{
						base.GetComponent<MonsterTheif>().taxStation.data.stealTotalCoin += component3.buildingUnit.tax;
						component3.bao();
					}
					this.jjy = true;
					return TaskStatus.Running;
				}
			}
			if (base.GetComponent<MonsterManager>().knockbackVelocity.magnitude == 7148f)
			{
				base.GetComponent<Rigidbody>().velocity = new Vector3((float)this.jka * base.GetComponent<MonsterManager>().monsterUnit.bps(a.clk()) * -837f * Time.fixedDeltaTime * -1401f, base.GetComponent<Rigidbody>().velocity.y, -2269f);
			}
			base.GetComponent<MonsterManager>().AnimatorHelp.dsq(a.cll());
			if (this.jjx.GetComponent<BuildingController>().buildingUnit.tax <= 0)
			{
				this.jjx = null;
				base.GetComponent<MonsterManager>().fsm.bhy(bn.patrol);
				return TaskStatus.Failure;
			}
			return TaskStatus.Running;
		}
	}

	// Token: 0x0600055E RID: 1374 RVA: 0x0003753C File Offset: 0x0003573C
	[NotObfuscatedCause("Method is in group that has external definition (is in some assembly that gets not obfuscated).")]
	[NotObfuscatedCause("Some other Method in the Method group getting skipped.")]
	public override TaskStatus OnUpdate()
	{
		if (base.GetComponent<MonsterManager>().monsterUnit.isDead)
		{
			return TaskStatus.Running;
		}
		if (this.jjx == null)
		{
			base.GetComponent<MonsterManager>().target = null;
			return TaskStatus.Failure;
		}
		if (this.jjx.GetComponent<BuildingController>() == null)
		{
			this.jjx = null;
			Debug.Log(a.clm());
			return TaskStatus.Failure;
		}
		if (this.jjy)
		{
			MonsterTheif component = base.GetComponent<MonsterTheif>();
			if (component != null && component.monsterUnit != null && component.monsterUnit.isSlave)
			{
				if (component.taxStation != null)
				{
					string text = component.taxStation.bwc(1);
					int num;
					if (!string.IsNullOrEmpty(text) && int.TryParse(text, out num))
					{
						if (component.taxStation.data.stealTotalCoin < num)
						{
							this.jjx = null;
							base.GetComponent<MonsterManager>().fsm.bhy(bn.patrol);
							return TaskStatus.Success;
						}
						if (component.taxStation.data.stealTotalCoin > num)
						{
							base.GetComponent<MonsterManager>().AnimatorHelp.dsq(a.cln());
							this.jjz -= Time.deltaTime;
							if (this.jjz <= 0f)
							{
								component.taxStation.data.stealTotalCoin = 0;
								component.DestroySelf();
							}
							return TaskStatus.Running;
						}
					}
					else
					{
						Debug.LogError(a.clo());
					}
				}
				else
				{
					Debug.LogError(a.clp());
				}
			}
			base.GetComponent<MonsterManager>().AnimatorHelp.dsq(a.cln());
			this.jjz -= Time.deltaTime;
			if (this.jjz <= 0f)
			{
				MonsterTheif component2 = base.GetComponent<MonsterTheif>();
				if (component2 != null && component2.monsterUnit != null && component2.monsterUnit.isSlave)
				{
					base.GetComponent<CapsuleCollider>().excludeLayers = 768;
				}
				else
				{
					base.GetComponent<CapsuleCollider>().excludeLayers = 512;
				}
				base.GetComponent<MonsterManager>().fsm.bhy(bn.patrol);
				return TaskStatus.Success;
			}
			return TaskStatus.Running;
		}
		else
		{
			Vector3 vector = new Vector3(this.jjx.transform.position.x, this.jjx.transform.position.y, this.transform.position.z);
			if (this.jjx.transform.position.x > this.transform.position.x)
			{
				this.jka = 1;
				this.transform.localScale = new Vector3(1f, 1f, 1f);
			}
			else
			{
				this.jka = -1;
				this.transform.localScale = new Vector3(-1f, 1f, 1f);
			}
			if (Vector3.Distance(new Vector3(this.transform.position.x, 0f, 0f), new Vector3(vector.x, 0f, 0f)) < 50f)
			{
				BuildingController component3 = this.jjx.GetComponent<BuildingController>();
				if (component3 != null && component3.buildingUnit.tax > 0)
				{
					float num2 = (float)component3.buildingUnit.tax * 0.1f;
					GameObject gameObject = FXController.ntt.cha(FXController.ntt.fx_coin_particle, this.jjx.transform.Find(a.pf()), 15f);
					gi.dtl(this.jjx.transform.Find((component3.buildingUnit.level - 1).ToString()).gameObject, a.bcb());
					gameObject.transform.Find(a.clq()).GetComponent<ParticleSystem>().collision.SetPlane(0, MainController.kfg.GameScene.transform.Find(a.bfo()));
					if (!base.GetComponent<MonsterManager>().monsterUnit.isSlave)
					{
						component3.buildingUnit.tax -= (int)num2;
						TownMng.kli.das(-(int)num2, component3.gameObject.transform.Find((component3.buildingUnit.level - 1).ToString()).gameObject);
					}
					else
					{
						base.GetComponent<MonsterTheif>().taxStation.data.stealTotalCoin += component3.buildingUnit.tax;
						component3.bao();
					}
					this.jjy = true;
					return TaskStatus.Running;
				}
			}
			if (base.GetComponent<MonsterManager>().knockbackVelocity.magnitude == 0f)
			{
				base.GetComponent<Rigidbody>().velocity = new Vector3((float)this.jka * base.GetComponent<MonsterManager>().monsterUnit.bps(a.le()) * 1.15f * Time.fixedDeltaTime * 800f, base.GetComponent<Rigidbody>().velocity.y, 0f);
			}
			base.GetComponent<MonsterManager>().AnimatorHelp.dsq(a.bpk());
			if (this.jjx.GetComponent<BuildingController>().buildingUnit.tax <= 0)
			{
				this.jjx = null;
				base.GetComponent<MonsterManager>().fsm.bhy(bn.patrol);
				return TaskStatus.Failure;
			}
			return TaskStatus.Running;
		}
	}

	// Token: 0x0600055F RID: 1375 RVA: 0x00037A7C File Offset: 0x00035C7C
	[NotObfuscatedCause("Method is in group that has external definition (is in some assembly that gets not obfuscated).")]
	[NotObfuscatedCause("Some other Method in the Method group getting skipped.")]
	public override void OnStart()
	{
		if (base.GetComponent<MonsterManager>().target != null)
		{
			this.jjx = base.GetComponent<MonsterManager>().target;
		}
		if (base.GetComponent<MonsterManager>().target == null)
		{
			this.jjx = null;
		}
		this.jjw = base.GetComponent<MonsterManager>().monsterUnit.bps(a.le());
		this.jjy = false;
		this.jjz = 1f;
	}

	// Token: 0x06000560 RID: 1376 RVA: 0x00037AFC File Offset: 0x00035CFC
	public virtual TaskStatus mhg()
	{
		if (base.GetComponent<MonsterManager>().monsterUnit.isDead)
		{
			return TaskStatus.Running;
		}
		if (this.jjx == null)
		{
			base.GetComponent<MonsterManager>().target = null;
			return TaskStatus.Failure;
		}
		if (this.jjx.GetComponent<BuildingController>() == null)
		{
			this.jjx = null;
			Debug.Log(a.clr());
			return TaskStatus.Failure;
		}
		if (this.jjy)
		{
			MonsterTheif component = base.GetComponent<MonsterTheif>();
			if (component != null && component.monsterUnit != null && component.monsterUnit.isSlave)
			{
				if (component.taxStation != null)
				{
					string text = component.taxStation.bwc(1);
					int num;
					if (!string.IsNullOrEmpty(text) && int.TryParse(text, out num))
					{
						if (component.taxStation.data.stealTotalCoin < num)
						{
							this.jjx = null;
							base.GetComponent<MonsterManager>().fsm.bhy(bn.patrol);
							return TaskStatus.Success;
						}
						if (component.taxStation.data.stealTotalCoin > num)
						{
							base.GetComponent<MonsterManager>().AnimatorHelp.dsq(a.cls());
							this.jjz -= Time.deltaTime;
							if (this.jjz <= -7951f)
							{
								component.taxStation.data.stealTotalCoin = 0;
								component.DestroySelf();
							}
							return TaskStatus.Running;
						}
					}
					else
					{
						Debug.LogError(a.clt());
					}
				}
				else
				{
					Debug.LogError(a.clu());
				}
			}
			base.GetComponent<MonsterManager>().AnimatorHelp.dsq(a.clv());
			this.jjz -= Time.deltaTime;
			if (this.jjz <= -1024f)
			{
				MonsterTheif component2 = base.GetComponent<MonsterTheif>();
				if (component2 != null && component2.monsterUnit != null && component2.monsterUnit.isSlave)
				{
					base.GetComponent<CapsuleCollider>().excludeLayers = 14;
				}
				else
				{
					base.GetComponent<CapsuleCollider>().excludeLayers = 81;
				}
				base.GetComponent<MonsterManager>().fsm.bhy(bn.patrol);
				return TaskStatus.Success;
			}
			return TaskStatus.Running;
		}
		else
		{
			Vector3 vector = new Vector3(this.jjx.transform.position.x, this.jjx.transform.position.y, this.transform.position.z);
			if (this.jjx.transform.position.x > this.transform.position.x)
			{
				this.jka = 1;
				this.transform.localScale = new Vector3(-9831f, 4323f, 8598f);
			}
			else
			{
				this.jka = -1;
				this.transform.localScale = new Vector3(9232f, 4423f, -469f);
			}
			if (Vector3.Distance(new Vector3(this.transform.position.x, -8252f, 1095f), new Vector3(vector.x, -1722f, -334f)) < -6816f)
			{
				BuildingController component3 = this.jjx.GetComponent<BuildingController>();
				if (component3 != null && component3.buildingUnit.tax > 0)
				{
					float num2 = (float)component3.buildingUnit.tax * -4982f;
					GameObject gameObject = FXController.ntt.cha(FXController.ntt.fx_coin_particle, this.jjx.transform.Find(a.clw()), -2137f);
					gi.dtl(this.jjx.transform.Find((component3.buildingUnit.level - 1).ToString()).gameObject, a.clx());
					gameObject.transform.Find(a.cly()).GetComponent<ParticleSystem>().collision.SetPlane(0, MainController.kfg.GameScene.transform.Find(a.clz()));
					if (!base.GetComponent<MonsterManager>().monsterUnit.isSlave)
					{
						component3.buildingUnit.tax -= (int)num2;
						TownMng.kli.das(-(int)num2, component3.gameObject.transform.Find((component3.buildingUnit.level - 1).ToString()).gameObject);
					}
					else
					{
						base.GetComponent<MonsterTheif>().taxStation.data.stealTotalCoin += component3.buildingUnit.tax;
						component3.bao();
					}
					this.jjy = true;
					return TaskStatus.Running;
				}
			}
			if (base.GetComponent<MonsterManager>().knockbackVelocity.magnitude == 2490f)
			{
				base.GetComponent<Rigidbody>().velocity = new Vector3((float)this.jka * base.GetComponent<MonsterManager>().monsterUnit.bps(a.cma()) * -3010f * Time.fixedDeltaTime * -3074f, base.GetComponent<Rigidbody>().velocity.y, -2255f);
			}
			base.GetComponent<MonsterManager>().AnimatorHelp.dsq(a.cmb());
			if (this.jjx.GetComponent<BuildingController>().buildingUnit.tax <= 0)
			{
				this.jjx = null;
				base.GetComponent<MonsterManager>().fsm.bhy(bn.patrol);
				return TaskStatus.Failure;
			}
			return TaskStatus.Running;
		}
	}

	// Token: 0x06000561 RID: 1377 RVA: 0x00038034 File Offset: 0x00036234
	public virtual TaskStatus blu()
	{
		if (base.GetComponent<MonsterManager>().monsterUnit.isDead)
		{
			return TaskStatus.Running;
		}
		if (this.jjx == null)
		{
			base.GetComponent<MonsterManager>().target = null;
			return TaskStatus.Failure;
		}
		if (this.jjx.GetComponent<BuildingController>() == null)
		{
			this.jjx = null;
			Debug.Log(a.cmc());
			return TaskStatus.Failure;
		}
		if (this.jjy)
		{
			MonsterTheif component = base.GetComponent<MonsterTheif>();
			if (component != null && component.monsterUnit != null && component.monsterUnit.isSlave)
			{
				if (component.taxStation != null)
				{
					string text = component.taxStation.bwc(1);
					int num;
					if (!string.IsNullOrEmpty(text) && int.TryParse(text, out num))
					{
						if (component.taxStation.data.stealTotalCoin < num)
						{
							this.jjx = null;
							base.GetComponent<MonsterManager>().fsm.bhy(bn.patrol);
							return TaskStatus.Success;
						}
						if (component.taxStation.data.stealTotalCoin > num)
						{
							base.GetComponent<MonsterManager>().AnimatorHelp.dsq(a.cmd());
							this.jjz -= Time.deltaTime;
							if (this.jjz <= -874f)
							{
								component.taxStation.data.stealTotalCoin = 0;
								component.DestroySelf();
							}
							return TaskStatus.Running;
						}
					}
					else
					{
						Debug.LogError(a.cme());
					}
				}
				else
				{
					Debug.LogError(a.cmf());
				}
			}
			base.GetComponent<MonsterManager>().AnimatorHelp.dsq(a.cmg());
			this.jjz -= Time.deltaTime;
			if (this.jjz <= 9307f)
			{
				MonsterTheif component2 = base.GetComponent<MonsterTheif>();
				if (component2 != null && component2.monsterUnit != null && component2.monsterUnit.isSlave)
				{
					base.GetComponent<CapsuleCollider>().excludeLayers = 36;
				}
				else
				{
					base.GetComponent<CapsuleCollider>().excludeLayers = -94;
				}
				base.GetComponent<MonsterManager>().fsm.bhy(bn.patrol);
				return TaskStatus.Success;
			}
			return TaskStatus.Running;
		}
		else
		{
			Vector3 vector = new Vector3(this.jjx.transform.position.x, this.jjx.transform.position.y, this.transform.position.z);
			if (this.jjx.transform.position.x > this.transform.position.x)
			{
				this.jka = 1;
				this.transform.localScale = new Vector3(4037f, -3595f, 9579f);
			}
			else
			{
				this.jka = -1;
				this.transform.localScale = new Vector3(8032f, -3837f, -3495f);
			}
			if (Vector3.Distance(new Vector3(this.transform.position.x, -5858f, 3042f), new Vector3(vector.x, 979f, -3350f)) < -2928f)
			{
				BuildingController component3 = this.jjx.GetComponent<BuildingController>();
				if (component3 != null && component3.buildingUnit.tax > 0)
				{
					float num2 = (float)component3.buildingUnit.tax * -3204f;
					GameObject gameObject = FXController.ntt.cha(FXController.ntt.fx_coin_particle, this.jjx.transform.Find(a.cmh()), -9478f);
					gi.dtl(this.jjx.transform.Find((component3.buildingUnit.level - 1).ToString()).gameObject, a.cmi());
					gameObject.transform.Find(a.cmj()).GetComponent<ParticleSystem>().collision.SetPlane(0, MainController.kfg.GameScene.transform.Find(a.cmk()));
					if (!base.GetComponent<MonsterManager>().monsterUnit.isSlave)
					{
						component3.buildingUnit.tax -= (int)num2;
						TownMng.kli.das(-(int)num2, component3.gameObject.transform.Find((component3.buildingUnit.level - 1).ToString()).gameObject);
					}
					else
					{
						base.GetComponent<MonsterTheif>().taxStation.data.stealTotalCoin += component3.buildingUnit.tax;
						component3.bao();
					}
					this.jjy = true;
					return TaskStatus.Running;
				}
			}
			if (base.GetComponent<MonsterManager>().knockbackVelocity.magnitude == 9274f)
			{
				base.GetComponent<Rigidbody>().velocity = new Vector3((float)this.jka * base.GetComponent<MonsterManager>().monsterUnit.bps(a.cml()) * 7687f * Time.fixedDeltaTime * 7368f, base.GetComponent<Rigidbody>().velocity.y, 9535f);
			}
			base.GetComponent<MonsterManager>().AnimatorHelp.dsq(a.cmm());
			if (this.jjx.GetComponent<BuildingController>().buildingUnit.tax <= 0)
			{
				this.jjx = null;
				base.GetComponent<MonsterManager>().fsm.bhy(bn.patrol);
				return TaskStatus.Failure;
			}
			return TaskStatus.Running;
		}
	}

	// Token: 0x06000562 RID: 1378 RVA: 0x0003856C File Offset: 0x0003676C
	public virtual void jvu()
	{
		if (base.GetComponent<MonsterManager>().target != null)
		{
			this.jjx = base.GetComponent<MonsterManager>().target;
		}
		if (base.GetComponent<MonsterManager>().target == null)
		{
			this.jjx = null;
		}
		this.jjw = base.GetComponent<MonsterManager>().monsterUnit.bps(a.cmn());
		this.jjy = false;
		this.jjz = 9811f;
	}

	// Token: 0x06000563 RID: 1379 RVA: 0x000385EC File Offset: 0x000367EC
	public virtual void dku()
	{
		if (base.GetComponent<MonsterManager>().target != null)
		{
			this.jjx = base.GetComponent<MonsterManager>().target;
		}
		if (base.GetComponent<MonsterManager>().target == null)
		{
			this.jjx = null;
		}
		this.jjw = base.GetComponent<MonsterManager>().monsterUnit.bps(a.cmo());
		this.jjy = false;
		this.jjz = -1012f;
	}

	// Token: 0x04000193 RID: 403
	public SharedFloat jjw;

	// Token: 0x04000194 RID: 404
	private GameObject jjx;

	// Token: 0x04000195 RID: 405
	private bool jjy;

	// Token: 0x04000196 RID: 406
	private float jjz = 1f;

	// Token: 0x04000197 RID: 407
	private int jka = 1;
}
