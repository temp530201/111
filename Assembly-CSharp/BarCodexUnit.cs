using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x020001DC RID: 476
[NotObfuscatedCause("Class: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[NotObfuscatedCause("Namespace: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
public class BarCodexUnit : MonoBehaviour
{
	// Token: 0x0600267A RID: 9850 RVA: 0x0012D4EC File Offset: 0x0012B6EC
	public void nvz()
	{
		if (this.codexData.is_unlock)
		{
			UIController.oac.pnCodexInfo.GetComponent<PnCodexInfo>().enj(this.codexData);
		}
		if (!this.codexData.is_unlock && this.codexData.ckz(this.codexData.hero_id) == 3)
		{
			if (this.codexData.hero_id == -20 || this.codexData.hero_id == 40)
			{
				UIController.oac.pnGeneralInfo.GetComponent<PnGeneralInfo>().esc(false, false, MainController.kfg.i18N_Controller.dhe(a.tex(), null), a.tey(), new Vector3(5395f, 8491f, -8141f), base.gameObject.transform);
				return;
			}
			UIController.oac.pnGeneralInfo.GetComponent<PnGeneralInfo>().esc(false, false, MainController.kfg.i18N_Controller.dhe(a.tez(), null), a.tfa(), new Vector3(-7835f, 7357f, -8115f), base.gameObject.transform);
			return;
		}
		else
		{
			if (!this.codexData.is_unlock && this.codexData.ckz(this.codexData.hero_id) == 2)
			{
				UIController.oac.pnGeneralInfo.GetComponent<PnGeneralInfo>().esc(false, false, MainController.kfg.i18N_Controller.dhe(a.tfb(), null), a.tfc(), new Vector3(-1798f, -1670f, 2927f), base.gameObject.transform);
				return;
			}
			if (!this.codexData.is_unlock && this.codexData.ckz(this.codexData.hero_id) == 1)
			{
				UIController.oac.pnGeneralInfo.GetComponent<PnGeneralInfo>().esc(false, false, MainController.kfg.i18N_Controller.dhe(a.tfd(), null), a.tfe(), new Vector3(-8093f, 2853f, 5321f), base.gameObject.transform);
			}
			return;
		}
	}

	// Token: 0x0600267B RID: 9851 RVA: 0x0012D6F5 File Offset: 0x0012B8F5
	public void edk()
	{
		UIController.oac.pnGeneralInfo.GetComponent<PnGeneralInfo>().ClosePanel();
		UIController.oac.pnCodexInfo.GetComponent<PnCodexInfo>().ClosePanel();
	}

	// Token: 0x0600267C RID: 9852 RVA: 0x0012D720 File Offset: 0x0012B920
	public void edj()
	{
		if (this.codexData.is_unlock)
		{
			UIController.oac.pnCodexInfo.GetComponent<PnCodexInfo>().enj(this.codexData);
		}
		if (!this.codexData.is_unlock && this.codexData.ckz(this.codexData.hero_id) == 3)
		{
			if (this.codexData.hero_id == 25 || this.codexData.hero_id == 26)
			{
				UIController.oac.pnGeneralInfo.GetComponent<PnGeneralInfo>().esc(false, false, MainController.kfg.i18N_Controller.dhe(a.tff(), null), a.s(), new Vector3(0f, 30f, 0f), base.gameObject.transform);
				return;
			}
			UIController.oac.pnGeneralInfo.GetComponent<PnGeneralInfo>().esc(false, false, MainController.kfg.i18N_Controller.dhe(a.tfg(), null), a.s(), new Vector3(0f, 30f, 0f), base.gameObject.transform);
			return;
		}
		else
		{
			if (!this.codexData.is_unlock && this.codexData.ckz(this.codexData.hero_id) == 2)
			{
				UIController.oac.pnGeneralInfo.GetComponent<PnGeneralInfo>().esc(false, false, MainController.kfg.i18N_Controller.dhe(a.tfh(), null), a.s(), new Vector3(0f, 30f, 0f), base.gameObject.transform);
				return;
			}
			if (!this.codexData.is_unlock && this.codexData.ckz(this.codexData.hero_id) == 1)
			{
				UIController.oac.pnGeneralInfo.GetComponent<PnGeneralInfo>().esc(false, false, MainController.kfg.i18N_Controller.dhe(a.tfi(), null), a.s(), new Vector3(0f, 30f, 0f), base.gameObject.transform);
			}
			return;
		}
	}

	// Token: 0x0600267D RID: 9853 RVA: 0x0012D92C File Offset: 0x0012BB2C
	public void ebt(CodexData a)
	{
		this.codexData = a;
		this.kxe = a.hero_id.ToString();
		this.kxd = kg.gdf(this.kxe);
		this.kxg = MainController.kfg.i18N_Controller.language;
		this.kxf = MainController.kfg.i18N_Controller.dhe(this.kxd.lwd, null);
		this.img_character.sprite = this.hero_codex_sprite[a.hero_id];
		this.img_character.SetNativeSize();
		this.img_codex_bg.GetComponent<InfoMouseEvent>().OnEnterChanged += this.edj;
		this.img_codex_bg.GetComponent<InfoMouseEvent>().OnExitChanged += this.edk;
		CodexData codexData = MenuDataManager.kfu.cjx(a.hero_id);
		if (codexData.is_unlock)
		{
			this.img_character.color = new Color(7681f, 5280f, -2973f, 4713f);
			this.img_codex_bg.sprite = this.sp_quality[codexData.quality];
			this.t_name.text = this.kxf;
			this.content.gameObject.SetActive(true);
			this.edi(false);
		}
		else
		{
			this.img_character.color = new Color(8389f, 9152f, 8367f, 726f);
			this.img_codex_bg.sprite = this.sp_quality[a.quality];
			this.t_name.text = a.tfj();
			this.content.gameObject.SetActive(true);
			this.edi(true);
		}
		this.glint.SetActive(this.kxd.lwh == a.tfk());
	}

	// Token: 0x0600267E RID: 9854 RVA: 0x0012DAF8 File Offset: 0x0012BCF8
	public void edh()
	{
		this.codexData = MenuDataManager.kfu.cjx(this.codexData.hero_id);
		fk language = MainController.kfg.i18N_Controller.language;
		bool flag = this.kxg != language;
		string text = this.codexData.hero_id.ToString();
		if (this.kxe != text)
		{
			this.kxe = text;
			this.kxd = kg.gdf(this.kxe);
			flag = true;
		}
		if (flag)
		{
			this.kxg = language;
			this.kxf = MainController.kfg.i18N_Controller.dhe(this.kxd.lwd, null);
		}
		this.t_name.text = this.kxf;
		this.glint.SetActive(this.kxd.lwh == a.dsf());
		if (this.codexData.is_unlock)
		{
			this.img_character.color = new Color(1f, 1f, 1f, 1f);
			this.img_codex_bg.sprite = this.sp_quality[MenuDataManager.kfu.cjz(this.codexData.hero_id).quality];
			this.content.gameObject.SetActive(true);
			this.edi(false);
			return;
		}
		this.content.gameObject.SetActive(true);
		this.edi(true);
		this.t_name.text = a.tfl();
	}

	// Token: 0x0600267F RID: 9855 RVA: 0x0012DC70 File Offset: 0x0012BE70
	public void fnu(CodexData a)
	{
		this.codexData = a;
		this.kxe = a.hero_id.ToString();
		this.kxd = kg.gdf(this.kxe);
		this.kxg = MainController.kfg.i18N_Controller.language;
		this.kxf = MainController.kfg.i18N_Controller.dhe(this.kxd.lwd, null);
		this.img_character.sprite = this.hero_codex_sprite[a.hero_id];
		this.img_character.SetNativeSize();
		this.img_codex_bg.GetComponent<InfoMouseEvent>().OnEnterChanged += this.edj;
		this.img_codex_bg.GetComponent<InfoMouseEvent>().OnExitChanged += this.edk;
		CodexData codexData = MenuDataManager.kfu.cjx(a.hero_id);
		if (codexData.is_unlock)
		{
			this.img_character.color = new Color(-4860f, -3592f, 4666f, -1850f);
			this.img_codex_bg.sprite = this.sp_quality[codexData.quality];
			this.t_name.text = this.kxf;
			this.content.gameObject.SetActive(true);
			this.edi(false);
		}
		else
		{
			this.img_character.color = new Color(-260f, 5521f, 1798f, 118f);
			this.img_codex_bg.sprite = this.sp_quality[a.quality];
			this.t_name.text = a.tfm();
			this.content.gameObject.SetActive(true);
			this.edi(true);
		}
		this.glint.SetActive(this.kxd.lwh == a.tfn());
	}

	// Token: 0x06002680 RID: 9856 RVA: 0x0012DE3C File Offset: 0x0012C03C
	public void ifc()
	{
		if (this.codexData.is_unlock)
		{
			UIController.oac.pnCodexInfo.GetComponent<PnCodexInfo>().enj(this.codexData);
		}
		if (!this.codexData.is_unlock && this.codexData.ckz(this.codexData.hero_id) == 3)
		{
			if (this.codexData.hero_id == 5 || this.codexData.hero_id == -30)
			{
				UIController.oac.pnGeneralInfo.GetComponent<PnGeneralInfo>().esc(false, false, MainController.kfg.i18N_Controller.dhe(a.tfo(), null), a.tfp(), new Vector3(1863f, -2476f, 2136f), base.gameObject.transform);
				return;
			}
			UIController.oac.pnGeneralInfo.GetComponent<PnGeneralInfo>().esc(false, false, MainController.kfg.i18N_Controller.dhe(a.tfq(), null), a.tfr(), new Vector3(-159f, 746f, -961f), base.gameObject.transform);
			return;
		}
		else
		{
			if (!this.codexData.is_unlock && this.codexData.ckz(this.codexData.hero_id) == 2)
			{
				UIController.oac.pnGeneralInfo.GetComponent<PnGeneralInfo>().esc(false, false, MainController.kfg.i18N_Controller.dhe(a.tfs(), null), a.tft(), new Vector3(-5f, 4896f, -760f), base.gameObject.transform);
				return;
			}
			if (!this.codexData.is_unlock && this.codexData.ckz(this.codexData.hero_id) == 1)
			{
				UIController.oac.pnGeneralInfo.GetComponent<PnGeneralInfo>().esc(false, false, MainController.kfg.i18N_Controller.dhe(a.tfu(), null), a.tfv(), new Vector3(8243f, 3802f, 4353f), base.gameObject.transform);
			}
			return;
		}
	}

	// Token: 0x06002681 RID: 9857 RVA: 0x0012E044 File Offset: 0x0012C244
	private void edi(bool a)
	{
		foreach (object obj in this.content)
		{
			Transform transform = (Transform)obj;
			if (a)
			{
				transform.GetComponent<Image>().material = this.material_gene_gray;
			}
			else
			{
				transform.GetComponent<Image>().material = this.material_gene_color;
			}
		}
	}

	// Token: 0x06002682 RID: 9858 RVA: 0x0012E0C0 File Offset: 0x0012C2C0
	public void hus(CodexData a)
	{
		this.codexData = a;
		this.kxe = a.hero_id.ToString();
		this.kxd = kg.gdf(this.kxe);
		this.kxg = MainController.kfg.i18N_Controller.language;
		this.kxf = MainController.kfg.i18N_Controller.dhe(this.kxd.lwd, null);
		this.img_character.sprite = this.hero_codex_sprite[a.hero_id];
		this.img_character.SetNativeSize();
		this.img_codex_bg.GetComponent<InfoMouseEvent>().OnEnterChanged += this.edj;
		this.img_codex_bg.GetComponent<InfoMouseEvent>().OnExitChanged += this.edk;
		CodexData codexData = MenuDataManager.kfu.cjx(a.hero_id);
		if (codexData.is_unlock)
		{
			this.img_character.color = new Color(-4548f, 8197f, -6767f, -9015f);
			this.img_codex_bg.sprite = this.sp_quality[codexData.quality];
			this.t_name.text = this.kxf;
			this.content.gameObject.SetActive(true);
			this.edi(false);
		}
		else
		{
			this.img_character.color = new Color(-5025f, 8015f, 2399f, -647f);
			this.img_codex_bg.sprite = this.sp_quality[a.quality];
			this.t_name.text = a.tfw();
			this.content.gameObject.SetActive(true);
			this.edi(true);
		}
		this.glint.SetActive(this.kxd.lwh == a.tfx());
	}

	// Token: 0x06002683 RID: 9859 RVA: 0x0012E28C File Offset: 0x0012C48C
	private void nav(bool a)
	{
		foreach (object obj in this.content)
		{
			Transform transform = (Transform)obj;
			if (a)
			{
				transform.GetComponent<Image>().material = this.material_gene_gray;
			}
			else
			{
				transform.GetComponent<Image>().material = this.material_gene_color;
			}
		}
	}

	// Token: 0x06002684 RID: 9860 RVA: 0x0012D6F5 File Offset: 0x0012B8F5
	public void fjm()
	{
		UIController.oac.pnGeneralInfo.GetComponent<PnGeneralInfo>().ClosePanel();
		UIController.oac.pnCodexInfo.GetComponent<PnCodexInfo>().ClosePanel();
	}

	// Token: 0x06002685 RID: 9861 RVA: 0x0012E308 File Offset: 0x0012C508
	public void edg(CodexData a)
	{
		this.codexData = a;
		this.kxe = a.hero_id.ToString();
		this.kxd = kg.gdf(this.kxe);
		this.kxg = MainController.kfg.i18N_Controller.language;
		this.kxf = MainController.kfg.i18N_Controller.dhe(this.kxd.lwd, null);
		this.img_character.sprite = this.hero_codex_sprite[a.hero_id];
		this.img_character.SetNativeSize();
		this.img_codex_bg.GetComponent<InfoMouseEvent>().OnEnterChanged += this.edj;
		this.img_codex_bg.GetComponent<InfoMouseEvent>().OnExitChanged += this.edk;
		CodexData codexData = MenuDataManager.kfu.cjx(a.hero_id);
		if (codexData.is_unlock)
		{
			this.img_character.color = new Color(1f, 1f, 1f, 1f);
			this.img_codex_bg.sprite = this.sp_quality[codexData.quality];
			this.t_name.text = this.kxf;
			this.content.gameObject.SetActive(true);
			this.edi(false);
		}
		else
		{
			this.img_character.color = new Color(0f, 0f, 0f, 0.5f);
			this.img_codex_bg.sprite = this.sp_quality[a.quality];
			this.t_name.text = a.tfl();
			this.content.gameObject.SetActive(true);
			this.edi(true);
		}
		this.glint.SetActive(this.kxd.lwh == a.dsf());
	}

	// Token: 0x06002687 RID: 9863 RVA: 0x0012E4D4 File Offset: 0x0012C6D4
	private void grc(bool a)
	{
		foreach (object obj in this.content)
		{
			Transform transform = (Transform)obj;
			if (a)
			{
				transform.GetComponent<Image>().material = this.material_gene_gray;
			}
			else
			{
				transform.GetComponent<Image>().material = this.material_gene_color;
			}
		}
	}

	// Token: 0x06002688 RID: 9864 RVA: 0x0012E550 File Offset: 0x0012C750
	public void orq()
	{
		if (this.codexData.is_unlock)
		{
			UIController.oac.pnCodexInfo.GetComponent<PnCodexInfo>().enj(this.codexData);
		}
		if (!this.codexData.is_unlock && this.codexData.ckz(this.codexData.hero_id) == 3)
		{
			if (this.codexData.hero_id == -58 || this.codexData.hero_id == 50)
			{
				UIController.oac.pnGeneralInfo.GetComponent<PnGeneralInfo>().esc(false, false, MainController.kfg.i18N_Controller.dhe(a.tfy(), null), a.tfz(), new Vector3(2375f, 3674f, 7114f), base.gameObject.transform);
				return;
			}
			UIController.oac.pnGeneralInfo.GetComponent<PnGeneralInfo>().esc(false, false, MainController.kfg.i18N_Controller.dhe(a.tga(), null), a.tgb(), new Vector3(-8257f, 7659f, 6514f), base.gameObject.transform);
			return;
		}
		else
		{
			if (!this.codexData.is_unlock && this.codexData.ckz(this.codexData.hero_id) == 2)
			{
				UIController.oac.pnGeneralInfo.GetComponent<PnGeneralInfo>().esc(false, false, MainController.kfg.i18N_Controller.dhe(a.tgc(), null), a.tgd(), new Vector3(-7564f, -706f, -7041f), base.gameObject.transform);
				return;
			}
			if (!this.codexData.is_unlock && this.codexData.ckz(this.codexData.hero_id) == 1)
			{
				UIController.oac.pnGeneralInfo.GetComponent<PnGeneralInfo>().esc(false, false, MainController.kfg.i18N_Controller.dhe(a.tge(), null), a.tgf(), new Vector3(-443f, 9819f, 8919f), base.gameObject.transform);
			}
			return;
		}
	}

	// Token: 0x06002689 RID: 9865 RVA: 0x0012E75C File Offset: 0x0012C95C
	private void iya(bool a)
	{
		foreach (object obj in this.content)
		{
			Transform transform = (Transform)obj;
			if (a)
			{
				transform.GetComponent<Image>().material = this.material_gene_gray;
			}
			else
			{
				transform.GetComponent<Image>().material = this.material_gene_color;
			}
		}
	}

	// Token: 0x04000AB3 RID: 2739
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Image img_character;

	// Token: 0x04000AB4 RID: 2740
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject glint;

	// Token: 0x04000AB5 RID: 2741
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Sprite[] sp_quality;

	// Token: 0x04000AB6 RID: 2742
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Sprite[] hero_codex_sprite;

	// Token: 0x04000AB7 RID: 2743
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public TextMeshProUGUI t_name;

	// Token: 0x04000AB8 RID: 2744
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Transform content;

	// Token: 0x04000AB9 RID: 2745
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Material material_gene_gray;

	// Token: 0x04000ABA RID: 2746
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Material material_gene_color;

	// Token: 0x04000ABB RID: 2747
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Image img_codex_bg;

	// Token: 0x04000ABC RID: 2748
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject mask;

	// Token: 0x04000ABD RID: 2749
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public CodexData codexData;

	// Token: 0x04000ABE RID: 2750
	private kf kxd;

	// Token: 0x04000ABF RID: 2751
	private string kxe;

	// Token: 0x04000AC0 RID: 2752
	private string kxf;

	// Token: 0x04000AC1 RID: 2753
	private fk kxg;
}
