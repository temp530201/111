using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using TMPro;
using UnityEngine;

// Token: 0x02000206 RID: 518
[NotObfuscatedCause("Class: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[NotObfuscatedCause("Namespace: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
public class PnAltarLvupInfo : MonoBehaviour
{
	// Token: 0x06002AA4 RID: 10916 RVA: 0x0014DA38 File Offset: 0x0014BC38
	public void lnc()
	{
		base.transform.position = ZZTool.dxm(base.transform, this.altar.GetComponent<AltarController>().ui_anchor.transform, MainController.kfg.ObjectsCamera.transform, MainController.kfg.RenderTexture.transform);
		Vector3 vector = ZZTool.dxm(base.transform, this.altar.GetComponent<AltarController>().ui_anchor.transform, MainController.kfg.ObjectsCamera.transform, MainController.kfg.RenderTexture.transform);
		if (this.altar.altarUnit.level + 1 >= iz.fnr().Count)
		{
			base.transform.position = new Vector3(vector.x, vector.y + -8690f, vector.z);
			return;
		}
		base.transform.position = vector + new Vector3(4655f, -4471f, -1966f);
	}

	// Token: 0x06002AA5 RID: 10917 RVA: 0x0014DB39 File Offset: 0x0014BD39
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	public void Update()
	{
		if (this.altar == null)
		{
			this.altar = TownMng.kli.altar.GetComponent<AltarController>();
		}
		this.ekw();
	}

	// Token: 0x06002AA6 RID: 10918 RVA: 0x00117E98 File Offset: 0x00116098
	[NotObfuscatedCause("Because the method might be a gui method.")]
	[NotObfuscatedCause("Because the method might be a method called through reflection.")]
	public void ClosePanel()
	{
		base.gameObject.SetActive(false);
	}

	// Token: 0x06002AA7 RID: 10919 RVA: 0x0014DB64 File Offset: 0x0014BD64
	public void itp()
	{
		base.transform.position = ZZTool.dxm(base.transform, this.altar.GetComponent<AltarController>().ui_anchor.transform, MainController.kfg.ObjectsCamera.transform, MainController.kfg.RenderTexture.transform);
		Vector3 vector = ZZTool.dxm(base.transform, this.altar.GetComponent<AltarController>().ui_anchor.transform, MainController.kfg.ObjectsCamera.transform, MainController.kfg.RenderTexture.transform);
		if (this.altar.altarUnit.level + 1 >= iz.fnr().Count)
		{
			base.transform.position = new Vector3(vector.x, vector.y + -7087f, vector.z);
			return;
		}
		base.transform.position = vector + new Vector3(-7434f, 5173f, -8787f);
	}

	// Token: 0x06002AA8 RID: 10920 RVA: 0x00117E98 File Offset: 0x00116098
	public void epo()
	{
		base.gameObject.SetActive(false);
	}

	// Token: 0x06002AA9 RID: 10921 RVA: 0x0014DC68 File Offset: 0x0014BE68
	public void ekw()
	{
		base.transform.position = ZZTool.dxm(base.transform, this.altar.GetComponent<AltarController>().ui_anchor.transform, MainController.kfg.ObjectsCamera.transform, MainController.kfg.RenderTexture.transform);
		Vector3 vector = ZZTool.dxm(base.transform, this.altar.GetComponent<AltarController>().ui_anchor.transform, MainController.kfg.ObjectsCamera.transform, MainController.kfg.RenderTexture.transform);
		if (this.altar.altarUnit.level + 1 >= iz.fnr().Count)
		{
			base.transform.position = new Vector3(vector.x, vector.y + 40f, vector.z);
			return;
		}
		base.transform.position = vector + new Vector3(0f, 2f, 0f);
	}

	// Token: 0x06002AAA RID: 10922 RVA: 0x0014DD69 File Offset: 0x0014BF69
	private void fvu(GameObject a, bool b)
	{
		if (a != null && a.transform.parent != null)
		{
			a.transform.parent.gameObject.SetActive(b);
		}
	}

	// Token: 0x06002AAC RID: 10924 RVA: 0x0014DDAC File Offset: 0x0014BFAC
	public void ord()
	{
		if (this.altar == null)
		{
			this.altar = TownMng.kli.altar.GetComponent<AltarController>();
		}
		this.ekw();
		this.t_current_level.GetComponent<TextMeshProUGUI>().text = this.altar.altarUnit.level.ToString();
		this.t_next_level.GetComponent<TextMeshProUGUI>().text = ((this.altar.altarUnit.level + 1 >= iz.fnr().Count) ? MainController.kfg.i18N_Controller.dhi(a.uqf(), null) : (this.altar.altarUnit.level + 1).ToString());
		this.t_next_level.GetComponent<TextMeshProUGUI>().color = ((this.altar.altarUnit.level + 1 >= iz.fnr().Count) ? Color.white : gm.kud);
		string text = this.altar.altarUnit.nox.ToString();
		string text2 = a.uqg();
		this.t_current_housecount.GetComponent<TextMeshProUGUI>().text = text;
		if (this.altar.altarUnit.level + 1 >= iz.fnr().Count)
		{
			text2 = MainController.kfg.i18N_Controller.dhi(a.uqh(), null);
			this.t_next_housecount.GetComponent<TextMeshProUGUI>().text = text2;
			this.t_next_housecount.GetComponent<TextMeshProUGUI>().color = Color.white;
		}
		else
		{
			text2 = iz.fnq((this.altar.altarUnit.level + 1).ToString()).lou;
			this.t_next_housecount.GetComponent<TextMeshProUGUI>().text = text2;
			if (text2 == text)
			{
				this.t_next_housecount.GetComponent<TextMeshProUGUI>().color = Color.white;
			}
			else
			{
				this.t_next_housecount.GetComponent<TextMeshProUGUI>().color = gm.kud;
			}
		}
		this.ekv(this.t_current_housecount, text != text2);
		string text3 = (this.altar.altarUnit.noy ? a.uqj() : a.uqi());
		string text4 = a.uqk();
		this.t_current_rite.GetComponent<TextMeshProUGUI>().text = text3;
		if (this.altar.altarUnit.level + 1 >= iz.fnr().Count)
		{
			text4 = MainController.kfg.i18N_Controller.dhi(a.uql(), null);
			this.t_next_rite.GetComponent<TextMeshProUGUI>().text = text4;
			this.t_next_rite.GetComponent<TextMeshProUGUI>().color = Color.white;
		}
		else
		{
			text4 = ((iz.fnq((this.altar.altarUnit.level + 1).ToString()).lov == a.uqm()) ? a.uqo() : a.uqn());
			this.t_next_rite.GetComponent<TextMeshProUGUI>().text = text4;
			if (text4 == text3)
			{
				this.t_next_rite.GetComponent<TextMeshProUGUI>().color = Color.white;
			}
			else
			{
				this.t_next_rite.GetComponent<TextMeshProUGUI>().color = gm.kud;
			}
		}
		this.ekv(this.t_current_rite, text3 != text4);
		string text5 = (this.altar.altarUnit.noy ? this.altar.altarUnit.npa.ToString() : a.uqp());
		string text6 = a.uqq();
		bool flag = false;
		this.t_current_riteCD.GetComponent<TextMeshProUGUI>().text = text5;
		if (this.altar.altarUnit.level + 1 >= iz.fnr().Count)
		{
			text6 = MainController.kfg.i18N_Controller.dhi(a.uqr(), null);
			this.t_next_riteCD.GetComponent<TextMeshProUGUI>().text = text6;
			this.t_next_riteCD.GetComponent<TextMeshProUGUI>().color = Color.white;
		}
		else
		{
			flag = iz.fnq((this.altar.altarUnit.level + 1).ToString()).lov == a.uqs();
			if (flag)
			{
				text6 = iz.fnq((this.altar.altarUnit.level + 1).ToString()).lpa;
			}
			else
			{
				text6 = a.uqt();
			}
			this.t_next_riteCD.GetComponent<TextMeshProUGUI>().text = text6;
			if (text6 == text5)
			{
				this.t_next_riteCD.GetComponent<TextMeshProUGUI>().color = Color.white;
			}
			else
			{
				this.t_next_riteCD.GetComponent<TextMeshProUGUI>().color = gm.kud;
			}
		}
		bool flag2 = text5 != text6 || (!this.altar.altarUnit.noy && flag);
		this.ekv(this.t_current_riteCD, flag2);
		if (this.t_current_ritecount != null && this.t_next_ritecount != null)
		{
			string text7 = (this.altar.altarUnit.noy ? this.altar.altarUnit.npe.ToString() : a.uqu());
			string text8 = a.uqv();
			this.t_current_ritecount.GetComponent<TextMeshProUGUI>().text = text7;
			if (this.altar.altarUnit.level + 1 >= iz.fnr().Count)
			{
				text8 = MainController.kfg.i18N_Controller.dhi(a.uqw(), null);
				this.t_next_ritecount.GetComponent<TextMeshProUGUI>().text = text8;
				this.t_next_ritecount.GetComponent<TextMeshProUGUI>().color = Color.white;
			}
			else
			{
				if (iz.fnq((this.altar.altarUnit.level + 1).ToString()).lov == a.uqx())
				{
					text8 = iz.fnq((this.altar.altarUnit.level + 1).ToString()).lpb;
				}
				else
				{
					text8 = a.uqy();
				}
				this.t_next_ritecount.GetComponent<TextMeshProUGUI>().text = text8;
				if (text8 == text7)
				{
					this.t_next_ritecount.GetComponent<TextMeshProUGUI>().color = Color.white;
				}
				else
				{
					this.t_next_ritecount.GetComponent<TextMeshProUGUI>().color = gm.kud;
				}
			}
			bool flag3;
			if (this.altar.altarUnit.level + 1 >= iz.fnr().Count)
			{
				flag3 = false;
			}
			else
			{
				bool flag4 = iz.fnq((this.altar.altarUnit.level + 1).ToString()).lov == a.uqz();
				flag3 = text7 != text8 || (!this.altar.altarUnit.noy && flag4);
			}
			this.ekv(this.t_current_ritecount, flag3);
		}
		if (this.t_current_auto_gen_level != null && this.t_next_auto_gen_level != null)
		{
			string text9 = this.altar.altarUnit.npd.ToString();
			string text10 = a.ura();
			this.t_current_auto_gen_level.GetComponent<TextMeshProUGUI>().text = ZZTool.dxo(text9);
			if (this.altar.altarUnit.level + 1 >= iz.fnr().Count)
			{
				text10 = MainController.kfg.i18N_Controller.dhi(a.urb(), null);
				this.t_next_auto_gen_level.GetComponent<TextMeshProUGUI>().text = text10;
				this.t_next_auto_gen_level.GetComponent<TextMeshProUGUI>().color = Color.white;
			}
			else
			{
				text10 = iz.fnq((this.altar.altarUnit.level + 1).ToString()).lpe;
				this.t_next_auto_gen_level.GetComponent<TextMeshProUGUI>().text = ZZTool.dxo(text10);
				if (text10 == text9)
				{
					this.t_next_auto_gen_level.GetComponent<TextMeshProUGUI>().color = Color.white;
				}
				else
				{
					this.t_next_auto_gen_level.GetComponent<TextMeshProUGUI>().color = gm.kud;
				}
			}
			this.ekv(this.t_current_auto_gen_level, text9 != text10);
		}
		if (this.t_current_scene_wall_multi != null && this.t_next_scene_wall_multi != null)
		{
			string text11 = this.altar.altarUnit.npc.ToString(a.urc());
			string text12 = a.urd();
			this.t_current_scene_wall_multi.GetComponent<TextMeshProUGUI>().text = text11;
			if (this.altar.altarUnit.level + 1 >= iz.fnr().Count)
			{
				text12 = MainController.kfg.i18N_Controller.dhi(a.ure(), null);
				this.t_next_scene_wall_multi.GetComponent<TextMeshProUGUI>().text = text12;
				this.t_next_scene_wall_multi.GetComponent<TextMeshProUGUI>().color = Color.white;
			}
			else
			{
				text12 = float.Parse(iz.fnq((this.altar.altarUnit.level + 1).ToString()).lpd).ToString(a.urf());
				this.t_next_scene_wall_multi.GetComponent<TextMeshProUGUI>().text = text12;
				if (text12 == text11)
				{
					this.t_next_scene_wall_multi.GetComponent<TextMeshProUGUI>().color = Color.white;
				}
				else
				{
					this.t_next_scene_wall_multi.GetComponent<TextMeshProUGUI>().color = gm.kud;
				}
			}
			this.ekv(this.t_current_scene_wall_multi, text11 != text12);
		}
		if (this.t_current_event_new_count != null && this.t_next_event_new_count != null)
		{
			string text13 = this.altar.altarUnit.baa().ToString();
			string text14 = a.urg();
			this.t_current_event_new_count.GetComponent<TextMeshProUGUI>().text = text13;
			if (this.altar.altarUnit.level + 1 >= iz.fnr().Count)
			{
				text14 = MainController.kfg.i18N_Controller.dhi(a.urh(), null);
				this.t_next_event_new_count.GetComponent<TextMeshProUGUI>().text = text14;
				this.t_next_event_new_count.GetComponent<TextMeshProUGUI>().color = Color.white;
			}
			else
			{
				text14 = AltarUnit.bab(iz.fnq((this.altar.altarUnit.level + 1).ToString()).lpg).ToString();
				this.t_next_event_new_count.GetComponent<TextMeshProUGUI>().text = text14;
				if (text14 == text13)
				{
					this.t_next_event_new_count.GetComponent<TextMeshProUGUI>().color = Color.white;
				}
				else
				{
					this.t_next_event_new_count.GetComponent<TextMeshProUGUI>().color = gm.kud;
				}
			}
			this.ekv(this.t_current_event_new_count, text13 != text14);
		}
		if (this.t_current_summon_level != null && this.t_next_summon_level != null)
		{
			string text15 = iz.fnq(this.altar.altarUnit.level.ToString()).lpf;
			string text16 = a.uri();
			this.t_current_summon_level.GetComponent<TextMeshProUGUI>().text = ZZTool.dxo(text15);
			if (this.altar.altarUnit.level + 1 >= iz.fnr().Count)
			{
				text16 = MainController.kfg.i18N_Controller.dhi(a.urj(), null);
				this.t_next_summon_level.GetComponent<TextMeshProUGUI>().text = text16;
				this.t_next_summon_level.GetComponent<TextMeshProUGUI>().color = Color.white;
			}
			else
			{
				text16 = iz.fnq((this.altar.altarUnit.level + 1).ToString()).lpf;
				this.t_next_summon_level.GetComponent<TextMeshProUGUI>().text = ZZTool.dxo(text16);
				if (text16 == text15)
				{
					this.t_next_summon_level.GetComponent<TextMeshProUGUI>().color = Color.white;
				}
				else
				{
					this.t_next_summon_level.GetComponent<TextMeshProUGUI>().color = gm.kud;
				}
			}
			this.ekv(this.t_current_summon_level, text15 != text16);
		}
		if (this.altar.altarUnit.level + 1 >= iz.fnr().Count)
		{
			this.t_cost.GetComponent<TextMeshProUGUI>().text = a.urk();
		}
		else
		{
			this.t_cost.GetComponent<TextMeshProUGUI>().text = ZZTool.dxs(this.altar.altarUnit.npb.ToString(), a.url());
			this.t_cost.GetComponent<TextMeshProUGUI>().color = (((long)this.altar.altarUnit.npb > TownMng.kli.nvo) ? gm.kuc : Color.white);
		}
		if (this.t_current_honor_exchange != null && this.t_next_honor_exchange != null)
		{
			string text17 = (this.altar.altarUnit.noz ? a.urn() : a.urm());
			string text18 = a.uro();
			this.t_current_honor_exchange.GetComponent<TextMeshProUGUI>().text = text17;
			if (this.altar.altarUnit.level + 1 >= iz.fnr().Count)
			{
				text18 = MainController.kfg.i18N_Controller.dhi(a.urp(), null);
				this.t_next_honor_exchange.GetComponent<TextMeshProUGUI>().text = text18;
				this.t_next_honor_exchange.GetComponent<TextMeshProUGUI>().color = Color.white;
			}
			else
			{
				text18 = ((iz.fnq((this.altar.altarUnit.level + 1).ToString()).loz == a.urq()) ? a.urs() : a.urr());
				this.t_next_honor_exchange.GetComponent<TextMeshProUGUI>().text = text18;
				if (text18 == text17)
				{
					this.t_next_honor_exchange.GetComponent<TextMeshProUGUI>().color = Color.white;
				}
				else
				{
					this.t_next_honor_exchange.GetComponent<TextMeshProUGUI>().color = gm.kud;
				}
			}
			this.ekv(this.t_current_honor_exchange, text17 != text18);
		}
		if (this.t_current_heromng != null && this.t_next_heromng != null)
		{
			string text19 = ((int.Parse(iz.fnq(this.altar.altarUnit.level.ToString()).lox) > 0) ? a.uru() : a.urt());
			string text20 = a.urv();
			this.t_current_heromng.GetComponent<TextMeshProUGUI>().text = text19;
			if (this.altar.altarUnit.level + 1 >= iz.fnr().Count)
			{
				text20 = MainController.kfg.i18N_Controller.dhi(a.urw(), null);
				this.t_next_heromng.GetComponent<TextMeshProUGUI>().text = text20;
				this.t_next_heromng.GetComponent<TextMeshProUGUI>().color = Color.white;
			}
			else
			{
				text20 = ((int.Parse(iz.fnq((this.altar.altarUnit.level + 1).ToString()).lox) > 0) ? a.ury() : a.urx());
				this.t_next_heromng.GetComponent<TextMeshProUGUI>().text = text20;
				if (text20 == text19)
				{
					this.t_next_heromng.GetComponent<TextMeshProUGUI>().color = Color.white;
				}
				else
				{
					this.t_next_heromng.GetComponent<TextMeshProUGUI>().color = gm.kud;
				}
			}
			this.ekv(this.t_current_heromng, text19 != text20);
		}
		if (this.t_current_favorite != null && this.t_next_favorite != null)
		{
			string text21 = ((iz.fnq(this.altar.altarUnit.level.ToString()).loy == a.urz()) ? a.usb() : a.usa());
			string text22 = a.usc();
			this.t_current_favorite.GetComponent<TextMeshProUGUI>().text = text21;
			if (this.altar.altarUnit.level + 1 >= iz.fnr().Count)
			{
				text22 = MainController.kfg.i18N_Controller.dhi(a.usd(), null);
				this.t_next_favorite.GetComponent<TextMeshProUGUI>().text = text22;
				this.t_next_favorite.GetComponent<TextMeshProUGUI>().color = Color.white;
			}
			else
			{
				text22 = ((iz.fnq((this.altar.altarUnit.level + 1).ToString()).loy == a.use()) ? a.usg() : a.usf());
				this.t_next_favorite.GetComponent<TextMeshProUGUI>().text = text22;
				if (text22 == text21)
				{
					this.t_next_favorite.GetComponent<TextMeshProUGUI>().color = Color.white;
				}
				else
				{
					this.t_next_favorite.GetComponent<TextMeshProUGUI>().color = gm.kud;
				}
			}
			this.ekv(this.t_current_favorite, text21 != text22);
		}
		if (this.t_current_autoboss != null && this.t_next_autoboss != null)
		{
			string text23 = ((int.Parse(iz.fnq(this.altar.altarUnit.level.ToString()).low) > 0) ? iz.fnq(this.altar.altarUnit.level.ToString()).low : a.ush());
			string text24 = a.usi();
			this.t_current_autoboss.GetComponent<TextMeshProUGUI>().text = text23;
			if (this.altar.altarUnit.level + 1 >= iz.fnr().Count)
			{
				text24 = MainController.kfg.i18N_Controller.dhi(a.usj(), null);
				this.t_next_autoboss.GetComponent<TextMeshProUGUI>().text = text24;
				this.t_next_autoboss.GetComponent<TextMeshProUGUI>().color = Color.white;
			}
			else
			{
				int num = int.Parse(iz.fnq((this.altar.altarUnit.level + 1).ToString()).low);
				int num2 = int.Parse(iz.fnq(this.altar.altarUnit.level.ToString()).low);
				text24 = ((num > num2) ? iz.fnq((this.altar.altarUnit.level + 1).ToString()).low : iz.fnq(this.altar.altarUnit.level.ToString()).low);
				this.t_next_autoboss.GetComponent<TextMeshProUGUI>().text = text24;
				if (text24 == text23)
				{
					this.t_next_autoboss.GetComponent<TextMeshProUGUI>().color = Color.white;
				}
				else
				{
					this.t_next_autoboss.GetComponent<TextMeshProUGUI>().color = gm.kud;
				}
			}
			this.ekv(this.t_current_autoboss, text23 != text24);
		}
	}

	// Token: 0x06002AAD RID: 10925 RVA: 0x0014DD69 File Offset: 0x0014BF69
	private void ekv(GameObject a, bool b)
	{
		if (a != null && a.transform.parent != null)
		{
			a.transform.parent.gameObject.SetActive(b);
		}
	}

	// Token: 0x06002AAE RID: 10926 RVA: 0x0014F060 File Offset: 0x0014D260
	public void lmw()
	{
		if (this.altar == null)
		{
			this.altar = TownMng.kli.altar.GetComponent<AltarController>();
		}
		bool flag = !base.gameObject.activeSelf || this.lcs != this.altar.altarUnit.level;
		base.gameObject.SetActive(true);
		if (flag)
		{
			this.eku();
			this.lcs = this.altar.altarUnit.level;
			return;
		}
		this.ekw();
	}

	// Token: 0x06002AAF RID: 10927 RVA: 0x0014F0EC File Offset: 0x0014D2EC
	public void eku()
	{
		if (this.altar == null)
		{
			this.altar = TownMng.kli.altar.GetComponent<AltarController>();
		}
		this.ekw();
		this.t_current_level.GetComponent<TextMeshProUGUI>().text = this.altar.altarUnit.level.ToString();
		this.t_next_level.GetComponent<TextMeshProUGUI>().text = ((this.altar.altarUnit.level + 1 >= iz.fnr().Count) ? MainController.kfg.i18N_Controller.dhi(a.usk(), null) : (this.altar.altarUnit.level + 1).ToString());
		this.t_next_level.GetComponent<TextMeshProUGUI>().color = ((this.altar.altarUnit.level + 1 >= iz.fnr().Count) ? Color.white : gm.kud);
		string text = this.altar.altarUnit.nox.ToString();
		string text2 = a.s();
		this.t_current_housecount.GetComponent<TextMeshProUGUI>().text = text;
		if (this.altar.altarUnit.level + 1 >= iz.fnr().Count)
		{
			text2 = MainController.kfg.i18N_Controller.dhi(a.usk(), null);
			this.t_next_housecount.GetComponent<TextMeshProUGUI>().text = text2;
			this.t_next_housecount.GetComponent<TextMeshProUGUI>().color = Color.white;
		}
		else
		{
			text2 = iz.fnq((this.altar.altarUnit.level + 1).ToString()).lou;
			this.t_next_housecount.GetComponent<TextMeshProUGUI>().text = text2;
			if (text2 == text)
			{
				this.t_next_housecount.GetComponent<TextMeshProUGUI>().color = Color.white;
			}
			else
			{
				this.t_next_housecount.GetComponent<TextMeshProUGUI>().color = gm.kud;
			}
		}
		this.ekv(this.t_current_housecount, text != text2);
		string text3 = (this.altar.altarUnit.noy ? a.usm() : a.usl());
		string text4 = a.s();
		this.t_current_rite.GetComponent<TextMeshProUGUI>().text = text3;
		if (this.altar.altarUnit.level + 1 >= iz.fnr().Count)
		{
			text4 = MainController.kfg.i18N_Controller.dhi(a.usk(), null);
			this.t_next_rite.GetComponent<TextMeshProUGUI>().text = text4;
			this.t_next_rite.GetComponent<TextMeshProUGUI>().color = Color.white;
		}
		else
		{
			text4 = ((iz.fnq((this.altar.altarUnit.level + 1).ToString()).lov == a.bca()) ? a.usm() : a.usl());
			this.t_next_rite.GetComponent<TextMeshProUGUI>().text = text4;
			if (text4 == text3)
			{
				this.t_next_rite.GetComponent<TextMeshProUGUI>().color = Color.white;
			}
			else
			{
				this.t_next_rite.GetComponent<TextMeshProUGUI>().color = gm.kud;
			}
		}
		this.ekv(this.t_current_rite, text3 != text4);
		string text5 = (this.altar.altarUnit.noy ? this.altar.altarUnit.npa.ToString() : a.usl());
		string text6 = a.s();
		bool flag = false;
		this.t_current_riteCD.GetComponent<TextMeshProUGUI>().text = text5;
		if (this.altar.altarUnit.level + 1 >= iz.fnr().Count)
		{
			text6 = MainController.kfg.i18N_Controller.dhi(a.usk(), null);
			this.t_next_riteCD.GetComponent<TextMeshProUGUI>().text = text6;
			this.t_next_riteCD.GetComponent<TextMeshProUGUI>().color = Color.white;
		}
		else
		{
			flag = iz.fnq((this.altar.altarUnit.level + 1).ToString()).lov == a.bca();
			if (flag)
			{
				text6 = iz.fnq((this.altar.altarUnit.level + 1).ToString()).lpa;
			}
			else
			{
				text6 = a.hvt();
			}
			this.t_next_riteCD.GetComponent<TextMeshProUGUI>().text = text6;
			if (text6 == text5)
			{
				this.t_next_riteCD.GetComponent<TextMeshProUGUI>().color = Color.white;
			}
			else
			{
				this.t_next_riteCD.GetComponent<TextMeshProUGUI>().color = gm.kud;
			}
		}
		bool flag2 = text5 != text6 || (!this.altar.altarUnit.noy && flag);
		this.ekv(this.t_current_riteCD, flag2);
		if (this.t_current_ritecount != null && this.t_next_ritecount != null)
		{
			string text7 = (this.altar.altarUnit.noy ? this.altar.altarUnit.npe.ToString() : a.usl());
			string text8 = a.s();
			this.t_current_ritecount.GetComponent<TextMeshProUGUI>().text = text7;
			if (this.altar.altarUnit.level + 1 >= iz.fnr().Count)
			{
				text8 = MainController.kfg.i18N_Controller.dhi(a.usk(), null);
				this.t_next_ritecount.GetComponent<TextMeshProUGUI>().text = text8;
				this.t_next_ritecount.GetComponent<TextMeshProUGUI>().color = Color.white;
			}
			else
			{
				if (iz.fnq((this.altar.altarUnit.level + 1).ToString()).lov == a.bca())
				{
					text8 = iz.fnq((this.altar.altarUnit.level + 1).ToString()).lpb;
				}
				else
				{
					text8 = a.hvt();
				}
				this.t_next_ritecount.GetComponent<TextMeshProUGUI>().text = text8;
				if (text8 == text7)
				{
					this.t_next_ritecount.GetComponent<TextMeshProUGUI>().color = Color.white;
				}
				else
				{
					this.t_next_ritecount.GetComponent<TextMeshProUGUI>().color = gm.kud;
				}
			}
			bool flag3;
			if (this.altar.altarUnit.level + 1 >= iz.fnr().Count)
			{
				flag3 = false;
			}
			else
			{
				bool flag4 = iz.fnq((this.altar.altarUnit.level + 1).ToString()).lov == a.bca();
				flag3 = text7 != text8 || (!this.altar.altarUnit.noy && flag4);
			}
			this.ekv(this.t_current_ritecount, flag3);
		}
		if (this.t_current_auto_gen_level != null && this.t_next_auto_gen_level != null)
		{
			string text9 = this.altar.altarUnit.npd.ToString();
			string text10 = a.s();
			this.t_current_auto_gen_level.GetComponent<TextMeshProUGUI>().text = ZZTool.dxo(text9);
			if (this.altar.altarUnit.level + 1 >= iz.fnr().Count)
			{
				text10 = MainController.kfg.i18N_Controller.dhi(a.usk(), null);
				this.t_next_auto_gen_level.GetComponent<TextMeshProUGUI>().text = text10;
				this.t_next_auto_gen_level.GetComponent<TextMeshProUGUI>().color = Color.white;
			}
			else
			{
				text10 = iz.fnq((this.altar.altarUnit.level + 1).ToString()).lpe;
				this.t_next_auto_gen_level.GetComponent<TextMeshProUGUI>().text = ZZTool.dxo(text10);
				if (text10 == text9)
				{
					this.t_next_auto_gen_level.GetComponent<TextMeshProUGUI>().color = Color.white;
				}
				else
				{
					this.t_next_auto_gen_level.GetComponent<TextMeshProUGUI>().color = gm.kud;
				}
			}
			this.ekv(this.t_current_auto_gen_level, text9 != text10);
		}
		if (this.t_current_scene_wall_multi != null && this.t_next_scene_wall_multi != null)
		{
			string text11 = this.altar.altarUnit.npc.ToString(a.tv());
			string text12 = a.s();
			this.t_current_scene_wall_multi.GetComponent<TextMeshProUGUI>().text = text11;
			if (this.altar.altarUnit.level + 1 >= iz.fnr().Count)
			{
				text12 = MainController.kfg.i18N_Controller.dhi(a.usk(), null);
				this.t_next_scene_wall_multi.GetComponent<TextMeshProUGUI>().text = text12;
				this.t_next_scene_wall_multi.GetComponent<TextMeshProUGUI>().color = Color.white;
			}
			else
			{
				text12 = float.Parse(iz.fnq((this.altar.altarUnit.level + 1).ToString()).lpd).ToString(a.tv());
				this.t_next_scene_wall_multi.GetComponent<TextMeshProUGUI>().text = text12;
				if (text12 == text11)
				{
					this.t_next_scene_wall_multi.GetComponent<TextMeshProUGUI>().color = Color.white;
				}
				else
				{
					this.t_next_scene_wall_multi.GetComponent<TextMeshProUGUI>().color = gm.kud;
				}
			}
			this.ekv(this.t_current_scene_wall_multi, text11 != text12);
		}
		if (this.t_current_event_new_count != null && this.t_next_event_new_count != null)
		{
			string text13 = this.altar.altarUnit.baa().ToString();
			string text14 = a.s();
			this.t_current_event_new_count.GetComponent<TextMeshProUGUI>().text = text13;
			if (this.altar.altarUnit.level + 1 >= iz.fnr().Count)
			{
				text14 = MainController.kfg.i18N_Controller.dhi(a.usk(), null);
				this.t_next_event_new_count.GetComponent<TextMeshProUGUI>().text = text14;
				this.t_next_event_new_count.GetComponent<TextMeshProUGUI>().color = Color.white;
			}
			else
			{
				text14 = AltarUnit.bab(iz.fnq((this.altar.altarUnit.level + 1).ToString()).lpg).ToString();
				this.t_next_event_new_count.GetComponent<TextMeshProUGUI>().text = text14;
				if (text14 == text13)
				{
					this.t_next_event_new_count.GetComponent<TextMeshProUGUI>().color = Color.white;
				}
				else
				{
					this.t_next_event_new_count.GetComponent<TextMeshProUGUI>().color = gm.kud;
				}
			}
			this.ekv(this.t_current_event_new_count, text13 != text14);
		}
		if (this.t_current_summon_level != null && this.t_next_summon_level != null)
		{
			string text15 = iz.fnq(this.altar.altarUnit.level.ToString()).lpf;
			string text16 = a.s();
			this.t_current_summon_level.GetComponent<TextMeshProUGUI>().text = ZZTool.dxo(text15);
			if (this.altar.altarUnit.level + 1 >= iz.fnr().Count)
			{
				text16 = MainController.kfg.i18N_Controller.dhi(a.usk(), null);
				this.t_next_summon_level.GetComponent<TextMeshProUGUI>().text = text16;
				this.t_next_summon_level.GetComponent<TextMeshProUGUI>().color = Color.white;
			}
			else
			{
				text16 = iz.fnq((this.altar.altarUnit.level + 1).ToString()).lpf;
				this.t_next_summon_level.GetComponent<TextMeshProUGUI>().text = ZZTool.dxo(text16);
				if (text16 == text15)
				{
					this.t_next_summon_level.GetComponent<TextMeshProUGUI>().color = Color.white;
				}
				else
				{
					this.t_next_summon_level.GetComponent<TextMeshProUGUI>().color = gm.kud;
				}
			}
			this.ekv(this.t_current_summon_level, text15 != text16);
		}
		if (this.altar.altarUnit.level + 1 >= iz.fnr().Count)
		{
			this.t_cost.GetComponent<TextMeshProUGUI>().text = a.usk();
		}
		else
		{
			this.t_cost.GetComponent<TextMeshProUGUI>().text = ZZTool.dxs(this.altar.altarUnit.npb.ToString(), a.sld());
			this.t_cost.GetComponent<TextMeshProUGUI>().color = (((long)this.altar.altarUnit.npb > TownMng.kli.nvo) ? gm.kuc : Color.white);
		}
		if (this.t_current_honor_exchange != null && this.t_next_honor_exchange != null)
		{
			string text17 = (this.altar.altarUnit.noz ? a.usm() : a.usl());
			string text18 = a.s();
			this.t_current_honor_exchange.GetComponent<TextMeshProUGUI>().text = text17;
			if (this.altar.altarUnit.level + 1 >= iz.fnr().Count)
			{
				text18 = MainController.kfg.i18N_Controller.dhi(a.usk(), null);
				this.t_next_honor_exchange.GetComponent<TextMeshProUGUI>().text = text18;
				this.t_next_honor_exchange.GetComponent<TextMeshProUGUI>().color = Color.white;
			}
			else
			{
				text18 = ((iz.fnq((this.altar.altarUnit.level + 1).ToString()).loz == a.bca()) ? a.usm() : a.usl());
				this.t_next_honor_exchange.GetComponent<TextMeshProUGUI>().text = text18;
				if (text18 == text17)
				{
					this.t_next_honor_exchange.GetComponent<TextMeshProUGUI>().color = Color.white;
				}
				else
				{
					this.t_next_honor_exchange.GetComponent<TextMeshProUGUI>().color = gm.kud;
				}
			}
			this.ekv(this.t_current_honor_exchange, text17 != text18);
		}
		if (this.t_current_heromng != null && this.t_next_heromng != null)
		{
			string text19 = ((int.Parse(iz.fnq(this.altar.altarUnit.level.ToString()).lox) > 0) ? a.usm() : a.usl());
			string text20 = a.s();
			this.t_current_heromng.GetComponent<TextMeshProUGUI>().text = text19;
			if (this.altar.altarUnit.level + 1 >= iz.fnr().Count)
			{
				text20 = MainController.kfg.i18N_Controller.dhi(a.usk(), null);
				this.t_next_heromng.GetComponent<TextMeshProUGUI>().text = text20;
				this.t_next_heromng.GetComponent<TextMeshProUGUI>().color = Color.white;
			}
			else
			{
				text20 = ((int.Parse(iz.fnq((this.altar.altarUnit.level + 1).ToString()).lox) > 0) ? a.usm() : a.usl());
				this.t_next_heromng.GetComponent<TextMeshProUGUI>().text = text20;
				if (text20 == text19)
				{
					this.t_next_heromng.GetComponent<TextMeshProUGUI>().color = Color.white;
				}
				else
				{
					this.t_next_heromng.GetComponent<TextMeshProUGUI>().color = gm.kud;
				}
			}
			this.ekv(this.t_current_heromng, text19 != text20);
		}
		if (this.t_current_favorite != null && this.t_next_favorite != null)
		{
			string text21 = ((iz.fnq(this.altar.altarUnit.level.ToString()).loy == a.bca()) ? a.usm() : a.usl());
			string text22 = a.s();
			this.t_current_favorite.GetComponent<TextMeshProUGUI>().text = text21;
			if (this.altar.altarUnit.level + 1 >= iz.fnr().Count)
			{
				text22 = MainController.kfg.i18N_Controller.dhi(a.usk(), null);
				this.t_next_favorite.GetComponent<TextMeshProUGUI>().text = text22;
				this.t_next_favorite.GetComponent<TextMeshProUGUI>().color = Color.white;
			}
			else
			{
				text22 = ((iz.fnq((this.altar.altarUnit.level + 1).ToString()).loy == a.bca()) ? a.usm() : a.usl());
				this.t_next_favorite.GetComponent<TextMeshProUGUI>().text = text22;
				if (text22 == text21)
				{
					this.t_next_favorite.GetComponent<TextMeshProUGUI>().color = Color.white;
				}
				else
				{
					this.t_next_favorite.GetComponent<TextMeshProUGUI>().color = gm.kud;
				}
			}
			this.ekv(this.t_current_favorite, text21 != text22);
		}
		if (this.t_current_autoboss != null && this.t_next_autoboss != null)
		{
			string text23 = ((int.Parse(iz.fnq(this.altar.altarUnit.level.ToString()).low) > 0) ? iz.fnq(this.altar.altarUnit.level.ToString()).low : a.usl());
			string text24 = a.s();
			this.t_current_autoboss.GetComponent<TextMeshProUGUI>().text = text23;
			if (this.altar.altarUnit.level + 1 >= iz.fnr().Count)
			{
				text24 = MainController.kfg.i18N_Controller.dhi(a.usk(), null);
				this.t_next_autoboss.GetComponent<TextMeshProUGUI>().text = text24;
				this.t_next_autoboss.GetComponent<TextMeshProUGUI>().color = Color.white;
			}
			else
			{
				int num = int.Parse(iz.fnq((this.altar.altarUnit.level + 1).ToString()).low);
				int num2 = int.Parse(iz.fnq(this.altar.altarUnit.level.ToString()).low);
				text24 = ((num > num2) ? iz.fnq((this.altar.altarUnit.level + 1).ToString()).low : iz.fnq(this.altar.altarUnit.level.ToString()).low);
				this.t_next_autoboss.GetComponent<TextMeshProUGUI>().text = text24;
				if (text24 == text23)
				{
					this.t_next_autoboss.GetComponent<TextMeshProUGUI>().color = Color.white;
				}
				else
				{
					this.t_next_autoboss.GetComponent<TextMeshProUGUI>().color = gm.kud;
				}
			}
			this.ekv(this.t_current_autoboss, text23 != text24);
		}
	}

	// Token: 0x06002AB0 RID: 10928 RVA: 0x00117E98 File Offset: 0x00116098
	public void ddu()
	{
		base.gameObject.SetActive(false);
	}

	// Token: 0x06002AB1 RID: 10929 RVA: 0x001503A0 File Offset: 0x0014E5A0
	public void ewx()
	{
		if (this.altar == null)
		{
			this.altar = TownMng.kli.altar.GetComponent<AltarController>();
		}
		bool flag = !base.gameObject.activeSelf || this.lcs != this.altar.altarUnit.level;
		base.gameObject.SetActive(true);
		if (flag)
		{
			this.eku();
			this.lcs = this.altar.altarUnit.level;
			return;
		}
		this.ekw();
	}

	// Token: 0x06002AB2 RID: 10930 RVA: 0x00117E98 File Offset: 0x00116098
	public void keu()
	{
		base.gameObject.SetActive(false);
	}

	// Token: 0x06002AB3 RID: 10931 RVA: 0x00117E98 File Offset: 0x00116098
	public void cc()
	{
		base.gameObject.SetActive(false);
	}

	// Token: 0x06002AB4 RID: 10932 RVA: 0x00117E98 File Offset: 0x00116098
	public void eog()
	{
		base.gameObject.SetActive(false);
	}

	// Token: 0x06002AB5 RID: 10933 RVA: 0x0015042C File Offset: 0x0014E62C
	public void ftt()
	{
		if (this.altar == null)
		{
			this.altar = TownMng.kli.altar.GetComponent<AltarController>();
		}
		this.ekw();
		this.t_current_level.GetComponent<TextMeshProUGUI>().text = this.altar.altarUnit.level.ToString();
		this.t_next_level.GetComponent<TextMeshProUGUI>().text = ((this.altar.altarUnit.level + 1 >= iz.fnr().Count) ? MainController.kfg.i18N_Controller.dhi(a.usn(), null) : (this.altar.altarUnit.level + 1).ToString());
		this.t_next_level.GetComponent<TextMeshProUGUI>().color = ((this.altar.altarUnit.level + 1 >= iz.fnr().Count) ? Color.white : gm.kud);
		string text = this.altar.altarUnit.nox.ToString();
		string text2 = a.uso();
		this.t_current_housecount.GetComponent<TextMeshProUGUI>().text = text;
		if (this.altar.altarUnit.level + 1 >= iz.fnr().Count)
		{
			text2 = MainController.kfg.i18N_Controller.dhi(a.usp(), null);
			this.t_next_housecount.GetComponent<TextMeshProUGUI>().text = text2;
			this.t_next_housecount.GetComponent<TextMeshProUGUI>().color = Color.white;
		}
		else
		{
			text2 = iz.fnq((this.altar.altarUnit.level + 1).ToString()).lou;
			this.t_next_housecount.GetComponent<TextMeshProUGUI>().text = text2;
			if (text2 == text)
			{
				this.t_next_housecount.GetComponent<TextMeshProUGUI>().color = Color.white;
			}
			else
			{
				this.t_next_housecount.GetComponent<TextMeshProUGUI>().color = gm.kud;
			}
		}
		this.ekv(this.t_current_housecount, text != text2);
		string text3 = (this.altar.altarUnit.noy ? a.usr() : a.usq());
		string text4 = a.uss();
		this.t_current_rite.GetComponent<TextMeshProUGUI>().text = text3;
		if (this.altar.altarUnit.level + 1 >= iz.fnr().Count)
		{
			text4 = MainController.kfg.i18N_Controller.dhi(a.ust(), null);
			this.t_next_rite.GetComponent<TextMeshProUGUI>().text = text4;
			this.t_next_rite.GetComponent<TextMeshProUGUI>().color = Color.white;
		}
		else
		{
			text4 = ((iz.fnq((this.altar.altarUnit.level + 1).ToString()).lov == a.usu()) ? a.usw() : a.usv());
			this.t_next_rite.GetComponent<TextMeshProUGUI>().text = text4;
			if (text4 == text3)
			{
				this.t_next_rite.GetComponent<TextMeshProUGUI>().color = Color.white;
			}
			else
			{
				this.t_next_rite.GetComponent<TextMeshProUGUI>().color = gm.kud;
			}
		}
		this.ekv(this.t_current_rite, text3 != text4);
		string text5 = (this.altar.altarUnit.noy ? this.altar.altarUnit.npa.ToString() : a.usx());
		string text6 = a.usy();
		bool flag = false;
		this.t_current_riteCD.GetComponent<TextMeshProUGUI>().text = text5;
		if (this.altar.altarUnit.level + 1 >= iz.fnr().Count)
		{
			text6 = MainController.kfg.i18N_Controller.dhi(a.usz(), null);
			this.t_next_riteCD.GetComponent<TextMeshProUGUI>().text = text6;
			this.t_next_riteCD.GetComponent<TextMeshProUGUI>().color = Color.white;
		}
		else
		{
			flag = iz.fnq((this.altar.altarUnit.level + 1).ToString()).lov == a.uta();
			if (flag)
			{
				text6 = iz.fnq((this.altar.altarUnit.level + 1).ToString()).lpa;
			}
			else
			{
				text6 = a.utb();
			}
			this.t_next_riteCD.GetComponent<TextMeshProUGUI>().text = text6;
			if (text6 == text5)
			{
				this.t_next_riteCD.GetComponent<TextMeshProUGUI>().color = Color.white;
			}
			else
			{
				this.t_next_riteCD.GetComponent<TextMeshProUGUI>().color = gm.kud;
			}
		}
		bool flag2 = text5 != text6 || (!this.altar.altarUnit.noy && flag);
		this.ekv(this.t_current_riteCD, flag2);
		if (this.t_current_ritecount != null && this.t_next_ritecount != null)
		{
			string text7 = (this.altar.altarUnit.noy ? this.altar.altarUnit.npe.ToString() : a.utc());
			string text8 = a.utd();
			this.t_current_ritecount.GetComponent<TextMeshProUGUI>().text = text7;
			if (this.altar.altarUnit.level + 1 >= iz.fnr().Count)
			{
				text8 = MainController.kfg.i18N_Controller.dhi(a.ute(), null);
				this.t_next_ritecount.GetComponent<TextMeshProUGUI>().text = text8;
				this.t_next_ritecount.GetComponent<TextMeshProUGUI>().color = Color.white;
			}
			else
			{
				if (iz.fnq((this.altar.altarUnit.level + 1).ToString()).lov == a.utf())
				{
					text8 = iz.fnq((this.altar.altarUnit.level + 1).ToString()).lpb;
				}
				else
				{
					text8 = a.utg();
				}
				this.t_next_ritecount.GetComponent<TextMeshProUGUI>().text = text8;
				if (text8 == text7)
				{
					this.t_next_ritecount.GetComponent<TextMeshProUGUI>().color = Color.white;
				}
				else
				{
					this.t_next_ritecount.GetComponent<TextMeshProUGUI>().color = gm.kud;
				}
			}
			bool flag3;
			if (this.altar.altarUnit.level + 1 >= iz.fnr().Count)
			{
				flag3 = false;
			}
			else
			{
				bool flag4 = iz.fnq((this.altar.altarUnit.level + 1).ToString()).lov == a.uth();
				flag3 = text7 != text8 || (!this.altar.altarUnit.noy && flag4);
			}
			this.ekv(this.t_current_ritecount, flag3);
		}
		if (this.t_current_auto_gen_level != null && this.t_next_auto_gen_level != null)
		{
			string text9 = this.altar.altarUnit.npd.ToString();
			string text10 = a.uti();
			this.t_current_auto_gen_level.GetComponent<TextMeshProUGUI>().text = ZZTool.dxo(text9);
			if (this.altar.altarUnit.level + 1 >= iz.fnr().Count)
			{
				text10 = MainController.kfg.i18N_Controller.dhi(a.utj(), null);
				this.t_next_auto_gen_level.GetComponent<TextMeshProUGUI>().text = text10;
				this.t_next_auto_gen_level.GetComponent<TextMeshProUGUI>().color = Color.white;
			}
			else
			{
				text10 = iz.fnq((this.altar.altarUnit.level + 1).ToString()).lpe;
				this.t_next_auto_gen_level.GetComponent<TextMeshProUGUI>().text = ZZTool.dxo(text10);
				if (text10 == text9)
				{
					this.t_next_auto_gen_level.GetComponent<TextMeshProUGUI>().color = Color.white;
				}
				else
				{
					this.t_next_auto_gen_level.GetComponent<TextMeshProUGUI>().color = gm.kud;
				}
			}
			this.ekv(this.t_current_auto_gen_level, text9 != text10);
		}
		if (this.t_current_scene_wall_multi != null && this.t_next_scene_wall_multi != null)
		{
			string text11 = this.altar.altarUnit.npc.ToString(a.utk());
			string text12 = a.utl();
			this.t_current_scene_wall_multi.GetComponent<TextMeshProUGUI>().text = text11;
			if (this.altar.altarUnit.level + 1 >= iz.fnr().Count)
			{
				text12 = MainController.kfg.i18N_Controller.dhi(a.utm(), null);
				this.t_next_scene_wall_multi.GetComponent<TextMeshProUGUI>().text = text12;
				this.t_next_scene_wall_multi.GetComponent<TextMeshProUGUI>().color = Color.white;
			}
			else
			{
				text12 = float.Parse(iz.fnq((this.altar.altarUnit.level + 1).ToString()).lpd).ToString(a.utn());
				this.t_next_scene_wall_multi.GetComponent<TextMeshProUGUI>().text = text12;
				if (text12 == text11)
				{
					this.t_next_scene_wall_multi.GetComponent<TextMeshProUGUI>().color = Color.white;
				}
				else
				{
					this.t_next_scene_wall_multi.GetComponent<TextMeshProUGUI>().color = gm.kud;
				}
			}
			this.ekv(this.t_current_scene_wall_multi, text11 != text12);
		}
		if (this.t_current_event_new_count != null && this.t_next_event_new_count != null)
		{
			string text13 = this.altar.altarUnit.baa().ToString();
			string text14 = a.uto();
			this.t_current_event_new_count.GetComponent<TextMeshProUGUI>().text = text13;
			if (this.altar.altarUnit.level + 1 >= iz.fnr().Count)
			{
				text14 = MainController.kfg.i18N_Controller.dhi(a.utp(), null);
				this.t_next_event_new_count.GetComponent<TextMeshProUGUI>().text = text14;
				this.t_next_event_new_count.GetComponent<TextMeshProUGUI>().color = Color.white;
			}
			else
			{
				text14 = AltarUnit.bab(iz.fnq((this.altar.altarUnit.level + 1).ToString()).lpg).ToString();
				this.t_next_event_new_count.GetComponent<TextMeshProUGUI>().text = text14;
				if (text14 == text13)
				{
					this.t_next_event_new_count.GetComponent<TextMeshProUGUI>().color = Color.white;
				}
				else
				{
					this.t_next_event_new_count.GetComponent<TextMeshProUGUI>().color = gm.kud;
				}
			}
			this.ekv(this.t_current_event_new_count, text13 != text14);
		}
		if (this.t_current_summon_level != null && this.t_next_summon_level != null)
		{
			string text15 = iz.fnq(this.altar.altarUnit.level.ToString()).lpf;
			string text16 = a.utq();
			this.t_current_summon_level.GetComponent<TextMeshProUGUI>().text = ZZTool.dxo(text15);
			if (this.altar.altarUnit.level + 1 >= iz.fnr().Count)
			{
				text16 = MainController.kfg.i18N_Controller.dhi(a.utr(), null);
				this.t_next_summon_level.GetComponent<TextMeshProUGUI>().text = text16;
				this.t_next_summon_level.GetComponent<TextMeshProUGUI>().color = Color.white;
			}
			else
			{
				text16 = iz.fnq((this.altar.altarUnit.level + 1).ToString()).lpf;
				this.t_next_summon_level.GetComponent<TextMeshProUGUI>().text = ZZTool.dxo(text16);
				if (text16 == text15)
				{
					this.t_next_summon_level.GetComponent<TextMeshProUGUI>().color = Color.white;
				}
				else
				{
					this.t_next_summon_level.GetComponent<TextMeshProUGUI>().color = gm.kud;
				}
			}
			this.ekv(this.t_current_summon_level, text15 != text16);
		}
		if (this.altar.altarUnit.level + 1 >= iz.fnr().Count)
		{
			this.t_cost.GetComponent<TextMeshProUGUI>().text = a.uts();
		}
		else
		{
			this.t_cost.GetComponent<TextMeshProUGUI>().text = ZZTool.dxs(this.altar.altarUnit.npb.ToString(), a.utt());
			this.t_cost.GetComponent<TextMeshProUGUI>().color = (((long)this.altar.altarUnit.npb > TownMng.kli.nvo) ? gm.kuc : Color.white);
		}
		if (this.t_current_honor_exchange != null && this.t_next_honor_exchange != null)
		{
			string text17 = (this.altar.altarUnit.noz ? a.utv() : a.utu());
			string text18 = a.utw();
			this.t_current_honor_exchange.GetComponent<TextMeshProUGUI>().text = text17;
			if (this.altar.altarUnit.level + 1 >= iz.fnr().Count)
			{
				text18 = MainController.kfg.i18N_Controller.dhi(a.utx(), null);
				this.t_next_honor_exchange.GetComponent<TextMeshProUGUI>().text = text18;
				this.t_next_honor_exchange.GetComponent<TextMeshProUGUI>().color = Color.white;
			}
			else
			{
				text18 = ((iz.fnq((this.altar.altarUnit.level + 1).ToString()).loz == a.uty()) ? a.uua() : a.utz());
				this.t_next_honor_exchange.GetComponent<TextMeshProUGUI>().text = text18;
				if (text18 == text17)
				{
					this.t_next_honor_exchange.GetComponent<TextMeshProUGUI>().color = Color.white;
				}
				else
				{
					this.t_next_honor_exchange.GetComponent<TextMeshProUGUI>().color = gm.kud;
				}
			}
			this.ekv(this.t_current_honor_exchange, text17 != text18);
		}
		if (this.t_current_heromng != null && this.t_next_heromng != null)
		{
			string text19 = ((int.Parse(iz.fnq(this.altar.altarUnit.level.ToString()).lox) > 0) ? a.uuc() : a.uub());
			string text20 = a.uud();
			this.t_current_heromng.GetComponent<TextMeshProUGUI>().text = text19;
			if (this.altar.altarUnit.level + 1 >= iz.fnr().Count)
			{
				text20 = MainController.kfg.i18N_Controller.dhi(a.uue(), null);
				this.t_next_heromng.GetComponent<TextMeshProUGUI>().text = text20;
				this.t_next_heromng.GetComponent<TextMeshProUGUI>().color = Color.white;
			}
			else
			{
				text20 = ((int.Parse(iz.fnq((this.altar.altarUnit.level + 1).ToString()).lox) > 0) ? a.uug() : a.uuf());
				this.t_next_heromng.GetComponent<TextMeshProUGUI>().text = text20;
				if (text20 == text19)
				{
					this.t_next_heromng.GetComponent<TextMeshProUGUI>().color = Color.white;
				}
				else
				{
					this.t_next_heromng.GetComponent<TextMeshProUGUI>().color = gm.kud;
				}
			}
			this.ekv(this.t_current_heromng, text19 != text20);
		}
		if (this.t_current_favorite != null && this.t_next_favorite != null)
		{
			string text21 = ((iz.fnq(this.altar.altarUnit.level.ToString()).loy == a.uuh()) ? a.uuj() : a.uui());
			string text22 = a.uuk();
			this.t_current_favorite.GetComponent<TextMeshProUGUI>().text = text21;
			if (this.altar.altarUnit.level + 1 >= iz.fnr().Count)
			{
				text22 = MainController.kfg.i18N_Controller.dhi(a.uul(), null);
				this.t_next_favorite.GetComponent<TextMeshProUGUI>().text = text22;
				this.t_next_favorite.GetComponent<TextMeshProUGUI>().color = Color.white;
			}
			else
			{
				text22 = ((iz.fnq((this.altar.altarUnit.level + 1).ToString()).loy == a.uum()) ? a.uuo() : a.uun());
				this.t_next_favorite.GetComponent<TextMeshProUGUI>().text = text22;
				if (text22 == text21)
				{
					this.t_next_favorite.GetComponent<TextMeshProUGUI>().color = Color.white;
				}
				else
				{
					this.t_next_favorite.GetComponent<TextMeshProUGUI>().color = gm.kud;
				}
			}
			this.ekv(this.t_current_favorite, text21 != text22);
		}
		if (this.t_current_autoboss != null && this.t_next_autoboss != null)
		{
			string text23 = ((int.Parse(iz.fnq(this.altar.altarUnit.level.ToString()).low) > 0) ? iz.fnq(this.altar.altarUnit.level.ToString()).low : a.uup());
			string text24 = a.uuq();
			this.t_current_autoboss.GetComponent<TextMeshProUGUI>().text = text23;
			if (this.altar.altarUnit.level + 1 >= iz.fnr().Count)
			{
				text24 = MainController.kfg.i18N_Controller.dhi(a.uur(), null);
				this.t_next_autoboss.GetComponent<TextMeshProUGUI>().text = text24;
				this.t_next_autoboss.GetComponent<TextMeshProUGUI>().color = Color.white;
			}
			else
			{
				int num = int.Parse(iz.fnq((this.altar.altarUnit.level + 1).ToString()).low);
				int num2 = int.Parse(iz.fnq(this.altar.altarUnit.level.ToString()).low);
				text24 = ((num > num2) ? iz.fnq((this.altar.altarUnit.level + 1).ToString()).low : iz.fnq(this.altar.altarUnit.level.ToString()).low);
				this.t_next_autoboss.GetComponent<TextMeshProUGUI>().text = text24;
				if (text24 == text23)
				{
					this.t_next_autoboss.GetComponent<TextMeshProUGUI>().color = Color.white;
				}
				else
				{
					this.t_next_autoboss.GetComponent<TextMeshProUGUI>().color = gm.kud;
				}
			}
			this.ekv(this.t_current_autoboss, text23 != text24);
		}
	}

	// Token: 0x06002AB6 RID: 10934 RVA: 0x001516E0 File Offset: 0x0014F8E0
	public void jtz()
	{
		base.transform.position = ZZTool.dxm(base.transform, this.altar.GetComponent<AltarController>().ui_anchor.transform, MainController.kfg.ObjectsCamera.transform, MainController.kfg.RenderTexture.transform);
		Vector3 vector = ZZTool.dxm(base.transform, this.altar.GetComponent<AltarController>().ui_anchor.transform, MainController.kfg.ObjectsCamera.transform, MainController.kfg.RenderTexture.transform);
		if (this.altar.altarUnit.level + 1 >= iz.fnr().Count)
		{
			base.transform.position = new Vector3(vector.x, vector.y + 6972f, vector.z);
			return;
		}
		base.transform.position = vector + new Vector3(-4237f, 447f, -5313f);
	}

	// Token: 0x06002AB7 RID: 10935 RVA: 0x001517E4 File Offset: 0x0014F9E4
	public void coh()
	{
		base.transform.position = ZZTool.dxm(base.transform, this.altar.GetComponent<AltarController>().ui_anchor.transform, MainController.kfg.ObjectsCamera.transform, MainController.kfg.RenderTexture.transform);
		Vector3 vector = ZZTool.dxm(base.transform, this.altar.GetComponent<AltarController>().ui_anchor.transform, MainController.kfg.ObjectsCamera.transform, MainController.kfg.RenderTexture.transform);
		if (this.altar.altarUnit.level + 1 >= iz.fnr().Count)
		{
			base.transform.position = new Vector3(vector.x, vector.y + -9959f, vector.z);
			return;
		}
		base.transform.position = vector + new Vector3(9351f, -1633f, 2748f);
	}

	// Token: 0x06002AB8 RID: 10936 RVA: 0x001518E8 File Offset: 0x0014FAE8
	public void ekt()
	{
		if (this.altar == null)
		{
			this.altar = TownMng.kli.altar.GetComponent<AltarController>();
		}
		bool flag = !base.gameObject.activeSelf || this.lcs != this.altar.altarUnit.level;
		base.gameObject.SetActive(true);
		if (flag)
		{
			this.eku();
			this.lcs = this.altar.altarUnit.level;
			return;
		}
		this.ekw();
	}

	// Token: 0x06002AB9 RID: 10937 RVA: 0x0014DD69 File Offset: 0x0014BF69
	private void bwt(GameObject a, bool b)
	{
		if (a != null && a.transform.parent != null)
		{
			a.transform.parent.gameObject.SetActive(b);
		}
	}

	// Token: 0x06002ABA RID: 10938 RVA: 0x00151974 File Offset: 0x0014FB74
	public void esv()
	{
		if (this.altar == null)
		{
			this.altar = TownMng.kli.altar.GetComponent<AltarController>();
		}
		this.ekw();
		this.t_current_level.GetComponent<TextMeshProUGUI>().text = this.altar.altarUnit.level.ToString();
		this.t_next_level.GetComponent<TextMeshProUGUI>().text = ((this.altar.altarUnit.level + 1 >= iz.fnr().Count) ? MainController.kfg.i18N_Controller.dhi(a.uus(), null) : (this.altar.altarUnit.level + 1).ToString());
		this.t_next_level.GetComponent<TextMeshProUGUI>().color = ((this.altar.altarUnit.level + 1 >= iz.fnr().Count) ? Color.white : gm.kud);
		string text = this.altar.altarUnit.nox.ToString();
		string text2 = a.uut();
		this.t_current_housecount.GetComponent<TextMeshProUGUI>().text = text;
		if (this.altar.altarUnit.level + 1 >= iz.fnr().Count)
		{
			text2 = MainController.kfg.i18N_Controller.dhi(a.uuu(), null);
			this.t_next_housecount.GetComponent<TextMeshProUGUI>().text = text2;
			this.t_next_housecount.GetComponent<TextMeshProUGUI>().color = Color.white;
		}
		else
		{
			text2 = iz.fnq((this.altar.altarUnit.level + 1).ToString()).lou;
			this.t_next_housecount.GetComponent<TextMeshProUGUI>().text = text2;
			if (text2 == text)
			{
				this.t_next_housecount.GetComponent<TextMeshProUGUI>().color = Color.white;
			}
			else
			{
				this.t_next_housecount.GetComponent<TextMeshProUGUI>().color = gm.kud;
			}
		}
		this.ekv(this.t_current_housecount, text != text2);
		string text3 = (this.altar.altarUnit.noy ? a.uuw() : a.uuv());
		string text4 = a.uux();
		this.t_current_rite.GetComponent<TextMeshProUGUI>().text = text3;
		if (this.altar.altarUnit.level + 1 >= iz.fnr().Count)
		{
			text4 = MainController.kfg.i18N_Controller.dhi(a.uuy(), null);
			this.t_next_rite.GetComponent<TextMeshProUGUI>().text = text4;
			this.t_next_rite.GetComponent<TextMeshProUGUI>().color = Color.white;
		}
		else
		{
			text4 = ((iz.fnq((this.altar.altarUnit.level + 1).ToString()).lov == a.uuz()) ? a.uvb() : a.uva());
			this.t_next_rite.GetComponent<TextMeshProUGUI>().text = text4;
			if (text4 == text3)
			{
				this.t_next_rite.GetComponent<TextMeshProUGUI>().color = Color.white;
			}
			else
			{
				this.t_next_rite.GetComponent<TextMeshProUGUI>().color = gm.kud;
			}
		}
		this.ekv(this.t_current_rite, text3 != text4);
		string text5 = (this.altar.altarUnit.noy ? this.altar.altarUnit.npa.ToString() : a.uvc());
		string text6 = a.uvd();
		bool flag = false;
		this.t_current_riteCD.GetComponent<TextMeshProUGUI>().text = text5;
		if (this.altar.altarUnit.level + 1 >= iz.fnr().Count)
		{
			text6 = MainController.kfg.i18N_Controller.dhi(a.uve(), null);
			this.t_next_riteCD.GetComponent<TextMeshProUGUI>().text = text6;
			this.t_next_riteCD.GetComponent<TextMeshProUGUI>().color = Color.white;
		}
		else
		{
			flag = iz.fnq((this.altar.altarUnit.level + 1).ToString()).lov == a.uvf();
			if (flag)
			{
				text6 = iz.fnq((this.altar.altarUnit.level + 1).ToString()).lpa;
			}
			else
			{
				text6 = a.uvg();
			}
			this.t_next_riteCD.GetComponent<TextMeshProUGUI>().text = text6;
			if (text6 == text5)
			{
				this.t_next_riteCD.GetComponent<TextMeshProUGUI>().color = Color.white;
			}
			else
			{
				this.t_next_riteCD.GetComponent<TextMeshProUGUI>().color = gm.kud;
			}
		}
		bool flag2 = text5 != text6 || (!this.altar.altarUnit.noy && flag);
		this.ekv(this.t_current_riteCD, flag2);
		if (this.t_current_ritecount != null && this.t_next_ritecount != null)
		{
			string text7 = (this.altar.altarUnit.noy ? this.altar.altarUnit.npe.ToString() : a.uvh());
			string text8 = a.uvi();
			this.t_current_ritecount.GetComponent<TextMeshProUGUI>().text = text7;
			if (this.altar.altarUnit.level + 1 >= iz.fnr().Count)
			{
				text8 = MainController.kfg.i18N_Controller.dhi(a.uvj(), null);
				this.t_next_ritecount.GetComponent<TextMeshProUGUI>().text = text8;
				this.t_next_ritecount.GetComponent<TextMeshProUGUI>().color = Color.white;
			}
			else
			{
				if (iz.fnq((this.altar.altarUnit.level + 1).ToString()).lov == a.uvk())
				{
					text8 = iz.fnq((this.altar.altarUnit.level + 1).ToString()).lpb;
				}
				else
				{
					text8 = a.uvl();
				}
				this.t_next_ritecount.GetComponent<TextMeshProUGUI>().text = text8;
				if (text8 == text7)
				{
					this.t_next_ritecount.GetComponent<TextMeshProUGUI>().color = Color.white;
				}
				else
				{
					this.t_next_ritecount.GetComponent<TextMeshProUGUI>().color = gm.kud;
				}
			}
			bool flag3;
			if (this.altar.altarUnit.level + 1 >= iz.fnr().Count)
			{
				flag3 = false;
			}
			else
			{
				bool flag4 = iz.fnq((this.altar.altarUnit.level + 1).ToString()).lov == a.uvm();
				flag3 = text7 != text8 || (!this.altar.altarUnit.noy && flag4);
			}
			this.ekv(this.t_current_ritecount, flag3);
		}
		if (this.t_current_auto_gen_level != null && this.t_next_auto_gen_level != null)
		{
			string text9 = this.altar.altarUnit.npd.ToString();
			string text10 = a.uvn();
			this.t_current_auto_gen_level.GetComponent<TextMeshProUGUI>().text = ZZTool.dxo(text9);
			if (this.altar.altarUnit.level + 1 >= iz.fnr().Count)
			{
				text10 = MainController.kfg.i18N_Controller.dhi(a.uvo(), null);
				this.t_next_auto_gen_level.GetComponent<TextMeshProUGUI>().text = text10;
				this.t_next_auto_gen_level.GetComponent<TextMeshProUGUI>().color = Color.white;
			}
			else
			{
				text10 = iz.fnq((this.altar.altarUnit.level + 1).ToString()).lpe;
				this.t_next_auto_gen_level.GetComponent<TextMeshProUGUI>().text = ZZTool.dxo(text10);
				if (text10 == text9)
				{
					this.t_next_auto_gen_level.GetComponent<TextMeshProUGUI>().color = Color.white;
				}
				else
				{
					this.t_next_auto_gen_level.GetComponent<TextMeshProUGUI>().color = gm.kud;
				}
			}
			this.ekv(this.t_current_auto_gen_level, text9 != text10);
		}
		if (this.t_current_scene_wall_multi != null && this.t_next_scene_wall_multi != null)
		{
			string text11 = this.altar.altarUnit.npc.ToString(a.uvp());
			string text12 = a.uvq();
			this.t_current_scene_wall_multi.GetComponent<TextMeshProUGUI>().text = text11;
			if (this.altar.altarUnit.level + 1 >= iz.fnr().Count)
			{
				text12 = MainController.kfg.i18N_Controller.dhi(a.uvr(), null);
				this.t_next_scene_wall_multi.GetComponent<TextMeshProUGUI>().text = text12;
				this.t_next_scene_wall_multi.GetComponent<TextMeshProUGUI>().color = Color.white;
			}
			else
			{
				text12 = float.Parse(iz.fnq((this.altar.altarUnit.level + 1).ToString()).lpd).ToString(a.uvs());
				this.t_next_scene_wall_multi.GetComponent<TextMeshProUGUI>().text = text12;
				if (text12 == text11)
				{
					this.t_next_scene_wall_multi.GetComponent<TextMeshProUGUI>().color = Color.white;
				}
				else
				{
					this.t_next_scene_wall_multi.GetComponent<TextMeshProUGUI>().color = gm.kud;
				}
			}
			this.ekv(this.t_current_scene_wall_multi, text11 != text12);
		}
		if (this.t_current_event_new_count != null && this.t_next_event_new_count != null)
		{
			string text13 = this.altar.altarUnit.baa().ToString();
			string text14 = a.uvt();
			this.t_current_event_new_count.GetComponent<TextMeshProUGUI>().text = text13;
			if (this.altar.altarUnit.level + 1 >= iz.fnr().Count)
			{
				text14 = MainController.kfg.i18N_Controller.dhi(a.uvu(), null);
				this.t_next_event_new_count.GetComponent<TextMeshProUGUI>().text = text14;
				this.t_next_event_new_count.GetComponent<TextMeshProUGUI>().color = Color.white;
			}
			else
			{
				text14 = AltarUnit.bab(iz.fnq((this.altar.altarUnit.level + 1).ToString()).lpg).ToString();
				this.t_next_event_new_count.GetComponent<TextMeshProUGUI>().text = text14;
				if (text14 == text13)
				{
					this.t_next_event_new_count.GetComponent<TextMeshProUGUI>().color = Color.white;
				}
				else
				{
					this.t_next_event_new_count.GetComponent<TextMeshProUGUI>().color = gm.kud;
				}
			}
			this.ekv(this.t_current_event_new_count, text13 != text14);
		}
		if (this.t_current_summon_level != null && this.t_next_summon_level != null)
		{
			string text15 = iz.fnq(this.altar.altarUnit.level.ToString()).lpf;
			string text16 = a.uvv();
			this.t_current_summon_level.GetComponent<TextMeshProUGUI>().text = ZZTool.dxo(text15);
			if (this.altar.altarUnit.level + 1 >= iz.fnr().Count)
			{
				text16 = MainController.kfg.i18N_Controller.dhi(a.uvw(), null);
				this.t_next_summon_level.GetComponent<TextMeshProUGUI>().text = text16;
				this.t_next_summon_level.GetComponent<TextMeshProUGUI>().color = Color.white;
			}
			else
			{
				text16 = iz.fnq((this.altar.altarUnit.level + 1).ToString()).lpf;
				this.t_next_summon_level.GetComponent<TextMeshProUGUI>().text = ZZTool.dxo(text16);
				if (text16 == text15)
				{
					this.t_next_summon_level.GetComponent<TextMeshProUGUI>().color = Color.white;
				}
				else
				{
					this.t_next_summon_level.GetComponent<TextMeshProUGUI>().color = gm.kud;
				}
			}
			this.ekv(this.t_current_summon_level, text15 != text16);
		}
		if (this.altar.altarUnit.level + 1 >= iz.fnr().Count)
		{
			this.t_cost.GetComponent<TextMeshProUGUI>().text = a.uvx();
		}
		else
		{
			this.t_cost.GetComponent<TextMeshProUGUI>().text = ZZTool.dxs(this.altar.altarUnit.npb.ToString(), a.uvy());
			this.t_cost.GetComponent<TextMeshProUGUI>().color = (((long)this.altar.altarUnit.npb > TownMng.kli.nvo) ? gm.kuc : Color.white);
		}
		if (this.t_current_honor_exchange != null && this.t_next_honor_exchange != null)
		{
			string text17 = (this.altar.altarUnit.noz ? a.uwa() : a.uvz());
			string text18 = a.uwb();
			this.t_current_honor_exchange.GetComponent<TextMeshProUGUI>().text = text17;
			if (this.altar.altarUnit.level + 1 >= iz.fnr().Count)
			{
				text18 = MainController.kfg.i18N_Controller.dhi(a.uwc(), null);
				this.t_next_honor_exchange.GetComponent<TextMeshProUGUI>().text = text18;
				this.t_next_honor_exchange.GetComponent<TextMeshProUGUI>().color = Color.white;
			}
			else
			{
				text18 = ((iz.fnq((this.altar.altarUnit.level + 1).ToString()).loz == a.uwd()) ? a.uwf() : a.uwe());
				this.t_next_honor_exchange.GetComponent<TextMeshProUGUI>().text = text18;
				if (text18 == text17)
				{
					this.t_next_honor_exchange.GetComponent<TextMeshProUGUI>().color = Color.white;
				}
				else
				{
					this.t_next_honor_exchange.GetComponent<TextMeshProUGUI>().color = gm.kud;
				}
			}
			this.ekv(this.t_current_honor_exchange, text17 != text18);
		}
		if (this.t_current_heromng != null && this.t_next_heromng != null)
		{
			string text19 = ((int.Parse(iz.fnq(this.altar.altarUnit.level.ToString()).lox) > 0) ? a.uwh() : a.uwg());
			string text20 = a.uwi();
			this.t_current_heromng.GetComponent<TextMeshProUGUI>().text = text19;
			if (this.altar.altarUnit.level + 1 >= iz.fnr().Count)
			{
				text20 = MainController.kfg.i18N_Controller.dhi(a.uwj(), null);
				this.t_next_heromng.GetComponent<TextMeshProUGUI>().text = text20;
				this.t_next_heromng.GetComponent<TextMeshProUGUI>().color = Color.white;
			}
			else
			{
				text20 = ((int.Parse(iz.fnq((this.altar.altarUnit.level + 1).ToString()).lox) > 0) ? a.uwl() : a.uwk());
				this.t_next_heromng.GetComponent<TextMeshProUGUI>().text = text20;
				if (text20 == text19)
				{
					this.t_next_heromng.GetComponent<TextMeshProUGUI>().color = Color.white;
				}
				else
				{
					this.t_next_heromng.GetComponent<TextMeshProUGUI>().color = gm.kud;
				}
			}
			this.ekv(this.t_current_heromng, text19 != text20);
		}
		if (this.t_current_favorite != null && this.t_next_favorite != null)
		{
			string text21 = ((iz.fnq(this.altar.altarUnit.level.ToString()).loy == a.uwm()) ? a.uwo() : a.uwn());
			string text22 = a.uwp();
			this.t_current_favorite.GetComponent<TextMeshProUGUI>().text = text21;
			if (this.altar.altarUnit.level + 1 >= iz.fnr().Count)
			{
				text22 = MainController.kfg.i18N_Controller.dhi(a.uwq(), null);
				this.t_next_favorite.GetComponent<TextMeshProUGUI>().text = text22;
				this.t_next_favorite.GetComponent<TextMeshProUGUI>().color = Color.white;
			}
			else
			{
				text22 = ((iz.fnq((this.altar.altarUnit.level + 1).ToString()).loy == a.uwr()) ? a.uwt() : a.uws());
				this.t_next_favorite.GetComponent<TextMeshProUGUI>().text = text22;
				if (text22 == text21)
				{
					this.t_next_favorite.GetComponent<TextMeshProUGUI>().color = Color.white;
				}
				else
				{
					this.t_next_favorite.GetComponent<TextMeshProUGUI>().color = gm.kud;
				}
			}
			this.ekv(this.t_current_favorite, text21 != text22);
		}
		if (this.t_current_autoboss != null && this.t_next_autoboss != null)
		{
			string text23 = ((int.Parse(iz.fnq(this.altar.altarUnit.level.ToString()).low) > 0) ? iz.fnq(this.altar.altarUnit.level.ToString()).low : a.uwu());
			string text24 = a.uwv();
			this.t_current_autoboss.GetComponent<TextMeshProUGUI>().text = text23;
			if (this.altar.altarUnit.level + 1 >= iz.fnr().Count)
			{
				text24 = MainController.kfg.i18N_Controller.dhi(a.uww(), null);
				this.t_next_autoboss.GetComponent<TextMeshProUGUI>().text = text24;
				this.t_next_autoboss.GetComponent<TextMeshProUGUI>().color = Color.white;
			}
			else
			{
				int num = int.Parse(iz.fnq((this.altar.altarUnit.level + 1).ToString()).low);
				int num2 = int.Parse(iz.fnq(this.altar.altarUnit.level.ToString()).low);
				text24 = ((num > num2) ? iz.fnq((this.altar.altarUnit.level + 1).ToString()).low : iz.fnq(this.altar.altarUnit.level.ToString()).low);
				this.t_next_autoboss.GetComponent<TextMeshProUGUI>().text = text24;
				if (text24 == text23)
				{
					this.t_next_autoboss.GetComponent<TextMeshProUGUI>().color = Color.white;
				}
				else
				{
					this.t_next_autoboss.GetComponent<TextMeshProUGUI>().color = gm.kud;
				}
			}
			this.ekv(this.t_current_autoboss, text23 != text24);
		}
	}

	// Token: 0x06002ABB RID: 10939 RVA: 0x0014DD69 File Offset: 0x0014BF69
	private void lzb(GameObject a, bool b)
	{
		if (a != null && a.transform.parent != null)
		{
			a.transform.parent.gameObject.SetActive(b);
		}
	}

	// Token: 0x06002ABC RID: 10940 RVA: 0x0014DD69 File Offset: 0x0014BF69
	private void ko(GameObject a, bool b)
	{
		if (a != null && a.transform.parent != null)
		{
			a.transform.parent.gameObject.SetActive(b);
		}
	}

	// Token: 0x06002ABD RID: 10941 RVA: 0x00117E98 File Offset: 0x00116098
	[NotObfuscatedCause("Because the method might be a gui method.")]
	public void init()
	{
		base.gameObject.SetActive(false);
	}

	// Token: 0x06002ABE RID: 10942 RVA: 0x0014DB39 File Offset: 0x0014BD39
	public void bul()
	{
		if (this.altar == null)
		{
			this.altar = TownMng.kli.altar.GetComponent<AltarController>();
		}
		this.ekw();
	}

	// Token: 0x04000BFB RID: 3067
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public AltarController altar;

	// Token: 0x04000BFC RID: 3068
	private int lcs = -1;

	// Token: 0x04000BFD RID: 3069
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject t_current_level;

	// Token: 0x04000BFE RID: 3070
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject t_next_level;

	// Token: 0x04000BFF RID: 3071
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject t_current_housecount;

	// Token: 0x04000C00 RID: 3072
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject t_next_housecount;

	// Token: 0x04000C01 RID: 3073
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject t_current_rite;

	// Token: 0x04000C02 RID: 3074
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject t_next_rite;

	// Token: 0x04000C03 RID: 3075
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject t_current_riteCD;

	// Token: 0x04000C04 RID: 3076
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject t_next_riteCD;

	// Token: 0x04000C05 RID: 3077
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject t_current_ritecount;

	// Token: 0x04000C06 RID: 3078
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject t_next_ritecount;

	// Token: 0x04000C07 RID: 3079
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject t_current_auto_gen_level;

	// Token: 0x04000C08 RID: 3080
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject t_next_auto_gen_level;

	// Token: 0x04000C09 RID: 3081
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject t_current_scene_wall_multi;

	// Token: 0x04000C0A RID: 3082
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject t_next_scene_wall_multi;

	// Token: 0x04000C0B RID: 3083
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject t_current_event_new_count;

	// Token: 0x04000C0C RID: 3084
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject t_next_event_new_count;

	// Token: 0x04000C0D RID: 3085
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject t_current_summon_level;

	// Token: 0x04000C0E RID: 3086
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject t_next_summon_level;

	// Token: 0x04000C0F RID: 3087
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject t_current_honor_exchange;

	// Token: 0x04000C10 RID: 3088
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject t_next_honor_exchange;

	// Token: 0x04000C11 RID: 3089
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject t_current_heromng;

	// Token: 0x04000C12 RID: 3090
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject t_next_heromng;

	// Token: 0x04000C13 RID: 3091
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject t_current_favorite;

	// Token: 0x04000C14 RID: 3092
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject t_next_favorite;

	// Token: 0x04000C15 RID: 3093
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject t_current_autoboss;

	// Token: 0x04000C16 RID: 3094
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject t_next_autoboss;

	// Token: 0x04000C17 RID: 3095
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject t_cost;
}
