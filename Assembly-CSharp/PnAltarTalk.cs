using System;
using System.Collections;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x02000207 RID: 519
[NotObfuscatedCause("Class: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[NotObfuscatedCause("Namespace: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
public class PnAltarTalk : MonoBehaviour
{
	// Token: 0x06002ABF RID: 10943 RVA: 0x00152C28 File Offset: 0x00150E28
	public void ele(string a)
	{
		this.ldb = a;
		this.lcx = 0;
		MainController.kfg.i18N_Controller.dhb(this.talk_msg_text);
		if (base.gameObject.activeInHierarchy)
		{
			this.ldd = true;
			this.lde = 0;
			this.ldf = 0f;
			this.lcz.text = a.s();
			this.lcz.ForceMeshUpdate(false, false);
		}
	}

	// Token: 0x06002AC0 RID: 10944 RVA: 0x00152C9C File Offset: 0x00150E9C
	private void jzw()
	{
		int lineCount = this.talk_msg_text.GetComponent<TextMeshProUGUI>().textInfo.lineCount;
		if (lineCount > this.lcx)
		{
			this.elg(-3745f);
			this.lcx = lineCount;
		}
	}

	// Token: 0x06002AC1 RID: 10945 RVA: 0x00152CDC File Offset: 0x00150EDC
	private void elh()
	{
		if (this.bg != null)
		{
			RectTransform component = this.bg.GetComponent<RectTransform>();
			Vector2 anchoredPosition = component.anchoredPosition;
			anchoredPosition.y = this.lcw;
			component.anchoredPosition = anchoredPosition;
			this.lcx = 0;
		}
	}

	// Token: 0x06002AC2 RID: 10946 RVA: 0x00152D23 File Offset: 0x00150F23
	public void elj()
	{
		base.gameObject.SetActive(true);
		base.transform.Find(a.uhn()).gameObject.SetActive(true);
	}

	// Token: 0x06002AC3 RID: 10947 RVA: 0x00152D4C File Offset: 0x00150F4C
	private IEnumerator lrc()
	{
		this.talk_msg_text.GetComponent<TextMeshProUGUI>().text = a.bl();
		RectTransform component = this.bg.GetComponent<RectTransform>();
		component.sizeDelta = new Vector2(component.sizeDelta.x, 0f);
		Canvas.ForceUpdateCanvases();
		LayoutRebuilder.ForceRebuildLayoutImmediate(this.bg.GetComponent<RectTransform>());
		yield return null;
		base.transform.Find(a.uhn()).gameObject.SetActive(false);
		base.gameObject.SetActive(false);
		this.isTalking = false;
		this.elh();
		if (this.onDialogueEnd != null)
		{
			this.onDialogueEnd();
		}
		yield break;
	}

	// Token: 0x06002AC4 RID: 10948 RVA: 0x00152D5C File Offset: 0x00150F5C
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	public void LateUpdate()
	{
		this.eli();
		if (this.ldd && !string.IsNullOrEmpty(this.ldb))
		{
			this.ldf += Time.deltaTime;
			if (this.ldf >= this.typeSpeed)
			{
				this.ldf -= this.typeSpeed;
				if (this.lde < this.ldb.Length)
				{
					TextMeshProUGUI component = this.talk_msg_text.GetComponent<TextMeshProUGUI>();
					component.text += this.ldb[this.lde].ToString();
					this.lde++;
				}
				else if (this.lde == this.ldb.Length)
				{
					TextMeshProUGUI component2 = this.talk_msg_text.GetComponent<TextMeshProUGUI>();
					component2.text += a.bl();
					this.lde++;
					this.ldd = false;
				}
				else
				{
					this.ldd = false;
				}
				this.lcz.ForceMeshUpdate(false, false);
				this.elf();
				Canvas.ForceUpdateCanvases();
				LayoutRebuilder.ForceRebuildLayoutImmediate(this.talk_msg_text.transform.parent.GetComponent<RectTransform>());
			}
		}
	}

	// Token: 0x06002AC5 RID: 10949 RVA: 0x00152E9C File Offset: 0x0015109C
	public void cgf(string a)
	{
		this.ldb = a;
		this.lcx = 0;
		MainController.kfg.i18N_Controller.dhb(this.talk_msg_text);
		if (base.gameObject.activeInHierarchy)
		{
			this.ldd = true;
			this.lde = 0;
			this.ldf = -4437f;
			this.lcz.text = a.uxb();
			this.lcz.ForceMeshUpdate(false, false);
		}
	}

	// Token: 0x06002AC6 RID: 10950 RVA: 0x00152F10 File Offset: 0x00151110
	private void jse()
	{
		if (this.bg != null)
		{
			RectTransform component = this.bg.GetComponent<RectTransform>();
			Vector2 anchoredPosition = component.anchoredPosition;
			anchoredPosition.y = this.lcw;
			component.anchoredPosition = anchoredPosition;
			this.lcx = 0;
		}
	}

	// Token: 0x06002AC7 RID: 10951 RVA: 0x00152F58 File Offset: 0x00151158
	public void gij()
	{
		this.talk_msg_text.GetComponent<TextMeshProUGUI>().text = a.uxc();
		RectTransform component = this.bg.GetComponent<RectTransform>();
		component.sizeDelta = new Vector2(component.sizeDelta.x, -9576f);
		Canvas.ForceUpdateCanvases();
		LayoutRebuilder.ForceRebuildLayoutImmediate(this.bg.GetComponent<RectTransform>());
		base.transform.Find(a.uxd()).gameObject.SetActive(false);
		base.gameObject.SetActive(false);
		this.isTalking = false;
		this.elh();
		if (this.onDialogueEnd != null)
		{
			this.onDialogueEnd();
		}
	}

	// Token: 0x06002AC8 RID: 10952 RVA: 0x00152FFB File Offset: 0x001511FB
	public void clt()
	{
		base.gameObject.SetActive(true);
		base.transform.Find(a.uxe()).gameObject.SetActive(true);
	}

	// Token: 0x06002AC9 RID: 10953 RVA: 0x00153024 File Offset: 0x00151224
	private void ehh()
	{
		int lineCount = this.talk_msg_text.GetComponent<TextMeshProUGUI>().textInfo.lineCount;
		if (lineCount > this.lcx)
		{
			this.elg(8371f);
			this.lcx = lineCount;
		}
	}

	// Token: 0x06002ACA RID: 10954 RVA: 0x00153064 File Offset: 0x00151264
	public void jyh(float a, string b, Color c = default(Color), bool d = false, bool e = false)
	{
		if (!this.lcy && this.bg != null)
		{
			this.lcw = this.bg.GetComponent<RectTransform>().anchoredPosition.y;
			this.lcy = true;
		}
		if (!UIController.oac.pnSetting.GetComponent<PnSetting>().settingData.altarHint)
		{
			return;
		}
		if (!MainController.kfg.canvas.transform.Find(a.uxf()).gameObject.activeSelf)
		{
			return;
		}
		base.CancelInvoke(a.uxg());
		this.elc();
		this.elh();
		base.gameObject.SetActive(true);
		this.talk_msg_text.GetComponent<TextMeshProUGUI>().color = ((c == default(Color)) ? gm.kuq : c);
		this.ele(b);
		this.lda = (float)this.ldb.Length * this.typeSpeed + a;
		this.isTalking = true;
		base.Invoke(a.uxh(), this.lda);
		if (d)
		{
			gi.dtl(this.talk_msg_text.transform.parent.gameObject, a.uxi());
		}
		if (e)
		{
			this.icon_tutorial.SetActive(true);
			return;
		}
		this.icon_tutorial.SetActive(false);
	}

	// Token: 0x06002ACB RID: 10955 RVA: 0x001531B4 File Offset: 0x001513B4
	public void elc()
	{
		this.talk_msg_text.GetComponent<TextMeshProUGUI>().text = a.bl();
		RectTransform component = this.bg.GetComponent<RectTransform>();
		component.sizeDelta = new Vector2(component.sizeDelta.x, 0f);
		Canvas.ForceUpdateCanvases();
		LayoutRebuilder.ForceRebuildLayoutImmediate(this.bg.GetComponent<RectTransform>());
		base.transform.Find(a.uhn()).gameObject.SetActive(false);
		base.gameObject.SetActive(false);
		this.isTalking = false;
		this.elh();
		if (this.onDialogueEnd != null)
		{
			this.onDialogueEnd();
		}
	}

	// Token: 0x06002ACC RID: 10956 RVA: 0x00153257 File Offset: 0x00151457
	public void elm()
	{
		base.CancelInvoke(a.uxj());
		Debug.Log(a.uxk());
	}

	// Token: 0x06002ACD RID: 10957 RVA: 0x00153270 File Offset: 0x00151470
	private void dde()
	{
		if (this.bg != null)
		{
			this.lcw = this.bg.GetComponent<RectTransform>().anchoredPosition.y;
			this.lcy = true;
		}
		this.lcz = this.talk_msg_text.GetComponent<TextMeshProUGUI>();
	}

	// Token: 0x06002ACE RID: 10958 RVA: 0x001532C0 File Offset: 0x001514C0
	public void dru()
	{
		this.eli();
		if (this.ldd && !string.IsNullOrEmpty(this.ldb))
		{
			this.ldf += Time.deltaTime;
			if (this.ldf >= this.typeSpeed)
			{
				this.ldf -= this.typeSpeed;
				if (this.lde < this.ldb.Length)
				{
					TextMeshProUGUI component = this.talk_msg_text.GetComponent<TextMeshProUGUI>();
					component.text += this.ldb[this.lde].ToString();
					this.lde++;
				}
				else if (this.lde == this.ldb.Length)
				{
					TextMeshProUGUI component2 = this.talk_msg_text.GetComponent<TextMeshProUGUI>();
					component2.text += a.uxl();
					this.lde++;
					this.ldd = false;
				}
				else
				{
					this.ldd = false;
				}
				this.lcz.ForceMeshUpdate(false, false);
				this.elf();
				Canvas.ForceUpdateCanvases();
				LayoutRebuilder.ForceRebuildLayoutImmediate(this.talk_msg_text.transform.parent.GetComponent<RectTransform>());
			}
		}
	}

	// Token: 0x06002ACF RID: 10959 RVA: 0x00153400 File Offset: 0x00151600
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Awake()
	{
		if (this.bg != null)
		{
			this.lcw = this.bg.GetComponent<RectTransform>().anchoredPosition.y;
			this.lcy = true;
		}
		this.lcz = this.talk_msg_text.GetComponent<TextMeshProUGUI>();
	}

	// Token: 0x06002AD0 RID: 10960 RVA: 0x00153450 File Offset: 0x00151650
	public void npp(string a)
	{
		this.elb(-3427f, a, default(Color), false, false);
	}

	// Token: 0x06002AD1 RID: 10961 RVA: 0x00153474 File Offset: 0x00151674
	public void lmn(float a, string b, Color c = default(Color), bool d = false, bool e = false)
	{
		if (!this.lcy && this.bg != null)
		{
			this.lcw = this.bg.GetComponent<RectTransform>().anchoredPosition.y;
			this.lcy = true;
		}
		if (!UIController.oac.pnSetting.GetComponent<PnSetting>().settingData.altarHint)
		{
			return;
		}
		if (!MainController.kfg.canvas.transform.Find(a.uxm()).gameObject.activeSelf)
		{
			return;
		}
		base.CancelInvoke(a.uxn());
		this.elc();
		this.elh();
		base.gameObject.SetActive(true);
		this.talk_msg_text.GetComponent<TextMeshProUGUI>().color = ((c == default(Color)) ? gm.kuq : c);
		this.ele(b);
		this.lda = (float)this.ldb.Length * this.typeSpeed + a;
		this.isTalking = true;
		base.Invoke(a.uxo(), this.lda);
		if (d)
		{
			gi.dtl(this.talk_msg_text.transform.parent.gameObject, a.uxp());
		}
		if (e)
		{
			this.icon_tutorial.SetActive(true);
			return;
		}
		this.icon_tutorial.SetActive(false);
	}

	// Token: 0x06002AD2 RID: 10962 RVA: 0x001535C4 File Offset: 0x001517C4
	public void elb(float a, string b, Color c = default(Color), bool d = false, bool e = false)
	{
		if (!this.lcy && this.bg != null)
		{
			this.lcw = this.bg.GetComponent<RectTransform>().anchoredPosition.y;
			this.lcy = true;
		}
		if (!UIController.oac.pnSetting.GetComponent<PnSetting>().settingData.altarHint)
		{
			return;
		}
		if (!MainController.kfg.canvas.transform.Find(a.uxq()).gameObject.activeSelf)
		{
			return;
		}
		base.CancelInvoke(a.uxj());
		this.elc();
		this.elh();
		base.gameObject.SetActive(true);
		this.talk_msg_text.GetComponent<TextMeshProUGUI>().color = ((c == default(Color)) ? gm.kuq : c);
		this.ele(b);
		this.lda = (float)this.ldb.Length * this.typeSpeed + a;
		this.isTalking = true;
		base.Invoke(a.uxj(), this.lda);
		if (d)
		{
			gi.dtl(this.talk_msg_text.transform.parent.gameObject, a.mxz());
		}
		if (e)
		{
			this.icon_tutorial.SetActive(true);
			return;
		}
		this.icon_tutorial.SetActive(false);
	}

	// Token: 0x06002AD3 RID: 10963 RVA: 0x00153714 File Offset: 0x00151914
	private void oox(float a)
	{
		RectTransform component = this.bg.GetComponent<RectTransform>();
		Vector2 anchoredPosition = component.anchoredPosition;
		anchoredPosition.y += a;
		component.anchoredPosition = anchoredPosition;
	}

	// Token: 0x06002AD4 RID: 10964 RVA: 0x00153748 File Offset: 0x00151948
	public void elk()
	{
		base.CancelInvoke(a.uxj());
		this.talk_msg_text.GetComponent<TextMeshProUGUI>().text = a.s();
		base.transform.Find(a.uhn()).gameObject.SetActive(false);
		base.gameObject.SetActive(false);
		this.isTalking = false;
		this.elh();
	}

	// Token: 0x06002AD5 RID: 10965 RVA: 0x001537AC File Offset: 0x001519AC
	private void ibg()
	{
		int lineCount = this.talk_msg_text.GetComponent<TextMeshProUGUI>().textInfo.lineCount;
		if (lineCount > this.lcx)
		{
			this.elg(83f);
			this.lcx = lineCount;
		}
	}

	// Token: 0x06002AD6 RID: 10966 RVA: 0x001537EC File Offset: 0x001519EC
	public void nrp()
	{
		this.talk_msg_text.GetComponent<TextMeshProUGUI>().text = a.uxr();
		RectTransform component = this.bg.GetComponent<RectTransform>();
		component.sizeDelta = new Vector2(component.sizeDelta.x, -3075f);
		Canvas.ForceUpdateCanvases();
		LayoutRebuilder.ForceRebuildLayoutImmediate(this.bg.GetComponent<RectTransform>());
		base.transform.Find(a.uxs()).gameObject.SetActive(false);
		base.gameObject.SetActive(false);
		this.isTalking = false;
		this.elh();
		if (this.onDialogueEnd != null)
		{
			this.onDialogueEnd();
		}
	}

	// Token: 0x06002AD7 RID: 10967 RVA: 0x00153890 File Offset: 0x00151A90
	public void ihf()
	{
		this.eli();
		if (this.ldd && !string.IsNullOrEmpty(this.ldb))
		{
			this.ldf += Time.deltaTime;
			if (this.ldf >= this.typeSpeed)
			{
				this.ldf -= this.typeSpeed;
				if (this.lde < this.ldb.Length)
				{
					TextMeshProUGUI component = this.talk_msg_text.GetComponent<TextMeshProUGUI>();
					component.text += this.ldb[this.lde].ToString();
					this.lde++;
				}
				else if (this.lde == this.ldb.Length)
				{
					TextMeshProUGUI component2 = this.talk_msg_text.GetComponent<TextMeshProUGUI>();
					component2.text += a.uxt();
					this.lde++;
					this.ldd = false;
				}
				else
				{
					this.ldd = false;
				}
				this.lcz.ForceMeshUpdate(false, false);
				this.elf();
				Canvas.ForceUpdateCanvases();
				LayoutRebuilder.ForceRebuildLayoutImmediate(this.talk_msg_text.transform.parent.GetComponent<RectTransform>());
			}
		}
	}

	// Token: 0x06002AD8 RID: 10968 RVA: 0x001539D0 File Offset: 0x00151BD0
	private void esu()
	{
		if (this.bg != null)
		{
			this.lcw = this.bg.GetComponent<RectTransform>().anchoredPosition.y;
			this.lcy = true;
		}
		this.lcz = this.talk_msg_text.GetComponent<TextMeshProUGUI>();
	}

	// Token: 0x06002AD9 RID: 10969 RVA: 0x00152D4C File Offset: 0x00150F4C
	private IEnumerator eld()
	{
		this.talk_msg_text.GetComponent<TextMeshProUGUI>().text = a.bl();
		RectTransform component = this.bg.GetComponent<RectTransform>();
		component.sizeDelta = new Vector2(component.sizeDelta.x, 0f);
		Canvas.ForceUpdateCanvases();
		LayoutRebuilder.ForceRebuildLayoutImmediate(this.bg.GetComponent<RectTransform>());
		yield return null;
		base.transform.Find(a.uhn()).gameObject.SetActive(false);
		base.gameObject.SetActive(false);
		this.isTalking = false;
		this.elh();
		if (this.onDialogueEnd != null)
		{
			this.onDialogueEnd();
		}
		yield break;
	}

	// Token: 0x06002ADA RID: 10970 RVA: 0x00153A20 File Offset: 0x00151C20
	public void ell(string a)
	{
		this.elb(2f, a, default(Color), false, false);
	}

	// Token: 0x06002ADB RID: 10971 RVA: 0x00153A44 File Offset: 0x00151C44
	public void lmi()
	{
		base.CancelInvoke(a.uxu());
		this.talk_msg_text.GetComponent<TextMeshProUGUI>().text = a.uxv();
		base.transform.Find(a.uxw()).gameObject.SetActive(false);
		base.gameObject.SetActive(false);
		this.isTalking = false;
		this.elh();
	}

	// Token: 0x06002ADC RID: 10972 RVA: 0x00153AA8 File Offset: 0x00151CA8
	public void hsw(float a, string b, Color c = default(Color), bool d = false, bool e = false)
	{
		if (!this.lcy && this.bg != null)
		{
			this.lcw = this.bg.GetComponent<RectTransform>().anchoredPosition.y;
			this.lcy = true;
		}
		if (!UIController.oac.pnSetting.GetComponent<PnSetting>().settingData.altarHint)
		{
			return;
		}
		if (!MainController.kfg.canvas.transform.Find(a.uxx()).gameObject.activeSelf)
		{
			return;
		}
		base.CancelInvoke(a.uxy());
		this.elc();
		this.elh();
		base.gameObject.SetActive(true);
		this.talk_msg_text.GetComponent<TextMeshProUGUI>().color = ((c == default(Color)) ? gm.kuq : c);
		this.ele(b);
		this.lda = (float)this.ldb.Length * this.typeSpeed + a;
		this.isTalking = true;
		base.Invoke(a.uxz(), this.lda);
		if (d)
		{
			gi.dtl(this.talk_msg_text.transform.parent.gameObject, a.uya());
		}
		if (e)
		{
			this.icon_tutorial.SetActive(true);
			return;
		}
		this.icon_tutorial.SetActive(false);
	}

	// Token: 0x06002ADD RID: 10973 RVA: 0x00153BF8 File Offset: 0x00151DF8
	public void eli()
	{
		base.transform.position = ZZTool.dxm(base.transform, TownMng.kli.altar.GetComponent<AltarController>().ui_anchor.transform, MainController.kfg.ObjectsCamera.transform, MainController.kfg.RenderTexture.transform);
		if (!base.transform.Find(a.uhn()).gameObject.activeSelf)
		{
			base.transform.Find(a.uhn()).gameObject.SetActive(true);
		}
	}

	// Token: 0x06002ADE RID: 10974 RVA: 0x00153C8C File Offset: 0x00151E8C
	private void elg(float a)
	{
		RectTransform component = this.bg.GetComponent<RectTransform>();
		Vector2 anchoredPosition = component.anchoredPosition;
		anchoredPosition.y += a;
		component.anchoredPosition = anchoredPosition;
	}

	// Token: 0x06002ADF RID: 10975 RVA: 0x00153CC0 File Offset: 0x00151EC0
	private void mhm()
	{
		int lineCount = this.talk_msg_text.GetComponent<TextMeshProUGUI>().textInfo.lineCount;
		if (lineCount > this.lcx)
		{
			this.elg(6606f);
			this.lcx = lineCount;
		}
	}

	// Token: 0x06002AE0 RID: 10976 RVA: 0x00153D00 File Offset: 0x00151F00
	private void elf()
	{
		int lineCount = this.talk_msg_text.GetComponent<TextMeshProUGUI>().textInfo.lineCount;
		if (lineCount > this.lcx)
		{
			this.elg(5.6f);
			this.lcx = lineCount;
		}
	}

	// Token: 0x06002AE1 RID: 10977 RVA: 0x00153D40 File Offset: 0x00151F40
	public void cog()
	{
		base.CancelInvoke(a.uyb());
		this.talk_msg_text.GetComponent<TextMeshProUGUI>().text = a.uyc();
		base.transform.Find(a.uyd()).gameObject.SetActive(false);
		base.gameObject.SetActive(false);
		this.isTalking = false;
		this.elh();
	}

	// Token: 0x06002AE2 RID: 10978 RVA: 0x00153DA4 File Offset: 0x00151FA4
	public void jrf()
	{
		base.CancelInvoke(a.uye());
		this.talk_msg_text.GetComponent<TextMeshProUGUI>().text = a.uyf();
		base.transform.Find(a.uyg()).gameObject.SetActive(false);
		base.gameObject.SetActive(false);
		this.isTalking = false;
		this.elh();
	}

	// Token: 0x06002AE3 RID: 10979 RVA: 0x00153E08 File Offset: 0x00152008
	private void olx(float a)
	{
		RectTransform component = this.bg.GetComponent<RectTransform>();
		Vector2 anchoredPosition = component.anchoredPosition;
		anchoredPosition.y += a;
		component.anchoredPosition = anchoredPosition;
	}

	// Token: 0x06002AE5 RID: 10981 RVA: 0x00153E4C File Offset: 0x0015204C
	public void ebc()
	{
		base.CancelInvoke(a.uyh());
		this.talk_msg_text.GetComponent<TextMeshProUGUI>().text = a.uyi();
		base.transform.Find(a.uyj()).gameObject.SetActive(false);
		base.gameObject.SetActive(false);
		this.isTalking = false;
		this.elh();
	}

	// Token: 0x06002AE6 RID: 10982 RVA: 0x00153EB0 File Offset: 0x001520B0
	public void ln(string a)
	{
		this.elb(5037f, a, default(Color), false, false);
	}

	// Token: 0x06002AE7 RID: 10983 RVA: 0x00153ED4 File Offset: 0x001520D4
	[NotObfuscatedCause("Because the method might be a gui method.")]
	[NotObfuscatedCause("Because the method might be a method called through reflection.")]
	public void ClosePanel()
	{
		this.elc();
	}

	// Token: 0x04000C18 RID: 3096
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject talk_msg_text;

	// Token: 0x04000C19 RID: 3097
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject icon_tutorial;

	// Token: 0x04000C1A RID: 3098
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject bg;

	// Token: 0x04000C1B RID: 3099
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public bool isTalking;

	// Token: 0x04000C1C RID: 3100
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Action onDialogueEnd;

	// Token: 0x04000C1D RID: 3101
	private float lcw;

	// Token: 0x04000C1E RID: 3102
	private int lcx;

	// Token: 0x04000C1F RID: 3103
	private bool lcy;

	// Token: 0x04000C20 RID: 3104
	private TextMeshProUGUI lcz;

	// Token: 0x04000C21 RID: 3105
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float typeSpeed = 0.05f;

	// Token: 0x04000C22 RID: 3106
	private float lda;

	// Token: 0x04000C23 RID: 3107
	private string ldb;

	// Token: 0x04000C24 RID: 3108
	private Coroutine ldc;

	// Token: 0x04000C25 RID: 3109
	private bool ldd;

	// Token: 0x04000C26 RID: 3110
	private int lde;

	// Token: 0x04000C27 RID: 3111
	private float ldf;
}
