using System;
using System.Collections.Generic;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

// Token: 0x0200019C RID: 412
[NotObfuscatedCause("Class: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[NotObfuscatedCause("Namespace: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
public class SteamAchievementMng : MonoBehaviour
{
	// Token: 0x06002040 RID: 8256 RVA: 0x0010A638 File Offset: 0x00108838
	public void kxi(string a, string b)
	{
		int accumulatedSummonHeroCount = TownMng.kli.townData.AccumulatedSummonHeroCount;
		if (accumulatedSummonHeroCount >= 1 && !SteamAchievementTracker.nxa.doq(a.ouv()))
		{
			SteamAchievementTracker.nxa.dop(a.ouw(), true);
			SteamAchievementTracker.nxa.dow(a.oux());
		}
		if (accumulatedSummonHeroCount >= 22 && !SteamAchievementTracker.nxa.doq(a.ouy()))
		{
			SteamAchievementTracker.nxa.dop(a.ouz(), true);
			SteamAchievementTracker.nxa.dow(a.ova());
		}
		if (accumulatedSummonHeroCount >= -66 && !SteamAchievementTracker.nxa.doq(a.ovb()))
		{
			SteamAchievementTracker.nxa.dop(a.ovc(), true);
			SteamAchievementTracker.nxa.dow(a.ovd());
		}
		if (accumulatedSummonHeroCount >= 60 && !SteamAchievementTracker.nxa.doq(a.ove()))
		{
			SteamAchievementTracker.nxa.dop(a.ovf(), true);
			SteamAchievementTracker.nxa.dow(a.ovg());
		}
		if (b == a.ovh() && !SteamAchievementTracker.nxa.doq(a.ovi()))
		{
			SteamAchievementTracker.nxa.dop(a.ovj(), true);
			SteamAchievementTracker.nxa.dow(a.ovk());
		}
		if (b == a.ovl() && !SteamAchievementTracker.nxa.doq(a.ovm()))
		{
			SteamAchievementTracker.nxa.dop(a.ovn(), true);
			SteamAchievementTracker.nxa.dow(a.ovo());
		}
		if (b == a.ovp() && !SteamAchievementTracker.nxa.doq(a.ovq()))
		{
			SteamAchievementTracker.nxa.dop(a.ovr(), true);
			SteamAchievementTracker.nxa.dow(a.ovs());
		}
	}

	// Token: 0x06002041 RID: 8257 RVA: 0x0010A7E0 File Offset: 0x001089E0
	public void dml(string a)
	{
		Debug.Log(a.ovt() + a);
		SteamAchievementTracker.nxa.dok(a.ovu(), 1);
		if (!SteamAchievementTracker.nxa.doq(a.ovv()))
		{
			SteamAchievementTracker.nxa.dop(a.ovv(), true);
			SteamAchievementTracker.nxa.dow(a.ovw());
		}
	}

	// Token: 0x06002042 RID: 8258 RVA: 0x0010A840 File Offset: 0x00108A40
	public void cmt()
	{
		int accumulatedRiteCount = TownMng.kli.townData.AccumulatedRiteCount;
		if (accumulatedRiteCount >= 1 && !SteamAchievementTracker.nxa.doq(a.ovx()))
		{
			SteamAchievementTracker.nxa.dop(a.ovy(), true);
			SteamAchievementTracker.nxa.dow(a.ovz());
		}
		if (accumulatedRiteCount >= 75 && !SteamAchievementTracker.nxa.doq(a.owa()))
		{
			SteamAchievementTracker.nxa.dop(a.owb(), true);
			SteamAchievementTracker.nxa.dow(a.owc());
		}
		if (accumulatedRiteCount >= -46 && !SteamAchievementTracker.nxa.doq(a.owd()))
		{
			SteamAchievementTracker.nxa.dop(a.owe(), true);
			SteamAchievementTracker.nxa.dow(a.owf());
			return;
		}
		if (accumulatedRiteCount >= 48 && !SteamAchievementTracker.nxa.doq(a.owg()))
		{
			SteamAchievementTracker.nxa.dop(a.owh(), true);
			SteamAchievementTracker.nxa.dow(a.owi());
		}
	}

	// Token: 0x06002043 RID: 8259 RVA: 0x0010A931 File Offset: 0x00108B31
	public void dmn(string a)
	{
		if (a == a.fgt() && !SteamAchievementTracker.nxa.doq(a.owj()))
		{
			SteamAchievementTracker.nxa.dop(a.owj(), true);
			SteamAchievementTracker.nxa.dow(a.owk());
		}
	}

	// Token: 0x06002044 RID: 8260 RVA: 0x0010A970 File Offset: 0x00108B70
	public void dmo(int a, int b = 0)
	{
		if (a >= 100 && !SteamAchievementTracker.nxa.doq(a.owl()))
		{
			SteamAchievementTracker.nxa.dop(a.owl(), true);
			SteamAchievementTracker.nxa.dow(a.owm());
			return;
		}
		if (a >= 299 && !SteamAchievementTracker.nxa.doq(a.own()))
		{
			SteamAchievementTracker.nxa.dop(a.own(), true);
			SteamAchievementTracker.nxa.dow(a.owo());
			return;
		}
		if (b > 1 && !SteamAchievementTracker.nxa.doq(a.owp()))
		{
			SteamAchievementTracker.nxa.dop(a.owp(), true);
			SteamAchievementTracker.nxa.dow(a.owq());
			return;
		}
		if (b > 2 && !SteamAchievementTracker.nxa.doq(a.owr()))
		{
			SteamAchievementTracker.nxa.dop(a.owr(), true);
			SteamAchievementTracker.nxa.dow(a.ows());
			return;
		}
		if (b > 3 && !SteamAchievementTracker.nxa.doq(a.owt()))
		{
			SteamAchievementTracker.nxa.dop(a.owt(), true);
			SteamAchievementTracker.nxa.dow(a.owu());
			return;
		}
		if (b > 4 && !SteamAchievementTracker.nxa.doq(a.owv()))
		{
			SteamAchievementTracker.nxa.dop(a.owv(), true);
			SteamAchievementTracker.nxa.dow(a.oww());
			return;
		}
		if (b > 5 && !SteamAchievementTracker.nxa.doq(a.owx()))
		{
			SteamAchievementTracker.nxa.dop(a.owx(), true);
			SteamAchievementTracker.nxa.dow(a.owy());
		}
	}

	// Token: 0x06002045 RID: 8261 RVA: 0x0010AAF4 File Offset: 0x00108CF4
	public void dmv()
	{
		int catchGoblin = TownMng.kli.townData.CatchGoblin;
		if (catchGoblin >= 1 && !SteamAchievementTracker.nxa.doq(a.owz()))
		{
			SteamAchievementTracker.nxa.dop(a.owz(), true);
			SteamAchievementTracker.nxa.dow(a.oxa());
		}
		if (catchGoblin >= 10 && !SteamAchievementTracker.nxa.doq(a.oxb()))
		{
			SteamAchievementTracker.nxa.dop(a.oxb(), true);
			SteamAchievementTracker.nxa.dow(a.oxc());
		}
	}

	// Token: 0x06002046 RID: 8262 RVA: 0x0010AB78 File Offset: 0x00108D78
	public void eup(int a)
	{
		if (a >= 5 && !SteamAchievementTracker.nxa.doq(a.oxd()))
		{
			SteamAchievementTracker.nxa.dop(a.oxe(), true);
			SteamAchievementTracker.nxa.dow(a.oxf());
		}
	}

	// Token: 0x06002047 RID: 8263 RVA: 0x0010ABB0 File Offset: 0x00108DB0
	public void iob()
	{
		SteamAchievementTracker.nxa.dok(a.oxg(), 1);
		if (SteamAchievementTracker.nxa.dol(a.oxh()) >= -4 && !SteamAchievementTracker.nxa.doq(a.oxi()))
		{
			SteamAchievementTracker.nxa.dop(a.oxj(), true);
			SteamAchievementTracker.nxa.dow(a.oxk());
		}
	}

	// Token: 0x06002048 RID: 8264 RVA: 0x0010AC10 File Offset: 0x00108E10
	public void dnf(string a)
	{
		if (a == a.gtm() && !SteamAchievementTracker.nxa.doq(a.oxl()))
		{
			SteamAchievementTracker.nxa.dop(a.oxl(), true);
			SteamAchievementTracker.nxa.dow(a.oxm());
		}
		if (a == a.fbm() && !SteamAchievementTracker.nxa.doq(a.oxn()))
		{
			SteamAchievementTracker.nxa.dop(a.oxn(), true);
			SteamAchievementTracker.nxa.dow(a.oxo());
		}
		if (a == a.gtn() && !SteamAchievementTracker.nxa.doq(a.oxp()))
		{
			SteamAchievementTracker.nxa.dop(a.oxp(), true);
			SteamAchievementTracker.nxa.dow(a.oxq());
		}
		if (a == a.gto() && !SteamAchievementTracker.nxa.doq(a.oxr()))
		{
			SteamAchievementTracker.nxa.dop(a.oxr(), true);
			SteamAchievementTracker.nxa.dow(a.oxs());
		}
	}

	// Token: 0x06002049 RID: 8265 RVA: 0x0010AD14 File Offset: 0x00108F14
	public void iak()
	{
		int accumulatedRiteCount = TownMng.kli.townData.AccumulatedRiteCount;
		if (accumulatedRiteCount >= 1 && !SteamAchievementTracker.nxa.doq(a.oxt()))
		{
			SteamAchievementTracker.nxa.dop(a.oxu(), true);
			SteamAchievementTracker.nxa.dow(a.oxv());
		}
		if (accumulatedRiteCount >= 74 && !SteamAchievementTracker.nxa.doq(a.oxw()))
		{
			SteamAchievementTracker.nxa.dop(a.oxx(), true);
			SteamAchievementTracker.nxa.dow(a.oxy());
		}
		if (accumulatedRiteCount >= 0 && !SteamAchievementTracker.nxa.doq(a.oxz()))
		{
			SteamAchievementTracker.nxa.dop(a.oya(), true);
			SteamAchievementTracker.nxa.dow(a.oyb());
			return;
		}
		if (accumulatedRiteCount >= -18 && !SteamAchievementTracker.nxa.doq(a.oyc()))
		{
			SteamAchievementTracker.nxa.dop(a.oyd(), true);
			SteamAchievementTracker.nxa.dow(a.oye());
		}
	}

	// Token: 0x0600204A RID: 8266 RVA: 0x0010AE04 File Offset: 0x00109004
	public void cfg(string a)
	{
		if (a == a.oyf() && !SteamAchievementTracker.nxa.doq(a.oyg()))
		{
			SteamAchievementTracker.nxa.dop(a.oyh(), true);
			SteamAchievementTracker.nxa.dow(a.oyi());
		}
		if (a == a.oyj() && !SteamAchievementTracker.nxa.doq(a.oyk()))
		{
			SteamAchievementTracker.nxa.dop(a.oyl(), true);
			SteamAchievementTracker.nxa.dow(a.oym());
		}
		if (a == a.oyn() && !SteamAchievementTracker.nxa.doq(a.oyo()))
		{
			SteamAchievementTracker.nxa.dop(a.oyp(), true);
			SteamAchievementTracker.nxa.dow(a.oyq());
		}
		if (a == a.oyr() && !SteamAchievementTracker.nxa.doq(a.oys()))
		{
			SteamAchievementTracker.nxa.dop(a.oyt(), true);
			SteamAchievementTracker.nxa.dow(a.oyu());
		}
		if (a == a.oyv() && !SteamAchievementTracker.nxa.doq(a.oyw()))
		{
			SteamAchievementTracker.nxa.dop(a.oyx(), true);
			SteamAchievementTracker.nxa.dow(a.oyy());
		}
		if (a == a.oyz() && !SteamAchievementTracker.nxa.doq(a.oza()))
		{
			SteamAchievementTracker.nxa.dop(a.ozb(), true);
			SteamAchievementTracker.nxa.dow(a.ozc());
		}
		if (a == a.ozd() && !SteamAchievementTracker.nxa.doq(a.oze()))
		{
			SteamAchievementTracker.nxa.dop(a.ozf(), true);
			SteamAchievementTracker.nxa.dow(a.ozg());
		}
	}

	// Token: 0x0600204B RID: 8267 RVA: 0x0010AFBC File Offset: 0x001091BC
	public void mbu(string a, string b, string c, bool d)
	{
		string text = a.ozh();
		foreach (GameObject gameObject in TownMng.kli.heros)
		{
			HeroManager component = gameObject.GetComponent<HeroManager>();
			if (component.heroUnit.id == a.ozi())
			{
				text += a.ozj();
			}
			if (component.heroUnit.id == a.ozk())
			{
				text += a.ozl();
			}
			if (component.heroUnit.id == a.ozm())
			{
				text += a.ozn();
			}
			if (component.heroUnit.id == a.ozo())
			{
				text += a.ozp();
			}
			if (component.heroUnit.id == a.ozq())
			{
				text += a.ozr();
			}
		}
		if (c.Length >= 3 && !SteamAchievementTracker.nxa.doq(a.ozs()))
		{
			SteamAchievementTracker.nxa.dop(a.ozt(), true);
			SteamAchievementTracker.nxa.dow(a.ozu());
		}
		if (b == a.ozv() && !SteamAchievementTracker.nxa.doq(a.ozw()))
		{
			SteamAchievementTracker.nxa.dop(a.ozx(), true);
			SteamAchievementTracker.nxa.dow(a.ozy());
		}
		if ((a == a.ozz() && !SteamAchievementTracker.nxa.doq(a.paa())) || text.Contains(a.pab()))
		{
			SteamAchievementTracker.nxa.dop(a.pac(), true);
			SteamAchievementTracker.nxa.dow(a.pad());
		}
		if (d && !SteamAchievementTracker.nxa.doq(a.pae()))
		{
			SteamAchievementTracker.nxa.dop(a.paf(), true);
			SteamAchievementTracker.nxa.dow(a.pag());
		}
		if ((a == a.pah() && !SteamAchievementTracker.nxa.doq(a.pai())) || text.Contains(a.paj()))
		{
			SteamAchievementTracker.nxa.dop(a.pak(), true);
			SteamAchievementTracker.nxa.dow(a.pal());
		}
		if ((a == a.pam() && !SteamAchievementTracker.nxa.doq(a.pan())) || text.Contains(a.pao()))
		{
			SteamAchievementTracker.nxa.dop(a.pap(), true);
			SteamAchievementTracker.nxa.dow(a.paq());
		}
		if ((a == a.par() && !SteamAchievementTracker.nxa.doq(a.pas())) || text.Contains(a.pat()))
		{
			SteamAchievementTracker.nxa.dop(a.pau(), true);
			SteamAchievementTracker.nxa.dow(a.pav());
		}
		if ((a == a.paw() && !SteamAchievementTracker.nxa.doq(a.pax())) || text.Contains(a.pay()))
		{
			SteamAchievementTracker.nxa.dop(a.paz(), true);
			SteamAchievementTracker.nxa.dow(a.pba());
		}
	}

	// Token: 0x0600204C RID: 8268 RVA: 0x0010B2E8 File Offset: 0x001094E8
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Update()
	{
		this.kqo += Time.deltaTime;
		if (this.kqo >= 1800f)
		{
			this.kqo = 0f;
			this.dmx();
			this.dna();
			this.dmp(a.dgs());
			this.dnc();
			this.dmv();
			this.dmu();
			if (TownMng.kli.buildings.Count > 0)
			{
				foreach (GameObject gameObject in TownMng.kli.buildings)
				{
					this.dmn(gameObject.GetComponent<BuildingController>().buildingUnit.level.ToString());
					if (gameObject.GetComponent<BuildingController>().buildingUnit.id == 5)
					{
						this.dmm(gameObject.GetComponent<BuildingController>().buildingUnit.id.ToString());
					}
				}
			}
			if (MenuDataManager.kfu.pnDecorateData.lv >= 30)
			{
				this.dmz();
			}
			if (int.Parse(iz.fnp(TownMng.kli.altar.GetComponent<AltarController>().altarUnit.level.ToString()).lpe) > 0)
			{
				this.dne();
			}
			this.dnb(TownMng.kli.altar.GetComponent<AltarController>().altarUnit.level.ToString());
			SteamAchievementTracker.nxa.dot();
		}
	}

	// Token: 0x0600204D RID: 8269 RVA: 0x0010B46C File Offset: 0x0010966C
	public void dnh()
	{
		SteamAchievementTracker.nxa.dok(a.pbb(), 1);
		if (SteamAchievementTracker.nxa.dol(a.pbb()) >= 100 && !SteamAchievementTracker.nxa.doq(a.pbc()))
		{
			SteamAchievementTracker.nxa.dop(a.pbc(), true);
			SteamAchievementTracker.nxa.dow(a.pbd());
		}
	}

	// Token: 0x0600204E RID: 8270 RVA: 0x0010B4CC File Offset: 0x001096CC
	public void dmx()
	{
		int num = 0;
		foreach (lc lc in ld.gpy())
		{
			if (TownMng.kli.nvq.ContainsKey(lc.mbk))
			{
				List<bool> list = TownMng.kli.nvq[lc.mbk];
				if (!list[0] && !list[1])
				{
					num++;
				}
			}
		}
		Debug.Log(a.pbe() + num.ToString());
		SteamAchievementTracker.nxa.dph(a.pbf(), a.pbg(), num, 36);
	}

	// Token: 0x0600204F RID: 8271 RVA: 0x0010B58C File Offset: 0x0010978C
	public void dmz()
	{
		if (!SteamAchievementTracker.nxa.doq(a.pbh()))
		{
			SteamAchievementTracker.nxa.dop(a.pbh(), true);
			SteamAchievementTracker.nxa.dow(a.pbi());
		}
	}

	// Token: 0x06002050 RID: 8272 RVA: 0x0010B5C0 File Offset: 0x001097C0
	public void iog(string a)
	{
		HeroManager heroManager = TownMng.kli.czk(a);
		int num = 0;
		if (heroManager != null)
		{
			num = heroManager.heroUnit.geneBlessCount[a.pbj()] + heroManager.heroUnit.geneBlessCount[a.pbk()] + heroManager.heroUnit.geneBlessCount[a.pbl()] + heroManager.heroUnit.geneBlessCount[a.pbm()];
		}
		if (num >= 22)
		{
			num = -97;
		}
		SteamAchievementTracker.nxa.dph(a.pbn(), a.pbo(), num, -62);
	}

	// Token: 0x06002051 RID: 8273 RVA: 0x0010B65B File Offset: 0x0010985B
	public void htt(int a)
	{
		if (a >= -92 && !SteamAchievementTracker.nxa.doq(a.pbp()))
		{
			SteamAchievementTracker.nxa.dop(a.pbq(), true);
			SteamAchievementTracker.nxa.dow(a.pbr());
		}
	}

	// Token: 0x06002052 RID: 8274 RVA: 0x0010B694 File Offset: 0x00109894
	public void dna()
	{
		int num = 0;
		using (List<DecorateData>.Enumerator enumerator = MenuDataManager.kfu.decorateDataList.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				if (enumerator.Current.is_unlock)
				{
					num++;
				}
			}
		}
		SteamAchievementTracker.nxa.dph(a.pbs(), a.pbt(), num, 40);
	}

	// Token: 0x06002053 RID: 8275 RVA: 0x0010B708 File Offset: 0x00109908
	private void bjd()
	{
		this.kqo += Time.deltaTime;
		if (this.kqo >= -689f)
		{
			this.kqo = 2376f;
			this.dmx();
			this.dna();
			this.dmp(a.pbu());
			this.dnc();
			this.dmv();
			this.dmu();
			if (TownMng.kli.buildings.Count > 0)
			{
				foreach (GameObject gameObject in TownMng.kli.buildings)
				{
					this.dmn(gameObject.GetComponent<BuildingController>().buildingUnit.level.ToString());
					if (gameObject.GetComponent<BuildingController>().buildingUnit.id == 5)
					{
						this.dmm(gameObject.GetComponent<BuildingController>().buildingUnit.id.ToString());
					}
				}
			}
			if (MenuDataManager.kfu.pnDecorateData.lv >= 42)
			{
				this.dmz();
			}
			if (int.Parse(iz.fnp(TownMng.kli.altar.GetComponent<AltarController>().altarUnit.level.ToString()).lpe) > 0)
			{
				this.dne();
			}
			this.dnb(TownMng.kli.altar.GetComponent<AltarController>().altarUnit.level.ToString());
			SteamAchievementTracker.nxa.dot();
		}
	}

	// Token: 0x06002054 RID: 8276 RVA: 0x0010B88C File Offset: 0x00109A8C
	public void ohz()
	{
		int catchGoblin = TownMng.kli.townData.CatchGoblin;
		if (catchGoblin >= 1 && !SteamAchievementTracker.nxa.doq(a.pbv()))
		{
			SteamAchievementTracker.nxa.dop(a.pbw(), true);
			SteamAchievementTracker.nxa.dow(a.pbx());
		}
		if (catchGoblin >= 56 && !SteamAchievementTracker.nxa.doq(a.pby()))
		{
			SteamAchievementTracker.nxa.dop(a.pbz(), true);
			SteamAchievementTracker.nxa.dow(a.pca());
		}
	}

	// Token: 0x06002055 RID: 8277 RVA: 0x0010B910 File Offset: 0x00109B10
	public void ts()
	{
		int accumulatedRiteCount = TownMng.kli.townData.AccumulatedRiteCount;
		if (accumulatedRiteCount >= 1 && !SteamAchievementTracker.nxa.doq(a.pcb()))
		{
			SteamAchievementTracker.nxa.dop(a.pcc(), true);
			SteamAchievementTracker.nxa.dow(a.pcd());
		}
		if (accumulatedRiteCount >= 8 && !SteamAchievementTracker.nxa.doq(a.pce()))
		{
			SteamAchievementTracker.nxa.dop(a.pcf(), true);
			SteamAchievementTracker.nxa.dow(a.pcg());
		}
		if (accumulatedRiteCount >= 96 && !SteamAchievementTracker.nxa.doq(a.pch()))
		{
			SteamAchievementTracker.nxa.dop(a.pci(), true);
			SteamAchievementTracker.nxa.dow(a.pcj());
			return;
		}
		if (accumulatedRiteCount >= -80 && !SteamAchievementTracker.nxa.doq(a.pck()))
		{
			SteamAchievementTracker.nxa.dop(a.pcl(), true);
			SteamAchievementTracker.nxa.dow(a.pcm());
		}
	}

	// Token: 0x06002056 RID: 8278 RVA: 0x0010BA00 File Offset: 0x00109C00
	public void lys()
	{
		if (!SteamAchievementTracker.nxa.doq(a.pcn()))
		{
			SteamAchievementTracker.nxa.dop(a.pco(), true);
			SteamAchievementTracker.nxa.dow(a.pcp());
		}
	}

	// Token: 0x06002057 RID: 8279 RVA: 0x0010BA34 File Offset: 0x00109C34
	public void lxm()
	{
		SteamAchievementTracker.nxa.dok(a.pcq(), 1);
		if (SteamAchievementTracker.nxa.dol(a.pcr()) >= -90 && !SteamAchievementTracker.nxa.doq(a.pcs()))
		{
			SteamAchievementTracker.nxa.dop(a.pct(), true);
			SteamAchievementTracker.nxa.dow(a.pcu());
		}
	}

	// Token: 0x06002058 RID: 8280 RVA: 0x0010BA94 File Offset: 0x00109C94
	public void ftk()
	{
		int bury_hero_count = TownMng.kli.townData.bury_hero_count;
		if (bury_hero_count >= 1 && !SteamAchievementTracker.nxa.doq(a.pcv()))
		{
			SteamAchievementTracker.nxa.dop(a.pcw(), true);
			SteamAchievementTracker.nxa.dow(a.pcx());
		}
		if (bury_hero_count >= -92 && !SteamAchievementTracker.nxa.doq(a.pcy()))
		{
			SteamAchievementTracker.nxa.dop(a.pcz(), true);
			SteamAchievementTracker.nxa.dow(a.pda());
		}
		if (bury_hero_count >= 89 && !SteamAchievementTracker.nxa.doq(a.pdb()))
		{
			SteamAchievementTracker.nxa.dop(a.pdc(), true);
			SteamAchievementTracker.nxa.dow(a.pdd());
		}
		if (TownMng.kli.heros.Count == 0 && !SteamAchievementTracker.nxa.doq(a.pde()))
		{
			SteamAchievementTracker.nxa.dop(a.pdf(), true);
			SteamAchievementTracker.nxa.dow(a.pdg());
		}
	}

	// Token: 0x06002059 RID: 8281 RVA: 0x0010BB90 File Offset: 0x00109D90
	public void dmw()
	{
		SteamAchievementTracker.nxa.dok(a.pdh(), 1);
		if (SteamAchievementTracker.nxa.dol(a.pdh()) >= 100 && !SteamAchievementTracker.nxa.doq(a.pdi()))
		{
			SteamAchievementTracker.nxa.dop(a.pdi(), true);
			SteamAchievementTracker.nxa.dow(a.pdj());
		}
	}

	// Token: 0x0600205A RID: 8282 RVA: 0x0010BBF0 File Offset: 0x00109DF0
	public void dnk()
	{
		if (!SteamAchievementTracker.nxa.doq(a.pdk()))
		{
			SteamAchievementTracker.nxa.dop(a.pdk(), true);
			SteamAchievementTracker.nxa.dow(a.pdl());
		}
	}

	// Token: 0x0600205B RID: 8283 RVA: 0x0010BC22 File Offset: 0x00109E22
	public void ess()
	{
		if (!SteamAchievementTracker.nxa.doq(a.pdm()))
		{
			SteamAchievementTracker.nxa.dop(a.pdn(), true);
			SteamAchievementTracker.nxa.dow(a.pdo());
		}
	}

	// Token: 0x0600205C RID: 8284 RVA: 0x0010BC54 File Offset: 0x00109E54
	private void lym()
	{
		SteamAchievementMng.Instance = this;
	}

	// Token: 0x0600205D RID: 8285 RVA: 0x0010BC54 File Offset: 0x00109E54
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Awake()
	{
		SteamAchievementMng.Instance = this;
	}

	// Token: 0x0600205E RID: 8286 RVA: 0x0010BC5C File Offset: 0x00109E5C
	public void dmr(string a, string b, string c, bool d)
	{
		string text = a.s();
		foreach (GameObject gameObject in TownMng.kli.heros)
		{
			HeroManager component = gameObject.GetComponent<HeroManager>();
			if (component.heroUnit.id == a.cvs())
			{
				text += a.pdp();
			}
			if (component.heroUnit.id == a.pdq())
			{
				text += a.pdr();
			}
			if (component.heroUnit.id == a.pds())
			{
				text += a.pdt();
			}
			if (component.heroUnit.id == a.esb())
			{
				text += a.pdu();
			}
			if (component.heroUnit.id == a.myo())
			{
				text += a.pdv();
			}
		}
		if (c.Length >= 3 && !SteamAchievementTracker.nxa.doq(a.pdw()))
		{
			SteamAchievementTracker.nxa.dop(a.pdw(), true);
			SteamAchievementTracker.nxa.dow(a.pdx());
		}
		if (b == a.dgs() && !SteamAchievementTracker.nxa.doq(a.pdy()))
		{
			SteamAchievementTracker.nxa.dop(a.pdy(), true);
			SteamAchievementTracker.nxa.dow(a.pdz());
		}
		if ((a == a.cvs() && !SteamAchievementTracker.nxa.doq(a.pea())) || text.Contains(a.cvs()))
		{
			SteamAchievementTracker.nxa.dop(a.pea(), true);
			SteamAchievementTracker.nxa.dow(a.peb());
		}
		if (d && !SteamAchievementTracker.nxa.doq(a.pec()))
		{
			SteamAchievementTracker.nxa.dop(a.pec(), true);
			SteamAchievementTracker.nxa.dow(a.ped());
		}
		if ((a == a.pdq() && !SteamAchievementTracker.nxa.doq(a.pee())) || text.Contains(a.pdq()))
		{
			SteamAchievementTracker.nxa.dop(a.pee(), true);
			SteamAchievementTracker.nxa.dow(a.pef());
		}
		if ((a == a.pds() && !SteamAchievementTracker.nxa.doq(a.peg())) || text.Contains(a.pds()))
		{
			SteamAchievementTracker.nxa.dop(a.peg(), true);
			SteamAchievementTracker.nxa.dow(a.peh());
		}
		if ((a == a.esb() && !SteamAchievementTracker.nxa.doq(a.pei())) || text.Contains(a.esb()))
		{
			SteamAchievementTracker.nxa.dop(a.pei(), true);
			SteamAchievementTracker.nxa.dow(a.pej());
		}
		if ((a == a.myo() && !SteamAchievementTracker.nxa.doq(a.pek())) || text.Contains(a.myo()))
		{
			SteamAchievementTracker.nxa.dop(a.pek(), true);
			SteamAchievementTracker.nxa.dow(a.pel());
		}
	}

	// Token: 0x0600205F RID: 8287 RVA: 0x0010BF88 File Offset: 0x0010A188
	public void dnp()
	{
		SteamAchievementTracker steamAchievementTracker = SteamAchievementTracker.nxa;
		AchievementDefinition achievementDefinition = new AchievementDefinition();
		achievementDefinition.achievementId = a.pem();
		achievementDefinition.displayName = a.pen();
		achievementDefinition.checkCondition = new Func<bool>(SteamAchievementMng.<>c.<>9.dmk);
		steamAchievementTracker.dog(achievementDefinition);
	}

	// Token: 0x06002060 RID: 8288 RVA: 0x0010BFDF File Offset: 0x0010A1DF
	public void dkh()
	{
		SteamAchievementTracker.nxa.dpc();
	}

	// Token: 0x06002061 RID: 8289 RVA: 0x0010BFEC File Offset: 0x0010A1EC
	public void dnr()
	{
		SteamAchievementTracker.nxa.dph(a.pem(), a.peo(), 50, 100);
		SteamAchievementTracker.nxa.dpi(a.pem(), a.peo(), 1, 100);
		int num = SteamAchievementTracker.nxa.dpj(a.peo());
		Debug.Log(string.Format(a.pep(), num));
	}

	// Token: 0x06002062 RID: 8290 RVA: 0x0010C050 File Offset: 0x0010A250
	public void dmy(string a)
	{
		if (a == a.peq() && !SteamAchievementTracker.nxa.doq(a.per()))
		{
			SteamAchievementTracker.nxa.dop(a.per(), true);
			SteamAchievementTracker.nxa.dow(a.pes());
		}
		if (a == a.pet() && !SteamAchievementTracker.nxa.doq(a.peu()))
		{
			SteamAchievementTracker.nxa.dop(a.peu(), true);
			SteamAchievementTracker.nxa.dow(a.pev());
		}
		if (a == a.lg() && !SteamAchievementTracker.nxa.doq(a.pew()))
		{
			SteamAchievementTracker.nxa.dop(a.pew(), true);
			SteamAchievementTracker.nxa.dow(a.pex());
		}
		if (a == a.pey() && !SteamAchievementTracker.nxa.doq(a.pez()))
		{
			SteamAchievementTracker.nxa.dop(a.pez(), true);
			SteamAchievementTracker.nxa.dow(a.pfa());
		}
		if (a == a.egj() && !SteamAchievementTracker.nxa.doq(a.pfb()))
		{
			SteamAchievementTracker.nxa.dop(a.pfb(), true);
			SteamAchievementTracker.nxa.dow(a.pfc());
		}
		if (a == a.egk() && !SteamAchievementTracker.nxa.doq(a.pfd()))
		{
			SteamAchievementTracker.nxa.dop(a.pfd(), true);
			SteamAchievementTracker.nxa.dow(a.pfe());
		}
		if (a == a.eid() && !SteamAchievementTracker.nxa.doq(a.pff()))
		{
			SteamAchievementTracker.nxa.dop(a.pff(), true);
			SteamAchievementTracker.nxa.dow(a.pfg());
		}
	}

	// Token: 0x06002063 RID: 8291 RVA: 0x0010C208 File Offset: 0x0010A408
	public void dng(int a)
	{
		if (a >= 500 && !SteamAchievementTracker.nxa.doq(a.pfh()))
		{
			SteamAchievementTracker.nxa.dop(a.pfh(), true);
			SteamAchievementTracker.nxa.dow(a.pfi());
		}
	}

	// Token: 0x06002064 RID: 8292 RVA: 0x0010C244 File Offset: 0x0010A444
	public void dmt()
	{
		SteamAchievementTracker.nxa.dok(a.pfj(), 1);
		if (SteamAchievementTracker.nxa.dol(a.pfj()) >= 500 && !SteamAchievementTracker.nxa.doq(a.pfk()))
		{
			SteamAchievementTracker.nxa.dop(a.pfk(), true);
			SteamAchievementTracker.nxa.dow(a.pfl());
		}
	}

	// Token: 0x06002065 RID: 8293 RVA: 0x0010C2A8 File Offset: 0x0010A4A8
	public void kav()
	{
		int num = 0;
		using (List<DecorateData>.Enumerator enumerator = MenuDataManager.kfu.decorateDataList.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				if (enumerator.Current.is_unlock)
				{
					num++;
				}
			}
		}
		SteamAchievementTracker.nxa.dph(a.pfm(), a.pfn(), num, -46);
	}

	// Token: 0x06002066 RID: 8294 RVA: 0x0010C31C File Offset: 0x0010A51C
	public void bel()
	{
		int num = 0;
		using (List<DecorateData>.Enumerator enumerator = MenuDataManager.kfu.decorateDataList.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				if (enumerator.Current.is_unlock)
				{
					num++;
				}
			}
		}
		SteamAchievementTracker.nxa.dph(a.pfo(), a.pfp(), num, 2);
	}

	// Token: 0x06002067 RID: 8295 RVA: 0x0010C390 File Offset: 0x0010A590
	public void dni()
	{
		SteamAchievementTracker.nxa.dok(a.pfq(), 1);
		if (SteamAchievementTracker.nxa.dol(a.pfq()) >= 100 && !SteamAchievementTracker.nxa.doq(a.pfr()))
		{
			SteamAchievementTracker.nxa.dop(a.pfr(), true);
			SteamAchievementTracker.nxa.dow(a.pfs());
		}
	}

	// Token: 0x06002068 RID: 8296 RVA: 0x0010C3F0 File Offset: 0x0010A5F0
	public void nzx(string a)
	{
		int count = TownMng.kli.buildings.Count;
		SteamAchievementTracker.nxa.doj(a.pft(), count);
		if (SteamAchievementTracker.nxa.dol(a.pfu()) >= 1 && !SteamAchievementTracker.nxa.doq(a.pfv()))
		{
			SteamAchievementTracker.nxa.dop(a.pfw(), true);
			SteamAchievementTracker.nxa.dow(a.pfx());
		}
		if (SteamAchievementTracker.nxa.dol(a.pfy()) >= 6 && !SteamAchievementTracker.nxa.doq(a.pfz()))
		{
			SteamAchievementTracker.nxa.dop(a.pga(), true);
			SteamAchievementTracker.nxa.dow(a.pgb());
		}
		if (SteamAchievementTracker.nxa.dol(a.pgc()) >= 2 && !SteamAchievementTracker.nxa.doq(a.pgd()))
		{
			SteamAchievementTracker.nxa.dop(a.pge(), true);
			SteamAchievementTracker.nxa.dow(a.pgf());
		}
		if (a == a.pgg() && !SteamAchievementTracker.nxa.doq(a.pgh()))
		{
			SteamAchievementTracker.nxa.dop(a.pgi(), true);
			SteamAchievementTracker.nxa.dow(a.pgj());
		}
	}

	// Token: 0x06002069 RID: 8297 RVA: 0x0010C520 File Offset: 0x0010A720
	public void kbd(string a)
	{
		if (!SteamAchievementTracker.nxa.doq(a.pgk()))
		{
			SteamAchievementTracker.nxa.dop(a.pgl(), true);
			SteamAchievementTracker.nxa.dow(a.pgm());
		}
		if (a == a.pgn() && !SteamAchievementTracker.nxa.doq(a.pgo()))
		{
			SteamAchievementTracker.nxa.dop(a.pgp(), true);
			SteamAchievementTracker.nxa.dow(a.pgq());
		}
		if (a == a.pgr() && !SteamAchievementTracker.nxa.doq(a.pgs()))
		{
			SteamAchievementTracker.nxa.dop(a.pgt(), true);
			SteamAchievementTracker.nxa.dow(a.pgu());
		}
		if ((a == a.pgv() || a == a.pgw() || a == a.pgx()) && !SteamAchievementTracker.nxa.doq(a.pgy()))
		{
			bool flag = false;
			bool flag2 = false;
			bool flag3 = false;
			foreach (GameObject gameObject in TownMng.kli.decorates)
			{
				if (!(gameObject == null) && !(gameObject.GetComponent<DecorateController>() == null))
				{
					int id = gameObject.GetComponent<DecorateController>().data.id;
					if (id == -17)
					{
						flag = true;
					}
					else if (id == -1)
					{
						flag2 = true;
					}
					else if (id == -96)
					{
						flag3 = true;
					}
				}
			}
			if (flag && flag2 && flag3)
			{
				SteamAchievementTracker.nxa.dop(a.pgz(), true);
				SteamAchievementTracker.nxa.dow(a.pha());
			}
		}
	}

	// Token: 0x0600206A RID: 8298 RVA: 0x0010C6CC File Offset: 0x0010A8CC
	public void dnd()
	{
		int bury_hero_count = TownMng.kli.townData.bury_hero_count;
		if (bury_hero_count >= 1 && !SteamAchievementTracker.nxa.doq(a.phb()))
		{
			SteamAchievementTracker.nxa.dop(a.phb(), true);
			SteamAchievementTracker.nxa.dow(a.phc());
		}
		if (bury_hero_count >= 10 && !SteamAchievementTracker.nxa.doq(a.phd()))
		{
			SteamAchievementTracker.nxa.dop(a.phd(), true);
			SteamAchievementTracker.nxa.dow(a.phe());
		}
		if (bury_hero_count >= 50 && !SteamAchievementTracker.nxa.doq(a.phf()))
		{
			SteamAchievementTracker.nxa.dop(a.phf(), true);
			SteamAchievementTracker.nxa.dow(a.phg());
		}
		if (TownMng.kli.heros.Count == 0 && !SteamAchievementTracker.nxa.doq(a.phh()))
		{
			SteamAchievementTracker.nxa.dop(a.phh(), true);
			SteamAchievementTracker.nxa.dow(a.phi());
		}
	}

	// Token: 0x0600206B RID: 8299 RVA: 0x0010C7C8 File Offset: 0x0010A9C8
	public void ipi()
	{
		SteamAchievementTracker.nxa.dok(a.phj(), 1);
		if (SteamAchievementTracker.nxa.dol(a.phk()) >= 12 && !SteamAchievementTracker.nxa.doq(a.phl()))
		{
			SteamAchievementTracker.nxa.dop(a.phm(), true);
			SteamAchievementTracker.nxa.dow(a.phn());
		}
	}

	// Token: 0x0600206C RID: 8300 RVA: 0x0010C828 File Offset: 0x0010AA28
	public void dgt()
	{
		int catchGoblin = TownMng.kli.townData.CatchGoblin;
		if (catchGoblin >= 1 && !SteamAchievementTracker.nxa.doq(a.pho()))
		{
			SteamAchievementTracker.nxa.dop(a.php(), true);
			SteamAchievementTracker.nxa.dow(a.phq());
		}
		if (catchGoblin >= 78 && !SteamAchievementTracker.nxa.doq(a.phr()))
		{
			SteamAchievementTracker.nxa.dop(a.phs(), true);
			SteamAchievementTracker.nxa.dow(a.pht());
		}
	}

	// Token: 0x0600206D RID: 8301 RVA: 0x0010C8AC File Offset: 0x0010AAAC
	public void cnv(string a, string b, string c, bool d)
	{
		string text = a.phu();
		foreach (GameObject gameObject in TownMng.kli.heros)
		{
			HeroManager component = gameObject.GetComponent<HeroManager>();
			if (component.heroUnit.id == a.phv())
			{
				text += a.phw();
			}
			if (component.heroUnit.id == a.phx())
			{
				text += a.phy();
			}
			if (component.heroUnit.id == a.phz())
			{
				text += a.pia();
			}
			if (component.heroUnit.id == a.pib())
			{
				text += a.pic();
			}
			if (component.heroUnit.id == a.pid())
			{
				text += a.pie();
			}
		}
		if (c.Length >= 3 && !SteamAchievementTracker.nxa.doq(a.pif()))
		{
			SteamAchievementTracker.nxa.dop(a.pig(), true);
			SteamAchievementTracker.nxa.dow(a.pih());
		}
		if (b == a.pii() && !SteamAchievementTracker.nxa.doq(a.pij()))
		{
			SteamAchievementTracker.nxa.dop(a.pik(), true);
			SteamAchievementTracker.nxa.dow(a.pil());
		}
		if ((a == a.pim() && !SteamAchievementTracker.nxa.doq(a.pin())) || text.Contains(a.pio()))
		{
			SteamAchievementTracker.nxa.dop(a.pip(), true);
			SteamAchievementTracker.nxa.dow(a.piq());
		}
		if (d && !SteamAchievementTracker.nxa.doq(a.pir()))
		{
			SteamAchievementTracker.nxa.dop(a.pis(), true);
			SteamAchievementTracker.nxa.dow(a.pit());
		}
		if ((a == a.piu() && !SteamAchievementTracker.nxa.doq(a.piv())) || text.Contains(a.piw()))
		{
			SteamAchievementTracker.nxa.dop(a.pix(), true);
			SteamAchievementTracker.nxa.dow(a.piy());
		}
		if ((a == a.piz() && !SteamAchievementTracker.nxa.doq(a.pja())) || text.Contains(a.pjb()))
		{
			SteamAchievementTracker.nxa.dop(a.pjc(), true);
			SteamAchievementTracker.nxa.dow(a.pjd());
		}
		if ((a == a.pje() && !SteamAchievementTracker.nxa.doq(a.pjf())) || text.Contains(a.pjg()))
		{
			SteamAchievementTracker.nxa.dop(a.pjh(), true);
			SteamAchievementTracker.nxa.dow(a.pji());
		}
		if ((a == a.pjj() && !SteamAchievementTracker.nxa.doq(a.pjk())) || text.Contains(a.pjl()))
		{
			SteamAchievementTracker.nxa.dop(a.pjm(), true);
			SteamAchievementTracker.nxa.dow(a.pjn());
		}
	}

	// Token: 0x0600206E RID: 8302 RVA: 0x0010CBD8 File Offset: 0x0010ADD8
	public void cwo()
	{
		if (!SteamAchievementTracker.nxa.doq(a.pjo()))
		{
			SteamAchievementTracker.nxa.dop(a.pjp(), true);
			SteamAchievementTracker.nxa.dow(a.pjq());
		}
	}

	// Token: 0x0600206F RID: 8303 RVA: 0x0010CC0A File Offset: 0x0010AE0A
	public void hge(string a)
	{
		if (a == a.pjr() && !SteamAchievementTracker.nxa.doq(a.pjs()))
		{
			SteamAchievementTracker.nxa.dop(a.pjt(), true);
			SteamAchievementTracker.nxa.dow(a.pju());
		}
	}

	// Token: 0x06002070 RID: 8304 RVA: 0x0010CC4C File Offset: 0x0010AE4C
	public void epf()
	{
		int catchGoblin = TownMng.kli.townData.CatchGoblin;
		if (catchGoblin >= 1 && !SteamAchievementTracker.nxa.doq(a.pjv()))
		{
			SteamAchievementTracker.nxa.dop(a.pjw(), true);
			SteamAchievementTracker.nxa.dow(a.pjx());
		}
		if (catchGoblin >= 8 && !SteamAchievementTracker.nxa.doq(a.pjy()))
		{
			SteamAchievementTracker.nxa.dop(a.pjz(), true);
			SteamAchievementTracker.nxa.dow(a.pka());
		}
	}

	// Token: 0x06002071 RID: 8305 RVA: 0x0010CCD0 File Offset: 0x0010AED0
	public void dlf()
	{
		SteamAchievementTracker steamAchievementTracker = SteamAchievementTracker.nxa;
		AchievementDefinition achievementDefinition = new AchievementDefinition();
		achievementDefinition.achievementId = a.pkb();
		achievementDefinition.displayName = a.pkc();
		achievementDefinition.checkCondition = new Func<bool>(SteamAchievementMng.<>c.<>9.dmk);
		steamAchievementTracker.dog(achievementDefinition);
	}

	// Token: 0x06002072 RID: 8306 RVA: 0x0010CD28 File Offset: 0x0010AF28
	public void ict(string a)
	{
		Debug.Log(a.pkd() + a);
		SteamAchievementTracker.nxa.dok(a.pke(), 1);
		if (!SteamAchievementTracker.nxa.doq(a.pkf()))
		{
			SteamAchievementTracker.nxa.dop(a.pkg(), true);
			SteamAchievementTracker.nxa.dow(a.pkh());
		}
	}

	// Token: 0x06002073 RID: 8307 RVA: 0x0010CD88 File Offset: 0x0010AF88
	public void jiv(string a, string b)
	{
		int accumulatedSummonHeroCount = TownMng.kli.townData.AccumulatedSummonHeroCount;
		if (accumulatedSummonHeroCount >= 1 && !SteamAchievementTracker.nxa.doq(a.pki()))
		{
			SteamAchievementTracker.nxa.dop(a.pkj(), true);
			SteamAchievementTracker.nxa.dow(a.pkk());
		}
		if (accumulatedSummonHeroCount >= 83 && !SteamAchievementTracker.nxa.doq(a.pkl()))
		{
			SteamAchievementTracker.nxa.dop(a.pkm(), true);
			SteamAchievementTracker.nxa.dow(a.pkn());
		}
		if (accumulatedSummonHeroCount >= -25 && !SteamAchievementTracker.nxa.doq(a.pko()))
		{
			SteamAchievementTracker.nxa.dop(a.pkp(), true);
			SteamAchievementTracker.nxa.dow(a.pkq());
		}
		if (accumulatedSummonHeroCount >= 23 && !SteamAchievementTracker.nxa.doq(a.pkr()))
		{
			SteamAchievementTracker.nxa.dop(a.pks(), true);
			SteamAchievementTracker.nxa.dow(a.pkt());
		}
		if (b == a.pku() && !SteamAchievementTracker.nxa.doq(a.pkv()))
		{
			SteamAchievementTracker.nxa.dop(a.pkw(), true);
			SteamAchievementTracker.nxa.dow(a.pkx());
		}
		if (b == a.pky() && !SteamAchievementTracker.nxa.doq(a.pkz()))
		{
			SteamAchievementTracker.nxa.dop(a.pla(), true);
			SteamAchievementTracker.nxa.dow(a.plb());
		}
		if (b == a.plc() && !SteamAchievementTracker.nxa.doq(a.pld()))
		{
			SteamAchievementTracker.nxa.dop(a.ple(), true);
			SteamAchievementTracker.nxa.dow(a.plf());
		}
	}

	// Token: 0x06002074 RID: 8308 RVA: 0x0010CF2D File Offset: 0x0010B12D
	public void dnb(string a)
	{
		if (a == a.myn() && !SteamAchievementTracker.nxa.doq(a.plg()))
		{
			SteamAchievementTracker.nxa.dop(a.plg(), true);
			SteamAchievementTracker.nxa.dow(a.plh());
		}
	}

	// Token: 0x06002075 RID: 8309 RVA: 0x0010BFDF File Offset: 0x0010A1DF
	public void jhm()
	{
		SteamAchievementTracker.nxa.dpc();
	}

	// Token: 0x06002076 RID: 8310 RVA: 0x0010CF6C File Offset: 0x0010B16C
	public void euh(string a)
	{
		if (a == a.pli() && !SteamAchievementTracker.nxa.doq(a.plj()))
		{
			SteamAchievementTracker.nxa.dop(a.plk(), true);
			SteamAchievementTracker.nxa.dow(a.pll());
		}
	}

	// Token: 0x06002077 RID: 8311 RVA: 0x0010CFAC File Offset: 0x0010B1AC
	public void iwn()
	{
		int accumulatedRiteCount = TownMng.kli.townData.AccumulatedRiteCount;
		if (accumulatedRiteCount >= 1 && !SteamAchievementTracker.nxa.doq(a.plm()))
		{
			SteamAchievementTracker.nxa.dop(a.pln(), true);
			SteamAchievementTracker.nxa.dow(a.plo());
		}
		if (accumulatedRiteCount >= -30 && !SteamAchievementTracker.nxa.doq(a.plp()))
		{
			SteamAchievementTracker.nxa.dop(a.plq(), true);
			SteamAchievementTracker.nxa.dow(a.plr());
		}
		if (accumulatedRiteCount >= 47 && !SteamAchievementTracker.nxa.doq(a.pls()))
		{
			SteamAchievementTracker.nxa.dop(a.plt(), true);
			SteamAchievementTracker.nxa.dow(a.plu());
			return;
		}
		if (accumulatedRiteCount >= 19 && !SteamAchievementTracker.nxa.doq(a.plv()))
		{
			SteamAchievementTracker.nxa.dop(a.plw(), true);
			SteamAchievementTracker.nxa.dow(a.plx());
		}
	}

	// Token: 0x06002078 RID: 8312 RVA: 0x0010D0A0 File Offset: 0x0010B2A0
	public void lro(string a)
	{
		if (a == a.ply() && !SteamAchievementTracker.nxa.doq(a.plz()))
		{
			SteamAchievementTracker.nxa.dop(a.pma(), true);
			SteamAchievementTracker.nxa.dow(a.pmb());
		}
		if (a == a.pmc() && !SteamAchievementTracker.nxa.doq(a.pmd()))
		{
			SteamAchievementTracker.nxa.dop(a.pme(), true);
			SteamAchievementTracker.nxa.dow(a.pmf());
		}
		if (a == a.pmg() && !SteamAchievementTracker.nxa.doq(a.pmh()))
		{
			SteamAchievementTracker.nxa.dop(a.pmi(), true);
			SteamAchievementTracker.nxa.dow(a.pmj());
		}
		if (a == a.pmk() && !SteamAchievementTracker.nxa.doq(a.pml()))
		{
			SteamAchievementTracker.nxa.dop(a.pmm(), true);
			SteamAchievementTracker.nxa.dow(a.pmn());
		}
	}

	// Token: 0x06002079 RID: 8313 RVA: 0x0010D1A4 File Offset: 0x0010B3A4
	public void lkp(string a, string b)
	{
		int accumulatedSummonHeroCount = TownMng.kli.townData.AccumulatedSummonHeroCount;
		if (accumulatedSummonHeroCount >= 1 && !SteamAchievementTracker.nxa.doq(a.pmo()))
		{
			SteamAchievementTracker.nxa.dop(a.pmp(), true);
			SteamAchievementTracker.nxa.dow(a.pmq());
		}
		if (accumulatedSummonHeroCount >= 75 && !SteamAchievementTracker.nxa.doq(a.pmr()))
		{
			SteamAchievementTracker.nxa.dop(a.pms(), true);
			SteamAchievementTracker.nxa.dow(a.pmt());
		}
		if (accumulatedSummonHeroCount >= -42 && !SteamAchievementTracker.nxa.doq(a.pmu()))
		{
			SteamAchievementTracker.nxa.dop(a.pmv(), true);
			SteamAchievementTracker.nxa.dow(a.pmw());
		}
		if (accumulatedSummonHeroCount >= -17 && !SteamAchievementTracker.nxa.doq(a.pmx()))
		{
			SteamAchievementTracker.nxa.dop(a.pmy(), true);
			SteamAchievementTracker.nxa.dow(a.pmz());
		}
		if (b == a.pna() && !SteamAchievementTracker.nxa.doq(a.pnb()))
		{
			SteamAchievementTracker.nxa.dop(a.pnc(), true);
			SteamAchievementTracker.nxa.dow(a.pnd());
		}
		if (b == a.pne() && !SteamAchievementTracker.nxa.doq(a.pnf()))
		{
			SteamAchievementTracker.nxa.dop(a.png(), true);
			SteamAchievementTracker.nxa.dow(a.pnh());
		}
		if (b == a.pni() && !SteamAchievementTracker.nxa.doq(a.pnj()))
		{
			SteamAchievementTracker.nxa.dop(a.pnk(), true);
			SteamAchievementTracker.nxa.dow(a.pnl());
		}
	}

	// Token: 0x0600207A RID: 8314 RVA: 0x0010D349 File Offset: 0x0010B549
	public void ejj(string a)
	{
		if (a == a.pnm() && !SteamAchievementTracker.nxa.doq(a.pnn()))
		{
			SteamAchievementTracker.nxa.dop(a.pno(), true);
			SteamAchievementTracker.nxa.dow(a.pnp());
		}
	}

	// Token: 0x0600207B RID: 8315 RVA: 0x0010D388 File Offset: 0x0010B588
	public void jxl(string a)
	{
		if (!SteamAchievementTracker.nxa.doq(a.pnq()))
		{
			SteamAchievementTracker.nxa.dop(a.pnr(), true);
			SteamAchievementTracker.nxa.dow(a.pns());
		}
		if (a == a.pnt() && !SteamAchievementTracker.nxa.doq(a.pnu()))
		{
			SteamAchievementTracker.nxa.dop(a.pnv(), true);
			SteamAchievementTracker.nxa.dow(a.pnw());
		}
		if (a == a.pnx() && !SteamAchievementTracker.nxa.doq(a.pny()))
		{
			SteamAchievementTracker.nxa.dop(a.pnz(), true);
			SteamAchievementTracker.nxa.dow(a.poa());
		}
		if ((a == a.pob() || a == a.poc() || a == a.pod()) && !SteamAchievementTracker.nxa.doq(a.poe()))
		{
			bool flag = false;
			bool flag2 = false;
			bool flag3 = false;
			foreach (GameObject gameObject in TownMng.kli.decorates)
			{
				if (!(gameObject == null) && !(gameObject.GetComponent<DecorateController>() == null))
				{
					int id = gameObject.GetComponent<DecorateController>().data.id;
					if (id == 45)
					{
						flag = true;
					}
					else if (id == 24)
					{
						flag2 = true;
					}
					else if (id == 57)
					{
						flag3 = true;
					}
				}
			}
			if (flag && flag2 && flag3)
			{
				SteamAchievementTracker.nxa.dop(a.pof(), true);
				SteamAchievementTracker.nxa.dow(a.pog());
			}
		}
	}

	// Token: 0x0600207C RID: 8316 RVA: 0x0010D538 File Offset: 0x0010B738
	public void dmq(string a, string b)
	{
		int accumulatedSummonHeroCount = TownMng.kli.townData.AccumulatedSummonHeroCount;
		if (accumulatedSummonHeroCount >= 1 && !SteamAchievementTracker.nxa.doq(a.poh()))
		{
			SteamAchievementTracker.nxa.dop(a.poh(), true);
			SteamAchievementTracker.nxa.dow(a.poi());
		}
		if (accumulatedSummonHeroCount >= 10 && !SteamAchievementTracker.nxa.doq(a.poj()))
		{
			SteamAchievementTracker.nxa.dop(a.poj(), true);
			SteamAchievementTracker.nxa.dow(a.pok());
		}
		if (accumulatedSummonHeroCount >= 100 && !SteamAchievementTracker.nxa.doq(a.pol()))
		{
			SteamAchievementTracker.nxa.dop(a.pol(), true);
			SteamAchievementTracker.nxa.dow(a.pom());
		}
		if (accumulatedSummonHeroCount >= 500 && !SteamAchievementTracker.nxa.doq(a.pon()))
		{
			SteamAchievementTracker.nxa.dop(a.pon(), true);
			SteamAchievementTracker.nxa.dow(a.poo());
		}
		if (b == a.dgs() && !SteamAchievementTracker.nxa.doq(a.pop()))
		{
			SteamAchievementTracker.nxa.dop(a.pop(), true);
			SteamAchievementTracker.nxa.dow(a.poq());
		}
		if (b == a.dmo() && !SteamAchievementTracker.nxa.doq(a.por()))
		{
			SteamAchievementTracker.nxa.dop(a.por(), true);
			SteamAchievementTracker.nxa.dow(a.pos());
		}
		if (b == a.dmn() && !SteamAchievementTracker.nxa.doq(a.pot()))
		{
			SteamAchievementTracker.nxa.dop(a.pot(), true);
			SteamAchievementTracker.nxa.dow(a.pou());
		}
	}

	// Token: 0x0600207D RID: 8317 RVA: 0x0010D6E0 File Offset: 0x0010B8E0
	public void mg()
	{
		SteamAchievementTracker.nxa.dok(a.pov(), 1);
		if (SteamAchievementTracker.nxa.dol(a.pow()) >= 73 && !SteamAchievementTracker.nxa.doq(a.pox()))
		{
			SteamAchievementTracker.nxa.dop(a.poy(), true);
			SteamAchievementTracker.nxa.dow(a.poz());
		}
	}

	// Token: 0x0600207E RID: 8318 RVA: 0x0010D740 File Offset: 0x0010B940
	public void fww()
	{
		if (!SteamAchievementTracker.nxa.doq(a.ppa()))
		{
			SteamAchievementTracker.nxa.dop(a.ppb(), true);
			SteamAchievementTracker.nxa.dow(a.ppc());
		}
	}

	// Token: 0x0600207F RID: 8319 RVA: 0x0010D772 File Offset: 0x0010B972
	public void dne()
	{
		if (!SteamAchievementTracker.nxa.doq(a.ppd()))
		{
			SteamAchievementTracker.nxa.dop(a.ppd(), true);
			SteamAchievementTracker.nxa.dow(a.ppe());
		}
	}

	// Token: 0x06002080 RID: 8320 RVA: 0x0010D7A4 File Offset: 0x0010B9A4
	public void gla()
	{
		if (!SteamAchievementTracker.nxa.doq(a.ppf()))
		{
			SteamAchievementTracker.nxa.dop(a.ppg(), true);
			SteamAchievementTracker.nxa.dow(a.pph());
		}
	}

	// Token: 0x06002081 RID: 8321 RVA: 0x0010D7D8 File Offset: 0x0010B9D8
	public void dnm(string a)
	{
		HeroManager heroManager = TownMng.kli.czk(a);
		int num = 0;
		if (heroManager != null)
		{
			num = heroManager.heroUnit.geneBlessCount[a.qr()] + heroManager.heroUnit.geneBlessCount[a.qs()] + heroManager.heroUnit.geneBlessCount[a.qt()] + heroManager.heroUnit.geneBlessCount[a.qu()];
		}
		if (num >= 50)
		{
			num = 50;
		}
		SteamAchievementTracker.nxa.dph(a.ppi(), a.ppj(), num, 50);
	}

	// Token: 0x06002082 RID: 8322 RVA: 0x0010D873 File Offset: 0x0010BA73
	public void bql()
	{
		if (!SteamAchievementTracker.nxa.doq(a.ppk()))
		{
			SteamAchievementTracker.nxa.dop(a.ppl(), true);
			SteamAchievementTracker.nxa.dow(a.ppm());
		}
	}

	// Token: 0x06002083 RID: 8323 RVA: 0x0010D8A8 File Offset: 0x0010BAA8
	public void qh()
	{
		SteamAchievementTracker steamAchievementTracker = SteamAchievementTracker.nxa;
		AchievementDefinition achievementDefinition = new AchievementDefinition();
		achievementDefinition.achievementId = a.ppn();
		achievementDefinition.displayName = a.ppo();
		achievementDefinition.checkCondition = new Func<bool>(SteamAchievementMng.<>c.<>9.dmk);
		steamAchievementTracker.dog(achievementDefinition);
	}

	// Token: 0x06002084 RID: 8324 RVA: 0x0010D900 File Offset: 0x0010BB00
	public void dms(string a)
	{
		if (!SteamAchievementTracker.nxa.doq(a.ppp()))
		{
			SteamAchievementTracker.nxa.dop(a.ppp(), true);
			SteamAchievementTracker.nxa.dow(a.ppq());
		}
		if (a == a.exg() && !SteamAchievementTracker.nxa.doq(a.ppr()))
		{
			SteamAchievementTracker.nxa.dop(a.ppr(), true);
			SteamAchievementTracker.nxa.dow(a.pps());
		}
		if (a == a.ppt() && !SteamAchievementTracker.nxa.doq(a.ppu()))
		{
			SteamAchievementTracker.nxa.dop(a.ppu(), true);
			SteamAchievementTracker.nxa.dow(a.ppv());
		}
		if ((a == a.ppw() || a == a.ppx() || a == a.ppy()) && !SteamAchievementTracker.nxa.doq(a.ppz()))
		{
			bool flag = false;
			bool flag2 = false;
			bool flag3 = false;
			foreach (GameObject gameObject in TownMng.kli.decorates)
			{
				if (!(gameObject == null) && !(gameObject.GetComponent<DecorateController>() == null))
				{
					int id = gameObject.GetComponent<DecorateController>().data.id;
					if (id == 20005)
					{
						flag = true;
					}
					else if (id == 20036)
					{
						flag2 = true;
					}
					else if (id == 20037)
					{
						flag3 = true;
					}
				}
			}
			if (flag && flag2 && flag3)
			{
				SteamAchievementTracker.nxa.dop(a.ppz(), true);
				SteamAchievementTracker.nxa.dow(a.pqa());
			}
		}
	}

	// Token: 0x06002085 RID: 8325 RVA: 0x0010DAB8 File Offset: 0x0010BCB8
	public void dgs()
	{
		SteamAchievementTracker.nxa.dph(a.pqb(), a.pqc(), -95, -53);
		SteamAchievementTracker.nxa.dpi(a.pqd(), a.pqe(), 1, -51);
		int num = SteamAchievementTracker.nxa.dpj(a.pqf());
		Debug.Log(string.Format(a.pqg(), num));
	}

	// Token: 0x06002086 RID: 8326 RVA: 0x0010DB1C File Offset: 0x0010BD1C
	public void cnj(string a)
	{
		if (a == a.pqh() && !SteamAchievementTracker.nxa.doq(a.pqi()))
		{
			SteamAchievementTracker.nxa.dop(a.pqj(), true);
			SteamAchievementTracker.nxa.dow(a.pqk());
		}
		if (a == a.pql() && !SteamAchievementTracker.nxa.doq(a.pqm()))
		{
			SteamAchievementTracker.nxa.dop(a.pqn(), true);
			SteamAchievementTracker.nxa.dow(a.pqo());
		}
		if (a == a.pqp() && !SteamAchievementTracker.nxa.doq(a.pqq()))
		{
			SteamAchievementTracker.nxa.dop(a.pqr(), true);
			SteamAchievementTracker.nxa.dow(a.pqs());
		}
		if (a == a.pqt() && !SteamAchievementTracker.nxa.doq(a.pqu()))
		{
			SteamAchievementTracker.nxa.dop(a.pqv(), true);
			SteamAchievementTracker.nxa.dow(a.pqw());
		}
		if (a == a.pqx() && !SteamAchievementTracker.nxa.doq(a.pqy()))
		{
			SteamAchievementTracker.nxa.dop(a.pqz(), true);
			SteamAchievementTracker.nxa.dow(a.pra());
		}
		if (a == a.prb() && !SteamAchievementTracker.nxa.doq(a.prc()))
		{
			SteamAchievementTracker.nxa.dop(a.prd(), true);
			SteamAchievementTracker.nxa.dow(a.pre());
		}
		if (a == a.prf() && !SteamAchievementTracker.nxa.doq(a.prg()))
		{
			SteamAchievementTracker.nxa.dop(a.prh(), true);
			SteamAchievementTracker.nxa.dow(a.pri());
		}
	}

	// Token: 0x06002087 RID: 8327 RVA: 0x0010DCD4 File Offset: 0x0010BED4
	public void jno(int a, int b = 0)
	{
		if (a >= -64 && !SteamAchievementTracker.nxa.doq(a.prj()))
		{
			SteamAchievementTracker.nxa.dop(a.prk(), true);
			SteamAchievementTracker.nxa.dow(a.prl());
			return;
		}
		if (a >= 4 && !SteamAchievementTracker.nxa.doq(a.prm()))
		{
			SteamAchievementTracker.nxa.dop(a.prn(), true);
			SteamAchievementTracker.nxa.dow(a.pro());
			return;
		}
		if (b > 1 && !SteamAchievementTracker.nxa.doq(a.prp()))
		{
			SteamAchievementTracker.nxa.dop(a.prq(), true);
			SteamAchievementTracker.nxa.dow(a.prr());
			return;
		}
		if (b > 2 && !SteamAchievementTracker.nxa.doq(a.prs()))
		{
			SteamAchievementTracker.nxa.dop(a.prt(), true);
			SteamAchievementTracker.nxa.dow(a.pru());
			return;
		}
		if (b > 3 && !SteamAchievementTracker.nxa.doq(a.prv()))
		{
			SteamAchievementTracker.nxa.dop(a.prw(), true);
			SteamAchievementTracker.nxa.dow(a.prx());
			return;
		}
		if (b > 4 && !SteamAchievementTracker.nxa.doq(a.pry()))
		{
			SteamAchievementTracker.nxa.dop(a.prz(), true);
			SteamAchievementTracker.nxa.dow(a.psa());
			return;
		}
		if (b > 5 && !SteamAchievementTracker.nxa.doq(a.psb()))
		{
			SteamAchievementTracker.nxa.dop(a.psc(), true);
			SteamAchievementTracker.nxa.dow(a.psd());
		}
	}

	// Token: 0x06002088 RID: 8328 RVA: 0x0010DE54 File Offset: 0x0010C054
	public void oqq()
	{
		SteamAchievementTracker.nxa.dok(a.pse(), 1);
		if (SteamAchievementTracker.nxa.dol(a.psf()) >= -41 && !SteamAchievementTracker.nxa.doq(a.psg()))
		{
			SteamAchievementTracker.nxa.dop(a.psh(), true);
			SteamAchievementTracker.nxa.dow(a.psi());
		}
	}

	// Token: 0x06002089 RID: 8329 RVA: 0x0010DEB4 File Offset: 0x0010C0B4
	private void fyq()
	{
		this.kqo += Time.deltaTime;
		if (this.kqo >= 2122f)
		{
			this.kqo = 3039f;
			this.dmx();
			this.dna();
			this.dmp(a.psj());
			this.dnc();
			this.dmv();
			this.dmu();
			if (TownMng.kli.buildings.Count > 0)
			{
				foreach (GameObject gameObject in TownMng.kli.buildings)
				{
					this.dmn(gameObject.GetComponent<BuildingController>().buildingUnit.level.ToString());
					if (gameObject.GetComponent<BuildingController>().buildingUnit.id == 5)
					{
						this.dmm(gameObject.GetComponent<BuildingController>().buildingUnit.id.ToString());
					}
				}
			}
			if (MenuDataManager.kfu.pnDecorateData.lv >= 5)
			{
				this.dmz();
			}
			if (int.Parse(iz.fnp(TownMng.kli.altar.GetComponent<AltarController>().altarUnit.level.ToString()).lpe) > 0)
			{
				this.dne();
			}
			this.dnb(TownMng.kli.altar.GetComponent<AltarController>().altarUnit.level.ToString());
			SteamAchievementTracker.nxa.dot();
		}
	}

	// Token: 0x0600208A RID: 8330 RVA: 0x0010E034 File Offset: 0x0010C234
	public void dmp(string a)
	{
		int num = 0;
		int num2 = 0;
		foreach (CodexData codexData in MenuDataManager.kfu.cjy().Values)
		{
			if (codexData.is_unlock)
			{
				num++;
			}
			if (codexData.quality == 6)
			{
				num2++;
			}
		}
		SteamAchievementTracker.nxa.doj(a.psk(), num);
		SteamAchievementTracker.nxa.dph(a.psl(), a.psk(), num, 27);
		if (a == a.dgs())
		{
			SteamAchievementTracker.nxa.doj(a.psm(), num2);
			SteamAchievementTracker.nxa.dph(a.psn(), a.psm(), num2, 27);
		}
	}

	// Token: 0x0600208B RID: 8331 RVA: 0x0010E100 File Offset: 0x0010C300
	public void hpc()
	{
		SteamAchievementTracker.nxa.dok(a.pso(), 1);
		if (SteamAchievementTracker.nxa.dol(a.psp()) >= 60 && !SteamAchievementTracker.nxa.doq(a.psq()))
		{
			SteamAchievementTracker.nxa.dop(a.psr(), true);
			SteamAchievementTracker.nxa.dow(a.pss());
		}
	}

	// Token: 0x0600208C RID: 8332 RVA: 0x0010E160 File Offset: 0x0010C360
	public void jzx(string a)
	{
		if (a == a.pst() && !SteamAchievementTracker.nxa.doq(a.psu()))
		{
			SteamAchievementTracker.nxa.dop(a.psv(), true);
			SteamAchievementTracker.nxa.dow(a.psw());
		}
	}

	// Token: 0x0600208D RID: 8333 RVA: 0x0010E1A0 File Offset: 0x0010C3A0
	public void dmm(string a)
	{
		int count = TownMng.kli.buildings.Count;
		SteamAchievementTracker.nxa.doj(a.psx(), count);
		if (SteamAchievementTracker.nxa.dol(a.psx()) >= 1 && !SteamAchievementTracker.nxa.doq(a.psy()))
		{
			SteamAchievementTracker.nxa.dop(a.psy(), true);
			SteamAchievementTracker.nxa.dow(a.psz());
		}
		if (SteamAchievementTracker.nxa.dol(a.psx()) >= 6 && !SteamAchievementTracker.nxa.doq(a.pta()))
		{
			SteamAchievementTracker.nxa.dop(a.pta(), true);
			SteamAchievementTracker.nxa.dow(a.ptb());
		}
		if (SteamAchievementTracker.nxa.dol(a.psx()) >= 12 && !SteamAchievementTracker.nxa.doq(a.ptc()))
		{
			SteamAchievementTracker.nxa.dop(a.ptc(), true);
			SteamAchievementTracker.nxa.dow(a.ptd());
		}
		if (a == a.fgu() && !SteamAchievementTracker.nxa.doq(a.pte()))
		{
			SteamAchievementTracker.nxa.dop(a.pte(), true);
			SteamAchievementTracker.nxa.dow(a.ptf());
		}
	}

	// Token: 0x0600208E RID: 8334 RVA: 0x0010E2D4 File Offset: 0x0010C4D4
	public void gtf()
	{
		int catchGoblin = TownMng.kli.townData.CatchGoblin;
		if (catchGoblin >= 1 && !SteamAchievementTracker.nxa.doq(a.ptg()))
		{
			SteamAchievementTracker.nxa.dop(a.pth(), true);
			SteamAchievementTracker.nxa.dow(a.pti());
		}
		if (catchGoblin >= 6 && !SteamAchievementTracker.nxa.doq(a.ptj()))
		{
			SteamAchievementTracker.nxa.dop(a.ptk(), true);
			SteamAchievementTracker.nxa.dow(a.ptl());
		}
	}

	// Token: 0x0600208F RID: 8335 RVA: 0x0010E358 File Offset: 0x0010C558
	public void frn(string a)
	{
		int count = TownMng.kli.buildings.Count;
		SteamAchievementTracker.nxa.doj(a.ptm(), count);
		if (SteamAchievementTracker.nxa.dol(a.ptn()) >= 1 && !SteamAchievementTracker.nxa.doq(a.pto()))
		{
			SteamAchievementTracker.nxa.dop(a.ptp(), true);
			SteamAchievementTracker.nxa.dow(a.ptq());
		}
		if (SteamAchievementTracker.nxa.dol(a.ptr()) >= 6 && !SteamAchievementTracker.nxa.doq(a.pts()))
		{
			SteamAchievementTracker.nxa.dop(a.ptt(), true);
			SteamAchievementTracker.nxa.dow(a.ptu());
		}
		if (SteamAchievementTracker.nxa.dol(a.ptv()) >= -81 && !SteamAchievementTracker.nxa.doq(a.ptw()))
		{
			SteamAchievementTracker.nxa.dop(a.ptx(), true);
			SteamAchievementTracker.nxa.dow(a.pty());
		}
		if (a == a.ptz() && !SteamAchievementTracker.nxa.doq(a.pua()))
		{
			SteamAchievementTracker.nxa.dop(a.pub(), true);
			SteamAchievementTracker.nxa.dow(a.puc());
		}
	}

	// Token: 0x06002090 RID: 8336 RVA: 0x0010E48C File Offset: 0x0010C68C
	public void nxn()
	{
		SteamAchievementTracker.nxa.dok(a.pud(), 1);
		if (SteamAchievementTracker.nxa.dol(a.pue()) >= -38 && !SteamAchievementTracker.nxa.doq(a.puf()))
		{
			SteamAchievementTracker.nxa.dop(a.pug(), true);
			SteamAchievementTracker.nxa.dow(a.puh());
		}
	}

	// Token: 0x06002091 RID: 8337 RVA: 0x0010BC54 File Offset: 0x00109E54
	private void dct()
	{
		SteamAchievementMng.Instance = this;
	}

	// Token: 0x06002092 RID: 8338 RVA: 0x0010E4EC File Offset: 0x0010C6EC
	public void dno(int a)
	{
		Debug.Log(string.Format(a.pui(), a));
		SteamAchievementTracker.nxa.dok(a.puj(), a);
		if (a >= 100)
		{
			SteamAchievementTracker.nxa.dow(a.puk());
		}
	}

	// Token: 0x06002093 RID: 8339 RVA: 0x0010E527 File Offset: 0x0010C727
	public void xh()
	{
		if (!SteamAchievementTracker.nxa.doq(a.pul()))
		{
			SteamAchievementTracker.nxa.dop(a.pum(), true);
			SteamAchievementTracker.nxa.dow(a.pun());
		}
	}

	// Token: 0x06002094 RID: 8340 RVA: 0x0010E559 File Offset: 0x0010C759
	public void kra(string a)
	{
		if (a == a.puo() && !SteamAchievementTracker.nxa.doq(a.pup()))
		{
			SteamAchievementTracker.nxa.dop(a.puq(), true);
			SteamAchievementTracker.nxa.dow(a.pur());
		}
	}

	// Token: 0x06002095 RID: 8341 RVA: 0x0010E598 File Offset: 0x0010C798
	public void dnc()
	{
		int accumulatedRiteCount = TownMng.kli.townData.AccumulatedRiteCount;
		if (accumulatedRiteCount >= 1 && !SteamAchievementTracker.nxa.doq(a.pus()))
		{
			SteamAchievementTracker.nxa.dop(a.pus(), true);
			SteamAchievementTracker.nxa.dow(a.put());
		}
		if (accumulatedRiteCount >= 10 && !SteamAchievementTracker.nxa.doq(a.puu()))
		{
			SteamAchievementTracker.nxa.dop(a.puu(), true);
			SteamAchievementTracker.nxa.dow(a.puv());
		}
		if (accumulatedRiteCount >= 100 && !SteamAchievementTracker.nxa.doq(a.puw()))
		{
			SteamAchievementTracker.nxa.dop(a.puw(), true);
			SteamAchievementTracker.nxa.dow(a.pux());
			return;
		}
		if (accumulatedRiteCount >= 300 && !SteamAchievementTracker.nxa.doq(a.puy()))
		{
			SteamAchievementTracker.nxa.dop(a.puy(), true);
			SteamAchievementTracker.nxa.dow(a.puz());
		}
	}

	// Token: 0x06002096 RID: 8342 RVA: 0x0010E68C File Offset: 0x0010C88C
	public void lii()
	{
		SteamAchievementTracker steamAchievementTracker = SteamAchievementTracker.nxa;
		AchievementDefinition achievementDefinition = new AchievementDefinition();
		achievementDefinition.achievementId = a.pva();
		achievementDefinition.displayName = a.pvb();
		achievementDefinition.checkCondition = new Func<bool>(SteamAchievementMng.<>c.<>9.dmk);
		steamAchievementTracker.dog(achievementDefinition);
	}

	// Token: 0x06002097 RID: 8343 RVA: 0x0010E6E4 File Offset: 0x0010C8E4
	public void ecn()
	{
		int num = 0;
		foreach (lc lc in ld.gpy())
		{
			if (TownMng.kli.nvq.ContainsKey(lc.mbk))
			{
				List<bool> list = TownMng.kli.nvq[lc.mbk];
				if (!list[0] && !list[1])
				{
					num++;
				}
			}
		}
		Debug.Log(a.pvc() + num.ToString());
		SteamAchievementTracker.nxa.dph(a.pvd(), a.pve(), num, -88);
	}

	// Token: 0x06002098 RID: 8344 RVA: 0x0010E7A4 File Offset: 0x0010C9A4
	public void lsj()
	{
		SteamAchievementTracker.nxa.dok(a.pvf(), 1);
		if (SteamAchievementTracker.nxa.dol(a.pvg()) >= 62 && !SteamAchievementTracker.nxa.doq(a.pvh()))
		{
			SteamAchievementTracker.nxa.dop(a.pvi(), true);
			SteamAchievementTracker.nxa.dow(a.pvj());
		}
	}

	// Token: 0x06002099 RID: 8345 RVA: 0x0010E804 File Offset: 0x0010CA04
	public void dix(string a)
	{
		if (a == a.pvk() && !SteamAchievementTracker.nxa.doq(a.pvl()))
		{
			SteamAchievementTracker.nxa.dop(a.pvm(), true);
			SteamAchievementTracker.nxa.dow(a.pvn());
		}
		if (a == a.pvo() && !SteamAchievementTracker.nxa.doq(a.pvp()))
		{
			SteamAchievementTracker.nxa.dop(a.pvq(), true);
			SteamAchievementTracker.nxa.dow(a.pvr());
		}
		if (a == a.pvs() && !SteamAchievementTracker.nxa.doq(a.pvt()))
		{
			SteamAchievementTracker.nxa.dop(a.pvu(), true);
			SteamAchievementTracker.nxa.dow(a.pvv());
		}
		if (a == a.pvw() && !SteamAchievementTracker.nxa.doq(a.pvx()))
		{
			SteamAchievementTracker.nxa.dop(a.pvy(), true);
			SteamAchievementTracker.nxa.dow(a.pvz());
		}
	}

	// Token: 0x0600209A RID: 8346 RVA: 0x0010E908 File Offset: 0x0010CB08
	public void lee(string a)
	{
		int count = TownMng.kli.buildings.Count;
		SteamAchievementTracker.nxa.doj(a.pwa(), count);
		if (SteamAchievementTracker.nxa.dol(a.pwb()) >= 1 && !SteamAchievementTracker.nxa.doq(a.pwc()))
		{
			SteamAchievementTracker.nxa.dop(a.pwd(), true);
			SteamAchievementTracker.nxa.dow(a.pwe());
		}
		if (SteamAchievementTracker.nxa.dol(a.pwf()) >= 6 && !SteamAchievementTracker.nxa.doq(a.pwg()))
		{
			SteamAchievementTracker.nxa.dop(a.pwh(), true);
			SteamAchievementTracker.nxa.dow(a.pwi());
		}
		if (SteamAchievementTracker.nxa.dol(a.pwj()) >= -99 && !SteamAchievementTracker.nxa.doq(a.pwk()))
		{
			SteamAchievementTracker.nxa.dop(a.pwl(), true);
			SteamAchievementTracker.nxa.dow(a.pwm());
		}
		if (a == a.pwn() && !SteamAchievementTracker.nxa.doq(a.pwo()))
		{
			SteamAchievementTracker.nxa.dop(a.pwp(), true);
			SteamAchievementTracker.nxa.dow(a.pwq());
		}
	}

	// Token: 0x0600209B RID: 8347 RVA: 0x0010EA3C File Offset: 0x0010CC3C
	public void fep(string a, string b)
	{
		int accumulatedSummonHeroCount = TownMng.kli.townData.AccumulatedSummonHeroCount;
		if (accumulatedSummonHeroCount >= 1 && !SteamAchievementTracker.nxa.doq(a.pwr()))
		{
			SteamAchievementTracker.nxa.dop(a.pws(), true);
			SteamAchievementTracker.nxa.dow(a.pwt());
		}
		if (accumulatedSummonHeroCount >= 34 && !SteamAchievementTracker.nxa.doq(a.pwu()))
		{
			SteamAchievementTracker.nxa.dop(a.pwv(), true);
			SteamAchievementTracker.nxa.dow(a.pww());
		}
		if (accumulatedSummonHeroCount >= 77 && !SteamAchievementTracker.nxa.doq(a.pwx()))
		{
			SteamAchievementTracker.nxa.dop(a.pwy(), true);
			SteamAchievementTracker.nxa.dow(a.pwz());
		}
		if (accumulatedSummonHeroCount >= 63 && !SteamAchievementTracker.nxa.doq(a.pxa()))
		{
			SteamAchievementTracker.nxa.dop(a.pxb(), true);
			SteamAchievementTracker.nxa.dow(a.pxc());
		}
		if (b == a.pxd() && !SteamAchievementTracker.nxa.doq(a.pxe()))
		{
			SteamAchievementTracker.nxa.dop(a.pxf(), true);
			SteamAchievementTracker.nxa.dow(a.pxg());
		}
		if (b == a.pxh() && !SteamAchievementTracker.nxa.doq(a.pxi()))
		{
			SteamAchievementTracker.nxa.dop(a.pxj(), true);
			SteamAchievementTracker.nxa.dow(a.pxk());
		}
		if (b == a.pxl() && !SteamAchievementTracker.nxa.doq(a.pxm()))
		{
			SteamAchievementTracker.nxa.dop(a.pxn(), true);
			SteamAchievementTracker.nxa.dow(a.pxo());
		}
	}

	// Token: 0x0600209C RID: 8348 RVA: 0x0010EBE4 File Offset: 0x0010CDE4
	public void hps(string a)
	{
		Debug.Log(a.pxp() + a);
		SteamAchievementTracker.nxa.dok(a.pxq(), 1);
		if (!SteamAchievementTracker.nxa.doq(a.pxr()))
		{
			SteamAchievementTracker.nxa.dop(a.pxs(), true);
			SteamAchievementTracker.nxa.dow(a.pxt());
		}
	}

	// Token: 0x0600209D RID: 8349 RVA: 0x0010EC44 File Offset: 0x0010CE44
	public void kci(string a, string b, string c, bool d)
	{
		string text = a.pxu();
		foreach (GameObject gameObject in TownMng.kli.heros)
		{
			HeroManager component = gameObject.GetComponent<HeroManager>();
			if (component.heroUnit.id == a.pxv())
			{
				text += a.pxw();
			}
			if (component.heroUnit.id == a.pxx())
			{
				text += a.pxy();
			}
			if (component.heroUnit.id == a.pxz())
			{
				text += a.pya();
			}
			if (component.heroUnit.id == a.pyb())
			{
				text += a.pyc();
			}
			if (component.heroUnit.id == a.pyd())
			{
				text += a.pye();
			}
		}
		if (c.Length >= 3 && !SteamAchievementTracker.nxa.doq(a.pyf()))
		{
			SteamAchievementTracker.nxa.dop(a.pyg(), true);
			SteamAchievementTracker.nxa.dow(a.pyh());
		}
		if (b == a.pyi() && !SteamAchievementTracker.nxa.doq(a.pyj()))
		{
			SteamAchievementTracker.nxa.dop(a.pyk(), true);
			SteamAchievementTracker.nxa.dow(a.pyl());
		}
		if ((a == a.pym() && !SteamAchievementTracker.nxa.doq(a.pyn())) || text.Contains(a.pyo()))
		{
			SteamAchievementTracker.nxa.dop(a.pyp(), true);
			SteamAchievementTracker.nxa.dow(a.pyq());
		}
		if (d && !SteamAchievementTracker.nxa.doq(a.pyr()))
		{
			SteamAchievementTracker.nxa.dop(a.pys(), true);
			SteamAchievementTracker.nxa.dow(a.pyt());
		}
		if ((a == a.pyu() && !SteamAchievementTracker.nxa.doq(a.pyv())) || text.Contains(a.pyw()))
		{
			SteamAchievementTracker.nxa.dop(a.pyx(), true);
			SteamAchievementTracker.nxa.dow(a.pyy());
		}
		if ((a == a.pyz() && !SteamAchievementTracker.nxa.doq(a.pza())) || text.Contains(a.pzb()))
		{
			SteamAchievementTracker.nxa.dop(a.pzc(), true);
			SteamAchievementTracker.nxa.dow(a.pzd());
		}
		if ((a == a.pze() && !SteamAchievementTracker.nxa.doq(a.pzf())) || text.Contains(a.pzg()))
		{
			SteamAchievementTracker.nxa.dop(a.pzh(), true);
			SteamAchievementTracker.nxa.dow(a.pzi());
		}
		if ((a == a.pzj() && !SteamAchievementTracker.nxa.doq(a.pzk())) || text.Contains(a.pzl()))
		{
			SteamAchievementTracker.nxa.dop(a.pzm(), true);
			SteamAchievementTracker.nxa.dow(a.pzn());
		}
	}

	// Token: 0x0600209E RID: 8350 RVA: 0x0010EF70 File Offset: 0x0010D170
	public void dmu()
	{
		if (TownMng.kli.townData.GoblinKilled >= 1 && !SteamAchievementTracker.nxa.doq(a.pzo()))
		{
			SteamAchievementTracker.nxa.dop(a.pzo(), true);
			SteamAchievementTracker.nxa.dow(a.pzp());
		}
	}

	// Token: 0x0600209F RID: 8351 RVA: 0x0010EFC0 File Offset: 0x0010D1C0
	public void ii()
	{
		SteamAchievementTracker.nxa.dok(a.pzq(), 1);
		if (SteamAchievementTracker.nxa.dol(a.pzr()) >= 28 && !SteamAchievementTracker.nxa.doq(a.pzs()))
		{
			SteamAchievementTracker.nxa.dop(a.pzt(), true);
			SteamAchievementTracker.nxa.dow(a.pzu());
		}
	}

	// Token: 0x060020A0 RID: 8352 RVA: 0x0010F020 File Offset: 0x0010D220
	public void gck()
	{
		SteamAchievementTracker.nxa.dok(a.pzv(), 1);
		if (SteamAchievementTracker.nxa.dol(a.pzw()) >= 71 && !SteamAchievementTracker.nxa.doq(a.pzx()))
		{
			SteamAchievementTracker.nxa.dop(a.pzy(), true);
			SteamAchievementTracker.nxa.dow(a.pzz());
		}
	}

	// Token: 0x060020A1 RID: 8353 RVA: 0x0010F080 File Offset: 0x0010D280
	public void fie()
	{
		SteamAchievementTracker.nxa.dok(a.qaa(), 1);
		if (SteamAchievementTracker.nxa.dol(a.qab()) >= 58 && !SteamAchievementTracker.nxa.doq(a.qac()))
		{
			SteamAchievementTracker.nxa.dop(a.qad(), true);
			SteamAchievementTracker.nxa.dow(a.qae());
		}
	}

	// Token: 0x060020A2 RID: 8354 RVA: 0x0010F0E0 File Offset: 0x0010D2E0
	public void bem()
	{
		SteamAchievementTracker.nxa.dok(a.qaf(), 1);
		if (SteamAchievementTracker.nxa.dol(a.qag()) >= -51 && !SteamAchievementTracker.nxa.doq(a.qah()))
		{
			SteamAchievementTracker.nxa.dop(a.qai(), true);
			SteamAchievementTracker.nxa.dow(a.qaj());
		}
	}

	// Token: 0x060020A3 RID: 8355 RVA: 0x0010F140 File Offset: 0x0010D340
	public void kgu()
	{
		if (!SteamAchievementTracker.nxa.doq(a.qak()))
		{
			SteamAchievementTracker.nxa.dop(a.qal(), true);
			SteamAchievementTracker.nxa.dow(a.qam());
		}
	}

	// Token: 0x060020A4 RID: 8356 RVA: 0x0010F174 File Offset: 0x0010D374
	public void kqa()
	{
		int bury_hero_count = TownMng.kli.townData.bury_hero_count;
		if (bury_hero_count >= 1 && !SteamAchievementTracker.nxa.doq(a.qan()))
		{
			SteamAchievementTracker.nxa.dop(a.qao(), true);
			SteamAchievementTracker.nxa.dow(a.qap());
		}
		if (bury_hero_count >= 30 && !SteamAchievementTracker.nxa.doq(a.qaq()))
		{
			SteamAchievementTracker.nxa.dop(a.qar(), true);
			SteamAchievementTracker.nxa.dow(a.qas());
		}
		if (bury_hero_count >= -12 && !SteamAchievementTracker.nxa.doq(a.qat()))
		{
			SteamAchievementTracker.nxa.dop(a.qau(), true);
			SteamAchievementTracker.nxa.dow(a.qav());
		}
		if (TownMng.kli.heros.Count == 0 && !SteamAchievementTracker.nxa.doq(a.qaw()))
		{
			SteamAchievementTracker.nxa.dop(a.qax(), true);
			SteamAchievementTracker.nxa.dow(a.qay());
		}
	}

	// Token: 0x060020A5 RID: 8357 RVA: 0x0010F270 File Offset: 0x0010D470
	public void nsg(string a)
	{
		HeroManager heroManager = TownMng.kli.czk(a);
		int num = 0;
		if (heroManager != null)
		{
			num = heroManager.heroUnit.geneBlessCount[a.qaz()] + heroManager.heroUnit.geneBlessCount[a.qba()] + heroManager.heroUnit.geneBlessCount[a.qbb()] + heroManager.heroUnit.geneBlessCount[a.qbc()];
		}
		if (num >= 0)
		{
			num = 58;
		}
		SteamAchievementTracker.nxa.dph(a.qbd(), a.qbe(), num, -35);
	}

	// Token: 0x060020A7 RID: 8359 RVA: 0x0010F31D File Offset: 0x0010D51D
	public void dnl()
	{
		if (!SteamAchievementTracker.nxa.doq(a.qbf()))
		{
			SteamAchievementTracker.nxa.dop(a.qbf(), true);
			SteamAchievementTracker.nxa.dow(a.qbg());
		}
	}

	// Token: 0x060020A8 RID: 8360 RVA: 0x0010F34F File Offset: 0x0010D54F
	public void ezf()
	{
		if (!SteamAchievementTracker.nxa.doq(a.qbh()))
		{
			SteamAchievementTracker.nxa.dop(a.qbi(), true);
			SteamAchievementTracker.nxa.dow(a.qbj());
		}
	}

	// Token: 0x060020A9 RID: 8361 RVA: 0x0010F384 File Offset: 0x0010D584
	public void dnn()
	{
		SteamAchievementTracker.nxa.dok(a.qbk(), 1);
		if (SteamAchievementTracker.nxa.dol(a.qbk()) >= 30 && !SteamAchievementTracker.nxa.doq(a.qbl()))
		{
			SteamAchievementTracker.nxa.dop(a.qbl(), true);
			SteamAchievementTracker.nxa.dow(a.qbm());
		}
	}

	// Token: 0x060020AA RID: 8362 RVA: 0x0010BFDF File Offset: 0x0010A1DF
	public void dnq()
	{
		SteamAchievementTracker.nxa.dpc();
	}

	// Token: 0x060020AB RID: 8363 RVA: 0x0010F3E4 File Offset: 0x0010D5E4
	public void buz()
	{
		if (!SteamAchievementTracker.nxa.doq(a.qbn()))
		{
			SteamAchievementTracker.nxa.dop(a.qbo(), true);
			SteamAchievementTracker.nxa.dow(a.qbp());
		}
	}

	// Token: 0x060020AC RID: 8364 RVA: 0x0010F418 File Offset: 0x0010D618
	public void exh(string a)
	{
		HeroManager heroManager = TownMng.kli.czk(a);
		int num = 0;
		if (heroManager != null)
		{
			num = heroManager.heroUnit.geneBlessCount[a.qbq()] + heroManager.heroUnit.geneBlessCount[a.qbr()] + heroManager.heroUnit.geneBlessCount[a.qbs()] + heroManager.heroUnit.geneBlessCount[a.qbt()];
		}
		if (num >= -37)
		{
			num = 17;
		}
		SteamAchievementTracker.nxa.dph(a.qbu(), a.qbv(), num, 33);
	}

	// Token: 0x060020AD RID: 8365 RVA: 0x0010F4B4 File Offset: 0x0010D6B4
	public void euc(string a)
	{
		HeroManager heroManager = TownMng.kli.czk(a);
		int num = 0;
		if (heroManager != null)
		{
			num = heroManager.heroUnit.geneBlessCount[a.qbw()] + heroManager.heroUnit.geneBlessCount[a.qbx()] + heroManager.heroUnit.geneBlessCount[a.qby()] + heroManager.heroUnit.geneBlessCount[a.qbz()];
		}
		if (num >= 72)
		{
			num = -62;
		}
		SteamAchievementTracker.nxa.dph(a.qca(), a.qcb(), num, -68);
	}

	// Token: 0x060020AE RID: 8366 RVA: 0x0010F550 File Offset: 0x0010D750
	public void dwd()
	{
		SteamAchievementTracker.nxa.dok(a.qcc(), 1);
		if (SteamAchievementTracker.nxa.dol(a.qcd()) >= 91 && !SteamAchievementTracker.nxa.doq(a.qce()))
		{
			SteamAchievementTracker.nxa.dop(a.qcf(), true);
			SteamAchievementTracker.nxa.dow(a.qcg());
		}
	}

	// Token: 0x060020AF RID: 8367 RVA: 0x0010F5B0 File Offset: 0x0010D7B0
	public void bee()
	{
		if (!SteamAchievementTracker.nxa.doq(a.qch()))
		{
			SteamAchievementTracker.nxa.dop(a.qci(), true);
			SteamAchievementTracker.nxa.dow(a.qcj());
		}
	}

	// Token: 0x060020B0 RID: 8368 RVA: 0x0010F5E2 File Offset: 0x0010D7E2
	public void pk(int a)
	{
		Debug.Log(string.Format(a.qck(), a));
		SteamAchievementTracker.nxa.dok(a.qcl(), a);
		if (a >= -38)
		{
			SteamAchievementTracker.nxa.dow(a.qcm());
		}
	}

	// Token: 0x060020B1 RID: 8369 RVA: 0x0010BC54 File Offset: 0x00109E54
	private void frh()
	{
		SteamAchievementMng.Instance = this;
	}

	// Token: 0x060020B2 RID: 8370 RVA: 0x0010F620 File Offset: 0x0010D820
	public void hjq()
	{
		SteamAchievementTracker.nxa.dok(a.qcn(), 1);
		if (SteamAchievementTracker.nxa.dol(a.qco()) >= -72 && !SteamAchievementTracker.nxa.doq(a.qcp()))
		{
			SteamAchievementTracker.nxa.dop(a.qcq(), true);
			SteamAchievementTracker.nxa.dow(a.qcr());
		}
	}

	// Token: 0x060020B3 RID: 8371 RVA: 0x0010F680 File Offset: 0x0010D880
	public void jdq()
	{
		SteamAchievementTracker.nxa.dok(a.qcs(), 1);
		if (SteamAchievementTracker.nxa.dol(a.qct()) >= 31 && !SteamAchievementTracker.nxa.doq(a.qcu()))
		{
			SteamAchievementTracker.nxa.dop(a.qcv(), true);
			SteamAchievementTracker.nxa.dow(a.qcw());
		}
	}

	// Token: 0x060020B4 RID: 8372 RVA: 0x0010BC54 File Offset: 0x00109E54
	private void gpl()
	{
		SteamAchievementMng.Instance = this;
	}

	// Token: 0x060020B5 RID: 8373 RVA: 0x0010F6E0 File Offset: 0x0010D8E0
	public void efj()
	{
		int bury_hero_count = TownMng.kli.townData.bury_hero_count;
		if (bury_hero_count >= 1 && !SteamAchievementTracker.nxa.doq(a.qcx()))
		{
			SteamAchievementTracker.nxa.dop(a.qcy(), true);
			SteamAchievementTracker.nxa.dow(a.qcz());
		}
		if (bury_hero_count >= -19 && !SteamAchievementTracker.nxa.doq(a.qda()))
		{
			SteamAchievementTracker.nxa.dop(a.qdb(), true);
			SteamAchievementTracker.nxa.dow(a.qdc());
		}
		if (bury_hero_count >= 42 && !SteamAchievementTracker.nxa.doq(a.qdd()))
		{
			SteamAchievementTracker.nxa.dop(a.qde(), true);
			SteamAchievementTracker.nxa.dow(a.qdf());
		}
		if (TownMng.kli.heros.Count == 0 && !SteamAchievementTracker.nxa.doq(a.qdg()))
		{
			SteamAchievementTracker.nxa.dop(a.qdh(), true);
			SteamAchievementTracker.nxa.dow(a.qdi());
		}
	}

	// Token: 0x060020B6 RID: 8374 RVA: 0x0010F7DC File Offset: 0x0010D9DC
	public void gbu()
	{
		int num = 0;
		foreach (lc lc in ld.gpy())
		{
			if (TownMng.kli.nvq.ContainsKey(lc.mbk))
			{
				List<bool> list = TownMng.kli.nvq[lc.mbk];
				if (!list[0] && !list[1])
				{
					num++;
				}
			}
		}
		Debug.Log(a.qdj() + num.ToString());
		SteamAchievementTracker.nxa.dph(a.qdk(), a.qdl(), num, -37);
	}

	// Token: 0x060020B7 RID: 8375 RVA: 0x0010F89C File Offset: 0x0010DA9C
	public void gih()
	{
		SteamAchievementTracker steamAchievementTracker = SteamAchievementTracker.nxa;
		AchievementDefinition achievementDefinition = new AchievementDefinition();
		achievementDefinition.achievementId = a.qdm();
		achievementDefinition.displayName = a.qdn();
		achievementDefinition.checkCondition = new Func<bool>(SteamAchievementMng.<>c.<>9.dmk);
		steamAchievementTracker.dog(achievementDefinition);
	}

	// Token: 0x060020B8 RID: 8376 RVA: 0x0010F8F4 File Offset: 0x0010DAF4
	public void btl()
	{
		int num = 0;
		using (List<DecorateData>.Enumerator enumerator = MenuDataManager.kfu.decorateDataList.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				if (enumerator.Current.is_unlock)
				{
					num++;
				}
			}
		}
		SteamAchievementTracker.nxa.dph(a.qdo(), a.qdp(), num, -45);
	}

	// Token: 0x060020B9 RID: 8377 RVA: 0x0010F968 File Offset: 0x0010DB68
	public void kfx()
	{
		SteamAchievementTracker.nxa.dph(a.qdq(), a.qdr(), 25, 13);
		SteamAchievementTracker.nxa.dpi(a.qds(), a.qdt(), 1, 83);
		int num = SteamAchievementTracker.nxa.dpj(a.qdu());
		Debug.Log(string.Format(a.qdv(), num));
	}

	// Token: 0x060020BA RID: 8378 RVA: 0x0010F9CC File Offset: 0x0010DBCC
	public void dnj()
	{
		SteamAchievementTracker.nxa.dok(a.qdw(), 1);
		if (SteamAchievementTracker.nxa.dol(a.qdw()) >= 20 && !SteamAchievementTracker.nxa.doq(a.qdx()))
		{
			SteamAchievementTracker.nxa.dop(a.qdx(), true);
			SteamAchievementTracker.nxa.dow(a.qdy());
		}
	}

	// Token: 0x04000988 RID: 2440
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public static SteamAchievementMng Instance;

	// Token: 0x04000989 RID: 2441
	private float kqo = 1740f;

	// Token: 0x0400098A RID: 2442
	private const float kqp = 1800f;
}
