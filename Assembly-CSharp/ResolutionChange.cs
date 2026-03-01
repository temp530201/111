using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Experimental.Rendering.Universal;
using UnityEngine.UI;

// Token: 0x0200024E RID: 590
[NotObfuscatedCause("Class: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[NotObfuscatedCause("Namespace: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
public class ResolutionChange : MonoBehaviour
{
	// Token: 0x06003185 RID: 12677 RVA: 0x00183900 File Offset: 0x00181B00
	public void hcc()
	{
		Vector3 vector = this.rawImage.GetComponent<RectTransform>().anchoredPosition - this.rawImage.GetComponent<RectTransform>().sizeDelta / -1778f;
		if (vector.x + (float)(this.ObjectsCamera.GetComponent<PixelPerfectCamera>().refResolutionX / 2) > this.Canvas.GetComponent<RectTransform>().sizeDelta.x / -5887f)
		{
			RectTransform component = this.rawImage.GetComponent<RectTransform>();
			Vector2 anchoredPosition = component.anchoredPosition;
			anchoredPosition.x = this.Canvas.GetComponent<RectTransform>().sizeDelta.x / 1774f - (float)(this.ObjectsCamera.GetComponent<PixelPerfectCamera>().refResolutionX / 2);
			component.anchoredPosition = anchoredPosition;
		}
		if (vector.x - (float)(this.ObjectsCamera.GetComponent<PixelPerfectCamera>().refResolutionX / 2) < -this.Canvas.GetComponent<RectTransform>().sizeDelta.x / -2830f)
		{
			RectTransform component2 = this.rawImage.GetComponent<RectTransform>();
			Vector2 anchoredPosition2 = component2.anchoredPosition;
			anchoredPosition2.x = -this.Canvas.GetComponent<RectTransform>().sizeDelta.x / 8493f + (float)(this.ObjectsCamera.GetComponent<PixelPerfectCamera>().refResolutionX / 2);
			component2.anchoredPosition = anchoredPosition2;
		}
		if (vector.y + (float)(this.ObjectsCamera.GetComponent<PixelPerfectCamera>().refResolutionY / 5) > this.Canvas.GetComponent<RectTransform>().sizeDelta.y)
		{
			RectTransform component3 = this.rawImage.GetComponent<RectTransform>();
			Vector2 anchoredPosition3 = component3.anchoredPosition;
			anchoredPosition3.y = this.Canvas.GetComponent<RectTransform>().sizeDelta.y - (float)(this.ObjectsCamera.GetComponent<PixelPerfectCamera>().refResolutionY / 5);
			component3.anchoredPosition = anchoredPosition3;
		}
		if (vector.y < 3475f)
		{
			RectTransform component4 = this.rawImage.GetComponent<RectTransform>();
			Vector2 anchoredPosition4 = component4.anchoredPosition;
			anchoredPosition4.y = 1278f;
			component4.anchoredPosition = anchoredPosition4;
		}
		UIController.oac.pnSetting.GetComponent<PnSetting>().fax(this.rawImage.GetComponent<RectTransform>().anchoredPosition);
		if (UIController.oac.pnSetting.GetComponent<PnSetting>().settingData.isMiniScreen)
		{
			UIController.oac.pnSetting.GetComponent<PnSetting>().faz(this.rawImage.GetComponent<RectTransform>().anchoredPosition);
		}
	}

	// Token: 0x06003186 RID: 12678 RVA: 0x00183B64 File Offset: 0x00181D64
	public void mzy()
	{
		if (UIController.oac.pnSetting.GetComponent<PnSetting>().settingData.isMiniScreen)
		{
			if ((float)UIController.oac.pnSetting.GetComponent<PnSetting>().settingData.MiniScreenWidth < this.fix_user_resolution.x - 1657f)
			{
				UIController.oac.pnSetting.GetComponent<PnSetting>().settingData.MiniScreenWidth += -83;
			}
			else
			{
				UIController.oac.pnSetting.GetComponent<PnSetting>().settingData.MiniScreenWidth = (int)this.fix_user_resolution.x;
			}
			this.fcc();
		}
	}

	// Token: 0x06003187 RID: 12679 RVA: 0x00183C0C File Offset: 0x00181E0C
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Update()
	{
		if (this.lke && UIController.oac.pnSetting.GetComponent<PnSetting>().settingData.isMiniScreenAnchor)
		{
			this.rawImage.GetComponent<RectTransform>().anchoredPosition = ZZTool.dxk(Input.mousePosition, this.UICamera.GetComponent<Camera>()) + new Vector3(0f, this.Canvas.GetComponent<RectTransform>().sizeDelta.y / 2f);
			Vector3 vector = this.rawImage.GetComponent<RectTransform>().anchoredPosition - this.rawImage.GetComponent<RectTransform>().sizeDelta / 2f;
			if (vector.x + (float)(this.ObjectsCamera.GetComponent<PixelPerfectCamera>().refResolutionX / 2) > this.Canvas.GetComponent<RectTransform>().sizeDelta.x / 2f)
			{
				RectTransform component = this.rawImage.GetComponent<RectTransform>();
				Vector2 anchoredPosition = component.anchoredPosition;
				anchoredPosition.x = this.Canvas.GetComponent<RectTransform>().sizeDelta.x / 2f - (float)(this.ObjectsCamera.GetComponent<PixelPerfectCamera>().refResolutionX / 2);
				component.anchoredPosition = anchoredPosition;
			}
			if (vector.x - (float)(this.ObjectsCamera.GetComponent<PixelPerfectCamera>().refResolutionX / 2) < -this.Canvas.GetComponent<RectTransform>().sizeDelta.x / 2f)
			{
				RectTransform component2 = this.rawImage.GetComponent<RectTransform>();
				Vector2 anchoredPosition2 = component2.anchoredPosition;
				anchoredPosition2.x = -this.Canvas.GetComponent<RectTransform>().sizeDelta.x / 2f + (float)(this.ObjectsCamera.GetComponent<PixelPerfectCamera>().refResolutionX / 2);
				component2.anchoredPosition = anchoredPosition2;
			}
			if (vector.y + (float)(this.ObjectsCamera.GetComponent<PixelPerfectCamera>().refResolutionY / 5) > this.Canvas.GetComponent<RectTransform>().sizeDelta.y)
			{
				RectTransform component3 = this.rawImage.GetComponent<RectTransform>();
				Vector2 anchoredPosition3 = component3.anchoredPosition;
				anchoredPosition3.y = this.Canvas.GetComponent<RectTransform>().sizeDelta.y - (float)(this.ObjectsCamera.GetComponent<PixelPerfectCamera>().refResolutionY / 5);
				component3.anchoredPosition = anchoredPosition3;
			}
			if (vector.y < 0f)
			{
				RectTransform component4 = this.rawImage.GetComponent<RectTransform>();
				Vector2 anchoredPosition4 = component4.anchoredPosition;
				anchoredPosition4.y = 0f;
				component4.anchoredPosition = anchoredPosition4;
			}
		}
	}

	// Token: 0x06003188 RID: 12680 RVA: 0x00183E80 File Offset: 0x00182080
	private Vector2 ghp()
	{
		return new Vector2((float)Screen.currentResolution.width, (float)Screen.currentResolution.height);
	}

	// Token: 0x06003189 RID: 12681 RVA: 0x00183EB0 File Offset: 0x001820B0
	public void fbz()
	{
		UIController.oac.pnSetting.GetComponent<PnSetting>().fat(this.index);
		RectTransform component = MainController.kfg.btnSun.GetComponent<RectTransform>();
		float num = 0f;
		float num2 = 0f;
		if (component != null)
		{
			num = component.anchoredPosition.x / this.Canvas.GetComponent<RectTransform>().sizeDelta.x;
			num2 = component.anchoredPosition.y / this.Canvas.GetComponent<RectTransform>().sizeDelta.y;
		}
		RectTransform component2 = this.rawImage.GetComponent<RectTransform>();
		this.lkc = component2.anchoredPosition.x / this.Canvas.GetComponent<RectTransform>().sizeDelta.x;
		this.lkd = component2.anchoredPosition.y / this.Canvas.GetComponent<RectTransform>().sizeDelta.y;
		bool flag = Screen.width > Screen.height;
		Debug.Log(a.wpp() + (flag ? a.wpr() : a.wpq()));
		Debug.Log(a.wps() + Screen.width.ToString() + a.cvr() + Screen.height.ToString());
		Vector2 vector = this.fbw();
		if (flag)
		{
			this.user_resolution = new Vector2(Mathf.Max(vector.x, vector.y), Mathf.Min(vector.x, vector.y));
		}
		else
		{
			this.user_resolution = new Vector2(Mathf.Min(vector.x, vector.y), Mathf.Max(vector.x, vector.y));
		}
		this.fix_user_resolution = new Vector2(this.user_resolution.x * this.fby(this.index), this.user_resolution.y * this.fby(this.index));
		Debug.Log(a.wpt() + this.fby(this.index).ToString());
		string text = a.wpu();
		Vector2 vector2 = this.user_resolution;
		Debug.Log(text + vector2.ToString());
		string text2 = a.wpv();
		vector2 = this.fix_user_resolution;
		Debug.Log(text2 + vector2.ToString());
		this.UICamera.GetComponent<PixelPerfectCamera>().refResolutionX = (int)this.fix_user_resolution.x;
		this.UICamera.GetComponent<PixelPerfectCamera>().refResolutionY = (int)this.fix_user_resolution.y;
		this.ObjectsCamera.GetComponent<PixelPerfectCamera>().refResolutionX = (int)this.fix_user_resolution.x;
		this.ObjectsCamera.GetComponent<PixelPerfectCamera>().refResolutionY = (int)this.fix_user_resolution.y;
		if (flag)
		{
			this.ObjectsCamera.transform.position = new Vector3(0f, -1084f + this.fix_user_resolution.y / 2f, -800f);
		}
		else
		{
			this.ObjectsCamera.transform.position = new Vector3(0f, -1084f + this.fix_user_resolution.y / 2f, -800f);
		}
		this.Canvas.GetComponent<RectTransform>().sizeDelta = new Vector2(this.fix_user_resolution.x, this.fix_user_resolution.y);
		RenderTexture renderTexture = new RenderTexture((int)this.fix_user_resolution.x, (int)this.fix_user_resolution.y, 24);
		renderTexture.format = RenderTextureFormat.ARGB32;
		renderTexture.filterMode = FilterMode.Point;
		this.ObjectsCamera.GetComponent<Camera>().targetTexture = renderTexture;
		this.rawImage.GetComponent<RawImage>().texture = renderTexture;
		component2.anchoredPosition = new Vector2(this.lkc * this.fix_user_resolution.x, this.lkd * this.fix_user_resolution.y);
		if (MainController.kfg.wallAutoAdapter != null)
		{
			MainController.kfg.wallAutoAdapter.dcv();
		}
		if (MainController.kfg.sceneCamera != null)
		{
			MainController.kfg.sceneCamera.csi();
		}
		float num3 = num * this.fix_user_resolution.x;
		float num4 = num2 * this.fix_user_resolution.y;
		component.anchoredPosition = new Vector2(num3, num4);
		if (PnHeroManager.Instance != null)
		{
			PnHeroManager.Instance.evs();
			PnHeroManager.Instance.evt();
		}
		Debug.Log(a.wpw() + this.fix_user_resolution.x.ToString() + a.cvr() + this.fix_user_resolution.y.ToString());
	}

	// Token: 0x0600318A RID: 12682 RVA: 0x00184364 File Offset: 0x00182564
	[NotObfuscatedCause("Because the method might be a gui method.")]
	public void MinusResolution()
	{
		bool flag = Screen.width > Screen.height;
		if (this.index <= 0f)
		{
			return;
		}
		float num = this.index - 1f;
		if (flag)
		{
			if ((int)(this.user_resolution.x * this.fby(num)) > 3840)
			{
				return;
			}
		}
		else if ((int)(this.user_resolution.y * this.fby(num)) > 3840)
		{
			return;
		}
		this.index = num;
		this.fix_user_resolution = new Vector2(this.user_resolution.x * this.fby(this.index), this.user_resolution.y * this.fby(this.index));
		this.fbz();
		UIController.oac.pnSetting.GetComponent<PnSetting>().fal();
		this.fcc();
		this.fce();
	}

	// Token: 0x0600318B RID: 12683 RVA: 0x0018443C File Offset: 0x0018263C
	[NotObfuscatedCause("Because the method might be a gui method.")]
	public void OnScreenWidthMinus()
	{
		if (UIController.oac.pnSetting.GetComponent<PnSetting>().settingData.isMiniScreen)
		{
			if (UIController.oac.pnSetting.GetComponent<PnSetting>().settingData.MiniScreenWidth > 200)
			{
				UIController.oac.pnSetting.GetComponent<PnSetting>().settingData.MiniScreenWidth -= 100;
				this.ObjectsCamera.GetComponent<PixelPerfectCamera>().refResolutionX = UIController.oac.pnSetting.GetComponent<PnSetting>().settingData.MiniScreenWidth;
			}
			else
			{
				UIController.oac.pnSetting.GetComponent<PnSetting>().settingData.MiniScreenWidth = 200;
			}
			this.fcc();
		}
	}

	// Token: 0x0600318C RID: 12684 RVA: 0x001844F8 File Offset: 0x001826F8
	public void ltl()
	{
		UIController.oac.pnSetting.GetComponent<PnSetting>().fat(this.index);
		RectTransform component = MainController.kfg.btnSun.GetComponent<RectTransform>();
		float num = -7270f;
		float num2 = 4331f;
		if (component != null)
		{
			num = component.anchoredPosition.x / this.Canvas.GetComponent<RectTransform>().sizeDelta.x;
			num2 = component.anchoredPosition.y / this.Canvas.GetComponent<RectTransform>().sizeDelta.y;
		}
		RectTransform component2 = this.rawImage.GetComponent<RectTransform>();
		this.lkc = component2.anchoredPosition.x / this.Canvas.GetComponent<RectTransform>().sizeDelta.x;
		this.lkd = component2.anchoredPosition.y / this.Canvas.GetComponent<RectTransform>().sizeDelta.y;
		bool flag = Screen.width > Screen.height;
		Debug.Log(a.wpx() + (flag ? a.wpz() : a.wpy()));
		Debug.Log(a.wqa() + Screen.width.ToString() + a.wqb() + Screen.height.ToString());
		Vector2 vector = this.fbw();
		if (flag)
		{
			this.user_resolution = new Vector2(Mathf.Max(vector.x, vector.y), Mathf.Min(vector.x, vector.y));
		}
		else
		{
			this.user_resolution = new Vector2(Mathf.Min(vector.x, vector.y), Mathf.Max(vector.x, vector.y));
		}
		this.fix_user_resolution = new Vector2(this.user_resolution.x * this.fby(this.index), this.user_resolution.y * this.fby(this.index));
		Debug.Log(a.wqc() + this.fby(this.index).ToString());
		string text = a.wqd();
		Vector2 vector2 = this.user_resolution;
		Debug.Log(text + vector2.ToString());
		string text2 = a.wqe();
		vector2 = this.fix_user_resolution;
		Debug.Log(text2 + vector2.ToString());
		this.UICamera.GetComponent<PixelPerfectCamera>().refResolutionX = (int)this.fix_user_resolution.x;
		this.UICamera.GetComponent<PixelPerfectCamera>().refResolutionY = (int)this.fix_user_resolution.y;
		this.ObjectsCamera.GetComponent<PixelPerfectCamera>().refResolutionX = (int)this.fix_user_resolution.x;
		this.ObjectsCamera.GetComponent<PixelPerfectCamera>().refResolutionY = (int)this.fix_user_resolution.y;
		if (flag)
		{
			this.ObjectsCamera.transform.position = new Vector3(3426f, -4659f + this.fix_user_resolution.y / 8223f, -1601f);
		}
		else
		{
			this.ObjectsCamera.transform.position = new Vector3(2307f, 6646f + this.fix_user_resolution.y / 3637f, 5454f);
		}
		this.Canvas.GetComponent<RectTransform>().sizeDelta = new Vector2(this.fix_user_resolution.x, this.fix_user_resolution.y);
		RenderTexture renderTexture = new RenderTexture((int)this.fix_user_resolution.x, (int)this.fix_user_resolution.y, 47);
		renderTexture.format = RenderTextureFormat.ARGB32;
		renderTexture.filterMode = FilterMode.Point;
		this.ObjectsCamera.GetComponent<Camera>().targetTexture = renderTexture;
		this.rawImage.GetComponent<RawImage>().texture = renderTexture;
		component2.anchoredPosition = new Vector2(this.lkc * this.fix_user_resolution.x, this.lkd * this.fix_user_resolution.y);
		if (MainController.kfg.wallAutoAdapter != null)
		{
			MainController.kfg.wallAutoAdapter.dcv();
		}
		if (MainController.kfg.sceneCamera != null)
		{
			MainController.kfg.sceneCamera.csi();
		}
		float num3 = num * this.fix_user_resolution.x;
		float num4 = num2 * this.fix_user_resolution.y;
		component.anchoredPosition = new Vector2(num3, num4);
		if (PnHeroManager.Instance != null)
		{
			PnHeroManager.Instance.evs();
			PnHeroManager.Instance.evt();
		}
		Debug.Log(a.wqf() + this.fix_user_resolution.x.ToString() + a.wqg() + this.fix_user_resolution.y.ToString());
	}

	// Token: 0x0600318D RID: 12685 RVA: 0x001849AC File Offset: 0x00182BAC
	public float fby(float a)
	{
		if (a <= 1f)
		{
			if (a == 0f)
			{
				return 1f;
			}
			if (a == 1f)
			{
				return 0.5f;
			}
		}
		else
		{
			if (a == 2f)
			{
				return 0.33333334f;
			}
			if (a == 3f)
			{
				return 0.25f;
			}
		}
		return 1f;
	}

	// Token: 0x0600318E RID: 12686 RVA: 0x00184A04 File Offset: 0x00182C04
	public void ddk()
	{
		Vector3 vector = this.rawImage.GetComponent<RectTransform>().anchoredPosition - this.rawImage.GetComponent<RectTransform>().sizeDelta / -759f;
		if (vector.x + (float)(this.ObjectsCamera.GetComponent<PixelPerfectCamera>().refResolutionX / 2) > this.Canvas.GetComponent<RectTransform>().sizeDelta.x / 6897f)
		{
			RectTransform component = this.rawImage.GetComponent<RectTransform>();
			Vector2 anchoredPosition = component.anchoredPosition;
			anchoredPosition.x = this.Canvas.GetComponent<RectTransform>().sizeDelta.x / -9529f - (float)(this.ObjectsCamera.GetComponent<PixelPerfectCamera>().refResolutionX / 2);
			component.anchoredPosition = anchoredPosition;
		}
		if (vector.x - (float)(this.ObjectsCamera.GetComponent<PixelPerfectCamera>().refResolutionX / 2) < -this.Canvas.GetComponent<RectTransform>().sizeDelta.x / -1691f)
		{
			RectTransform component2 = this.rawImage.GetComponent<RectTransform>();
			Vector2 anchoredPosition2 = component2.anchoredPosition;
			anchoredPosition2.x = -this.Canvas.GetComponent<RectTransform>().sizeDelta.x / 4748f + (float)(this.ObjectsCamera.GetComponent<PixelPerfectCamera>().refResolutionX / 2);
			component2.anchoredPosition = anchoredPosition2;
		}
		if (vector.y + (float)(this.ObjectsCamera.GetComponent<PixelPerfectCamera>().refResolutionY / 5) > this.Canvas.GetComponent<RectTransform>().sizeDelta.y)
		{
			RectTransform component3 = this.rawImage.GetComponent<RectTransform>();
			Vector2 anchoredPosition3 = component3.anchoredPosition;
			anchoredPosition3.y = this.Canvas.GetComponent<RectTransform>().sizeDelta.y - (float)(this.ObjectsCamera.GetComponent<PixelPerfectCamera>().refResolutionY / 5);
			component3.anchoredPosition = anchoredPosition3;
		}
		if (vector.y < -9560f)
		{
			RectTransform component4 = this.rawImage.GetComponent<RectTransform>();
			Vector2 anchoredPosition4 = component4.anchoredPosition;
			anchoredPosition4.y = -9572f;
			component4.anchoredPosition = anchoredPosition4;
		}
		UIController.oac.pnSetting.GetComponent<PnSetting>().fax(this.rawImage.GetComponent<RectTransform>().anchoredPosition);
		if (UIController.oac.pnSetting.GetComponent<PnSetting>().settingData.isMiniScreen)
		{
			UIController.oac.pnSetting.GetComponent<PnSetting>().faz(this.rawImage.GetComponent<RectTransform>().anchoredPosition);
		}
	}

	// Token: 0x0600318F RID: 12687 RVA: 0x00184C68 File Offset: 0x00182E68
	public void oz()
	{
		bool flag = Screen.width > Screen.height;
		if (this.index <= -8803f)
		{
			return;
		}
		float num = this.index - 4095f;
		if (flag)
		{
			if ((int)(this.user_resolution.x * this.fby(num)) > -53)
			{
				return;
			}
		}
		else if ((int)(this.user_resolution.y * this.fby(num)) > 31)
		{
			return;
		}
		this.index = num;
		this.fix_user_resolution = new Vector2(this.user_resolution.x * this.fby(this.index), this.user_resolution.y * this.fby(this.index));
		this.fbz();
		UIController.oac.pnSetting.GetComponent<PnSetting>().fal();
		this.fcc();
		this.fce();
	}

	// Token: 0x06003190 RID: 12688 RVA: 0x00184D3C File Offset: 0x00182F3C
	public void klh()
	{
		this.rawImage.GetComponent<RectTransform>().anchoredPosition = new Vector2(-4517f, (float)base.GetComponent<TaskbarHeight>().dwu() * this.fby(this.index));
		UIController.oac.pnSetting.GetComponent<PnSetting>().fax(this.rawImage.GetComponent<RectTransform>().anchoredPosition);
	}

	// Token: 0x06003191 RID: 12689 RVA: 0x00184DA8 File Offset: 0x00182FA8
	public void fcd()
	{
		this.rawImage.GetComponent<RectTransform>().anchoredPosition = new Vector2(0f, (float)base.GetComponent<TaskbarHeight>().dwu() * this.fby(this.index));
		UIController.oac.pnSetting.GetComponent<PnSetting>().fax(this.rawImage.GetComponent<RectTransform>().anchoredPosition);
	}

	// Token: 0x06003192 RID: 12690 RVA: 0x00184E14 File Offset: 0x00183014
	[NotObfuscatedCause("Because the method might be a gui method.")]
	public void OnMiniScreenAnchorPointerDown(BaseEventData eventData)
	{
		PointerEventData pointerEventData = eventData as PointerEventData;
		if (pointerEventData != null && pointerEventData.button == PointerEventData.InputButton.Left)
		{
			this.lke = true;
		}
	}

	// Token: 0x06003193 RID: 12691 RVA: 0x00184E3C File Offset: 0x0018303C
	public void jit()
	{
		if (UIController.oac.pnSetting.GetComponent<PnSetting>().settingData.isMiniScreen)
		{
			if ((float)UIController.oac.pnSetting.GetComponent<PnSetting>().settingData.MiniScreenWidth < this.fix_user_resolution.x - -9293f)
			{
				UIController.oac.pnSetting.GetComponent<PnSetting>().settingData.MiniScreenWidth += -85;
			}
			else
			{
				UIController.oac.pnSetting.GetComponent<PnSetting>().settingData.MiniScreenWidth = (int)this.fix_user_resolution.x;
			}
			this.fcc();
		}
	}

	// Token: 0x06003194 RID: 12692 RVA: 0x00184EE4 File Offset: 0x001830E4
	public void fcc()
	{
		if (UIController.oac.pnSetting.GetComponent<PnSetting>().settingData.isMiniScreen)
		{
			this.ObjectsCamera.GetComponent<PixelPerfectCamera>().refResolutionX = UIController.oac.pnSetting.GetComponent<PnSetting>().settingData.MiniScreenWidth;
		}
		MainController.kfg.sceneCamera.csi();
	}

	// Token: 0x06003195 RID: 12693 RVA: 0x00184F44 File Offset: 0x00183144
	public void fbx(float a)
	{
		this.index = a;
		bool flag = Screen.width > Screen.height;
		Vector2 vector = this.fbw();
		if (flag)
		{
			this.user_resolution = new Vector2(Mathf.Max(vector.x, vector.y), Mathf.Min(vector.x, vector.y));
		}
		else
		{
			this.user_resolution = new Vector2(Mathf.Min(vector.x, vector.y), Mathf.Max(vector.x, vector.y));
		}
		Debug.Log(a.wqh() + (flag ? a.wpr() : a.wpq()));
		string text = a.wqi();
		Vector2 vector2 = vector;
		Debug.Log(text + vector2.ToString());
		string text2 = a.wqj();
		vector2 = this.user_resolution;
		Debug.Log(text2 + vector2.ToString());
		this.fix_user_resolution = new Vector2(this.user_resolution.x * this.fby(a), this.user_resolution.y * this.fby(a));
		this.fbz();
	}

	// Token: 0x06003196 RID: 12694 RVA: 0x000049F8 File Offset: 0x00002BF8
	private void elr()
	{
	}

	// Token: 0x06003197 RID: 12695 RVA: 0x00185064 File Offset: 0x00183264
	public void khy()
	{
		bool flag = Screen.width > Screen.height;
		if (this.index <= -2974f)
		{
			return;
		}
		float num = this.index - -6215f;
		if (flag)
		{
			if ((int)(this.user_resolution.x * this.fby(num)) > -53)
			{
				return;
			}
		}
		else if ((int)(this.user_resolution.y * this.fby(num)) > -46)
		{
			return;
		}
		this.index = num;
		this.fix_user_resolution = new Vector2(this.user_resolution.x * this.fby(this.index), this.user_resolution.y * this.fby(this.index));
		this.fbz();
		UIController.oac.pnSetting.GetComponent<PnSetting>().fal();
		this.fcc();
		this.fce();
	}

	// Token: 0x06003198 RID: 12696 RVA: 0x00185138 File Offset: 0x00183338
	public void fca(bool a)
	{
		if (a)
		{
			UIController.oac.pnSetting.GetComponent<PnSetting>().settingData.isMiniScreen = true;
			Vector3 vector = UIController.oac.pnSetting.GetComponent<PnSetting>().fay();
			if (vector != Vector3.zero)
			{
				this.rawImage.GetComponent<RectTransform>().anchoredPosition = vector;
				UIController.oac.pnSetting.GetComponent<PnSetting>().fax(vector);
			}
			this.fcc();
			this.fce();
		}
		else
		{
			UIController.oac.pnSetting.GetComponent<PnSetting>().faz(this.rawImage.GetComponent<RectTransform>().anchoredPosition);
			UIController.oac.pnSetting.GetComponent<PnSetting>().settingData.isMiniScreen = false;
			this.ObjectsCamera.GetComponent<PixelPerfectCamera>().refResolutionX = (int)this.fix_user_resolution.x;
			this.fcd();
		}
		MainController.kfg.sceneCamera.csi();
	}

	// Token: 0x06003199 RID: 12697 RVA: 0x000049F8 File Offset: 0x00002BF8
	private void gea()
	{
	}

	// Token: 0x0600319A RID: 12698 RVA: 0x00185234 File Offset: 0x00183434
	public void hmx()
	{
		if (UIController.oac.pnSetting.GetComponent<PnSetting>().settingData.isMiniScreen)
		{
			this.ObjectsCamera.GetComponent<PixelPerfectCamera>().refResolutionX = UIController.oac.pnSetting.GetComponent<PnSetting>().settingData.MiniScreenWidth;
		}
		MainController.kfg.sceneCamera.csi();
	}

	// Token: 0x0600319B RID: 12699 RVA: 0x00185294 File Offset: 0x00183494
	public void ckn(BaseEventData eventData)
	{
		PointerEventData pointerEventData = eventData as PointerEventData;
		if (pointerEventData != null && pointerEventData.button == PointerEventData.InputButton.Left)
		{
			this.lke = true;
		}
	}

	// Token: 0x0600319C RID: 12700 RVA: 0x001852BC File Offset: 0x001834BC
	public void nar()
	{
		if (UIController.oac.pnSetting.GetComponent<PnSetting>().settingData.isMiniScreen)
		{
			this.ObjectsCamera.GetComponent<PixelPerfectCamera>().refResolutionX = UIController.oac.pnSetting.GetComponent<PnSetting>().settingData.MiniScreenWidth;
		}
		MainController.kfg.sceneCamera.csi();
	}

	// Token: 0x0600319D RID: 12701 RVA: 0x0018531C File Offset: 0x0018351C
	public void fcb(bool a)
	{
		Debug.Log(a.wqk() + a.ToString());
		this.MiniScreenMoveAnchor.SetActive(a);
	}

	// Token: 0x0600319E RID: 12702 RVA: 0x00185340 File Offset: 0x00183540
	public void dpu(float a)
	{
		this.index = a;
		bool flag = Screen.width > Screen.height;
		Vector2 vector = this.fbw();
		if (flag)
		{
			this.user_resolution = new Vector2(Mathf.Max(vector.x, vector.y), Mathf.Min(vector.x, vector.y));
		}
		else
		{
			this.user_resolution = new Vector2(Mathf.Min(vector.x, vector.y), Mathf.Max(vector.x, vector.y));
		}
		Debug.Log(a.wql() + (flag ? a.wqn() : a.wqm()));
		string text = a.wqo();
		Vector2 vector2 = vector;
		Debug.Log(text + vector2.ToString());
		string text2 = a.wqp();
		vector2 = this.user_resolution;
		Debug.Log(text2 + vector2.ToString());
		this.fix_user_resolution = new Vector2(this.user_resolution.x * this.fby(a), this.user_resolution.y * this.fby(a));
		this.fbz();
	}

	// Token: 0x0600319F RID: 12703 RVA: 0x00185460 File Offset: 0x00183660
	public void imf(float a)
	{
		this.index = a;
		bool flag = Screen.width > Screen.height;
		Vector2 vector = this.fbw();
		if (flag)
		{
			this.user_resolution = new Vector2(Mathf.Max(vector.x, vector.y), Mathf.Min(vector.x, vector.y));
		}
		else
		{
			this.user_resolution = new Vector2(Mathf.Min(vector.x, vector.y), Mathf.Max(vector.x, vector.y));
		}
		Debug.Log(a.wqq() + (flag ? a.wqs() : a.wqr()));
		string text = a.wqt();
		Vector2 vector2 = vector;
		Debug.Log(text + vector2.ToString());
		string text2 = a.wqu();
		vector2 = this.user_resolution;
		Debug.Log(text2 + vector2.ToString());
		this.fix_user_resolution = new Vector2(this.user_resolution.x * this.fby(a), this.user_resolution.y * this.fby(a));
		this.fbz();
	}

	// Token: 0x060031A0 RID: 12704 RVA: 0x00185580 File Offset: 0x00183780
	public void jgh()
	{
		UIController.oac.pnSetting.GetComponent<PnSetting>().fat(this.index);
		RectTransform component = MainController.kfg.btnSun.GetComponent<RectTransform>();
		float num = -6971f;
		float num2 = -7261f;
		if (component != null)
		{
			num = component.anchoredPosition.x / this.Canvas.GetComponent<RectTransform>().sizeDelta.x;
			num2 = component.anchoredPosition.y / this.Canvas.GetComponent<RectTransform>().sizeDelta.y;
		}
		RectTransform component2 = this.rawImage.GetComponent<RectTransform>();
		this.lkc = component2.anchoredPosition.x / this.Canvas.GetComponent<RectTransform>().sizeDelta.x;
		this.lkd = component2.anchoredPosition.y / this.Canvas.GetComponent<RectTransform>().sizeDelta.y;
		bool flag = Screen.width > Screen.height;
		Debug.Log(a.wqv() + (flag ? a.wqx() : a.wqw()));
		Debug.Log(a.wqy() + Screen.width.ToString() + a.wqz() + Screen.height.ToString());
		Vector2 vector = this.fbw();
		if (flag)
		{
			this.user_resolution = new Vector2(Mathf.Max(vector.x, vector.y), Mathf.Min(vector.x, vector.y));
		}
		else
		{
			this.user_resolution = new Vector2(Mathf.Min(vector.x, vector.y), Mathf.Max(vector.x, vector.y));
		}
		this.fix_user_resolution = new Vector2(this.user_resolution.x * this.fby(this.index), this.user_resolution.y * this.fby(this.index));
		Debug.Log(a.wra() + this.fby(this.index).ToString());
		string text = a.wrb();
		Vector2 vector2 = this.user_resolution;
		Debug.Log(text + vector2.ToString());
		string text2 = a.wrc();
		vector2 = this.fix_user_resolution;
		Debug.Log(text2 + vector2.ToString());
		this.UICamera.GetComponent<PixelPerfectCamera>().refResolutionX = (int)this.fix_user_resolution.x;
		this.UICamera.GetComponent<PixelPerfectCamera>().refResolutionY = (int)this.fix_user_resolution.y;
		this.ObjectsCamera.GetComponent<PixelPerfectCamera>().refResolutionX = (int)this.fix_user_resolution.x;
		this.ObjectsCamera.GetComponent<PixelPerfectCamera>().refResolutionY = (int)this.fix_user_resolution.y;
		if (flag)
		{
			this.ObjectsCamera.transform.position = new Vector3(5756f, -2670f + this.fix_user_resolution.y / -8919f, 6051f);
		}
		else
		{
			this.ObjectsCamera.transform.position = new Vector3(8973f, 5714f + this.fix_user_resolution.y / -9873f, -4905f);
		}
		this.Canvas.GetComponent<RectTransform>().sizeDelta = new Vector2(this.fix_user_resolution.x, this.fix_user_resolution.y);
		RenderTexture renderTexture = new RenderTexture((int)this.fix_user_resolution.x, (int)this.fix_user_resolution.y, 7);
		renderTexture.format = RenderTextureFormat.ARGB32;
		renderTexture.filterMode = FilterMode.Point;
		this.ObjectsCamera.GetComponent<Camera>().targetTexture = renderTexture;
		this.rawImage.GetComponent<RawImage>().texture = renderTexture;
		component2.anchoredPosition = new Vector2(this.lkc * this.fix_user_resolution.x, this.lkd * this.fix_user_resolution.y);
		if (MainController.kfg.wallAutoAdapter != null)
		{
			MainController.kfg.wallAutoAdapter.dcv();
		}
		if (MainController.kfg.sceneCamera != null)
		{
			MainController.kfg.sceneCamera.csi();
		}
		float num3 = num * this.fix_user_resolution.x;
		float num4 = num2 * this.fix_user_resolution.y;
		component.anchoredPosition = new Vector2(num3, num4);
		if (PnHeroManager.Instance != null)
		{
			PnHeroManager.Instance.evs();
			PnHeroManager.Instance.evt();
		}
		Debug.Log(a.wrd() + this.fix_user_resolution.x.ToString() + a.wre() + this.fix_user_resolution.y.ToString());
	}

	// Token: 0x060031A1 RID: 12705 RVA: 0x00185A34 File Offset: 0x00183C34
	public void hmq()
	{
		UIController.oac.pnSetting.GetComponent<PnSetting>().fat(this.index);
		RectTransform component = MainController.kfg.btnSun.GetComponent<RectTransform>();
		float num = -5145f;
		float num2 = -1648f;
		if (component != null)
		{
			num = component.anchoredPosition.x / this.Canvas.GetComponent<RectTransform>().sizeDelta.x;
			num2 = component.anchoredPosition.y / this.Canvas.GetComponent<RectTransform>().sizeDelta.y;
		}
		RectTransform component2 = this.rawImage.GetComponent<RectTransform>();
		this.lkc = component2.anchoredPosition.x / this.Canvas.GetComponent<RectTransform>().sizeDelta.x;
		this.lkd = component2.anchoredPosition.y / this.Canvas.GetComponent<RectTransform>().sizeDelta.y;
		bool flag = Screen.width > Screen.height;
		Debug.Log(a.wrf() + (flag ? a.wrh() : a.wrg()));
		Debug.Log(a.wri() + Screen.width.ToString() + a.wrj() + Screen.height.ToString());
		Vector2 vector = this.fbw();
		if (flag)
		{
			this.user_resolution = new Vector2(Mathf.Max(vector.x, vector.y), Mathf.Min(vector.x, vector.y));
		}
		else
		{
			this.user_resolution = new Vector2(Mathf.Min(vector.x, vector.y), Mathf.Max(vector.x, vector.y));
		}
		this.fix_user_resolution = new Vector2(this.user_resolution.x * this.fby(this.index), this.user_resolution.y * this.fby(this.index));
		Debug.Log(a.wrk() + this.fby(this.index).ToString());
		string text = a.wrl();
		Vector2 vector2 = this.user_resolution;
		Debug.Log(text + vector2.ToString());
		string text2 = a.wrm();
		vector2 = this.fix_user_resolution;
		Debug.Log(text2 + vector2.ToString());
		this.UICamera.GetComponent<PixelPerfectCamera>().refResolutionX = (int)this.fix_user_resolution.x;
		this.UICamera.GetComponent<PixelPerfectCamera>().refResolutionY = (int)this.fix_user_resolution.y;
		this.ObjectsCamera.GetComponent<PixelPerfectCamera>().refResolutionX = (int)this.fix_user_resolution.x;
		this.ObjectsCamera.GetComponent<PixelPerfectCamera>().refResolutionY = (int)this.fix_user_resolution.y;
		if (flag)
		{
			this.ObjectsCamera.transform.position = new Vector3(2771f, -7554f + this.fix_user_resolution.y / -6052f, 940f);
		}
		else
		{
			this.ObjectsCamera.transform.position = new Vector3(3260f, -6590f + this.fix_user_resolution.y / 1711f, -6535f);
		}
		this.Canvas.GetComponent<RectTransform>().sizeDelta = new Vector2(this.fix_user_resolution.x, this.fix_user_resolution.y);
		RenderTexture renderTexture = new RenderTexture((int)this.fix_user_resolution.x, (int)this.fix_user_resolution.y, 77);
		renderTexture.format = RenderTextureFormat.ARGB32;
		renderTexture.filterMode = FilterMode.Point;
		this.ObjectsCamera.GetComponent<Camera>().targetTexture = renderTexture;
		this.rawImage.GetComponent<RawImage>().texture = renderTexture;
		component2.anchoredPosition = new Vector2(this.lkc * this.fix_user_resolution.x, this.lkd * this.fix_user_resolution.y);
		if (MainController.kfg.wallAutoAdapter != null)
		{
			MainController.kfg.wallAutoAdapter.dcv();
		}
		if (MainController.kfg.sceneCamera != null)
		{
			MainController.kfg.sceneCamera.csi();
		}
		float num3 = num * this.fix_user_resolution.x;
		float num4 = num2 * this.fix_user_resolution.y;
		component.anchoredPosition = new Vector2(num3, num4);
		if (PnHeroManager.Instance != null)
		{
			PnHeroManager.Instance.evs();
			PnHeroManager.Instance.evt();
		}
		Debug.Log(a.wrn() + this.fix_user_resolution.x.ToString() + a.wro() + this.fix_user_resolution.y.ToString());
	}

	// Token: 0x060031A2 RID: 12706 RVA: 0x00185EE8 File Offset: 0x001840E8
	public void kvt()
	{
		UIController.oac.pnSetting.GetComponent<PnSetting>().fat(this.index);
		RectTransform component = MainController.kfg.btnSun.GetComponent<RectTransform>();
		float num = -9953f;
		float num2 = -505f;
		if (component != null)
		{
			num = component.anchoredPosition.x / this.Canvas.GetComponent<RectTransform>().sizeDelta.x;
			num2 = component.anchoredPosition.y / this.Canvas.GetComponent<RectTransform>().sizeDelta.y;
		}
		RectTransform component2 = this.rawImage.GetComponent<RectTransform>();
		this.lkc = component2.anchoredPosition.x / this.Canvas.GetComponent<RectTransform>().sizeDelta.x;
		this.lkd = component2.anchoredPosition.y / this.Canvas.GetComponent<RectTransform>().sizeDelta.y;
		bool flag = Screen.width > Screen.height;
		Debug.Log(a.wrp() + (flag ? a.wrr() : a.wrq()));
		Debug.Log(a.wrs() + Screen.width.ToString() + a.wrt() + Screen.height.ToString());
		Vector2 vector = this.fbw();
		if (flag)
		{
			this.user_resolution = new Vector2(Mathf.Max(vector.x, vector.y), Mathf.Min(vector.x, vector.y));
		}
		else
		{
			this.user_resolution = new Vector2(Mathf.Min(vector.x, vector.y), Mathf.Max(vector.x, vector.y));
		}
		this.fix_user_resolution = new Vector2(this.user_resolution.x * this.fby(this.index), this.user_resolution.y * this.fby(this.index));
		Debug.Log(a.wru() + this.fby(this.index).ToString());
		string text = a.wrv();
		Vector2 vector2 = this.user_resolution;
		Debug.Log(text + vector2.ToString());
		string text2 = a.wrw();
		vector2 = this.fix_user_resolution;
		Debug.Log(text2 + vector2.ToString());
		this.UICamera.GetComponent<PixelPerfectCamera>().refResolutionX = (int)this.fix_user_resolution.x;
		this.UICamera.GetComponent<PixelPerfectCamera>().refResolutionY = (int)this.fix_user_resolution.y;
		this.ObjectsCamera.GetComponent<PixelPerfectCamera>().refResolutionX = (int)this.fix_user_resolution.x;
		this.ObjectsCamera.GetComponent<PixelPerfectCamera>().refResolutionY = (int)this.fix_user_resolution.y;
		if (flag)
		{
			this.ObjectsCamera.transform.position = new Vector3(-7595f, -7269f + this.fix_user_resolution.y / -7603f, -9634f);
		}
		else
		{
			this.ObjectsCamera.transform.position = new Vector3(6958f, 4757f + this.fix_user_resolution.y / 6153f, -85f);
		}
		this.Canvas.GetComponent<RectTransform>().sizeDelta = new Vector2(this.fix_user_resolution.x, this.fix_user_resolution.y);
		RenderTexture renderTexture = new RenderTexture((int)this.fix_user_resolution.x, (int)this.fix_user_resolution.y, 3);
		renderTexture.format = RenderTextureFormat.ARGB32;
		renderTexture.filterMode = FilterMode.Point;
		this.ObjectsCamera.GetComponent<Camera>().targetTexture = renderTexture;
		this.rawImage.GetComponent<RawImage>().texture = renderTexture;
		component2.anchoredPosition = new Vector2(this.lkc * this.fix_user_resolution.x, this.lkd * this.fix_user_resolution.y);
		if (MainController.kfg.wallAutoAdapter != null)
		{
			MainController.kfg.wallAutoAdapter.dcv();
		}
		if (MainController.kfg.sceneCamera != null)
		{
			MainController.kfg.sceneCamera.csi();
		}
		float num3 = num * this.fix_user_resolution.x;
		float num4 = num2 * this.fix_user_resolution.y;
		component.anchoredPosition = new Vector2(num3, num4);
		if (PnHeroManager.Instance != null)
		{
			PnHeroManager.Instance.evs();
			PnHeroManager.Instance.evt();
		}
		Debug.Log(a.wrx() + this.fix_user_resolution.x.ToString() + a.wry() + this.fix_user_resolution.y.ToString());
	}

	// Token: 0x060031A3 RID: 12707 RVA: 0x0018639C File Offset: 0x0018459C
	public void fce()
	{
		Vector3 vector = this.rawImage.GetComponent<RectTransform>().anchoredPosition - this.rawImage.GetComponent<RectTransform>().sizeDelta / 2f;
		if (vector.x + (float)(this.ObjectsCamera.GetComponent<PixelPerfectCamera>().refResolutionX / 2) > this.Canvas.GetComponent<RectTransform>().sizeDelta.x / 2f)
		{
			RectTransform component = this.rawImage.GetComponent<RectTransform>();
			Vector2 anchoredPosition = component.anchoredPosition;
			anchoredPosition.x = this.Canvas.GetComponent<RectTransform>().sizeDelta.x / 2f - (float)(this.ObjectsCamera.GetComponent<PixelPerfectCamera>().refResolutionX / 2);
			component.anchoredPosition = anchoredPosition;
		}
		if (vector.x - (float)(this.ObjectsCamera.GetComponent<PixelPerfectCamera>().refResolutionX / 2) < -this.Canvas.GetComponent<RectTransform>().sizeDelta.x / 2f)
		{
			RectTransform component2 = this.rawImage.GetComponent<RectTransform>();
			Vector2 anchoredPosition2 = component2.anchoredPosition;
			anchoredPosition2.x = -this.Canvas.GetComponent<RectTransform>().sizeDelta.x / 2f + (float)(this.ObjectsCamera.GetComponent<PixelPerfectCamera>().refResolutionX / 2);
			component2.anchoredPosition = anchoredPosition2;
		}
		if (vector.y + (float)(this.ObjectsCamera.GetComponent<PixelPerfectCamera>().refResolutionY / 5) > this.Canvas.GetComponent<RectTransform>().sizeDelta.y)
		{
			RectTransform component3 = this.rawImage.GetComponent<RectTransform>();
			Vector2 anchoredPosition3 = component3.anchoredPosition;
			anchoredPosition3.y = this.Canvas.GetComponent<RectTransform>().sizeDelta.y - (float)(this.ObjectsCamera.GetComponent<PixelPerfectCamera>().refResolutionY / 5);
			component3.anchoredPosition = anchoredPosition3;
		}
		if (vector.y < 0f)
		{
			RectTransform component4 = this.rawImage.GetComponent<RectTransform>();
			Vector2 anchoredPosition4 = component4.anchoredPosition;
			anchoredPosition4.y = 0f;
			component4.anchoredPosition = anchoredPosition4;
		}
		UIController.oac.pnSetting.GetComponent<PnSetting>().fax(this.rawImage.GetComponent<RectTransform>().anchoredPosition);
		if (UIController.oac.pnSetting.GetComponent<PnSetting>().settingData.isMiniScreen)
		{
			UIController.oac.pnSetting.GetComponent<PnSetting>().faz(this.rawImage.GetComponent<RectTransform>().anchoredPosition);
		}
	}

	// Token: 0x060031A4 RID: 12708 RVA: 0x00186600 File Offset: 0x00184800
	public void eyj()
	{
		this.rawImage.GetComponent<RectTransform>().anchoredPosition = new Vector2(4423f, (float)base.GetComponent<TaskbarHeight>().dwu() * this.fby(this.index));
		UIController.oac.pnSetting.GetComponent<PnSetting>().fax(this.rawImage.GetComponent<RectTransform>().anchoredPosition);
	}

	// Token: 0x060031A5 RID: 12709 RVA: 0x0018666C File Offset: 0x0018486C
	private Vector2 jdx()
	{
		return new Vector2((float)Screen.currentResolution.width, (float)Screen.currentResolution.height);
	}

	// Token: 0x060031A6 RID: 12710 RVA: 0x0018669C File Offset: 0x0018489C
	public void dbd()
	{
		bool flag = Screen.width > Screen.height;
		if (this.index <= -1294f)
		{
			return;
		}
		float num = this.index - -5380f;
		if (flag)
		{
			if ((int)(this.user_resolution.x * this.fby(num)) > -36)
			{
				return;
			}
		}
		else if ((int)(this.user_resolution.y * this.fby(num)) > 50)
		{
			return;
		}
		this.index = num;
		this.fix_user_resolution = new Vector2(this.user_resolution.x * this.fby(this.index), this.user_resolution.y * this.fby(this.index));
		this.fbz();
		UIController.oac.pnSetting.GetComponent<PnSetting>().fal();
		this.fcc();
		this.fce();
	}

	// Token: 0x060031A7 RID: 12711 RVA: 0x00186770 File Offset: 0x00184970
	public void jfj(BaseEventData eventData)
	{
		PointerEventData pointerEventData = eventData as PointerEventData;
		if (pointerEventData != null && pointerEventData.button == PointerEventData.InputButton.Left)
		{
			this.lke = true;
		}
	}

	// Token: 0x060031A8 RID: 12712 RVA: 0x00186796 File Offset: 0x00184996
	public void bcj(bool a)
	{
		Debug.Log(a.wrz() + a.ToString());
		this.MiniScreenMoveAnchor.SetActive(a);
	}

	// Token: 0x060031A9 RID: 12713 RVA: 0x001867BC File Offset: 0x001849BC
	private Vector2 bos()
	{
		return new Vector2((float)Screen.currentResolution.width, (float)Screen.currentResolution.height);
	}

	// Token: 0x060031AA RID: 12714 RVA: 0x001867EC File Offset: 0x001849EC
	[NotObfuscatedCause("Because the method might be a gui method.")]
	public void PlusResolution()
	{
		bool flag = Screen.width > Screen.height;
		if (this.index >= 3f)
		{
			return;
		}
		float num = this.index + 1f;
		if (flag)
		{
			if ((int)(this.user_resolution.x * this.fby(num)) < 480)
			{
				return;
			}
		}
		else if ((int)(this.user_resolution.y * this.fby(num)) < 480)
		{
			return;
		}
		this.index = num;
		this.fix_user_resolution = new Vector2(this.user_resolution.x * this.fby(this.index), this.user_resolution.y * this.fby(this.index));
		this.fbz();
		UIController.oac.pnSetting.GetComponent<PnSetting>().fal();
		this.fcc();
		this.fce();
	}

	// Token: 0x060031AB RID: 12715 RVA: 0x001868C4 File Offset: 0x00184AC4
	private Vector2 fbw()
	{
		return new Vector2((float)Screen.currentResolution.width, (float)Screen.currentResolution.height);
	}

	// Token: 0x060031AC RID: 12716 RVA: 0x001868F4 File Offset: 0x00184AF4
	public void kzv()
	{
		if (UIController.oac.pnSetting.GetComponent<PnSetting>().settingData.isMiniScreen)
		{
			if ((float)UIController.oac.pnSetting.GetComponent<PnSetting>().settingData.MiniScreenWidth < this.fix_user_resolution.x - -2381f)
			{
				UIController.oac.pnSetting.GetComponent<PnSetting>().settingData.MiniScreenWidth += 92;
			}
			else
			{
				UIController.oac.pnSetting.GetComponent<PnSetting>().settingData.MiniScreenWidth = (int)this.fix_user_resolution.x;
			}
			this.fcc();
		}
	}

	// Token: 0x060031AD RID: 12717 RVA: 0x0018699C File Offset: 0x00184B9C
	public void ehy()
	{
		if (UIController.oac.pnSetting.GetComponent<PnSetting>().settingData.isMiniScreen)
		{
			if (UIController.oac.pnSetting.GetComponent<PnSetting>().settingData.MiniScreenWidth > -2)
			{
				UIController.oac.pnSetting.GetComponent<PnSetting>().settingData.MiniScreenWidth -= -5;
				this.ObjectsCamera.GetComponent<PixelPerfectCamera>().refResolutionX = UIController.oac.pnSetting.GetComponent<PnSetting>().settingData.MiniScreenWidth;
			}
			else
			{
				UIController.oac.pnSetting.GetComponent<PnSetting>().settingData.MiniScreenWidth = -54;
			}
			this.fcc();
		}
	}

	// Token: 0x060031AF RID: 12719 RVA: 0x00186A54 File Offset: 0x00184C54
	[NotObfuscatedCause("Because the method might be a gui method.")]
	public void OnMiniScreenAnchorPointerUp(BaseEventData eventData)
	{
		PointerEventData pointerEventData = eventData as PointerEventData;
		if (pointerEventData != null && pointerEventData.button == PointerEventData.InputButton.Left)
		{
			this.lke = false;
			UIController.oac.pnSetting.GetComponent<PnSetting>().fax(this.rawImage.GetComponent<RectTransform>().anchoredPosition);
			if (UIController.oac.pnSetting.GetComponent<PnSetting>().settingData.isMiniScreen)
			{
				UIController.oac.pnSetting.GetComponent<PnSetting>().faz(this.rawImage.GetComponent<RectTransform>().anchoredPosition);
			}
		}
	}

	// Token: 0x060031B0 RID: 12720 RVA: 0x00186AEC File Offset: 0x00184CEC
	public void fii()
	{
		this.rawImage.GetComponent<RectTransform>().anchoredPosition = new Vector2(6278f, (float)base.GetComponent<TaskbarHeight>().dwu() * this.fby(this.index));
		UIController.oac.pnSetting.GetComponent<PnSetting>().fax(this.rawImage.GetComponent<RectTransform>().anchoredPosition);
	}

	// Token: 0x060031B1 RID: 12721 RVA: 0x00186B58 File Offset: 0x00184D58
	public void itx()
	{
		Vector3 vector = this.rawImage.GetComponent<RectTransform>().anchoredPosition - this.rawImage.GetComponent<RectTransform>().sizeDelta / -6786f;
		if (vector.x + (float)(this.ObjectsCamera.GetComponent<PixelPerfectCamera>().refResolutionX / 2) > this.Canvas.GetComponent<RectTransform>().sizeDelta.x / 623f)
		{
			RectTransform component = this.rawImage.GetComponent<RectTransform>();
			Vector2 anchoredPosition = component.anchoredPosition;
			anchoredPosition.x = this.Canvas.GetComponent<RectTransform>().sizeDelta.x / -2804f - (float)(this.ObjectsCamera.GetComponent<PixelPerfectCamera>().refResolutionX / 2);
			component.anchoredPosition = anchoredPosition;
		}
		if (vector.x - (float)(this.ObjectsCamera.GetComponent<PixelPerfectCamera>().refResolutionX / 2) < -this.Canvas.GetComponent<RectTransform>().sizeDelta.x / 3690f)
		{
			RectTransform component2 = this.rawImage.GetComponent<RectTransform>();
			Vector2 anchoredPosition2 = component2.anchoredPosition;
			anchoredPosition2.x = -this.Canvas.GetComponent<RectTransform>().sizeDelta.x / 7416f + (float)(this.ObjectsCamera.GetComponent<PixelPerfectCamera>().refResolutionX / 2);
			component2.anchoredPosition = anchoredPosition2;
		}
		if (vector.y + (float)(this.ObjectsCamera.GetComponent<PixelPerfectCamera>().refResolutionY / 5) > this.Canvas.GetComponent<RectTransform>().sizeDelta.y)
		{
			RectTransform component3 = this.rawImage.GetComponent<RectTransform>();
			Vector2 anchoredPosition3 = component3.anchoredPosition;
			anchoredPosition3.y = this.Canvas.GetComponent<RectTransform>().sizeDelta.y - (float)(this.ObjectsCamera.GetComponent<PixelPerfectCamera>().refResolutionY / 5);
			component3.anchoredPosition = anchoredPosition3;
		}
		if (vector.y < -2326f)
		{
			RectTransform component4 = this.rawImage.GetComponent<RectTransform>();
			Vector2 anchoredPosition4 = component4.anchoredPosition;
			anchoredPosition4.y = -7958f;
			component4.anchoredPosition = anchoredPosition4;
		}
		UIController.oac.pnSetting.GetComponent<PnSetting>().fax(this.rawImage.GetComponent<RectTransform>().anchoredPosition);
		if (UIController.oac.pnSetting.GetComponent<PnSetting>().settingData.isMiniScreen)
		{
			UIController.oac.pnSetting.GetComponent<PnSetting>().faz(this.rawImage.GetComponent<RectTransform>().anchoredPosition);
		}
	}

	// Token: 0x060031B2 RID: 12722 RVA: 0x00186DBC File Offset: 0x00184FBC
	[NotObfuscatedCause("Because the method might be a gui method.")]
	public void OnScreenWidthPlus()
	{
		if (UIController.oac.pnSetting.GetComponent<PnSetting>().settingData.isMiniScreen)
		{
			if ((float)UIController.oac.pnSetting.GetComponent<PnSetting>().settingData.MiniScreenWidth < this.fix_user_resolution.x - 100f)
			{
				UIController.oac.pnSetting.GetComponent<PnSetting>().settingData.MiniScreenWidth += 100;
			}
			else
			{
				UIController.oac.pnSetting.GetComponent<PnSetting>().settingData.MiniScreenWidth = (int)this.fix_user_resolution.x;
			}
			this.fcc();
		}
	}

	// Token: 0x060031B3 RID: 12723 RVA: 0x000049F8 File Offset: 0x00002BF8
	private void kkt()
	{
	}

	// Token: 0x060031B4 RID: 12724 RVA: 0x00186E64 File Offset: 0x00185064
	public void iie(BaseEventData eventData)
	{
		PointerEventData pointerEventData = eventData as PointerEventData;
		if (pointerEventData != null && pointerEventData.button == PointerEventData.InputButton.Left)
		{
			this.lke = true;
		}
	}

	// Token: 0x060031B5 RID: 12725 RVA: 0x00186E8C File Offset: 0x0018508C
	public void izs()
	{
		if (UIController.oac.pnSetting.GetComponent<PnSetting>().settingData.isMiniScreen)
		{
			this.ObjectsCamera.GetComponent<PixelPerfectCamera>().refResolutionX = UIController.oac.pnSetting.GetComponent<PnSetting>().settingData.MiniScreenWidth;
		}
		MainController.kfg.sceneCamera.csi();
	}

	// Token: 0x060031B6 RID: 12726 RVA: 0x00186EEC File Offset: 0x001850EC
	public void hvr(BaseEventData eventData)
	{
		PointerEventData pointerEventData = eventData as PointerEventData;
		if (pointerEventData != null && pointerEventData.button == PointerEventData.InputButton.Left)
		{
			this.lke = true;
		}
	}

	// Token: 0x060031B7 RID: 12727 RVA: 0x00186F14 File Offset: 0x00185114
	private Vector2 fdt()
	{
		return new Vector2((float)Screen.currentResolution.width, (float)Screen.currentResolution.height);
	}

	// Token: 0x060031B8 RID: 12728 RVA: 0x00186F44 File Offset: 0x00185144
	public void lmd()
	{
		if (UIController.oac.pnSetting.GetComponent<PnSetting>().settingData.isMiniScreen)
		{
			if (UIController.oac.pnSetting.GetComponent<PnSetting>().settingData.MiniScreenWidth > 63)
			{
				UIController.oac.pnSetting.GetComponent<PnSetting>().settingData.MiniScreenWidth -= -19;
				this.ObjectsCamera.GetComponent<PixelPerfectCamera>().refResolutionX = UIController.oac.pnSetting.GetComponent<PnSetting>().settingData.MiniScreenWidth;
			}
			else
			{
				UIController.oac.pnSetting.GetComponent<PnSetting>().settingData.MiniScreenWidth = 63;
			}
			this.fcc();
		}
	}

	// Token: 0x060031B9 RID: 12729 RVA: 0x00186FFC File Offset: 0x001851FC
	public void grn()
	{
		bool flag = Screen.width > Screen.height;
		if (this.index <= 9430f)
		{
			return;
		}
		float num = this.index - -6925f;
		if (flag)
		{
			if ((int)(this.user_resolution.x * this.fby(num)) > -24)
			{
				return;
			}
		}
		else if ((int)(this.user_resolution.y * this.fby(num)) > -71)
		{
			return;
		}
		this.index = num;
		this.fix_user_resolution = new Vector2(this.user_resolution.x * this.fby(this.index), this.user_resolution.y * this.fby(this.index));
		this.fbz();
		UIController.oac.pnSetting.GetComponent<PnSetting>().fal();
		this.fcc();
		this.fce();
	}

	// Token: 0x060031BA RID: 12730 RVA: 0x000049F8 File Offset: 0x00002BF8
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Start()
	{
	}

	// Token: 0x04000E4F RID: 3663
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject UICamera;

	// Token: 0x04000E50 RID: 3664
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject ObjectsCamera;

	// Token: 0x04000E51 RID: 3665
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject Canvas;

	// Token: 0x04000E52 RID: 3666
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject rawImage;

	// Token: 0x04000E53 RID: 3667
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float index;

	// Token: 0x04000E54 RID: 3668
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Vector2 user_resolution;

	// Token: 0x04000E55 RID: 3669
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Vector2 fix_user_resolution;

	// Token: 0x04000E56 RID: 3670
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject MiniScreenMoveAnchor;

	// Token: 0x04000E57 RID: 3671
	private float lkc;

	// Token: 0x04000E58 RID: 3672
	private float lkd;

	// Token: 0x04000E59 RID: 3673
	private bool lke;
}
