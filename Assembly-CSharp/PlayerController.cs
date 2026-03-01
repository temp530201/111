using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Threading;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// Token: 0x02000122 RID: 290
[NotObfuscatedCause("Class: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[NotObfuscatedCause("Namespace: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
public class PlayerController : MonoBehaviour
{
	// Token: 0x1400000C RID: 12
	// (add) Token: 0x0600156A RID: 5482 RVA: 0x000B8A84 File Offset: 0x000B6C84
	// (remove) Token: 0x060015AF RID: 5551 RVA: 0x000BD008 File Offset: 0x000BB208
	[NotObfuscatedCause("Because of your defined Event obfuscation settings.")]
	[method: NotObfuscatedCause("Belonging property gets skipped: Because of your defined Event obfuscation settings.")]
	[field: NotObfuscatedCause("Belonging event gets skipped: Because of your defined Event obfuscation settings.")]
	public static event Action OnMonsterSummoned;

	// Token: 0x0600156B RID: 5483 RVA: 0x000B8AB8 File Offset: 0x000B6CB8
	private void eli(Vector3 a)
	{
		this.kgd = false;
		this.kge = 5795f;
		TownMng.kli.altar.GetComponent<cu>().yb();
		gk.dwd(this.moveTarget.GetComponent<Camera>());
		this.kgi = gk.dwe(a.jkw());
		if (this.kgi != null && this.kgi.tag == a.jkx() && this.mouseDownEgg == null)
		{
			this.kgi = this.kgi.transform.parent.gameObject;
			if (this.kgh != null && this.kgh.GetComponent<BuildingController>() != null)
			{
				this.kgh.GetComponent<BuildingController>().bbm();
				this.kgh = null;
				if (UIController.oac.pnHeroInfo.GetComponent<PnHeroInfo>().mouseEnter_interactable)
				{
					Debug.Log(a.jky());
					this.kgi.GetComponent<BuildingController>().bbp(this.mouseDownHero);
					UIController.oac.fdj();
					if (this.GrabGobj != null)
					{
						HeroManager component = this.GrabGobj.GetComponent<HeroManager>();
						if (component != null)
						{
							component.bng(true);
						}
						this.GrabGobj = null;
					}
				}
				UIController.oac.pnHeroInfo.GetComponent<PnHeroInfo>().etk();
			}
		}
		this.kgi = gk.dwe(a.jkz());
		if (this.kgi != null && this.kgi.tag == a.jla() && this.kgh != null && this.kgh.GetComponent<AltarController>() != null)
		{
			this.kgh.GetComponent<cu>().yb();
			this.kgh = null;
			if (UIController.oac.pnHeroInfo.GetComponent<PnHeroInfo>().mouseEnter_interactable && this.isMouseEnterAltar && this.GrabGobj != null && this.mouseDownHero != null && this.mouseDownHero.tag == a.jlb())
			{
				HeroManager component2 = this.GrabGobj.GetComponent<HeroManager>();
				if (component2 != null)
				{
					component2.bng(true);
				}
				this.GrabGobj = null;
				TownMng.kli.altar.GetComponent<AltarController>().yj(this.mouseDownHero);
				this.isMouseEnterAltar = false;
				this.mouseDownHero = null;
			}
			UIController.oac.pnHeroInfo.GetComponent<PnHeroInfo>().etk();
		}
		if (this.mouseEnterBuilding != null)
		{
			this.mouseEnterBuilding.GetComponent<BuildingController>().yb();
		}
		if (this.GrabGobj == null && this.mouseDownHero != null && this.mouseDownHero.tag == a.jlc())
		{
			this.mouseDownHero.GetComponent<HeroManager>().isMouseDown = false;
		}
		if (this.GrabGobj == null && this.mouseDownEgg != null && this.mouseDownEgg.tag == a.jld())
		{
			this.mouseDownEgg.GetComponent<EggManager>().isMouseDown = false;
		}
		if (this.GrabGobj == null && this.mouseDownTomb != null && this.mouseDownTomb.tag == a.jle())
		{
			this.mouseDownTomb.GetComponent<Tomb>().isMouseDown = false;
		}
		if (this.mouseEnterBuilding != null)
		{
			if (this.mouseDownEgg != null)
			{
				this.mouseEnterBuilding.GetComponent<BuildingController>().bbj(this.mouseDownEgg);
			}
			this.mouseDownHero != null;
			this.mouseEnterBuilding = null;
		}
		if (this.mouseEnterDecorate != null && this.mouseEnterDecorate.GetComponent<DecorateController>() != null)
		{
			if (this.GrabGobj != null && this.mouseDownHero != null && this.mouseEnterDecorate.GetComponent<DecorateController>() is DecorateBar)
			{
				if (UIController.oac.pnHeroInfo.GetComponent<PnHeroInfo>().mouseEnter_interactable)
				{
					DecorateBar component3 = this.mouseEnterDecorate.GetComponent<DecorateBar>();
					HeroManager component4 = this.mouseDownHero.GetComponent<HeroManager>();
					component4.bng(false);
					this.GrabGobj = null;
					this.mouseEnterDecorate.GetComponent<DecorateController>().yb();
					this.mouseEnterDecorate = null;
					UIController.oac.pnHeroInfo.GetComponent<PnHeroInfo>().etk();
					component4.bmo(component3);
					UIController.oac.fdj();
				}
				else
				{
					this.mouseEnterDecorate.GetComponent<DecorateController>().yb();
					this.mouseEnterDecorate = null;
					UIController.oac.pnHeroInfo.GetComponent<PnHeroInfo>().etk();
				}
			}
			else if (this.GrabGobj != null && this.GrabGobj.GetComponent<MonsterManager>() != null && (this.GrabGobj.GetComponent<MonsterManager>().monsterType == fi.theif || this.GrabGobj.GetComponent<MonsterManager>().monsterType == fi.slime))
			{
				this.mouseEnterDecorate.GetComponent<DecorateController>().bwa(this.GrabGobj);
				this.mouseEnterDecorate.GetComponent<DecorateController>().yb();
				this.mouseEnterDecorate = null;
			}
		}
		if (this.GrabGobj != null && this.GrabGobj.GetComponent<dg>() != null)
		{
			this.GrabGobj.GetComponent<dg>().ccx();
			this.GrabGobj = null;
		}
		if (this.GrabGobj != null && this.GrabGobj.GetComponent<EggManager>() != null)
		{
			UIController.oac.fdj();
			if (this.GrabGobj != null && this.GrabGobj.GetComponent<EggManager>().isGrab)
			{
				this.GrabGobj.GetComponent<EggManager>().bfi();
				this.GrabGobj.GetComponent<EggManager>().isMouseDown = false;
				this.GrabGobj = null;
			}
		}
		if (this.GrabGobj != null && this.GrabGobj.GetComponent<Tomb>() != null)
		{
			UIController.oac.fdj();
			if (this.GrabGobj != null && this.GrabGobj.GetComponent<Tomb>().isGrab)
			{
				this.GrabGobj.GetComponent<Tomb>().btq();
				this.GrabGobj.GetComponent<Tomb>().isMouseDown = false;
				this.GrabGobj = null;
			}
		}
		if (this.GrabGobj != null && this.GrabGobj.GetComponent<HeroManager>() != null && this.GrabGobj != null && this.GrabGobj.GetComponent<HeroManager>().isGrab)
		{
			this.GrabGobj.GetComponent<HeroManager>().bng(false);
			this.GrabGobj.GetComponent<HeroManager>().isMouseDown = false;
			this.GrabGobj = null;
		}
		this.mouseDownEgg = null;
		this.mouseDownHero = null;
		if (this.cmg())
		{
			return;
		}
		if (this.GrabGobj != null && this.GrabGobj.GetComponent<MonsterManager>() != null)
		{
			if (this.GrabGobj != null && this.GrabGobj.GetComponent<MonsterManager>().isPurchase)
			{
				if (TownMng.kli.boss_time_remain > 1831f)
				{
					UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.jlf(), null), a.jlg(), null, -592f);
					return;
				}
				if (MenuDataManager.kfu.genMonsterData.gen_count_remain > 0)
				{
					string monsterID = this.GrabGobj.GetComponent<MonsterManager>().monsterID;
					MenuDataManager.kfu.genMonsterData.gen_count_remain--;
					this.GrabGobj.GetComponent<MonsterManager>().isPurchase = false;
					GameObject gameObject = TownMng.kli.czq(monsterID, false, a.jlh());
					if (gameObject != null)
					{
						gameObject.GetComponent<MonsterManager>().isPurchase = true;
						gameObject.GetComponent<MonsterManager>().isGrab = true;
						if (this.GrabGobj != null && this.GrabGobj.GetComponent<MonsterManager>() != null && this.GrabGobj.GetComponent<Rigidbody>() != null)
						{
							this.GrabGobj.GetComponent<MonsterManager>().dfc();
							Action onMonsterSummoned = PlayerController.OnMonsterSummoned;
							if (onMonsterSummoned != null)
							{
								onMonsterSummoned();
							}
						}
						this.GrabGobj = gameObject;
						return;
					}
				}
				else
				{
					UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.jli(), null), a.jlj(), null, -4785f);
					this.cmm();
				}
				return;
			}
			else if (this.GrabGobj != null && !this.GrabGobj.GetComponent<MonsterManager>().isPurchase)
			{
				if (this.GrabGobj.GetComponent<Rigidbody>() != null)
				{
					this.GrabGobj.GetComponent<MonsterManager>().dfc();
				}
				this.GrabGobj = null;
			}
		}
	}

	// Token: 0x0600156C RID: 5484 RVA: 0x000B9388 File Offset: 0x000B7588
	private void cmh(Vector3 a)
	{
		if (this.cmg())
		{
			if (this.kgh != null)
			{
				this.kgh.GetComponent<cu>().yb();
			}
			return;
		}
		this.kgc += Time.deltaTime;
		if (this.kgc > 0.01f)
		{
			this.kgi = gk.dwg(this.moveTarget.GetComponent<Camera>(), a.jlk());
			if (this.kgi != null && this.kgi.tag == a.jlk())
			{
				this.kgi.GetComponent<ItemManager>().OnMouseEnter();
			}
		}
		if (this.kgc < 0.05f)
		{
			return;
		}
		this.kgc = 0f;
		gk.dwd(this.moveTarget.GetComponent<Camera>());
		this.kgi = gk.dwe(a.jll());
		if (this.kgi != null && this.kgi.tag == a.jll())
		{
			if (this.kgi.transform.parent.GetComponent<DecorateMagicTower>() != null)
			{
				this.kgi.transform.parent.GetComponent<DecorateMagicTower>().bwv(this.kgi);
			}
			if (this.kgi.transform.parent.GetComponent<DecorateField>() != null)
			{
				this.kgi.transform.parent.GetComponent<DecorateField>().bwm();
			}
			if (this.kgi.transform.parent.parent.GetComponent<DecorateTownBuff>() != null)
			{
				this.kgi.transform.parent.parent.GetComponent<DecorateTownBuff>().bxz(this.kgi.name);
			}
		}
		this.kgi = gk.dwe(a.jlm());
		if (this.kgi != null && this.kgi.tag == a.jlm())
		{
			TownMng.kli.altar.GetComponent<AltarController>().yc();
		}
		this.kgi = gk.dwe(a.jln());
		if (this.kgi != null && this.kgi.tag == a.jln())
		{
			this.kgi.transform.parent.GetComponent<BuildingController>().bap();
		}
		if (this.mouseDownEgg != null && this.GrabGobj != null)
		{
			this.kgi = gk.dwe(a.jln());
			if (this.kgi != null && this.kgi.tag == a.jln())
			{
				this.kgi = this.kgi.transform.parent.gameObject;
				if (this.mouseEnterBuilding != this.kgi)
				{
					if (this.mouseEnterBuilding != null)
					{
						this.mouseEnterBuilding.GetComponent<BuildingController>().bbi();
					}
					this.mouseEnterBuilding = this.kgi;
					this.mouseEnterBuilding.GetComponent<BuildingController>().bbh();
				}
			}
			else if (this.mouseEnterBuilding != null)
			{
				this.mouseEnterBuilding.GetComponent<BuildingController>().bbi();
				this.mouseEnterBuilding = null;
			}
		}
		if (this.GrabGobj != null && this.GrabGobj.GetComponent<MonsterManager>() != null && this.GrabGobj.GetComponent<MonsterManager>().monsterType == fi.theif)
		{
			this.kgi = gk.dwe(a.jlo());
			if (this.kgi != null && this.kgi.tag == a.jlo())
			{
				if (this.kgi.GetComponent<DecorateController>() is DecorateTaxStation && this.mouseEnterDecorate != this.kgi)
				{
					if (this.mouseEnterDecorate != null)
					{
						this.mouseEnterDecorate.GetComponent<DecorateController>().OnMouseExit();
					}
					this.mouseEnterDecorate = this.kgi;
					this.kgi.GetComponent<DecorateController>().OnMouseEnter();
				}
			}
			else if (this.mouseEnterDecorate != null)
			{
				this.mouseEnterDecorate.GetComponent<DecorateController>().OnMouseExit();
				this.mouseEnterDecorate = null;
			}
		}
		if (this.GrabGobj != null && this.GrabGobj.GetComponent<MonsterManager>() != null && this.GrabGobj.GetComponent<MonsterManager>().monsterType == fi.slime)
		{
			this.kgi = gk.dwe(a.jlo());
			if (this.kgi != null && this.kgi.tag == a.jlo())
			{
				Debug.Log(a.jlp() + this.kgi.name);
				string text = a.jlq();
				GameObject gameObject = this.mouseEnterDecorate;
				Debug.Log(text + ((gameObject != null) ? gameObject.ToString() : null));
				if (this.kgi.GetComponent<DecorateController>() is DecorateSlimePaotai && this.mouseEnterDecorate != this.kgi)
				{
					if (this.mouseEnterDecorate != null)
					{
						this.mouseEnterDecorate.GetComponent<DecorateController>().OnMouseExit();
					}
					this.mouseEnterDecorate = this.kgi;
					this.kgi.GetComponent<DecorateController>().OnMouseEnter();
				}
			}
			else if (this.mouseEnterDecorate != null)
			{
				this.mouseEnterDecorate.GetComponent<DecorateController>().OnMouseExit();
				this.mouseEnterDecorate = null;
			}
		}
		if (this.GrabGobj != null && this.mouseDownHero != null)
		{
			this.kgi = gk.dwe(a.jlm());
			if (this.kgi != null && this.kgi.tag == a.jlm())
			{
				if (this.kgh != this.kgi)
				{
					if (this.kgh != null)
					{
						this.kgh.GetComponent<cu>().yb();
						UIController.oac.pnHeroInfo.GetComponent<PnHeroInfo>().etk();
					}
					this.kgh = this.kgi;
					this.kgh.GetComponent<cu>().ya();
					UIController.oac.pnHeroInfo.GetComponent<PnHeroInfo>().eti();
				}
				this.isMouseEnterAltar = true;
			}
			else
			{
				if (this.kgh != null && this.kgh.GetComponent<AltarController>() != null)
				{
					Debug.Log(a.jlr() + this.kgh.gameObject.name);
					this.kgh.GetComponent<cu>().yb();
					this.kgh = null;
					UIController.oac.pnHeroInfo.GetComponent<PnHeroInfo>().etk();
				}
				TownMng.kli.altar.GetComponent<AltarController>().yb();
				this.isMouseEnterAltar = false;
			}
		}
		this.kgi = gk.dwe(a.jls());
		if (this.kgi != null && this.kgi.tag == a.jls())
		{
			this.kgi.GetComponent<Tomb>().btr();
		}
		if (this.GrabGobj != null && this.mouseDownHero != null)
		{
			this.kgi = gk.dwe(a.jlo());
			if (this.kgi != null && this.kgi.tag == a.jlo() && this.kgi.GetComponent<DecorateController>() is DecorateBar)
			{
				if (this.mouseEnterDecorate != this.kgi)
				{
					if (this.mouseEnterDecorate != null)
					{
						this.mouseEnterDecorate.GetComponent<DecorateController>().OnMouseExit();
					}
					if (this.kgh != null)
					{
						this.kgh.GetComponent<cu>().yb();
						UIController.oac.pnHeroInfo.GetComponent<PnHeroInfo>().etk();
						this.kgh = null;
					}
					this.mouseEnterDecorate = this.kgi;
					this.kgi.GetComponent<DecorateController>().OnMouseEnter();
					UIController.oac.pnHeroInfo.GetComponent<PnHeroInfo>().eti();
				}
				return;
			}
			this.kgi = gk.dwe(a.jln());
			if (this.kgi != null && this.kgi.tag == a.jln())
			{
				this.kgi = this.kgi.transform.parent.gameObject;
				if (this.kgh != this.kgi)
				{
					if (this.kgh != null)
					{
						this.kgh.GetComponent<cu>().yb();
						UIController.oac.pnHeroInfo.GetComponent<PnHeroInfo>().etk();
					}
					if (this.mouseEnterDecorate != null && this.mouseEnterDecorate.GetComponent<DecorateController>() is DecorateBar)
					{
						this.mouseEnterDecorate.GetComponent<DecorateController>().OnMouseExit();
						this.mouseEnterDecorate = null;
					}
					this.kgh = this.kgi;
					Debug.Log(a.jlt() + this.kgh.name);
					this.kgh.GetComponent<cu>().ya();
					UIController.oac.pnHeroInfo.GetComponent<PnHeroInfo>().eti();
					return;
				}
			}
			else
			{
				if (this.kgh != null && this.kgh.GetComponent<BuildingController>() != null)
				{
					this.kgh.GetComponent<cu>().yb();
					this.kgh = null;
					string text2 = a.jlu();
					GameObject gameObject2 = this.kgh;
					Debug.Log(text2 + ((gameObject2 != null) ? gameObject2.ToString() : null));
					UIController.oac.pnHeroInfo.GetComponent<PnHeroInfo>().etk();
				}
				if (this.mouseEnterDecorate != null && this.mouseEnterDecorate.GetComponent<DecorateController>() is DecorateBar)
				{
					this.mouseEnterDecorate.GetComponent<DecorateController>().OnMouseExit();
					this.mouseEnterDecorate = null;
				}
			}
		}
	}

	// Token: 0x0600156D RID: 5485 RVA: 0x000B9D88 File Offset: 0x000B7F88
	private void rg()
	{
		if (this.kgb != null)
		{
			this.kgb.OnLeftMouseSceneDown -= this.cmk;
			this.kgb.OnMiddleMouseSceneDrag -= this.cmp;
			this.kgb.OnLeftMouseBuildClick -= this.cnh;
			this.kgb.OnLeftMouseBuildDrag -= this.cni;
			this.kgb.OnLeftMouseBuildUp -= this.cnj;
			this.kgb.OnRightMouseBuildDown -= this.cnk;
			this.kgb.OnMouseSceneMove -= this.cng;
			this.kgb.OnLeftMouseSceneUp -= this.cml;
			this.kgb.OnRightMouseSceneDown -= this.cmn;
			this.kgb.OnRightMouseSceneUp -= this.cmo;
			this.kgb.OnMouseEnter -= this.cmh;
			this.kgb.OnBuildMouseEnter -= this.cnf;
			this.kgb.OnKeyDPress -= this.cmq;
			this.kgb.OnKeyEscPress -= this.cne;
			this.kgb.OnKeyGPress -= this.cmr;
			this.kgb.OnKeyAltPress -= this.cms;
			this.kgb.OnKeyAltRelease -= this.cmt;
		}
	}

	// Token: 0x0600156E RID: 5486 RVA: 0x000B9F30 File Offset: 0x000B8130
	private void cox()
	{
		if (this.kgb != null)
		{
			this.kgb.OnLeftMouseSceneDown -= this.cmk;
			this.kgb.OnMiddleMouseSceneDrag -= this.cmp;
			this.kgb.OnLeftMouseBuildClick -= this.cnh;
			this.kgb.OnLeftMouseBuildDrag -= this.cni;
			this.kgb.OnLeftMouseBuildUp -= this.cnj;
			this.kgb.OnRightMouseBuildDown -= this.cnk;
			this.kgb.OnMouseSceneMove -= this.cng;
			this.kgb.OnLeftMouseSceneUp -= this.cml;
			this.kgb.OnRightMouseSceneDown -= this.cmn;
			this.kgb.OnRightMouseSceneUp -= this.cmo;
			this.kgb.OnMouseEnter -= this.cmh;
			this.kgb.OnBuildMouseEnter -= this.cnf;
			this.kgb.OnKeyDPress -= this.cmq;
			this.kgb.OnKeyEscPress -= this.cne;
			this.kgb.OnKeyGPress -= this.cmr;
			this.kgb.OnKeyAltPress -= this.cms;
			this.kgb.OnKeyAltRelease -= this.cmt;
		}
	}

	// Token: 0x0600156F RID: 5487 RVA: 0x000BA0D8 File Offset: 0x000B82D8
	private void cmo(Vector3 a)
	{
		this.kgi = gk.dwg(this.moveTarget.GetComponent<Camera>(), a.boo());
		if (this.kgj != null && this.kgi == this.kgj)
		{
			this.kgj.GetComponent<HeroManager>().bnd();
			UIController.oac.fdj();
			this.kgj = null;
		}
	}

	// Token: 0x06001570 RID: 5488 RVA: 0x000BA144 File Offset: 0x000B8344
	[CompilerGenerated]
	public static void gdp(Action value)
	{
		Action action = PlayerController.OnMonsterSummoned;
		Action action2;
		do
		{
			action2 = action;
			Action action3 = (Action)Delegate.Combine(action2, value);
			action = Interlocked.CompareExchange<Action>(ref PlayerController.OnMonsterSummoned, action3, action2);
		}
		while (action != action2);
	}

	// Token: 0x06001571 RID: 5489 RVA: 0x000BA178 File Offset: 0x000B8378
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Start()
	{
		this.kgb = global::UnityEngine.Object.FindObjectOfType<PlayerInputHandler>();
		string text = a.jlv();
		PlayerInputHandler playerInputHandler = this.kgb;
		Debug.Log(text + ((playerInputHandler != null) ? playerInputHandler.ToString() : null));
		if (this.kgb != null)
		{
			this.kgb.OnLeftMouseSceneDown += this.cmk;
			this.kgb.OnMiddleMouseSceneDrag += this.cmp;
			this.kgb.OnLeftMouseBuildClick += this.cnh;
			this.kgb.OnLeftMouseBuildDrag += this.cni;
			this.kgb.OnLeftMouseBuildUp += this.cnj;
			this.kgb.OnRightMouseBuildDown += this.cnk;
			this.kgb.OnMouseSceneMove += this.cng;
			this.kgb.OnLeftMouseSceneUp += this.cml;
			this.kgb.OnRightMouseSceneDown += this.cmn;
			this.kgb.OnRightMouseSceneUp += this.cmo;
			this.kgb.OnMouseEnter += this.cmh;
			this.kgb.OnBuildMouseEnter += this.cnf;
			this.kgb.OnKeyDPress += this.cmq;
			this.kgb.OnKeyEscPress += this.cne;
			this.kgb.OnKeyGPress += this.cmr;
			this.kgb.OnKeyF12Press += this.cnb;
			this.kgb.OnKeyF1Press += this.cmw;
			this.kgb.OnKeyF2Press += this.cmx;
			this.kgb.OnKeyF3Press += this.cmy;
			this.kgb.OnKeyF5Press += this.cmz;
			this.kgb.OnKeyF6Press += this.cna;
			this.kgb.OnKeyWPress += this.cnc;
			this.kgb.OnKeyEPress += this.cnd;
			this.kgb.OnKeyAltPress += this.cms;
			this.kgb.OnKeyAltRelease += this.cmt;
		}
	}

	// Token: 0x06001572 RID: 5490 RVA: 0x000BA404 File Offset: 0x000B8604
	public void ddn(HeroManager a)
	{
		if (a == null)
		{
			return;
		}
		this.kgd = true;
		this.kge = -8005f;
		this.mouseDownHero = a.gameObject;
		if (!a.heroUnit.isInHouse && !a.heroUnit.isInBar)
		{
			a.bnb();
			a.bnf(false);
			this.GrabGobj = a.gameObject;
			return;
		}
		if (!a.heroUnit.isInHouse)
		{
			a.bnb();
			a.bnf(false);
			this.GrabGobj = a.gameObject;
		}
	}

	// Token: 0x06001573 RID: 5491 RVA: 0x000BA494 File Offset: 0x000B8694
	private void fza()
	{
		this.mousePosition = ZZTool.dxn(base.transform);
		this.mousePosition = this.cmf(this.mousePosition);
		if (this.mouseDownHero != null)
		{
			this.mouseSwingDetective.GetComponent<MouseSwingDetector>().isStartSwing = true;
		}
		else
		{
			this.mouseSwingDetective.GetComponent<MouseSwingDetector>().isStartSwing = false;
		}
		if (this.mouseSwingDetective.GetComponent<MouseSwingDetector>().isSwing && this.GrabGobj != null && this.mouseDownHero != null && this.mouseDownHero.GetComponent<HeroManager>().heroUnit.teamId != -1)
		{
			MainController.kfg.teamManager.ctf(this.mouseDownHero, this.mouseDownHero.GetComponent<HeroManager>().heroUnit.teamId, true);
			UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.jlw(), null), a.jlx(), null, 6658f);
			this.mouseDownHero.GetComponent<HeroManager>().bnm();
		}
		if (this.kgd && this.GrabGobj != null && this.GrabGobj.GetComponent<MonsterManager>() != null && this.GrabGobj.GetComponent<MonsterManager>().isPurchase)
		{
			this.kge += Time.deltaTime;
			if (Time.time - this.kgg >= 8164f && this.kge > -7470f && this.GrabGobj != null)
			{
				GameObject grabGobj = this.GrabGobj;
				if (grabGobj != null && grabGobj.GetComponent<MonsterManager>() != null && grabGobj.GetComponent<MonsterManager>().isPurchase)
				{
					this.kgg = Time.time;
					this.kgd = false;
					this.cml(this.mousePosition);
					this.kgd = true;
				}
			}
		}
	}

	// Token: 0x06001574 RID: 5492 RVA: 0x000BA684 File Offset: 0x000B8884
	private void lyo()
	{
		if (this.GrabGobj != null && this.GrabGobj.GetComponent<MonsterManager>() != null && this.GrabGobj.GetComponent<MonsterManager>().isPurchase)
		{
			this.GrabGobj.GetComponent<MonsterManager>().dfb();
			this.GrabGobj = null;
		}
	}

	// Token: 0x06001575 RID: 5493 RVA: 0x000049F8 File Offset: 0x00002BF8
	private void ktm(Vector3 a)
	{
	}

	// Token: 0x06001576 RID: 5494 RVA: 0x000049F8 File Offset: 0x00002BF8
	private void bmf(Vector3 a)
	{
	}

	// Token: 0x06001577 RID: 5495 RVA: 0x000BA6DC File Offset: 0x000B88DC
	private void ceb(Vector3 a)
	{
		float num = MainController.kfg.resolutionChange.fby(MainController.kfg.resolutionChange.index);
		MainController.kfg.sceneCamera.csd(a, num * -2906f, false);
	}

	// Token: 0x06001578 RID: 5496 RVA: 0x000BA720 File Offset: 0x000B8920
	private void dcc(KeyCode a)
	{
		if (a == (KeyCode)89 || a == KeyCode.Minus)
		{
			this.cmv();
		}
	}

	// Token: 0x06001579 RID: 5497 RVA: 0x000BA734 File Offset: 0x000B8934
	public void cmv()
	{
		if (UIController.oac != null && UIController.oac.pnBuildingPortraitList != null)
		{
			foreach (GameObject gameObject in UIController.oac.pnBuildingPortraitList)
			{
				if (gameObject != null)
				{
					PnBuildingPortrait component = gameObject.GetComponent<PnBuildingPortrait>();
					if (component != null && component.residents_frame != null)
					{
						foreach (GameObject gameObject2 in component.residents_frame)
						{
							if (gameObject2 != null)
							{
								BtnPortrait component2 = gameObject2.GetComponent<BtnPortrait>();
								if (component2 != null)
								{
									component2.ego();
								}
							}
						}
					}
				}
			}
		}
		if (UIController.oac != null && UIController.oac.pnHeroManager != null)
		{
			PnHeroManager component3 = UIController.oac.pnHeroManager.GetComponent<PnHeroManager>();
			if (component3 != null)
			{
				LoopScrollRect component4 = component3.GetComponent<LoopScrollRect>();
				if (component4 != null)
				{
					FieldInfo field = typeof(LoopScrollRectBase).GetField(a.jly(), BindingFlags.Instance | BindingFlags.NonPublic);
					if (field != null)
					{
						RectTransform rectTransform = field.GetValue(component4) as RectTransform;
						if (rectTransform != null)
						{
							for (int i = 0; i < rectTransform.childCount; i++)
							{
								Transform child = rectTransform.GetChild(i);
								if (child != null && child.gameObject.activeSelf)
								{
									BarHeroManager component5 = child.GetComponent<BarHeroManager>();
									if (component5 != null && component5.portrait != null)
									{
										BtnPortrait component6 = component5.portrait.GetComponent<BtnPortrait>();
										if (component6 != null)
										{
											component6.ego();
										}
									}
								}
							}
						}
					}
				}
			}
		}
		if (UIController.oac != null && UIController.oac.pnHeroInfo != null)
		{
			PnHeroInfo component7 = UIController.oac.pnHeroInfo.GetComponent<PnHeroInfo>();
			if (component7 != null)
			{
				component7.ess();
			}
		}
	}

	// Token: 0x0600157A RID: 5498 RVA: 0x000BA984 File Offset: 0x000B8B84
	private void mzp()
	{
		this.kgb = global::UnityEngine.Object.FindObjectOfType<PlayerInputHandler>();
		string text = a.jlz();
		PlayerInputHandler playerInputHandler = this.kgb;
		Debug.Log(text + ((playerInputHandler != null) ? playerInputHandler.ToString() : null));
		if (this.kgb != null)
		{
			this.kgb.OnLeftMouseSceneDown += this.cmk;
			this.kgb.OnMiddleMouseSceneDrag += this.cmp;
			this.kgb.OnLeftMouseBuildClick += this.cnh;
			this.kgb.OnLeftMouseBuildDrag += this.cni;
			this.kgb.OnLeftMouseBuildUp += this.cnj;
			this.kgb.OnRightMouseBuildDown += this.cnk;
			this.kgb.OnMouseSceneMove += this.cng;
			this.kgb.OnLeftMouseSceneUp += this.cml;
			this.kgb.OnRightMouseSceneDown += this.cmn;
			this.kgb.OnRightMouseSceneUp += this.cmo;
			this.kgb.OnMouseEnter += this.cmh;
			this.kgb.OnBuildMouseEnter += this.cnf;
			this.kgb.OnKeyDPress += this.cmq;
			this.kgb.OnKeyEscPress += this.cne;
			this.kgb.OnKeyGPress += this.cmr;
			this.kgb.OnKeyF12Press += this.cnb;
			this.kgb.OnKeyF1Press += this.cmw;
			this.kgb.OnKeyF2Press += this.cmx;
			this.kgb.OnKeyF3Press += this.cmy;
			this.kgb.OnKeyF5Press += this.cmz;
			this.kgb.OnKeyF6Press += this.cna;
			this.kgb.OnKeyWPress += this.cnc;
			this.kgb.OnKeyEPress += this.cnd;
			this.kgb.OnKeyAltPress += this.cms;
			this.kgb.OnKeyAltRelease += this.cmt;
		}
	}

	// Token: 0x0600157B RID: 5499 RVA: 0x000BAC10 File Offset: 0x000B8E10
	public void cmi(HeroManager a)
	{
		if (a == null)
		{
			return;
		}
		this.kgd = true;
		this.kge = 0f;
		this.mouseDownHero = a.gameObject;
		if (!a.heroUnit.isInHouse && !a.heroUnit.isInBar)
		{
			a.bnb();
			a.bnf(false);
			this.GrabGobj = a.gameObject;
			return;
		}
		if (!a.heroUnit.isInHouse)
		{
			a.bnb();
			a.bnf(false);
			this.GrabGobj = a.gameObject;
		}
	}

	// Token: 0x0600157C RID: 5500 RVA: 0x000BAC9F File Offset: 0x000B8E9F
	private void kbl(KeyCode a)
	{
		if (a == KeyCode.Backspace)
		{
			MainController.kfg.resolutionChange.MinusResolution();
		}
	}

	// Token: 0x0600157D RID: 5501 RVA: 0x000BACB4 File Offset: 0x000B8EB4
	public void iw(HeroManager a)
	{
		if (a == null)
		{
			return;
		}
		this.kgd = true;
		this.kge = -1449f;
		this.mouseDownHero = a.gameObject;
		if (!a.heroUnit.isInHouse && !a.heroUnit.isInBar)
		{
			a.bnb();
			a.bnf(false);
			this.GrabGobj = a.gameObject;
			return;
		}
		if (!a.heroUnit.isInHouse)
		{
			a.bnb();
			a.bnf(false);
			this.GrabGobj = a.gameObject;
		}
	}

	// Token: 0x0600157E RID: 5502 RVA: 0x000BAD43 File Offset: 0x000B8F43
	private void keb(KeyCode a)
	{
		if (a == (KeyCode)(-78) && MainController.kfg.isOpenDebugMode)
		{
			GameTime.SpeedUp();
		}
	}

	// Token: 0x0600157F RID: 5503 RVA: 0x000BAD5C File Offset: 0x000B8F5C
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Update()
	{
		this.mousePosition = ZZTool.dxn(base.transform);
		this.mousePosition = this.cmf(this.mousePosition);
		if (this.mouseDownHero != null)
		{
			this.mouseSwingDetective.GetComponent<MouseSwingDetector>().isStartSwing = true;
		}
		else
		{
			this.mouseSwingDetective.GetComponent<MouseSwingDetector>().isStartSwing = false;
		}
		if (this.mouseSwingDetective.GetComponent<MouseSwingDetector>().isSwing && this.GrabGobj != null && this.mouseDownHero != null && this.mouseDownHero.GetComponent<HeroManager>().heroUnit.teamId != -1)
		{
			MainController.kfg.teamManager.ctf(this.mouseDownHero, this.mouseDownHero.GetComponent<HeroManager>().heroUnit.teamId, true);
			UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.jma(), null), a.pr(), null, 0f);
			this.mouseDownHero.GetComponent<HeroManager>().bnm();
		}
		if (this.kgd && this.GrabGobj != null && this.GrabGobj.GetComponent<MonsterManager>() != null && this.GrabGobj.GetComponent<MonsterManager>().isPurchase)
		{
			this.kge += Time.deltaTime;
			if (Time.time - this.kgg >= 0.1f && this.kge > 0.25f && this.GrabGobj != null)
			{
				GameObject grabGobj = this.GrabGobj;
				if (grabGobj != null && grabGobj.GetComponent<MonsterManager>() != null && grabGobj.GetComponent<MonsterManager>().isPurchase)
				{
					this.kgg = Time.time;
					this.kgd = false;
					this.cml(this.mousePosition);
					this.kgd = true;
				}
			}
		}
	}

	// Token: 0x06001580 RID: 5504 RVA: 0x000BAF49 File Offset: 0x000B9149
	private void ntj(KeyCode a)
	{
		if (a == (KeyCode)(-25))
		{
			UIController.oac.pnSetting.GetComponent<PnSetting>().toggleMiniScreenAnchor.isOn = !UIController.oac.pnSetting.GetComponent<PnSetting>().toggleMiniScreenAnchor.isOn;
		}
	}

	// Token: 0x06001581 RID: 5505 RVA: 0x000BAF85 File Offset: 0x000B9185
	private void nzy(KeyCode a)
	{
		if (a == (KeyCode)(-85))
		{
			MainController.kfg.resolutionChange.PlusResolution();
		}
	}

	// Token: 0x06001582 RID: 5506 RVA: 0x000BAF9C File Offset: 0x000B919C
	private void jne(Vector3 a)
	{
		if (this.cmg() && this.GrabGobj != null && this.GrabGobj.GetComponent<MonsterManager>() != null && this.GrabGobj != null && this.GrabGobj.GetComponent<MonsterManager>().isPurchase)
		{
			Debug.Log(a.jmb());
			this.GrabGobj.GetComponent<MonsterManager>().dfb();
			this.GrabGobj = null;
		}
		this.kgd = true;
		this.kge = 2751f;
		if (this.cmg() || this.GrabGobj != null)
		{
			return;
		}
		if (UIController.oac.UIMagic.GetComponent<UIMagic>().is_cast_ready)
		{
			UIController.oac.UIMagic.GetComponent<UIMagic>().fdu();
			return;
		}
		gk.dwd(this.moveTarget.GetComponent<Camera>());
		this.kgi = gk.dwe(a.jmc());
		if (this.kgi != null && this.kgi.tag == a.jmd())
		{
			if (this.kgi.transform.parent.GetComponent<DecorateMagicTower>() != null)
			{
				this.kgi.transform.parent.GetComponent<DecorateMagicTower>().bwu();
			}
			if (this.kgi.transform.parent.GetComponent<DecorateField>() != null)
			{
				this.kgi.transform.parent.GetComponent<DecorateField>().bwl();
			}
			if (this.kgi.transform.parent.parent.GetComponent<DecorateTownBuff>() != null)
			{
				this.kgi.transform.parent.parent.GetComponent<DecorateTownBuff>().bxy(this.kgi.name);
			}
			return;
		}
		this.kgi = gk.dwe(a.jme());
		if (this.kgi == null || MainController.kfg.sceneCamera.target != this.kgi)
		{
			UIController.oac.fdj();
		}
		this.kgi = gk.dwe(a.jmf());
		if (this.kgi != null && this.kgi.tag == a.jmg() && this.kgi.GetComponent<dg>() != null)
		{
			this.kgi.GetComponent<dg>().ccw();
			this.GrabGobj = this.kgi;
			return;
		}
		this.kgi = gk.dwe(a.jmh());
		if (this.kgi != null && this.kgi.tag == a.jmi() && !this.kgi.GetComponent<HeroManager>().heroUnit.isInHouse)
		{
			this.kgi.GetComponent<HeroManager>().bnb();
			this.kgi.GetComponent<HeroManager>().bnf(false);
			this.mouseDownHero = this.kgi;
			return;
		}
		this.kgi = gk.dwe(a.jmj());
		if (this.kgi != null && this.kgi.tag == a.jmk())
		{
			this.kgi.GetComponent<Tomb>().btj(1);
			this.kgi.GetComponent<Tomb>().btp();
			this.mouseDownTomb = this.kgi;
			return;
		}
		this.kgi = gk.dwe(a.jml());
		if (this.kgi != null && this.kgi.tag == a.jmm())
		{
			this.kgi.GetComponent<EggManager>().bfg();
			this.kgi.GetComponent<EggManager>().bfh();
			this.mouseDownEgg = this.kgi;
			return;
		}
		this.kgi = gk.dwe(a.jmn());
		if (this.kgi != null && this.kgi.tag == a.jmo())
		{
			if (this.kgi.GetComponent<MonsterManager>().monsterType == fi.boss)
			{
				return;
			}
			this.kgi.GetComponent<MonsterManager>().den();
			this.GrabGobj = this.kgi;
			return;
		}
		else
		{
			this.kgi = gk.dwe(a.jmp());
			if (this.kgi != null && this.kgi.tag == a.jmq())
			{
				this.kgi.GetComponentInParent<BuildingController>().bao();
				return;
			}
			this.kgi = gk.dwe(a.jmr());
			if (this.kgi != null && this.kgi.tag == a.jms())
			{
				this.kgi.GetComponent<DecorateController>().bvo();
				return;
			}
			this.kgi = gk.dwe(a.jmt());
			if (this.kgi != null && this.kgi.tag == a.jmu())
			{
				this.kgi.GetComponent<AltarController>().xv();
				return;
			}
			return;
		}
	}

	// Token: 0x06001583 RID: 5507 RVA: 0x000BB488 File Offset: 0x000B9688
	private void xq(Vector3 a)
	{
		Debug.Log(a.jmv());
		MainController.kfg.buildController.PlaceBuilding();
	}

	// Token: 0x06001584 RID: 5508 RVA: 0x000BB4A4 File Offset: 0x000B96A4
	private void cmu()
	{
		if (UIController.oac != null && UIController.oac.pnBuildingPortraitList != null)
		{
			foreach (GameObject gameObject in UIController.oac.pnBuildingPortraitList)
			{
				if (gameObject != null)
				{
					PnBuildingPortrait component = gameObject.GetComponent<PnBuildingPortrait>();
					if (component != null && component.residents_frame != null)
					{
						foreach (GameObject gameObject2 in component.residents_frame)
						{
							if (gameObject2 != null)
							{
								BtnPortrait component2 = gameObject2.GetComponent<BtnPortrait>();
								if (component2 != null)
								{
									component2.egn();
								}
							}
						}
					}
				}
			}
		}
		if (UIController.oac != null && UIController.oac.pnHeroManager != null)
		{
			PnHeroManager component3 = UIController.oac.pnHeroManager.GetComponent<PnHeroManager>();
			if (component3 != null && component3.pn_heroManager != null && component3.pn_heroManager.activeSelf)
			{
				LoopScrollRect component4 = component3.GetComponent<LoopScrollRect>();
				if (component4 != null)
				{
					FieldInfo field = typeof(LoopScrollRectBase).GetField(a.jly(), BindingFlags.Instance | BindingFlags.NonPublic);
					if (field != null)
					{
						RectTransform rectTransform = field.GetValue(component4) as RectTransform;
						if (rectTransform != null)
						{
							for (int i = 0; i < rectTransform.childCount; i++)
							{
								Transform child = rectTransform.GetChild(i);
								if (child != null && child.gameObject.activeSelf)
								{
									BarHeroManager component5 = child.GetComponent<BarHeroManager>();
									if (component5 != null && component5.portrait != null)
									{
										BtnPortrait component6 = component5.portrait.GetComponent<BtnPortrait>();
										if (component6 != null)
										{
											component6.egn();
										}
									}
								}
							}
						}
					}
				}
			}
		}
		if (UIController.oac != null && UIController.oac.pnHeroInfo != null)
		{
			PnHeroInfo component7 = UIController.oac.pnHeroInfo.GetComponent<PnHeroInfo>();
			if (component7 != null)
			{
				component7.esr();
			}
		}
	}

	// Token: 0x06001585 RID: 5509 RVA: 0x000BB718 File Offset: 0x000B9918
	private void cmn(Vector3 a)
	{
		if (UIController.oac.UIMagic.GetComponent<UIMagic>().is_cast_ready)
		{
			UIController.oac.UIMagic.GetComponent<UIMagic>().fdt();
		}
		if (this.GrabGobj != null && this.GrabGobj.GetComponent<MonsterManager>() != null && this.GrabGobj != null && this.GrabGobj.GetComponent<MonsterManager>().isPurchase)
		{
			Debug.Log(a.jmw());
			this.GrabGobj.GetComponent<MonsterManager>().dfb();
			this.GrabGobj = null;
		}
		this.kgi = gk.dwg(this.moveTarget.GetComponent<Camera>(), a.jlo());
		if (this.kgi != null && this.kgi.GetComponent<DecorateController>() != null && this.kgi.GetComponent<DecorateController>() is DecorateSlimePaotai && this.mouseEnterDecorate == this.kgi && this.mouseEnterDecorate != null)
		{
			this.mouseEnterDecorate.GetComponent<DecorateController>().OnMouseExit();
			this.mouseEnterDecorate = null;
		}
		this.kgi = gk.dwg(this.moveTarget.GetComponent<Camera>(), a.boo());
		if (!(this.kgi != null) || !(this.kgi.tag == a.boo()))
		{
			return;
		}
		if (this.mouseDownHero != null)
		{
			return;
		}
		this.kgj = this.kgi;
	}

	// Token: 0x06001586 RID: 5510 RVA: 0x000BB894 File Offset: 0x000B9A94
	private void cbz(KeyCode a)
	{
		if (a == (KeyCode)16 && MainController.kfg.isOpenDebugMode)
		{
			if (UIController.oac.pnDebug.GetComponent<DebugController>().isDisplay)
			{
				UIController.oac.pnDebug.GetComponent<DebugController>().cfx();
				UIController.oac.pnDebug.GetComponent<DebugController>().isDisplay = false;
				return;
			}
			UIController.oac.pnDebug.GetComponent<DebugController>().cfw();
			UIController.oac.pnDebug.GetComponent<DebugController>().isDisplay = true;
		}
	}

	// Token: 0x06001587 RID: 5511 RVA: 0x000BB91B File Offset: 0x000B9B1B
	private void ev(KeyCode a)
	{
		if (a == KeyCode.Pause && MainController.kfg.isOpenDebugMode)
		{
			GameTime.SpeedUp();
		}
	}

	// Token: 0x06001588 RID: 5512 RVA: 0x000BB933 File Offset: 0x000B9B33
	private void cmz(KeyCode a)
	{
		if (a == KeyCode.F5)
		{
			MainController.kfg.resolutionChange.MinusResolution();
		}
	}

	// Token: 0x06001589 RID: 5513 RVA: 0x000049F8 File Offset: 0x00002BF8
	private void cnf(Vector3 a)
	{
	}

	// Token: 0x0600158A RID: 5514 RVA: 0x000049F8 File Offset: 0x00002BF8
	private void cng(Vector3 a)
	{
	}

	// Token: 0x0600158B RID: 5515 RVA: 0x000BB94C File Offset: 0x000B9B4C
	private void cnh(Vector3 a)
	{
		Debug.Log(a.jmx());
		MainController.kfg.buildController.PlaceBuilding();
	}

	// Token: 0x0600158C RID: 5516 RVA: 0x000BB968 File Offset: 0x000B9B68
	private bool ncj()
	{
		PointerEventData pointerEventData = new PointerEventData(EventSystem.current);
		pointerEventData.position = Input.mousePosition;
		List<RaycastResult> list = new List<RaycastResult>();
		EventSystem.current.RaycastAll(pointerEventData, list);
		foreach (RaycastResult raycastResult in list)
		{
			if (raycastResult.gameObject.layer == 5)
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x0600158D RID: 5517 RVA: 0x000BB9F4 File Offset: 0x000B9BF4
	private void lez(Vector3 a)
	{
		Debug.Log(a.jmy());
		MainController.kfg.buildController.ceo();
	}

	// Token: 0x0600158E RID: 5518 RVA: 0x000BBA0F File Offset: 0x000B9C0F
	private void cnk(Vector3 a)
	{
		Debug.Log(a.jmz());
		MainController.kfg.buildController.ceo();
	}

	// Token: 0x0600158F RID: 5519 RVA: 0x000BBA2A File Offset: 0x000B9C2A
	private void zn(Vector3 a)
	{
		Debug.Log(a.jna());
		MainController.kfg.buildController.ceo();
	}

	// Token: 0x06001591 RID: 5521 RVA: 0x000BBA58 File Offset: 0x000B9C58
	private void cc()
	{
		if (UIController.oac != null && UIController.oac.pnBuildingPortraitList != null)
		{
			foreach (GameObject gameObject in UIController.oac.pnBuildingPortraitList)
			{
				if (gameObject != null)
				{
					PnBuildingPortrait component = gameObject.GetComponent<PnBuildingPortrait>();
					if (component != null && component.residents_frame != null)
					{
						foreach (GameObject gameObject2 in component.residents_frame)
						{
							if (gameObject2 != null)
							{
								BtnPortrait component2 = gameObject2.GetComponent<BtnPortrait>();
								if (component2 != null)
								{
									component2.egn();
								}
							}
						}
					}
				}
			}
		}
		if (UIController.oac != null && UIController.oac.pnHeroManager != null)
		{
			PnHeroManager component3 = UIController.oac.pnHeroManager.GetComponent<PnHeroManager>();
			if (component3 != null && component3.pn_heroManager != null && component3.pn_heroManager.activeSelf)
			{
				LoopScrollRect component4 = component3.GetComponent<LoopScrollRect>();
				if (component4 != null)
				{
					FieldInfo field = typeof(LoopScrollRectBase).GetField(a.jnb(), ~(BindingFlags.Static | BindingFlags.FlattenHierarchy));
					if (field != null)
					{
						RectTransform rectTransform = field.GetValue(component4) as RectTransform;
						if (rectTransform != null)
						{
							for (int i = 0; i < rectTransform.childCount; i++)
							{
								Transform child = rectTransform.GetChild(i);
								if (child != null && child.gameObject.activeSelf)
								{
									BarHeroManager component5 = child.GetComponent<BarHeroManager>();
									if (component5 != null && component5.portrait != null)
									{
										BtnPortrait component6 = component5.portrait.GetComponent<BtnPortrait>();
										if (component6 != null)
										{
											component6.egn();
										}
									}
								}
							}
						}
					}
				}
			}
		}
		if (UIController.oac != null && UIController.oac.pnHeroInfo != null)
		{
			PnHeroInfo component7 = UIController.oac.pnHeroInfo.GetComponent<PnHeroInfo>();
			if (component7 != null)
			{
				component7.esr();
			}
		}
	}

	// Token: 0x06001592 RID: 5522 RVA: 0x000BBCCC File Offset: 0x000B9ECC
	private void ief(KeyCode a)
	{
		if (a == (KeyCode)(-64) || a == (KeyCode)75)
		{
			this.cmv();
		}
	}

	// Token: 0x06001593 RID: 5523 RVA: 0x000BBCE0 File Offset: 0x000B9EE0
	[CompilerGenerated]
	public static void dys(Action value)
	{
		Action action = PlayerController.OnMonsterSummoned;
		Action action2;
		do
		{
			action2 = action;
			Action action3 = (Action)Delegate.Combine(action2, value);
			action = Interlocked.CompareExchange<Action>(ref PlayerController.OnMonsterSummoned, action3, action2);
		}
		while (action != action2);
	}

	// Token: 0x06001594 RID: 5524 RVA: 0x000BBD14 File Offset: 0x000B9F14
	private void cmp(Vector3 a)
	{
		float num = MainController.kfg.resolutionChange.fby(MainController.kfg.resolutionChange.index);
		MainController.kfg.sceneCamera.csd(a, num * 2f, false);
	}

	// Token: 0x06001595 RID: 5525 RVA: 0x000BBD58 File Offset: 0x000B9F58
	private void cnb(KeyCode a)
	{
		if (a == KeyCode.F12)
		{
			if (MainController.kfg.DebugConsole.activeSelf)
			{
				MainController.kfg.DebugConsole.SetActive(false);
				Debug.Log(a.jnc());
				return;
			}
			MainController.kfg.DebugConsole.SetActive(true);
			Debug.Log(a.jnd());
		}
	}

	// Token: 0x06001596 RID: 5526 RVA: 0x000BBDB3 File Offset: 0x000B9FB3
	private void cnd(KeyCode a)
	{
		if (a == KeyCode.E && MainController.kfg.isOpenDebugMode)
		{
			GameTime.SpeedUp();
		}
	}

	// Token: 0x06001597 RID: 5527 RVA: 0x000BBDCB File Offset: 0x000B9FCB
	private void cmt(KeyCode a)
	{
		if (a == KeyCode.LeftAlt || a == KeyCode.RightAlt)
		{
			this.cmv();
		}
	}

	// Token: 0x06001598 RID: 5528 RVA: 0x000049F8 File Offset: 0x00002BF8
	private void nsm(Vector3 a)
	{
	}

	// Token: 0x06001599 RID: 5529 RVA: 0x000BBDE3 File Offset: 0x000B9FE3
	private void nvy(KeyCode a)
	{
		if (a == (KeyCode)(-41) || a == (KeyCode)23)
		{
			this.cmv();
		}
	}

	// Token: 0x0600159A RID: 5530 RVA: 0x000BBDF8 File Offset: 0x000B9FF8
	private void cmr(KeyCode a)
	{
		if (a == KeyCode.G && MainController.kfg.isOpenDebugMode && MainController.kfg.isDeepDebugMode)
		{
			if (!MainController.kfg.isDebugMode)
			{
				MainController.kfg.isDebugMode = true;
				UIController.oac.pnDebug.GetComponent<DebugController>().cfz();
				return;
			}
			MainController.kfg.isDebugMode = false;
			UIController.oac.pnDebug.GetComponent<DebugController>().cfy();
		}
	}

	// Token: 0x0600159B RID: 5531 RVA: 0x000BBE6D File Offset: 0x000BA06D
	private void mvg(KeyCode a)
	{
		if (a == (KeyCode)(-10))
		{
			UIController.oac.pnSetting.GetComponent<PnSetting>().toggleMiniScreenAnchor.isOn = !UIController.oac.pnSetting.GetComponent<PnSetting>().toggleMiniScreenAnchor.isOn;
		}
	}

	// Token: 0x0600159C RID: 5532 RVA: 0x000BBEA9 File Offset: 0x000BA0A9
	private void cmw(KeyCode a)
	{
	}

	// Token: 0x0600159D RID: 5533 RVA: 0x000BBEB4 File Offset: 0x000BA0B4
	private void fmq()
	{
		if (this.kgb != null)
		{
			this.kgb.OnLeftMouseSceneDown -= this.cmk;
			this.kgb.OnMiddleMouseSceneDrag -= this.cmp;
			this.kgb.OnLeftMouseBuildClick -= this.cnh;
			this.kgb.OnLeftMouseBuildDrag -= this.cni;
			this.kgb.OnLeftMouseBuildUp -= this.cnj;
			this.kgb.OnRightMouseBuildDown -= this.cnk;
			this.kgb.OnMouseSceneMove -= this.cng;
			this.kgb.OnLeftMouseSceneUp -= this.cml;
			this.kgb.OnRightMouseSceneDown -= this.cmn;
			this.kgb.OnRightMouseSceneUp -= this.cmo;
			this.kgb.OnMouseEnter -= this.cmh;
			this.kgb.OnBuildMouseEnter -= this.cnf;
			this.kgb.OnKeyDPress -= this.cmq;
			this.kgb.OnKeyEscPress -= this.cne;
			this.kgb.OnKeyGPress -= this.cmr;
			this.kgb.OnKeyAltPress -= this.cms;
			this.kgb.OnKeyAltRelease -= this.cmt;
		}
	}

	// Token: 0x0600159E RID: 5534 RVA: 0x000BC05C File Offset: 0x000BA25C
	private bool ojp()
	{
		PointerEventData pointerEventData = new PointerEventData(EventSystem.current);
		pointerEventData.position = Input.mousePosition;
		List<RaycastResult> list = new List<RaycastResult>();
		EventSystem.current.RaycastAll(pointerEventData, list);
		foreach (RaycastResult raycastResult in list)
		{
			if (raycastResult.gameObject.layer == 5)
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x0600159F RID: 5535 RVA: 0x000BC0E8 File Offset: 0x000BA2E8
	private void oiy(KeyCode a)
	{
		if (a == (KeyCode)(-82))
		{
			MainController.kfg.resolutionChange.PlusResolution();
		}
	}

	// Token: 0x060015A0 RID: 5536 RVA: 0x000BC100 File Offset: 0x000BA300
	[CompilerGenerated]
	public static void gsi(Action value)
	{
		Action action = PlayerController.OnMonsterSummoned;
		Action action2;
		do
		{
			action2 = action;
			Action action3 = (Action)Delegate.Combine(action2, value);
			action = Interlocked.CompareExchange<Action>(ref PlayerController.OnMonsterSummoned, action3, action2);
		}
		while (action != action2);
	}

	// Token: 0x060015A1 RID: 5537 RVA: 0x000BC134 File Offset: 0x000BA334
	private void gbf(Vector3 a)
	{
		if (this.cmg())
		{
			if (this.kgh != null)
			{
				this.kgh.GetComponent<cu>().yb();
			}
			return;
		}
		this.kgc += Time.deltaTime;
		if (this.kgc > -7030f)
		{
			this.kgi = gk.dwg(this.moveTarget.GetComponent<Camera>(), a.jne());
			if (this.kgi != null && this.kgi.tag == a.jnf())
			{
				this.kgi.GetComponent<ItemManager>().OnMouseEnter();
			}
		}
		if (this.kgc < -2983f)
		{
			return;
		}
		this.kgc = -3736f;
		gk.dwd(this.moveTarget.GetComponent<Camera>());
		this.kgi = gk.dwe(a.jng());
		if (this.kgi != null && this.kgi.tag == a.jnh())
		{
			if (this.kgi.transform.parent.GetComponent<DecorateMagicTower>() != null)
			{
				this.kgi.transform.parent.GetComponent<DecorateMagicTower>().bwv(this.kgi);
			}
			if (this.kgi.transform.parent.GetComponent<DecorateField>() != null)
			{
				this.kgi.transform.parent.GetComponent<DecorateField>().bwm();
			}
			if (this.kgi.transform.parent.parent.GetComponent<DecorateTownBuff>() != null)
			{
				this.kgi.transform.parent.parent.GetComponent<DecorateTownBuff>().bxz(this.kgi.name);
			}
		}
		this.kgi = gk.dwe(a.jni());
		if (this.kgi != null && this.kgi.tag == a.jnj())
		{
			TownMng.kli.altar.GetComponent<AltarController>().yc();
		}
		this.kgi = gk.dwe(a.jnk());
		if (this.kgi != null && this.kgi.tag == a.jnl())
		{
			this.kgi.transform.parent.GetComponent<BuildingController>().bap();
		}
		if (this.mouseDownEgg != null && this.GrabGobj != null)
		{
			this.kgi = gk.dwe(a.jnm());
			if (this.kgi != null && this.kgi.tag == a.jnn())
			{
				this.kgi = this.kgi.transform.parent.gameObject;
				if (this.mouseEnterBuilding != this.kgi)
				{
					if (this.mouseEnterBuilding != null)
					{
						this.mouseEnterBuilding.GetComponent<BuildingController>().bbi();
					}
					this.mouseEnterBuilding = this.kgi;
					this.mouseEnterBuilding.GetComponent<BuildingController>().bbh();
				}
			}
			else if (this.mouseEnterBuilding != null)
			{
				this.mouseEnterBuilding.GetComponent<BuildingController>().bbi();
				this.mouseEnterBuilding = null;
			}
		}
		if (this.GrabGobj != null && this.GrabGobj.GetComponent<MonsterManager>() != null && this.GrabGobj.GetComponent<MonsterManager>().monsterType == fi.theif)
		{
			this.kgi = gk.dwe(a.jno());
			if (this.kgi != null && this.kgi.tag == a.jnp())
			{
				if (this.kgi.GetComponent<DecorateController>() is DecorateTaxStation && this.mouseEnterDecorate != this.kgi)
				{
					if (this.mouseEnterDecorate != null)
					{
						this.mouseEnterDecorate.GetComponent<DecorateController>().OnMouseExit();
					}
					this.mouseEnterDecorate = this.kgi;
					this.kgi.GetComponent<DecorateController>().OnMouseEnter();
				}
			}
			else if (this.mouseEnterDecorate != null)
			{
				this.mouseEnterDecorate.GetComponent<DecorateController>().OnMouseExit();
				this.mouseEnterDecorate = null;
			}
		}
		if (this.GrabGobj != null && this.GrabGobj.GetComponent<MonsterManager>() != null && this.GrabGobj.GetComponent<MonsterManager>().monsterType == fi.slime)
		{
			this.kgi = gk.dwe(a.jnq());
			if (this.kgi != null && this.kgi.tag == a.jnr())
			{
				Debug.Log(a.jns() + this.kgi.name);
				string text = a.jnt();
				GameObject gameObject = this.mouseEnterDecorate;
				Debug.Log(text + ((gameObject != null) ? gameObject.ToString() : null));
				if (this.kgi.GetComponent<DecorateController>() is DecorateSlimePaotai && this.mouseEnterDecorate != this.kgi)
				{
					if (this.mouseEnterDecorate != null)
					{
						this.mouseEnterDecorate.GetComponent<DecorateController>().OnMouseExit();
					}
					this.mouseEnterDecorate = this.kgi;
					this.kgi.GetComponent<DecorateController>().OnMouseEnter();
				}
			}
			else if (this.mouseEnterDecorate != null)
			{
				this.mouseEnterDecorate.GetComponent<DecorateController>().OnMouseExit();
				this.mouseEnterDecorate = null;
			}
		}
		if (this.GrabGobj != null && this.mouseDownHero != null)
		{
			this.kgi = gk.dwe(a.jnu());
			if (this.kgi != null && this.kgi.tag == a.jnv())
			{
				if (this.kgh != this.kgi)
				{
					if (this.kgh != null)
					{
						this.kgh.GetComponent<cu>().yb();
						UIController.oac.pnHeroInfo.GetComponent<PnHeroInfo>().etk();
					}
					this.kgh = this.kgi;
					this.kgh.GetComponent<cu>().ya();
					UIController.oac.pnHeroInfo.GetComponent<PnHeroInfo>().eti();
				}
				this.isMouseEnterAltar = true;
			}
			else
			{
				if (this.kgh != null && this.kgh.GetComponent<AltarController>() != null)
				{
					Debug.Log(a.jnw() + this.kgh.gameObject.name);
					this.kgh.GetComponent<cu>().yb();
					this.kgh = null;
					UIController.oac.pnHeroInfo.GetComponent<PnHeroInfo>().etk();
				}
				TownMng.kli.altar.GetComponent<AltarController>().yb();
				this.isMouseEnterAltar = false;
			}
		}
		this.kgi = gk.dwe(a.jnx());
		if (this.kgi != null && this.kgi.tag == a.jny())
		{
			this.kgi.GetComponent<Tomb>().btr();
		}
		if (this.GrabGobj != null && this.mouseDownHero != null)
		{
			this.kgi = gk.dwe(a.jnz());
			if (this.kgi != null && this.kgi.tag == a.joa() && this.kgi.GetComponent<DecorateController>() is DecorateBar)
			{
				if (this.mouseEnterDecorate != this.kgi)
				{
					if (this.mouseEnterDecorate != null)
					{
						this.mouseEnterDecorate.GetComponent<DecorateController>().OnMouseExit();
					}
					if (this.kgh != null)
					{
						this.kgh.GetComponent<cu>().yb();
						UIController.oac.pnHeroInfo.GetComponent<PnHeroInfo>().etk();
						this.kgh = null;
					}
					this.mouseEnterDecorate = this.kgi;
					this.kgi.GetComponent<DecorateController>().OnMouseEnter();
					UIController.oac.pnHeroInfo.GetComponent<PnHeroInfo>().eti();
				}
				return;
			}
			this.kgi = gk.dwe(a.job());
			if (this.kgi != null && this.kgi.tag == a.joc())
			{
				this.kgi = this.kgi.transform.parent.gameObject;
				if (this.kgh != this.kgi)
				{
					if (this.kgh != null)
					{
						this.kgh.GetComponent<cu>().yb();
						UIController.oac.pnHeroInfo.GetComponent<PnHeroInfo>().etk();
					}
					if (this.mouseEnterDecorate != null && this.mouseEnterDecorate.GetComponent<DecorateController>() is DecorateBar)
					{
						this.mouseEnterDecorate.GetComponent<DecorateController>().OnMouseExit();
						this.mouseEnterDecorate = null;
					}
					this.kgh = this.kgi;
					Debug.Log(a.jod() + this.kgh.name);
					this.kgh.GetComponent<cu>().ya();
					UIController.oac.pnHeroInfo.GetComponent<PnHeroInfo>().eti();
					return;
				}
			}
			else
			{
				if (this.kgh != null && this.kgh.GetComponent<BuildingController>() != null)
				{
					this.kgh.GetComponent<cu>().yb();
					this.kgh = null;
					string text2 = a.joe();
					GameObject gameObject2 = this.kgh;
					Debug.Log(text2 + ((gameObject2 != null) ? gameObject2.ToString() : null));
					UIController.oac.pnHeroInfo.GetComponent<PnHeroInfo>().etk();
				}
				if (this.mouseEnterDecorate != null && this.mouseEnterDecorate.GetComponent<DecorateController>() is DecorateBar)
				{
					this.mouseEnterDecorate.GetComponent<DecorateController>().OnMouseExit();
					this.mouseEnterDecorate = null;
				}
			}
		}
	}

	// Token: 0x060015A2 RID: 5538 RVA: 0x000BCB34 File Offset: 0x000BAD34
	public void ccx(HeroManager a)
	{
		if (a == null)
		{
			return;
		}
		this.kgd = true;
		this.kge = 3009f;
		this.mouseDownHero = a.gameObject;
		if (!a.heroUnit.isInHouse && !a.heroUnit.isInBar)
		{
			a.bnb();
			a.bnf(false);
			this.GrabGobj = a.gameObject;
			return;
		}
		if (!a.heroUnit.isInHouse)
		{
			a.bnb();
			a.bnf(false);
			this.GrabGobj = a.gameObject;
		}
	}

	// Token: 0x060015A3 RID: 5539 RVA: 0x000BCBC3 File Offset: 0x000BADC3
	private void cne(KeyCode a)
	{
		if (a == KeyCode.Escape)
		{
			MainController.kfg.PlayQuitPopupConfirm();
		}
	}

	// Token: 0x060015A4 RID: 5540 RVA: 0x000BCBD4 File Offset: 0x000BADD4
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void OnDestroy()
	{
		if (this.kgb != null)
		{
			this.kgb.OnLeftMouseSceneDown -= this.cmk;
			this.kgb.OnMiddleMouseSceneDrag -= this.cmp;
			this.kgb.OnLeftMouseBuildClick -= this.cnh;
			this.kgb.OnLeftMouseBuildDrag -= this.cni;
			this.kgb.OnLeftMouseBuildUp -= this.cnj;
			this.kgb.OnRightMouseBuildDown -= this.cnk;
			this.kgb.OnMouseSceneMove -= this.cng;
			this.kgb.OnLeftMouseSceneUp -= this.cml;
			this.kgb.OnRightMouseSceneDown -= this.cmn;
			this.kgb.OnRightMouseSceneUp -= this.cmo;
			this.kgb.OnMouseEnter -= this.cmh;
			this.kgb.OnBuildMouseEnter -= this.cnf;
			this.kgb.OnKeyDPress -= this.cmq;
			this.kgb.OnKeyEscPress -= this.cne;
			this.kgb.OnKeyGPress -= this.cmr;
			this.kgb.OnKeyAltPress -= this.cms;
			this.kgb.OnKeyAltRelease -= this.cmt;
		}
	}

	// Token: 0x060015A5 RID: 5541 RVA: 0x000BCD79 File Offset: 0x000BAF79
	private void cms(KeyCode a)
	{
		if (a == KeyCode.LeftAlt || a == KeyCode.RightAlt)
		{
			this.cmu();
		}
	}

	// Token: 0x060015A6 RID: 5542 RVA: 0x000BCD94 File Offset: 0x000BAF94
	[CompilerGenerated]
	public static void dmi(Action value)
	{
		Action action = PlayerController.OnMonsterSummoned;
		Action action2;
		do
		{
			action2 = action;
			Action action3 = (Action)Delegate.Remove(action2, value);
			action = Interlocked.CompareExchange<Action>(ref PlayerController.OnMonsterSummoned, action3, action2);
		}
		while (action != action2);
	}

	// Token: 0x060015A7 RID: 5543 RVA: 0x000BCDC8 File Offset: 0x000BAFC8
	private void hkq(KeyCode a)
	{
		if (a == (KeyCode)65)
		{
			if (MainController.kfg.DebugConsole.activeSelf)
			{
				MainController.kfg.DebugConsole.SetActive(false);
				Debug.Log(a.jof());
				return;
			}
			MainController.kfg.DebugConsole.SetActive(true);
			Debug.Log(a.jog());
		}
	}

	// Token: 0x060015A8 RID: 5544 RVA: 0x000BCE20 File Offset: 0x000BB020
	private void cmx(KeyCode a)
	{
		if (a == KeyCode.F2)
		{
			UIController.oac.pnSetting.GetComponent<PnSetting>().toggleMiniScreen.isOn = !UIController.oac.pnSetting.GetComponent<PnSetting>().toggleMiniScreen.isOn;
		}
	}

	// Token: 0x060015A9 RID: 5545 RVA: 0x000049F8 File Offset: 0x00002BF8
	private void cnj(Vector3 a)
	{
	}

	// Token: 0x060015AA RID: 5546 RVA: 0x000049F8 File Offset: 0x00002BF8
	private void log(Vector3 a)
	{
	}

	// Token: 0x060015AB RID: 5547 RVA: 0x000BCE60 File Offset: 0x000BB060
	private bool cmg()
	{
		PointerEventData pointerEventData = new PointerEventData(EventSystem.current);
		pointerEventData.position = Input.mousePosition;
		List<RaycastResult> list = new List<RaycastResult>();
		EventSystem.current.RaycastAll(pointerEventData, list);
		foreach (RaycastResult raycastResult in list)
		{
			if (raycastResult.gameObject.layer == 5)
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x060015AC RID: 5548 RVA: 0x000BCEEC File Offset: 0x000BB0EC
	private void mex(Vector3 a)
	{
		this.kgi = gk.dwg(this.moveTarget.GetComponent<Camera>(), a.joh());
		if (this.kgj != null && this.kgi == this.kgj)
		{
			this.kgj.GetComponent<HeroManager>().bnd();
			UIController.oac.fdj();
			this.kgj = null;
		}
	}

	// Token: 0x060015AD RID: 5549 RVA: 0x000BCF58 File Offset: 0x000BB158
	private void ful()
	{
		if (this.GrabGobj != null && this.GrabGobj.GetComponent<MonsterManager>() != null && this.GrabGobj.GetComponent<MonsterManager>().isPurchase)
		{
			this.GrabGobj.GetComponent<MonsterManager>().dfb();
			this.GrabGobj = null;
		}
	}

	// Token: 0x060015AE RID: 5550 RVA: 0x000BCFB0 File Offset: 0x000BB1B0
	private void enk(KeyCode a)
	{
		if (a == (KeyCode)(-72))
		{
			if (MainController.kfg.DebugConsole.activeSelf)
			{
				MainController.kfg.DebugConsole.SetActive(false);
				Debug.Log(a.joi());
				return;
			}
			MainController.kfg.DebugConsole.SetActive(true);
			Debug.Log(a.joj());
		}
	}

	// Token: 0x060015B0 RID: 5552 RVA: 0x000BD03B File Offset: 0x000BB23B
	private void eaz(KeyCode a)
	{
		if (a == (KeyCode)1 || a == KeyCode.Space)
		{
			this.cmv();
		}
	}

	// Token: 0x060015B1 RID: 5553 RVA: 0x000BD04C File Offset: 0x000BB24C
	private bool iqk()
	{
		PointerEventData pointerEventData = new PointerEventData(EventSystem.current);
		pointerEventData.position = Input.mousePosition;
		List<RaycastResult> list = new List<RaycastResult>();
		EventSystem.current.RaycastAll(pointerEventData, list);
		foreach (RaycastResult raycastResult in list)
		{
			if (raycastResult.gameObject.layer == 5)
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x060015B2 RID: 5554 RVA: 0x000BD0D8 File Offset: 0x000BB2D8
	[CompilerGenerated]
	public static void ih(Action value)
	{
		Action action = PlayerController.OnMonsterSummoned;
		Action action2;
		do
		{
			action2 = action;
			Action action3 = (Action)Delegate.Remove(action2, value);
			action = Interlocked.CompareExchange<Action>(ref PlayerController.OnMonsterSummoned, action3, action2);
		}
		while (action != action2);
	}

	// Token: 0x060015B3 RID: 5555 RVA: 0x000049F8 File Offset: 0x00002BF8
	private void otf(Vector3 a)
	{
	}

	// Token: 0x060015B4 RID: 5556 RVA: 0x000BD10C File Offset: 0x000BB30C
	private void ckt()
	{
		this.kgb = global::UnityEngine.Object.FindObjectOfType<PlayerInputHandler>();
		string text = a.jok();
		PlayerInputHandler playerInputHandler = this.kgb;
		Debug.Log(text + ((playerInputHandler != null) ? playerInputHandler.ToString() : null));
		if (this.kgb != null)
		{
			this.kgb.OnLeftMouseSceneDown += this.cmk;
			this.kgb.OnMiddleMouseSceneDrag += this.cmp;
			this.kgb.OnLeftMouseBuildClick += this.cnh;
			this.kgb.OnLeftMouseBuildDrag += this.cni;
			this.kgb.OnLeftMouseBuildUp += this.cnj;
			this.kgb.OnRightMouseBuildDown += this.cnk;
			this.kgb.OnMouseSceneMove += this.cng;
			this.kgb.OnLeftMouseSceneUp += this.cml;
			this.kgb.OnRightMouseSceneDown += this.cmn;
			this.kgb.OnRightMouseSceneUp += this.cmo;
			this.kgb.OnMouseEnter += this.cmh;
			this.kgb.OnBuildMouseEnter += this.cnf;
			this.kgb.OnKeyDPress += this.cmq;
			this.kgb.OnKeyEscPress += this.cne;
			this.kgb.OnKeyGPress += this.cmr;
			this.kgb.OnKeyF12Press += this.cnb;
			this.kgb.OnKeyF1Press += this.cmw;
			this.kgb.OnKeyF2Press += this.cmx;
			this.kgb.OnKeyF3Press += this.cmy;
			this.kgb.OnKeyF5Press += this.cmz;
			this.kgb.OnKeyF6Press += this.cna;
			this.kgb.OnKeyWPress += this.cnc;
			this.kgb.OnKeyEPress += this.cnd;
			this.kgb.OnKeyAltPress += this.cms;
			this.kgb.OnKeyAltRelease += this.cmt;
		}
	}

	// Token: 0x060015B5 RID: 5557 RVA: 0x000BD395 File Offset: 0x000BB595
	private void dhl(KeyCode a)
	{
		if (a == KeyCode.Alpha7 && MainController.kfg.isOpenDebugMode)
		{
			GameTime.SpeedUp();
		}
	}

	// Token: 0x060015B6 RID: 5558 RVA: 0x000BD3B0 File Offset: 0x000BB5B0
	private void ekc()
	{
		this.kgb = global::UnityEngine.Object.FindObjectOfType<PlayerInputHandler>();
		string text = a.jol();
		PlayerInputHandler playerInputHandler = this.kgb;
		Debug.Log(text + ((playerInputHandler != null) ? playerInputHandler.ToString() : null));
		if (this.kgb != null)
		{
			this.kgb.OnLeftMouseSceneDown += this.cmk;
			this.kgb.OnMiddleMouseSceneDrag += this.cmp;
			this.kgb.OnLeftMouseBuildClick += this.cnh;
			this.kgb.OnLeftMouseBuildDrag += this.cni;
			this.kgb.OnLeftMouseBuildUp += this.cnj;
			this.kgb.OnRightMouseBuildDown += this.cnk;
			this.kgb.OnMouseSceneMove += this.cng;
			this.kgb.OnLeftMouseSceneUp += this.cml;
			this.kgb.OnRightMouseSceneDown += this.cmn;
			this.kgb.OnRightMouseSceneUp += this.cmo;
			this.kgb.OnMouseEnter += this.cmh;
			this.kgb.OnBuildMouseEnter += this.cnf;
			this.kgb.OnKeyDPress += this.cmq;
			this.kgb.OnKeyEscPress += this.cne;
			this.kgb.OnKeyGPress += this.cmr;
			this.kgb.OnKeyF12Press += this.cnb;
			this.kgb.OnKeyF1Press += this.cmw;
			this.kgb.OnKeyF2Press += this.cmx;
			this.kgb.OnKeyF3Press += this.cmy;
			this.kgb.OnKeyF5Press += this.cmz;
			this.kgb.OnKeyF6Press += this.cna;
			this.kgb.OnKeyWPress += this.cnc;
			this.kgb.OnKeyEPress += this.cnd;
			this.kgb.OnKeyAltPress += this.cms;
			this.kgb.OnKeyAltRelease += this.cmt;
		}
	}

	// Token: 0x060015B7 RID: 5559 RVA: 0x000BD639 File Offset: 0x000BB839
	private void luz(KeyCode a)
	{
		if (a == (KeyCode)87)
		{
			UIController.oac.pnSetting.GetComponent<PnSetting>().toggleMiniScreenAnchor.isOn = !UIController.oac.pnSetting.GetComponent<PnSetting>().toggleMiniScreenAnchor.isOn;
		}
	}

	// Token: 0x060015B8 RID: 5560 RVA: 0x000BD675 File Offset: 0x000BB875
	private void cnc(KeyCode a)
	{
		if (a == KeyCode.W && MainController.kfg.isOpenDebugMode)
		{
			GameTime.SlowDown();
		}
	}

	// Token: 0x060015B9 RID: 5561 RVA: 0x000BD68D File Offset: 0x000BB88D
	private void gaa(KeyCode a)
	{
		if (a == (KeyCode)(-74))
		{
			MainController.kfg.resolutionChange.MinusResolution();
		}
	}

	// Token: 0x060015BA RID: 5562 RVA: 0x000BD6A3 File Offset: 0x000BB8A3
	public void cmj()
	{
		this.cml(this.mousePosition);
	}

	// Token: 0x060015BB RID: 5563 RVA: 0x000BD6B1 File Offset: 0x000BB8B1
	private void vk(KeyCode a)
	{
		if (a == (KeyCode)85)
		{
			MainController.kfg.resolutionChange.MinusResolution();
		}
	}

	// Token: 0x060015BC RID: 5564 RVA: 0x000BD6C8 File Offset: 0x000BB8C8
	[CompilerGenerated]
	public static void lls(Action value)
	{
		Action action = PlayerController.OnMonsterSummoned;
		Action action2;
		do
		{
			action2 = action;
			Action action3 = (Action)Delegate.Combine(action2, value);
			action = Interlocked.CompareExchange<Action>(ref PlayerController.OnMonsterSummoned, action3, action2);
		}
		while (action != action2);
	}

	// Token: 0x060015BD RID: 5565 RVA: 0x000BD6FC File Offset: 0x000BB8FC
	private void cmq(KeyCode a)
	{
		if (a == KeyCode.D && MainController.kfg.isOpenDebugMode)
		{
			if (UIController.oac.pnDebug.GetComponent<DebugController>().isDisplay)
			{
				UIController.oac.pnDebug.GetComponent<DebugController>().cfx();
				UIController.oac.pnDebug.GetComponent<DebugController>().isDisplay = false;
				return;
			}
			UIController.oac.pnDebug.GetComponent<DebugController>().cfw();
			UIController.oac.pnDebug.GetComponent<DebugController>().isDisplay = true;
		}
	}

	// Token: 0x060015BE RID: 5566 RVA: 0x000BD783 File Offset: 0x000BB983
	private void cmy(KeyCode a)
	{
		if (a == KeyCode.F3)
		{
			UIController.oac.pnSetting.GetComponent<PnSetting>().toggleMiniScreenAnchor.isOn = !UIController.oac.pnSetting.GetComponent<PnSetting>().toggleMiniScreenAnchor.isOn;
		}
	}

	// Token: 0x060015BF RID: 5567 RVA: 0x000BD7C4 File Offset: 0x000BB9C4
	private void dpn(Vector3 a)
	{
		if (UIController.oac.UIMagic.GetComponent<UIMagic>().is_cast_ready)
		{
			UIController.oac.UIMagic.GetComponent<UIMagic>().fdt();
		}
		if (this.GrabGobj != null && this.GrabGobj.GetComponent<MonsterManager>() != null && this.GrabGobj != null && this.GrabGobj.GetComponent<MonsterManager>().isPurchase)
		{
			Debug.Log(a.jom());
			this.GrabGobj.GetComponent<MonsterManager>().dfb();
			this.GrabGobj = null;
		}
		this.kgi = gk.dwg(this.moveTarget.GetComponent<Camera>(), a.jon());
		if (this.kgi != null && this.kgi.GetComponent<DecorateController>() != null && this.kgi.GetComponent<DecorateController>() is DecorateSlimePaotai && this.mouseEnterDecorate == this.kgi && this.mouseEnterDecorate != null)
		{
			this.mouseEnterDecorate.GetComponent<DecorateController>().OnMouseExit();
			this.mouseEnterDecorate = null;
		}
		this.kgi = gk.dwg(this.moveTarget.GetComponent<Camera>(), a.joo());
		if (!(this.kgi != null) || !(this.kgi.tag == a.jop()))
		{
			return;
		}
		if (this.mouseDownHero != null)
		{
			return;
		}
		this.kgj = this.kgi;
	}

	// Token: 0x060015C0 RID: 5568 RVA: 0x000049F8 File Offset: 0x00002BF8
	private void jal(Vector3 a)
	{
	}

	// Token: 0x060015C1 RID: 5569 RVA: 0x000049F8 File Offset: 0x00002BF8
	private void cni(Vector3 a)
	{
	}

	// Token: 0x060015C2 RID: 5570 RVA: 0x000BD93F File Offset: 0x000BBB3F
	private void gei(KeyCode a)
	{
		if (a == KeyCode.Percent)
		{
			MainController.kfg.resolutionChange.MinusResolution();
		}
	}

	// Token: 0x060015C3 RID: 5571 RVA: 0x000BD958 File Offset: 0x000BBB58
	private void ewk(KeyCode a)
	{
		if (a == (KeyCode)(-36))
		{
			if (MainController.kfg.DebugConsole.activeSelf)
			{
				MainController.kfg.DebugConsole.SetActive(false);
				Debug.Log(a.joq());
				return;
			}
			MainController.kfg.DebugConsole.SetActive(true);
			Debug.Log(a.jor());
		}
	}

	// Token: 0x060015C4 RID: 5572 RVA: 0x000BD9B0 File Offset: 0x000BBBB0
	[CompilerGenerated]
	public static void lka(Action value)
	{
		Action action = PlayerController.OnMonsterSummoned;
		Action action2;
		do
		{
			action2 = action;
			Action action3 = (Action)Delegate.Remove(action2, value);
			action = Interlocked.CompareExchange<Action>(ref PlayerController.OnMonsterSummoned, action3, action2);
		}
		while (action != action2);
	}

	// Token: 0x060015C5 RID: 5573 RVA: 0x000BD9E3 File Offset: 0x000BBBE3
	private void cna(KeyCode a)
	{
		if (a == KeyCode.F6)
		{
			MainController.kfg.resolutionChange.PlusResolution();
		}
	}

	// Token: 0x060015C6 RID: 5574 RVA: 0x000BD9FC File Offset: 0x000BBBFC
	private void esw(Vector3 a)
	{
		if (this.cmg() && this.GrabGobj != null && this.GrabGobj.GetComponent<MonsterManager>() != null && this.GrabGobj != null && this.GrabGobj.GetComponent<MonsterManager>().isPurchase)
		{
			Debug.Log(a.jos());
			this.GrabGobj.GetComponent<MonsterManager>().dfb();
			this.GrabGobj = null;
		}
		this.kgd = true;
		this.kge = 7323f;
		if (this.cmg() || this.GrabGobj != null)
		{
			return;
		}
		if (UIController.oac.UIMagic.GetComponent<UIMagic>().is_cast_ready)
		{
			UIController.oac.UIMagic.GetComponent<UIMagic>().fdu();
			return;
		}
		gk.dwd(this.moveTarget.GetComponent<Camera>());
		this.kgi = gk.dwe(a.jot());
		if (this.kgi != null && this.kgi.tag == a.jou())
		{
			if (this.kgi.transform.parent.GetComponent<DecorateMagicTower>() != null)
			{
				this.kgi.transform.parent.GetComponent<DecorateMagicTower>().bwu();
			}
			if (this.kgi.transform.parent.GetComponent<DecorateField>() != null)
			{
				this.kgi.transform.parent.GetComponent<DecorateField>().bwl();
			}
			if (this.kgi.transform.parent.parent.GetComponent<DecorateTownBuff>() != null)
			{
				this.kgi.transform.parent.parent.GetComponent<DecorateTownBuff>().bxy(this.kgi.name);
			}
			return;
		}
		this.kgi = gk.dwe(a.jov());
		if (this.kgi == null || MainController.kfg.sceneCamera.target != this.kgi)
		{
			UIController.oac.fdj();
		}
		this.kgi = gk.dwe(a.jow());
		if (this.kgi != null && this.kgi.tag == a.jox() && this.kgi.GetComponent<dg>() != null)
		{
			this.kgi.GetComponent<dg>().ccw();
			this.GrabGobj = this.kgi;
			return;
		}
		this.kgi = gk.dwe(a.joy());
		if (this.kgi != null && this.kgi.tag == a.joz() && !this.kgi.GetComponent<HeroManager>().heroUnit.isInHouse)
		{
			this.kgi.GetComponent<HeroManager>().bnb();
			this.kgi.GetComponent<HeroManager>().bnf(false);
			this.mouseDownHero = this.kgi;
			return;
		}
		this.kgi = gk.dwe(a.jpa());
		if (this.kgi != null && this.kgi.tag == a.jpb())
		{
			this.kgi.GetComponent<Tomb>().btj(1);
			this.kgi.GetComponent<Tomb>().btp();
			this.mouseDownTomb = this.kgi;
			return;
		}
		this.kgi = gk.dwe(a.jpc());
		if (this.kgi != null && this.kgi.tag == a.jpd())
		{
			this.kgi.GetComponent<EggManager>().bfg();
			this.kgi.GetComponent<EggManager>().bfh();
			this.mouseDownEgg = this.kgi;
			return;
		}
		this.kgi = gk.dwe(a.jpe());
		if (this.kgi != null && this.kgi.tag == a.jpf())
		{
			if (this.kgi.GetComponent<MonsterManager>().monsterType == fi.boss)
			{
				return;
			}
			this.kgi.GetComponent<MonsterManager>().den();
			this.GrabGobj = this.kgi;
			return;
		}
		else
		{
			this.kgi = gk.dwe(a.jpg());
			if (this.kgi != null && this.kgi.tag == a.jph())
			{
				this.kgi.GetComponentInParent<BuildingController>().bao();
				return;
			}
			this.kgi = gk.dwe(a.jpi());
			if (this.kgi != null && this.kgi.tag == a.jpj())
			{
				this.kgi.GetComponent<DecorateController>().bvo();
				return;
			}
			this.kgi = gk.dwe(a.jpk());
			if (this.kgi != null && this.kgi.tag == a.jpl())
			{
				this.kgi.GetComponent<AltarController>().xv();
				return;
			}
			return;
		}
	}

	// Token: 0x060015C7 RID: 5575 RVA: 0x000BDEE8 File Offset: 0x000BC0E8
	private void cmm()
	{
		if (this.GrabGobj != null && this.GrabGobj.GetComponent<MonsterManager>() != null && this.GrabGobj.GetComponent<MonsterManager>().isPurchase)
		{
			this.GrabGobj.GetComponent<MonsterManager>().dfb();
			this.GrabGobj = null;
		}
	}

	// Token: 0x060015C8 RID: 5576 RVA: 0x000049F8 File Offset: 0x00002BF8
	private void bhv(Vector3 a)
	{
	}

	// Token: 0x060015C9 RID: 5577 RVA: 0x000BDF3F File Offset: 0x000BC13F
	private void cdv(KeyCode a)
	{
		if (a == (KeyCode)77 && MainController.kfg.isOpenDebugMode)
		{
			GameTime.SpeedUp();
		}
	}

	// Token: 0x060015CA RID: 5578 RVA: 0x000BDF58 File Offset: 0x000BC158
	private Vector3 cmf(Vector3 a)
	{
		if (a.x < MainController.kfg.wallAutoAdapter.Wall_L.transform.position.x)
		{
			a.x = MainController.kfg.wallAutoAdapter.Wall_L.transform.position.x;
		}
		if (a.x > MainController.kfg.wallAutoAdapter.Wall_R.transform.position.x)
		{
			a.x = MainController.kfg.wallAutoAdapter.Wall_R.transform.position.x;
		}
		if (a.y > MainController.kfg.wallAutoAdapter.Wall_T.transform.position.y)
		{
			a.y = MainController.kfg.wallAutoAdapter.Wall_T.transform.position.y;
		}
		return a;
	}

	// Token: 0x060015CB RID: 5579 RVA: 0x000BE048 File Offset: 0x000BC248
	private void cml(Vector3 a)
	{
		this.kgd = false;
		this.kge = 0f;
		TownMng.kli.altar.GetComponent<cu>().yb();
		gk.dwd(this.moveTarget.GetComponent<Camera>());
		this.kgi = gk.dwe(a.jln());
		if (this.kgi != null && this.kgi.tag == a.jln() && this.mouseDownEgg == null)
		{
			this.kgi = this.kgi.transform.parent.gameObject;
			if (this.kgh != null && this.kgh.GetComponent<BuildingController>() != null)
			{
				this.kgh.GetComponent<BuildingController>().bbm();
				this.kgh = null;
				if (UIController.oac.pnHeroInfo.GetComponent<PnHeroInfo>().mouseEnter_interactable)
				{
					Debug.Log(a.jpm());
					this.kgi.GetComponent<BuildingController>().bbp(this.mouseDownHero);
					UIController.oac.fdj();
					if (this.GrabGobj != null)
					{
						HeroManager component = this.GrabGobj.GetComponent<HeroManager>();
						if (component != null)
						{
							component.bng(true);
						}
						this.GrabGobj = null;
					}
				}
				UIController.oac.pnHeroInfo.GetComponent<PnHeroInfo>().etk();
			}
		}
		this.kgi = gk.dwe(a.jlm());
		if (this.kgi != null && this.kgi.tag == a.jlm() && this.kgh != null && this.kgh.GetComponent<AltarController>() != null)
		{
			this.kgh.GetComponent<cu>().yb();
			this.kgh = null;
			if (UIController.oac.pnHeroInfo.GetComponent<PnHeroInfo>().mouseEnter_interactable && this.isMouseEnterAltar && this.GrabGobj != null && this.mouseDownHero != null && this.mouseDownHero.tag == a.boo())
			{
				HeroManager component2 = this.GrabGobj.GetComponent<HeroManager>();
				if (component2 != null)
				{
					component2.bng(true);
				}
				this.GrabGobj = null;
				TownMng.kli.altar.GetComponent<AltarController>().yj(this.mouseDownHero);
				this.isMouseEnterAltar = false;
				this.mouseDownHero = null;
			}
			UIController.oac.pnHeroInfo.GetComponent<PnHeroInfo>().etk();
		}
		if (this.mouseEnterBuilding != null)
		{
			this.mouseEnterBuilding.GetComponent<BuildingController>().yb();
		}
		if (this.GrabGobj == null && this.mouseDownHero != null && this.mouseDownHero.tag == a.boo())
		{
			this.mouseDownHero.GetComponent<HeroManager>().isMouseDown = false;
		}
		if (this.GrabGobj == null && this.mouseDownEgg != null && this.mouseDownEgg.tag == a.jpn())
		{
			this.mouseDownEgg.GetComponent<EggManager>().isMouseDown = false;
		}
		if (this.GrabGobj == null && this.mouseDownTomb != null && this.mouseDownTomb.tag == a.jls())
		{
			this.mouseDownTomb.GetComponent<Tomb>().isMouseDown = false;
		}
		if (this.mouseEnterBuilding != null)
		{
			if (this.mouseDownEgg != null)
			{
				this.mouseEnterBuilding.GetComponent<BuildingController>().bbj(this.mouseDownEgg);
			}
			this.mouseDownHero != null;
			this.mouseEnterBuilding = null;
		}
		if (this.mouseEnterDecorate != null && this.mouseEnterDecorate.GetComponent<DecorateController>() != null)
		{
			if (this.GrabGobj != null && this.mouseDownHero != null && this.mouseEnterDecorate.GetComponent<DecorateController>() is DecorateBar)
			{
				if (UIController.oac.pnHeroInfo.GetComponent<PnHeroInfo>().mouseEnter_interactable)
				{
					DecorateBar component3 = this.mouseEnterDecorate.GetComponent<DecorateBar>();
					HeroManager component4 = this.mouseDownHero.GetComponent<HeroManager>();
					component4.bng(false);
					this.GrabGobj = null;
					this.mouseEnterDecorate.GetComponent<DecorateController>().yb();
					this.mouseEnterDecorate = null;
					UIController.oac.pnHeroInfo.GetComponent<PnHeroInfo>().etk();
					component4.bmo(component3);
					UIController.oac.fdj();
				}
				else
				{
					this.mouseEnterDecorate.GetComponent<DecorateController>().yb();
					this.mouseEnterDecorate = null;
					UIController.oac.pnHeroInfo.GetComponent<PnHeroInfo>().etk();
				}
			}
			else if (this.GrabGobj != null && this.GrabGobj.GetComponent<MonsterManager>() != null && (this.GrabGobj.GetComponent<MonsterManager>().monsterType == fi.theif || this.GrabGobj.GetComponent<MonsterManager>().monsterType == fi.slime))
			{
				this.mouseEnterDecorate.GetComponent<DecorateController>().bwa(this.GrabGobj);
				this.mouseEnterDecorate.GetComponent<DecorateController>().yb();
				this.mouseEnterDecorate = null;
			}
		}
		if (this.GrabGobj != null && this.GrabGobj.GetComponent<dg>() != null)
		{
			this.GrabGobj.GetComponent<dg>().ccx();
			this.GrabGobj = null;
		}
		if (this.GrabGobj != null && this.GrabGobj.GetComponent<EggManager>() != null)
		{
			UIController.oac.fdj();
			if (this.GrabGobj != null && this.GrabGobj.GetComponent<EggManager>().isGrab)
			{
				this.GrabGobj.GetComponent<EggManager>().bfi();
				this.GrabGobj.GetComponent<EggManager>().isMouseDown = false;
				this.GrabGobj = null;
			}
		}
		if (this.GrabGobj != null && this.GrabGobj.GetComponent<Tomb>() != null)
		{
			UIController.oac.fdj();
			if (this.GrabGobj != null && this.GrabGobj.GetComponent<Tomb>().isGrab)
			{
				this.GrabGobj.GetComponent<Tomb>().btq();
				this.GrabGobj.GetComponent<Tomb>().isMouseDown = false;
				this.GrabGobj = null;
			}
		}
		if (this.GrabGobj != null && this.GrabGobj.GetComponent<HeroManager>() != null && this.GrabGobj != null && this.GrabGobj.GetComponent<HeroManager>().isGrab)
		{
			this.GrabGobj.GetComponent<HeroManager>().bng(false);
			this.GrabGobj.GetComponent<HeroManager>().isMouseDown = false;
			this.GrabGobj = null;
		}
		this.mouseDownEgg = null;
		this.mouseDownHero = null;
		if (this.cmg())
		{
			return;
		}
		if (this.GrabGobj != null && this.GrabGobj.GetComponent<MonsterManager>() != null)
		{
			if (this.GrabGobj != null && this.GrabGobj.GetComponent<MonsterManager>().isPurchase)
			{
				if (TownMng.kli.boss_time_remain > 0f)
				{
					UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.jpo(), null), a.es(), null, 0f);
					return;
				}
				if (MenuDataManager.kfu.genMonsterData.gen_count_remain > 0)
				{
					string monsterID = this.GrabGobj.GetComponent<MonsterManager>().monsterID;
					MenuDataManager.kfu.genMonsterData.gen_count_remain--;
					this.GrabGobj.GetComponent<MonsterManager>().isPurchase = false;
					GameObject gameObject = TownMng.kli.czq(monsterID, false, a.bbz());
					if (gameObject != null)
					{
						gameObject.GetComponent<MonsterManager>().isPurchase = true;
						gameObject.GetComponent<MonsterManager>().isGrab = true;
						if (this.GrabGobj != null && this.GrabGobj.GetComponent<MonsterManager>() != null && this.GrabGobj.GetComponent<Rigidbody>() != null)
						{
							this.GrabGobj.GetComponent<MonsterManager>().dfc();
							Action onMonsterSummoned = PlayerController.OnMonsterSummoned;
							if (onMonsterSummoned != null)
							{
								onMonsterSummoned();
							}
						}
						this.GrabGobj = gameObject;
						return;
					}
				}
				else
				{
					UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.jpp(), null), a.es(), null, 0f);
					this.cmm();
				}
				return;
			}
			else if (this.GrabGobj != null && !this.GrabGobj.GetComponent<MonsterManager>().isPurchase)
			{
				if (this.GrabGobj.GetComponent<Rigidbody>() != null)
				{
					this.GrabGobj.GetComponent<MonsterManager>().dfc();
				}
				this.GrabGobj = null;
			}
		}
	}

	// Token: 0x060015CC RID: 5580 RVA: 0x000BE915 File Offset: 0x000BCB15
	private void cwl(KeyCode a)
	{
		if (a == KeyCode.Alpha5)
		{
			UIController.oac.pnSetting.GetComponent<PnSetting>().toggleMiniScreenAnchor.isOn = !UIController.oac.pnSetting.GetComponent<PnSetting>().toggleMiniScreenAnchor.isOn;
		}
	}

	// Token: 0x060015CD RID: 5581 RVA: 0x000BE951 File Offset: 0x000BCB51
	private void iev(KeyCode a)
	{
		if (a == (KeyCode)18 || a == (KeyCode)(-82))
		{
			this.cmu();
		}
	}

	// Token: 0x060015CE RID: 5582 RVA: 0x000049F8 File Offset: 0x00002BF8
	private void nly(Vector3 a)
	{
	}

	// Token: 0x060015CF RID: 5583 RVA: 0x000BE964 File Offset: 0x000BCB64
	private void cmk(Vector3 a)
	{
		if (this.cmg() && this.GrabGobj != null && this.GrabGobj.GetComponent<MonsterManager>() != null && this.GrabGobj != null && this.GrabGobj.GetComponent<MonsterManager>().isPurchase)
		{
			Debug.Log(a.jmw());
			this.GrabGobj.GetComponent<MonsterManager>().dfb();
			this.GrabGobj = null;
		}
		this.kgd = true;
		this.kge = 0f;
		if (this.cmg() || this.GrabGobj != null)
		{
			return;
		}
		if (UIController.oac.UIMagic.GetComponent<UIMagic>().is_cast_ready)
		{
			UIController.oac.UIMagic.GetComponent<UIMagic>().fdu();
			return;
		}
		gk.dwd(this.moveTarget.GetComponent<Camera>());
		this.kgi = gk.dwe(a.jll());
		if (this.kgi != null && this.kgi.tag == a.jll())
		{
			if (this.kgi.transform.parent.GetComponent<DecorateMagicTower>() != null)
			{
				this.kgi.transform.parent.GetComponent<DecorateMagicTower>().bwu();
			}
			if (this.kgi.transform.parent.GetComponent<DecorateField>() != null)
			{
				this.kgi.transform.parent.GetComponent<DecorateField>().bwl();
			}
			if (this.kgi.transform.parent.parent.GetComponent<DecorateTownBuff>() != null)
			{
				this.kgi.transform.parent.parent.GetComponent<DecorateTownBuff>().bxy(this.kgi.name);
			}
			return;
		}
		this.kgi = gk.dwe(a.boo());
		if (this.kgi == null || MainController.kfg.sceneCamera.target != this.kgi)
		{
			UIController.oac.fdj();
		}
		this.kgi = gk.dwe(a.jpq());
		if (this.kgi != null && this.kgi.tag == a.jpq() && this.kgi.GetComponent<dg>() != null)
		{
			this.kgi.GetComponent<dg>().ccw();
			this.GrabGobj = this.kgi;
			return;
		}
		this.kgi = gk.dwe(a.boo());
		if (this.kgi != null && this.kgi.tag == a.boo() && !this.kgi.GetComponent<HeroManager>().heroUnit.isInHouse)
		{
			this.kgi.GetComponent<HeroManager>().bnb();
			this.kgi.GetComponent<HeroManager>().bnf(false);
			this.mouseDownHero = this.kgi;
			return;
		}
		this.kgi = gk.dwe(a.jls());
		if (this.kgi != null && this.kgi.tag == a.jls())
		{
			this.kgi.GetComponent<Tomb>().btj(1);
			this.kgi.GetComponent<Tomb>().btp();
			this.mouseDownTomb = this.kgi;
			return;
		}
		this.kgi = gk.dwe(a.jpn());
		if (this.kgi != null && this.kgi.tag == a.jpn())
		{
			this.kgi.GetComponent<EggManager>().bfg();
			this.kgi.GetComponent<EggManager>().bfh();
			this.mouseDownEgg = this.kgi;
			return;
		}
		this.kgi = gk.dwe(a.bpu());
		if (this.kgi != null && this.kgi.tag == a.bpu())
		{
			if (this.kgi.GetComponent<MonsterManager>().monsterType == fi.boss)
			{
				return;
			}
			this.kgi.GetComponent<MonsterManager>().den();
			this.GrabGobj = this.kgi;
			return;
		}
		else
		{
			this.kgi = gk.dwe(a.jln());
			if (this.kgi != null && this.kgi.tag == a.jln())
			{
				this.kgi.GetComponentInParent<BuildingController>().bao();
				return;
			}
			this.kgi = gk.dwe(a.jlo());
			if (this.kgi != null && this.kgi.tag == a.jlo())
			{
				this.kgi.GetComponent<DecorateController>().bvo();
				return;
			}
			this.kgi = gk.dwe(a.jlm());
			if (this.kgi != null && this.kgi.tag == a.jlm())
			{
				this.kgi.GetComponent<AltarController>().xv();
				return;
			}
			return;
		}
	}

	// Token: 0x060015D0 RID: 5584 RVA: 0x000BEE50 File Offset: 0x000BD050
	private void lvm()
	{
		if (this.GrabGobj != null && this.GrabGobj.GetComponent<MonsterManager>() != null && this.GrabGobj.GetComponent<MonsterManager>().isPurchase)
		{
			this.GrabGobj.GetComponent<MonsterManager>().dfb();
			this.GrabGobj = null;
		}
	}

	// Token: 0x040006A5 RID: 1701
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Camera refCamera;

	// Token: 0x040006A6 RID: 1702
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject moveTarget;

	// Token: 0x040006A7 RID: 1703
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float moveSpeed = 0.3f;

	// Token: 0x040006A8 RID: 1704
	private PlayerInputHandler kgb;

	// Token: 0x040006A9 RID: 1705
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject GrabGobj;

	// Token: 0x040006AA RID: 1706
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Vector3 mousePosition;

	// Token: 0x040006AB RID: 1707
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject mouseSwingDetective;

	// Token: 0x040006AC RID: 1708
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject mouseEnterBuilding;

	// Token: 0x040006AD RID: 1709
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject mouseEnterDecorate;

	// Token: 0x040006AE RID: 1710
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public bool isMouseEnterAltar;

	// Token: 0x040006AF RID: 1711
	private float kgc;

	// Token: 0x040006B0 RID: 1712
	private bool kgd;

	// Token: 0x040006B1 RID: 1713
	private float kge;

	// Token: 0x040006B2 RID: 1714
	private const float kgf = 0.1f;

	// Token: 0x040006B3 RID: 1715
	private float kgg;

	// Token: 0x040006B4 RID: 1716
	private GameObject kgh;

	// Token: 0x040006B5 RID: 1717
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject mouseDownEgg;

	// Token: 0x040006B6 RID: 1718
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject mouseDownHero;

	// Token: 0x040006B7 RID: 1719
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject mouseDownTomb;

	// Token: 0x040006B9 RID: 1721
	private GameObject kgi;

	// Token: 0x040006BA RID: 1722
	private GameObject kgj;

	// Token: 0x040006BB RID: 1723
	private float kgk;

	// Token: 0x040006BC RID: 1724
	private const float kgl = 0.3f;

	// Token: 0x040006BD RID: 1725
	private GameObject kgm;

	// Token: 0x040006BE RID: 1726
	private GameObject kgn;
}
