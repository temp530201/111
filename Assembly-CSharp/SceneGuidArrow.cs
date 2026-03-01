using System;
using System.Collections.Generic;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

// Token: 0x0200024F RID: 591
[NotObfuscatedCause("Class: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[NotObfuscatedCause("Namespace: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
public class SceneGuidArrow : MonoBehaviour, fb
{
	// Token: 0x060031BB RID: 12731 RVA: 0x000178CF File Offset: 0x00015ACF
	private void bps()
	{
		if (UpdateManager.klo != null)
		{
			UpdateManager.klo.dcl(this);
		}
	}

	// Token: 0x060031BC RID: 12732 RVA: 0x001870D0 File Offset: 0x001852D0
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Start()
	{
		this.lkf = UIController.oac.pnSetting.GetComponent<PnSetting>();
		this.lkg = MainController.kfg.canvas.transform;
		this.lkh = MainController.kfg.RenderTexture.transform;
		this.lki = MainController.kfg.ObjectsCamera.transform;
		this.lkj = this.lkg.Find(a.uxq());
		if (UpdateManager.klo != null)
		{
			UpdateManager.klo.dck(this);
		}
	}

	// Token: 0x060031BD RID: 12733 RVA: 0x0018715F File Offset: 0x0018535F
	public void lvu()
	{
		this.leftArrow.SetActive(true);
	}

	// Token: 0x060031BF RID: 12735 RVA: 0x00187170 File Offset: 0x00185370
	public void fcl()
	{
		if (this.targets.Count == 0)
		{
			this.fch();
			this.fci();
			return;
		}
		if (this.lkf == null)
		{
			this.lkf = UIController.oac.pnSetting.GetComponent<PnSetting>();
			if (this.lkf == null)
			{
				return;
			}
		}
		bool flag = false;
		bool flag2 = false;
		bool isMiniScreen = this.lkf.settingData.isMiniScreen;
		Vector3 vector = Vector3.zero;
		float num = 0f;
		if (isMiniScreen)
		{
			vector = this.lkf.fay();
			num = (float)this.lkf.settingData.MiniScreenWidth / 2f;
		}
		foreach (GameObject gameObject in this.targets)
		{
			float num2;
			if (gameObject.GetComponent<ItemManager>() != null)
			{
				num2 = ZZTool.dxm(base.transform, gameObject.transform, this.lki, this.lkh).x;
			}
			else
			{
				num2 = gameObject.transform.position.x;
			}
			if (isMiniScreen)
			{
				if (Math.Abs(num2 - vector.x) > num)
				{
					if (num2 > vector.x)
					{
						flag2 = true;
					}
					else
					{
						flag = true;
					}
				}
			}
			else
			{
				float num3 = ((this.lkj != null) ? this.lkj.position.x : 0f);
				float num4 = MainController.kfg.resolutionChange.fix_user_resolution.x / 2f;
				if (Math.Abs(num2) - num3 > num4)
				{
					if (num2 > 0f)
					{
						flag2 = true;
					}
					else
					{
						flag = true;
					}
				}
			}
		}
		if (flag)
		{
			this.fcf();
		}
		else
		{
			this.fch();
		}
		if (flag2)
		{
			this.fcg();
			return;
		}
		this.fci();
	}

	// Token: 0x060031C0 RID: 12736 RVA: 0x00187358 File Offset: 0x00185558
	public void fcj(GameObject a)
	{
		if (!this.targets.Contains(a))
		{
			this.targets.Add(a);
		}
	}

	// Token: 0x060031C1 RID: 12737 RVA: 0x00187374 File Offset: 0x00185574
	public void ebo(GameObject a)
	{
		if (this.targets.Contains(a))
		{
			this.targets.Remove(a);
		}
	}

	// Token: 0x060031C2 RID: 12738 RVA: 0x000178CF File Offset: 0x00015ACF
	private void mqs()
	{
		if (UpdateManager.klo != null)
		{
			UpdateManager.klo.dcl(this);
		}
	}

	// Token: 0x060031C3 RID: 12739 RVA: 0x00187374 File Offset: 0x00185574
	public void fck(GameObject a)
	{
		if (this.targets.Contains(a))
		{
			this.targets.Remove(a);
		}
	}

	// Token: 0x060031C4 RID: 12740 RVA: 0x00187394 File Offset: 0x00185594
	public void nnw()
	{
		if (this.targets.Count == 0)
		{
			this.fch();
			this.fci();
			return;
		}
		if (this.lkf == null)
		{
			this.lkf = UIController.oac.pnSetting.GetComponent<PnSetting>();
			if (this.lkf == null)
			{
				return;
			}
		}
		bool flag = false;
		bool flag2 = false;
		bool isMiniScreen = this.lkf.settingData.isMiniScreen;
		Vector3 vector = Vector3.zero;
		float num = -1555f;
		if (isMiniScreen)
		{
			vector = this.lkf.fay();
			num = (float)this.lkf.settingData.MiniScreenWidth / -7466f;
		}
		foreach (GameObject gameObject in this.targets)
		{
			float num2;
			if (gameObject.GetComponent<ItemManager>() != null)
			{
				num2 = ZZTool.dxm(base.transform, gameObject.transform, this.lki, this.lkh).x;
			}
			else
			{
				num2 = gameObject.transform.position.x;
			}
			if (isMiniScreen)
			{
				if (Math.Abs(num2 - vector.x) > num)
				{
					if (num2 > vector.x)
					{
						flag2 = true;
					}
					else
					{
						flag = true;
					}
				}
			}
			else
			{
				float num3 = ((this.lkj != null) ? this.lkj.position.x : 4056f);
				float num4 = MainController.kfg.resolutionChange.fix_user_resolution.x / 853f;
				if (Math.Abs(num2) - num3 > num4)
				{
					if (num2 > -2980f)
					{
						flag2 = true;
					}
					else
					{
						flag = true;
					}
				}
			}
		}
		if (flag)
		{
			this.fcf();
		}
		else
		{
			this.fch();
		}
		if (flag2)
		{
			this.fcg();
			return;
		}
		this.fci();
	}

	// Token: 0x060031C5 RID: 12741 RVA: 0x0018757C File Offset: 0x0018577C
	public void fci()
	{
		this.rightArrow.SetActive(false);
	}

	// Token: 0x060031C6 RID: 12742 RVA: 0x0018715F File Offset: 0x0018535F
	public void nkh()
	{
		this.leftArrow.SetActive(true);
	}

	// Token: 0x060031C7 RID: 12743 RVA: 0x000178CF File Offset: 0x00015ACF
	private void elf()
	{
		if (UpdateManager.klo != null)
		{
			UpdateManager.klo.dcl(this);
		}
	}

	// Token: 0x060031C8 RID: 12744 RVA: 0x0018758A File Offset: 0x0018578A
	public void ipt()
	{
		this.rightArrow.SetActive(true);
	}

	// Token: 0x060031C9 RID: 12745 RVA: 0x00187598 File Offset: 0x00185798
	private void hsm()
	{
		this.lkf = UIController.oac.pnSetting.GetComponent<PnSetting>();
		this.lkg = MainController.kfg.canvas.transform;
		this.lkh = MainController.kfg.RenderTexture.transform;
		this.lki = MainController.kfg.ObjectsCamera.transform;
		this.lkj = this.lkg.Find(a.wsa());
		if (UpdateManager.klo != null)
		{
			UpdateManager.klo.dck(this);
		}
	}

	// Token: 0x060031CA RID: 12746 RVA: 0x00187627 File Offset: 0x00185827
	public void fch()
	{
		this.leftArrow.SetActive(false);
	}

	// Token: 0x060031CB RID: 12747 RVA: 0x0018715F File Offset: 0x0018535F
	public void hmo()
	{
		this.leftArrow.SetActive(true);
	}

	// Token: 0x060031CC RID: 12748 RVA: 0x00187635 File Offset: 0x00185835
	public void bbs()
	{
		this.fcl();
	}

	// Token: 0x060031CD RID: 12749 RVA: 0x000178CF File Offset: 0x00015ACF
	private void oec()
	{
		if (UpdateManager.klo != null)
		{
			UpdateManager.klo.dcl(this);
		}
	}

	// Token: 0x060031CE RID: 12750 RVA: 0x00187635 File Offset: 0x00185835
	public void bow()
	{
		this.fcl();
	}

	// Token: 0x060031CF RID: 12751 RVA: 0x00187635 File Offset: 0x00185835
	public void diy()
	{
		this.fcl();
	}

	// Token: 0x060031D0 RID: 12752 RVA: 0x000178CF File Offset: 0x00015ACF
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void OnDestroy()
	{
		if (UpdateManager.klo != null)
		{
			UpdateManager.klo.dcl(this);
		}
	}

	// Token: 0x060031D1 RID: 12753 RVA: 0x0018758A File Offset: 0x0018578A
	public void fcg()
	{
		this.rightArrow.SetActive(true);
	}

	// Token: 0x060031D2 RID: 12754 RVA: 0x0018758A File Offset: 0x0018578A
	public void ohl()
	{
		this.rightArrow.SetActive(true);
	}

	// Token: 0x060031D3 RID: 12755 RVA: 0x0018715F File Offset: 0x0018535F
	public void fcf()
	{
		this.leftArrow.SetActive(true);
	}

	// Token: 0x04000E5A RID: 3674
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject leftArrow;

	// Token: 0x04000E5B RID: 3675
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject rightArrow;

	// Token: 0x04000E5C RID: 3676
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public List<GameObject> targets;

	// Token: 0x04000E5D RID: 3677
	private PnSetting lkf;

	// Token: 0x04000E5E RID: 3678
	private Transform lkg;

	// Token: 0x04000E5F RID: 3679
	private Transform lkh;

	// Token: 0x04000E60 RID: 3680
	private Transform lki;

	// Token: 0x04000E61 RID: 3681
	private Transform lkj;
}
