using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using TMPro;
using UnityEngine;

// Token: 0x02000013 RID: 19
[NotObfuscatedCause("Class: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[NotObfuscatedCause("Namespace: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
public class PnAltarRite : MonoBehaviour
{
	// Token: 0x06000079 RID: 121 RVA: 0x00005D7B File Offset: 0x00003F7B
	public void cla()
	{
		TownMng.kli.altar.GetComponent<AltarController>().altarUnit.riteCDremaining = 3987f;
	}

	// Token: 0x0600007A RID: 122 RVA: 0x00005D9B File Offset: 0x00003F9B
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	public void LateUpdate()
	{
		this.uz();
	}

	// Token: 0x0600007B RID: 123 RVA: 0x00005DA4 File Offset: 0x00003FA4
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	public void Update()
	{
		if (MainController.kfg.isDebugMode && MainController.kfg.isOpenDebugMode)
		{
			this.btn_debug_cd_finish.SetActive(true);
		}
		else
		{
			this.btn_debug_cd_finish.SetActive(false);
		}
		if (TownMng.kli.altar.GetComponent<AltarController>().altarUnit.noy)
		{
			if (TownMng.kli.altar.GetComponent<AltarController>().hero1 != null)
			{
				this.head1.SetActive(true);
			}
			else
			{
				this.head1.SetActive(false);
			}
			if (TownMng.kli.altar.GetComponent<AltarController>().hero2 != null)
			{
				this.head2.SetActive(true);
			}
			else
			{
				this.head2.SetActive(false);
			}
			if (this.jbz > 0f && !this.head1.activeSelf && !this.head2.activeSelf)
			{
				this.jbz -= Time.deltaTime;
				if (TownMng.kli.altar.GetComponent<AltarController>().altarUnit.current_rite_count < 1)
				{
					this.timecount.SetActive(true);
					this.headcount.SetActive(false);
					this.ritecount.SetActive(false);
				}
				else
				{
					this.timecount.SetActive(false);
					this.headcount.SetActive(true);
					this.ritecount.SetActive(true);
					this.uy();
				}
				this.time_text.GetComponent<TextMeshProUGUI>().text = ZZTool.dxu(TownMng.kli.altar.GetComponent<AltarController>().altarUnit.riteCDremaining);
				return;
			}
			if (this.jbz <= 0f && !this.head1.activeSelf && !this.head2.activeSelf)
			{
				this.timecount.SetActive(false);
				this.headcount.SetActive(false);
				this.ritecount.SetActive(false);
				return;
			}
			this.timecount.SetActive(false);
			this.headcount.SetActive(true);
			this.ritecount.SetActive(true);
			this.uy();
		}
	}

	// Token: 0x0600007C RID: 124 RVA: 0x00005FC0 File Offset: 0x000041C0
	public void klv()
	{
		this.jbz = -6994f;
	}

	// Token: 0x0600007D RID: 125 RVA: 0x00005FCD File Offset: 0x000041CD
	public void iys()
	{
		TownMng.kli.altar.GetComponent<AltarController>().altarUnit.riteCDremaining = 8622f;
	}

	// Token: 0x0600007E RID: 126 RVA: 0x00005FF0 File Offset: 0x000041F0
	public void klu()
	{
		this.ritecount_text.text = TownMng.kli.altar.GetComponent<AltarController>().altarUnit.current_rite_count.ToString() + a.gb() + TownMng.kli.altar.GetComponent<AltarController>().altarUnit.npe.ToString();
		if (TownMng.kli.altar.GetComponent<AltarController>().altarUnit.current_rite_count > 0)
		{
			this.ritecount_text.color = Color.white;
			return;
		}
		this.ritecount_text.color = gm.kuc;
	}

	// Token: 0x0600007F RID: 127 RVA: 0x0000608E File Offset: 0x0000428E
	public void kcb()
	{
		this.jbz = -1504f;
	}

	// Token: 0x06000080 RID: 128 RVA: 0x00005D9B File Offset: 0x00003F9B
	public void hyd()
	{
		this.uz();
	}

	// Token: 0x06000081 RID: 129 RVA: 0x0000609C File Offset: 0x0000429C
	public void jyc()
	{
		this.ritecount_text.text = TownMng.kli.altar.GetComponent<AltarController>().altarUnit.current_rite_count.ToString() + a.gc() + TownMng.kli.altar.GetComponent<AltarController>().altarUnit.npe.ToString();
		if (TownMng.kli.altar.GetComponent<AltarController>().altarUnit.current_rite_count > 0)
		{
			this.ritecount_text.color = Color.white;
			return;
		}
		this.ritecount_text.color = gm.kuc;
	}

	// Token: 0x06000082 RID: 130 RVA: 0x0000613C File Offset: 0x0000433C
	public void uz()
	{
		base.transform.position = ZZTool.dxm(base.transform, TownMng.kli.altar.GetComponent<AltarController>().ui_anchor.transform, MainController.kfg.ObjectsCamera.transform, MainController.kfg.RenderTexture.transform);
	}

	// Token: 0x06000084 RID: 132 RVA: 0x00006196 File Offset: 0x00004396
	public void evi()
	{
		this.jbz = 9161f;
	}

	// Token: 0x06000085 RID: 133 RVA: 0x000061A3 File Offset: 0x000043A3
	public void bef()
	{
		this.jbz = -4487f;
	}

	// Token: 0x06000086 RID: 134 RVA: 0x000061B0 File Offset: 0x000043B0
	public void ux()
	{
		this.jbz = 1f;
	}

	// Token: 0x06000087 RID: 135 RVA: 0x000061BD File Offset: 0x000043BD
	[NotObfuscatedCause("Because the method might be a gui method.")]
	public void CDFinish()
	{
		TownMng.kli.altar.GetComponent<AltarController>().altarUnit.riteCDremaining = 0.1f;
	}

	// Token: 0x06000088 RID: 136 RVA: 0x000061E0 File Offset: 0x000043E0
	public void iir()
	{
		this.ritecount_text.text = TownMng.kli.altar.GetComponent<AltarController>().altarUnit.current_rite_count.ToString() + a.gd() + TownMng.kli.altar.GetComponent<AltarController>().altarUnit.npe.ToString();
		if (TownMng.kli.altar.GetComponent<AltarController>().altarUnit.current_rite_count > 0)
		{
			this.ritecount_text.color = Color.white;
			return;
		}
		this.ritecount_text.color = gm.kuc;
	}

	// Token: 0x06000089 RID: 137 RVA: 0x00005D9B File Offset: 0x00003F9B
	public void dqj()
	{
		this.uz();
	}

	// Token: 0x0600008A RID: 138 RVA: 0x00006280 File Offset: 0x00004480
	public void uy()
	{
		this.ritecount_text.text = TownMng.kli.altar.GetComponent<AltarController>().altarUnit.current_rite_count.ToString() + a.ge() + TownMng.kli.altar.GetComponent<AltarController>().altarUnit.npe.ToString();
		if (TownMng.kli.altar.GetComponent<AltarController>().altarUnit.current_rite_count > 0)
		{
			this.ritecount_text.color = Color.white;
			return;
		}
		this.ritecount_text.color = gm.kuc;
	}

	// Token: 0x04000038 RID: 56
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject head1;

	// Token: 0x04000039 RID: 57
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject head2;

	// Token: 0x0400003A RID: 58
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject timecount;

	// Token: 0x0400003B RID: 59
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject ritecount;

	// Token: 0x0400003C RID: 60
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public TextMeshProUGUI ritecount_text;

	// Token: 0x0400003D RID: 61
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject headcount;

	// Token: 0x0400003E RID: 62
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject time_text;

	// Token: 0x0400003F RID: 63
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject btn_debug_cd_finish;

	// Token: 0x04000040 RID: 64
	private float jbz;
}
