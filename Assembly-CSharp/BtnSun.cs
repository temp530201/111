using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// Token: 0x020001F5 RID: 501
[NotObfuscatedCause("Class: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[NotObfuscatedCause("Namespace: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
public class BtnSun : MonoBehaviour, IDragHandler, IEventSystemHandler, IPointerDownHandler, IPointerUpHandler
{
	// Token: 0x060028D8 RID: 10456
	[NotObfuscatedCause("Because of compatibility component: .Net Framework - Compatibility : Is Special.")]
	[DllImport("user32.dll")]
	private static extern IntPtr GetActiveWindow();

	// Token: 0x060028D9 RID: 10457 RVA: 0x0012E825 File Offset: 0x0012CA25
	private void kuk()
	{
		UIController.oac.pnGeneralInfo.GetComponent<PnGeneralInfo>().ClosePanel();
	}

	// Token: 0x060028DA RID: 10458
	[NotObfuscatedCause("Because of compatibility component: .Net Framework - Compatibility : Is Special.")]
	[DllImport("user32.dll")]
	private static extern bool ShowWindow(IntPtr hWnd, int nCmdShow);

	// Token: 0x060028DB RID: 10459 RVA: 0x00144DE4 File Offset: 0x00142FE4
	private IntPtr kta()
	{
		IntPtr intPtr2;
		try
		{
			string productName = Application.productName;
			IntPtr intPtr = BtnSun.FindWindow(null, productName);
			if (intPtr != IntPtr.Zero && this.eib(intPtr))
			{
				Debug.Log(a.udz() + productName);
				intPtr2 = intPtr;
			}
			else
			{
				foreach (string text in new string[]
				{
					productName,
					productName + a.uea(),
					Application.productName,
					a.ueb(),
					Path.GetFileNameWithoutExtension(Application.dataPath)
				})
				{
					intPtr = BtnSun.FindWindow(null, text);
					if (intPtr != IntPtr.Zero && this.eib(intPtr))
					{
						Debug.Log(a.uec() + text);
						return intPtr;
					}
				}
				IntPtr activeWindow = BtnSun.GetActiveWindow();
				if (activeWindow != IntPtr.Zero && this.eib(activeWindow))
				{
					Debug.Log(a.ued());
					intPtr2 = activeWindow;
				}
				else
				{
					Debug.LogWarning(a.uee());
					intPtr2 = IntPtr.Zero;
				}
			}
		}
		catch (Exception ex)
		{
			Debug.LogError(a.uef() + ex.Message);
			intPtr2 = IntPtr.Zero;
		}
		return intPtr2;
	}

	// Token: 0x060028DC RID: 10460 RVA: 0x000049F8 File Offset: 0x00002BF8
	private void nvo()
	{
	}

	// Token: 0x060028DD RID: 10461
	[NotObfuscatedCause("Because of compatibility component: .Net Framework - Compatibility : Is Special.")]
	[DllImport("user32.dll")]
	private static extern uint GetWindowThreadProcessId(IntPtr hWnd, out uint lpdwProcessId);

	// Token: 0x060028DE RID: 10462 RVA: 0x000049F8 File Offset: 0x00002BF8
	public void ouj()
	{
	}

	// Token: 0x060028DF RID: 10463 RVA: 0x00144F20 File Offset: 0x00143120
	private bool epz(IntPtr a)
	{
		bool flag;
		try
		{
			uint num;
			BtnSun.GetWindowThreadProcessId(a, out num);
			uint id = (uint)Process.GetCurrentProcess().Id;
			flag = num == id;
		}
		catch
		{
			flag = false;
		}
		return flag;
	}

	// Token: 0x060028E0 RID: 10464 RVA: 0x00144F60 File Offset: 0x00143160
	public void ehq()
	{
		BtnSun.Instance = this;
		this.lag = (RectTransform)base.transform;
		this.lak = MainController.kfg.canvas;
		this.lah = this.lak.GetComponent<RectTransform>().rect.width;
		this.lai = this.lak.GetComponent<RectTransform>().rect.height;
		this.btn_coin.GetComponent<InfoMouseEvent>().OnEnterChanged += this.ehr;
		this.btn_coin.GetComponent<InfoMouseEvent>().OnExitChanged += this.ehs;
		this.btn_coin.GetComponent<InfoMouseEvent>().OnPointerDownChanged += this.eht;
		this.ehu();
	}

	// Token: 0x060028E1 RID: 10465 RVA: 0x0014502A File Offset: 0x0014322A
	public void gws()
	{
		TownMng.kli.daw();
		UIController.oac.pnGeneralInfo.GetComponent<PnGeneralInfo>().ClosePanel();
		this.btn_coin.SetActive(false);
	}

	// Token: 0x060028E2 RID: 10466 RVA: 0x0012E825 File Offset: 0x0012CA25
	private void ehs()
	{
		UIController.oac.pnGeneralInfo.GetComponent<PnGeneralInfo>().ClosePanel();
	}

	// Token: 0x060028E3 RID: 10467 RVA: 0x0014502A File Offset: 0x0014322A
	public void eht()
	{
		TownMng.kli.daw();
		UIController.oac.pnGeneralInfo.GetComponent<PnGeneralInfo>().ClosePanel();
		this.btn_coin.SetActive(false);
	}

	// Token: 0x060028E4 RID: 10468 RVA: 0x00145058 File Offset: 0x00143258
	private void ehu()
	{
		if (PlayerPrefs.HasKey(a.ueg()) && PlayerPrefs.HasKey(a.ueh()))
		{
			float @float = PlayerPrefs.GetFloat(a.ueg());
			float float2 = PlayerPrefs.GetFloat(a.ueh());
			this.lag.anchoredPosition = new Vector2(@float, float2);
			Debug.Log(a.uei() + this.lag.anchoredPosition.ToString());
		}
		else
		{
			base.transform.position = this.originRectTransform.position;
			Debug.Log(a.uej());
		}
		this.eid();
	}

	// Token: 0x060028E5 RID: 10469 RVA: 0x001450F8 File Offset: 0x001432F8
	[NotObfuscatedCause("Method is in group that has external definition (is in some assembly that gets not obfuscated).")]
	[NotObfuscatedCause("Some other Method in the Method group getting skipped.")]
	public void OnDrag(PointerEventData data)
	{
		Vector2 vector;
		if (this.laj > 0.15f && RectTransformUtility.ScreenPointToLocalPointInRectangle(this.lak.transform as RectTransform, data.position, data.pressEventCamera, out vector))
		{
			this.lag.anchoredPosition = vector;
		}
	}

	// Token: 0x060028E6 RID: 10470 RVA: 0x00145144 File Offset: 0x00143344
	private void enn()
	{
		if (this.lak == null)
		{
			return;
		}
		this.lah = this.lak.GetComponent<RectTransform>().rect.width;
		this.lai = this.lak.GetComponent<RectTransform>().rect.height;
		Vector2 anchoredPosition = this.lag.anchoredPosition;
		anchoredPosition.x = Mathf.Clamp(anchoredPosition.x, -this.lah / 8269f + 8983f, this.lah / -1657f - 954f);
		anchoredPosition.y = Mathf.Clamp(anchoredPosition.y, -this.lai / -2236f + -4093f, this.lai / -3343f - -1015f);
		this.lag.anchoredPosition = anchoredPosition;
	}

	// Token: 0x060028E7 RID: 10471 RVA: 0x00145224 File Offset: 0x00143424
	private void bxt()
	{
		try
		{
			IntPtr intPtr = this.eia();
			if (intPtr != IntPtr.Zero)
			{
				BtnSun.ShowWindow(intPtr, 90);
				BtnSun.BringWindowToTop(intPtr);
				BtnSun.SetForegroundWindow(intPtr);
				Debug.Log(a.uek());
			}
			else
			{
				Debug.LogWarning(a.uel());
			}
		}
		catch (Exception ex)
		{
			Debug.LogError(a.uem() + ex.Message);
		}
	}

	// Token: 0x060028E8 RID: 10472 RVA: 0x0014529C File Offset: 0x0014349C
	[NotObfuscatedCause("Method is in group that has external definition (is in some assembly that gets not obfuscated).")]
	[NotObfuscatedCause("Some other Method in the Method group getting skipped.")]
	public void OnPointerUp(PointerEventData eventData)
	{
		if (this.laj > 0.15f)
		{
			this.ehv();
			this.laj = 0f;
			return;
		}
		this.ehw();
		this.laj = 0f;
	}

	// Token: 0x060028E9 RID: 10473 RVA: 0x001452D0 File Offset: 0x001434D0
	private void gxk()
	{
		try
		{
			IntPtr intPtr = this.eia();
			if (intPtr != IntPtr.Zero)
			{
				BtnSun.ShowWindow(intPtr, -62);
				BtnSun.BringWindowToTop(intPtr);
				BtnSun.SetForegroundWindow(intPtr);
				Debug.Log(a.uen());
			}
			else
			{
				Debug.LogWarning(a.ueo());
			}
		}
		catch (Exception ex)
		{
			Debug.LogError(a.uep() + ex.Message);
		}
	}

	// Token: 0x060028EA RID: 10474 RVA: 0x00145348 File Offset: 0x00143548
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Update()
	{
		this.eid();
		this.laj += Time.deltaTime;
		if (!this.isSun && UIController.oac.pnSetting.GetComponent<PnSetting>().settingData.isMoonMsg)
		{
			this.eic();
		}
		this.lan += Time.deltaTime;
		if (this.lan >= 2f)
		{
			this.lan = 0f;
			bool flag = TownMng.kli.dav();
			if (this.btn_coin.activeSelf != flag && this.isSun)
			{
				this.btn_coin.SetActive(flag);
			}
		}
	}

	// Token: 0x060028EB RID: 10475 RVA: 0x001453F0 File Offset: 0x001435F0
	public void ehw()
	{
		SteamAchievementMng.Instance.dmw();
		if (this.RawImage.activeSelf)
		{
			this.isSun = false;
			base.GetComponent<Image>().sprite = Resources.Load<Sprite>(a.ueq());
			this.btn_coin.gameObject.SetActive(false);
			this.RawImage.SetActive(false);
			this.SceneHandle.SetActive(false);
			if (!UIController.oac.pnSetting.GetComponent<PnSetting>().settingData.isAllPortrait)
			{
				UIController.oac.fdd();
			}
			Debug.Log(a.uer());
			return;
		}
		this.isSun = true;
		base.GetComponent<Image>().sprite = Resources.Load<Sprite>(a.ues());
		this.btn_coin.gameObject.SetActive(TownMng.kli.dav());
		this.RawImage.SetActive(true);
		this.SceneHandle.SetActive(true);
		this.msg_panel.SetActive(false);
		this.msgMark.SetActive(false);
		this.lal.Clear();
		this.ehz();
		Debug.Log(a.uet());
	}

	// Token: 0x060028EC RID: 10476 RVA: 0x0014550C File Offset: 0x0014370C
	public void tn()
	{
		bool flag = false;
		bool flag2 = false;
		bool flag3 = false;
		bool flag4 = false;
		this.coin_msg_count = 0;
		this.egg_msg_count = 0;
		this.lal.Clear();
		foreach (GameObject gameObject in TownMng.kli.buildings)
		{
			if (gameObject.GetComponent<BuildingController>().xy() == dk.Building)
			{
				if (gameObject.GetComponent<BuildingController>().buildingUnit.tax >= gameObject.GetComponent<BuildingController>().buildingUnit.npo)
				{
					this.coin_msg_count++;
					flag = true;
				}
				foreach (string text in gameObject.GetComponent<BuildingController>().buildingUnit.residents)
				{
					if (TownMng.kli.czl(text) != null && TownMng.kli.czl(text).eggUnit.isHatchFinished && !this.lal.Contains(text))
					{
						this.lal.Add(text);
					}
				}
			}
		}
		if (this.lal.Count > 0)
		{
			this.egg_msg_count = this.lal.Count;
			flag2 = true;
		}
		if (TownMng.kli.altar.GetComponent<AltarController>().altarUnit.riteCDremaining <= -6523f)
		{
			flag4 = true;
		}
		if (TownMng.kli.nvk >= TownMng.kli.nvl)
		{
			flag3 = true;
		}
		this.coin_msg_text.text = this.coin_msg_count.ToString();
		this.egg_msg_text.text = this.egg_msg_count.ToString();
		this.coin_msg.SetActive(flag);
		this.egg_msg.SetActive(flag2);
		this.boss_msg.SetActive(flag3);
		this.sacrifice_msg.SetActive(flag4);
		this.msgMark.SetActive(flag || flag2 || flag3 || flag4);
		this.msg_panel.SetActive(flag || flag2 || flag3 || flag4);
	}

	// Token: 0x060028ED RID: 10477 RVA: 0x00145738 File Offset: 0x00143938
	public void bqw()
	{
		base.StartCoroutine(this.ehy());
	}

	// Token: 0x060028EE RID: 10478 RVA: 0x00145748 File Offset: 0x00143948
	private IntPtr nec()
	{
		IntPtr intPtr2;
		try
		{
			string productName = Application.productName;
			IntPtr intPtr = BtnSun.FindWindow(null, productName);
			if (intPtr != IntPtr.Zero && this.eib(intPtr))
			{
				Debug.Log(a.ueu() + productName);
				intPtr2 = intPtr;
			}
			else
			{
				foreach (string text in new string[]
				{
					productName,
					productName + a.uev(),
					Application.productName,
					a.uew(),
					Path.GetFileNameWithoutExtension(Application.dataPath)
				})
				{
					intPtr = BtnSun.FindWindow(null, text);
					if (intPtr != IntPtr.Zero && this.eib(intPtr))
					{
						Debug.Log(a.uex() + text);
						return intPtr;
					}
				}
				IntPtr activeWindow = BtnSun.GetActiveWindow();
				if (activeWindow != IntPtr.Zero && this.eib(activeWindow))
				{
					Debug.Log(a.uey());
					intPtr2 = activeWindow;
				}
				else
				{
					Debug.LogWarning(a.uez());
					intPtr2 = IntPtr.Zero;
				}
			}
		}
		catch (Exception ex)
		{
			Debug.LogError(a.ufa() + ex.Message);
			intPtr2 = IntPtr.Zero;
		}
		return intPtr2;
	}

	// Token: 0x060028EF RID: 10479 RVA: 0x00145884 File Offset: 0x00143A84
	private IntPtr iio()
	{
		IntPtr intPtr2;
		try
		{
			string productName = Application.productName;
			IntPtr intPtr = BtnSun.FindWindow(null, productName);
			if (intPtr != IntPtr.Zero && this.eib(intPtr))
			{
				Debug.Log(a.ufb() + productName);
				intPtr2 = intPtr;
			}
			else
			{
				foreach (string text in new string[]
				{
					productName,
					productName + a.ufc(),
					Application.productName,
					a.ufd(),
					Path.GetFileNameWithoutExtension(Application.dataPath)
				})
				{
					intPtr = BtnSun.FindWindow(null, text);
					if (intPtr != IntPtr.Zero && this.eib(intPtr))
					{
						Debug.Log(a.ufe() + text);
						return intPtr;
					}
				}
				IntPtr activeWindow = BtnSun.GetActiveWindow();
				if (activeWindow != IntPtr.Zero && this.eib(activeWindow))
				{
					Debug.Log(a.uff());
					intPtr2 = activeWindow;
				}
				else
				{
					Debug.LogWarning(a.ufg());
					intPtr2 = IntPtr.Zero;
				}
			}
		}
		catch (Exception ex)
		{
			Debug.LogError(a.ufh() + ex.Message);
			intPtr2 = IntPtr.Zero;
		}
		return intPtr2;
	}

	// Token: 0x060028F0 RID: 10480 RVA: 0x000049F8 File Offset: 0x00002BF8
	private void nxm()
	{
	}

	// Token: 0x060028F1 RID: 10481 RVA: 0x001459C0 File Offset: 0x00143BC0
	private void ehv()
	{
		if (this.lag != null)
		{
			PlayerPrefs.SetFloat(a.ueg(), this.lag.anchoredPosition.x);
			PlayerPrefs.SetFloat(a.ueh(), this.lag.anchoredPosition.y);
			PlayerPrefs.Save();
			Debug.Log(a.ufi() + this.lag.anchoredPosition.ToString());
		}
	}

	// Token: 0x060028F2 RID: 10482
	[NotObfuscatedCause("Because of compatibility component: .Net Framework - Compatibility : Is Special.")]
	[DllImport("user32.dll")]
	private static extern bool BringWindowToTop(IntPtr hWnd);

	// Token: 0x060028F3 RID: 10483 RVA: 0x00145A3C File Offset: 0x00143C3C
	private void eid()
	{
		if (this.lak == null)
		{
			return;
		}
		this.lah = this.lak.GetComponent<RectTransform>().rect.width;
		this.lai = this.lak.GetComponent<RectTransform>().rect.height;
		Vector2 anchoredPosition = this.lag.anchoredPosition;
		anchoredPosition.x = Mathf.Clamp(anchoredPosition.x, -this.lah / 2f + 15f, this.lah / 2f - 15f);
		anchoredPosition.y = Mathf.Clamp(anchoredPosition.y, -this.lai / 2f + 15f, this.lai / 2f - 15f);
		this.lag.anchoredPosition = anchoredPosition;
	}

	// Token: 0x060028F4 RID: 10484 RVA: 0x00145B1C File Offset: 0x00143D1C
	public void mte()
	{
		bool flag = false;
		bool flag2 = false;
		bool flag3 = false;
		bool flag4 = false;
		this.coin_msg_count = 0;
		this.egg_msg_count = 0;
		this.lal.Clear();
		foreach (GameObject gameObject in TownMng.kli.buildings)
		{
			if (gameObject.GetComponent<BuildingController>().xy() == dk.Building)
			{
				if (gameObject.GetComponent<BuildingController>().buildingUnit.tax >= gameObject.GetComponent<BuildingController>().buildingUnit.npo)
				{
					this.coin_msg_count++;
					flag = true;
				}
				foreach (string text in gameObject.GetComponent<BuildingController>().buildingUnit.residents)
				{
					if (TownMng.kli.czl(text) != null && TownMng.kli.czl(text).eggUnit.isHatchFinished && !this.lal.Contains(text))
					{
						this.lal.Add(text);
					}
				}
			}
		}
		if (this.lal.Count > 0)
		{
			this.egg_msg_count = this.lal.Count;
			flag2 = true;
		}
		if (TownMng.kli.altar.GetComponent<AltarController>().altarUnit.riteCDremaining <= -6263f)
		{
			flag4 = true;
		}
		if (TownMng.kli.nvk >= TownMng.kli.nvl)
		{
			flag3 = true;
		}
		this.coin_msg_text.text = this.coin_msg_count.ToString();
		this.egg_msg_text.text = this.egg_msg_count.ToString();
		this.coin_msg.SetActive(flag);
		this.egg_msg.SetActive(flag2);
		this.boss_msg.SetActive(flag3);
		this.sacrifice_msg.SetActive(flag4);
		this.msgMark.SetActive(flag || flag2 || flag3 || flag4);
		this.msg_panel.SetActive(flag || flag2 || flag3 || flag4);
	}

	// Token: 0x060028F5 RID: 10485 RVA: 0x000049F8 File Offset: 0x00002BF8
	private void bmn()
	{
	}

	// Token: 0x060028F6 RID: 10486
	[NotObfuscatedCause("Because of compatibility component: .Net Framework - Compatibility : Is Special.")]
	[DllImport("user32.dll")]
	private static extern IntPtr FindWindow(string lpClassName, string lpWindowName);

	// Token: 0x060028F7 RID: 10487 RVA: 0x00145D48 File Offset: 0x00143F48
	private void kzq()
	{
		try
		{
			IntPtr intPtr = this.eia();
			if (intPtr != IntPtr.Zero)
			{
				BtnSun.ShowWindow(intPtr, -12);
				BtnSun.BringWindowToTop(intPtr);
				BtnSun.SetForegroundWindow(intPtr);
				Debug.Log(a.ufj());
			}
			else
			{
				Debug.LogWarning(a.ufk());
			}
		}
		catch (Exception ex)
		{
			Debug.LogError(a.ufl() + ex.Message);
		}
	}

	// Token: 0x060028F8 RID: 10488 RVA: 0x00145DC0 File Offset: 0x00143FC0
	private IEnumerator ehy()
	{
		yield return null;
		this.ehw();
		yield break;
	}

	// Token: 0x060028F9 RID: 10489 RVA: 0x00145738 File Offset: 0x00143938
	public void ehx()
	{
		base.StartCoroutine(this.ehy());
	}

	// Token: 0x060028FA RID: 10490 RVA: 0x000049F8 File Offset: 0x00002BF8
	public void gsr()
	{
	}

	// Token: 0x060028FB RID: 10491 RVA: 0x00145DD0 File Offset: 0x00143FD0
	public void eic()
	{
		bool flag = false;
		bool flag2 = false;
		bool flag3 = false;
		bool flag4 = false;
		this.coin_msg_count = 0;
		this.egg_msg_count = 0;
		this.lal.Clear();
		foreach (GameObject gameObject in TownMng.kli.buildings)
		{
			if (gameObject.GetComponent<BuildingController>().xy() == dk.Building)
			{
				if (gameObject.GetComponent<BuildingController>().buildingUnit.tax >= gameObject.GetComponent<BuildingController>().buildingUnit.npo)
				{
					this.coin_msg_count++;
					flag = true;
				}
				foreach (string text in gameObject.GetComponent<BuildingController>().buildingUnit.residents)
				{
					if (TownMng.kli.czl(text) != null && TownMng.kli.czl(text).eggUnit.isHatchFinished && !this.lal.Contains(text))
					{
						this.lal.Add(text);
					}
				}
			}
		}
		if (this.lal.Count > 0)
		{
			this.egg_msg_count = this.lal.Count;
			flag2 = true;
		}
		if (TownMng.kli.altar.GetComponent<AltarController>().altarUnit.riteCDremaining <= 0f)
		{
			flag4 = true;
		}
		if (TownMng.kli.nvk >= TownMng.kli.nvl)
		{
			flag3 = true;
		}
		this.coin_msg_text.text = this.coin_msg_count.ToString();
		this.egg_msg_text.text = this.egg_msg_count.ToString();
		this.coin_msg.SetActive(flag);
		this.egg_msg.SetActive(flag2);
		this.boss_msg.SetActive(flag3);
		this.sacrifice_msg.SetActive(flag4);
		this.msgMark.SetActive(flag || flag2 || flag3 || flag4);
		this.msg_panel.SetActive(flag || flag2 || flag3 || flag4);
	}

	// Token: 0x060028FC RID: 10492 RVA: 0x00145FFC File Offset: 0x001441FC
	private IntPtr eia()
	{
		IntPtr intPtr2;
		try
		{
			string productName = Application.productName;
			IntPtr intPtr = BtnSun.FindWindow(null, productName);
			if (intPtr != IntPtr.Zero && this.eib(intPtr))
			{
				Debug.Log(a.ufm() + productName);
				intPtr2 = intPtr;
			}
			else
			{
				foreach (string text in new string[]
				{
					productName,
					productName + a.ufn(),
					Application.productName,
					a.ufo(),
					Path.GetFileNameWithoutExtension(Application.dataPath)
				})
				{
					intPtr = BtnSun.FindWindow(null, text);
					if (intPtr != IntPtr.Zero && this.eib(intPtr))
					{
						Debug.Log(a.ufp() + text);
						return intPtr;
					}
				}
				IntPtr activeWindow = BtnSun.GetActiveWindow();
				if (activeWindow != IntPtr.Zero && this.eib(activeWindow))
				{
					Debug.Log(a.ufq());
					intPtr2 = activeWindow;
				}
				else
				{
					Debug.LogWarning(a.ufr());
					intPtr2 = IntPtr.Zero;
				}
			}
		}
		catch (Exception ex)
		{
			Debug.LogError(a.ufs() + ex.Message);
			intPtr2 = IntPtr.Zero;
		}
		return intPtr2;
	}

	// Token: 0x060028FD RID: 10493 RVA: 0x00146138 File Offset: 0x00144338
	private void gci()
	{
		if (this.lak == null)
		{
			return;
		}
		this.lah = this.lak.GetComponent<RectTransform>().rect.width;
		this.lai = this.lak.GetComponent<RectTransform>().rect.height;
		Vector2 anchoredPosition = this.lag.anchoredPosition;
		anchoredPosition.x = Mathf.Clamp(anchoredPosition.x, -this.lah / -3191f + 3043f, this.lah / 2607f - 1622f);
		anchoredPosition.y = Mathf.Clamp(anchoredPosition.y, -this.lai / 171f + -1616f, this.lai / 9239f - 8047f);
		this.lag.anchoredPosition = anchoredPosition;
	}

	// Token: 0x060028FE RID: 10494 RVA: 0x00146216 File Offset: 0x00144416
	public void csg(PointerEventData eventData)
	{
		if (this.laj > 7830f)
		{
			this.ehv();
			this.laj = 8654f;
			return;
		}
		this.ehw();
		this.laj = 3748f;
	}

	// Token: 0x060028FF RID: 10495 RVA: 0x00146248 File Offset: 0x00144448
	public void eby(PointerEventData data)
	{
		Vector2 vector;
		if (this.laj > 5258f && RectTransformUtility.ScreenPointToLocalPointInRectangle(this.lak.transform as RectTransform, data.position, data.pressEventCamera, out vector))
		{
			this.lag.anchoredPosition = vector;
		}
	}

	// Token: 0x06002900 RID: 10496 RVA: 0x00146293 File Offset: 0x00144493
	public void iig(PointerEventData eventData)
	{
		this.laj = 1694f;
	}

	// Token: 0x06002901 RID: 10497 RVA: 0x0012E825 File Offset: 0x0012CA25
	private void imj()
	{
		UIController.oac.pnGeneralInfo.GetComponent<PnGeneralInfo>().ClosePanel();
	}

	// Token: 0x06002902 RID: 10498 RVA: 0x001462A0 File Offset: 0x001444A0
	private void ehz()
	{
		try
		{
			IntPtr intPtr = this.eia();
			if (intPtr != IntPtr.Zero)
			{
				BtnSun.ShowWindow(intPtr, 9);
				BtnSun.BringWindowToTop(intPtr);
				BtnSun.SetForegroundWindow(intPtr);
				Debug.Log(a.uft());
			}
			else
			{
				Debug.LogWarning(a.ufu());
			}
		}
		catch (Exception ex)
		{
			Debug.LogError(a.ufv() + ex.Message);
		}
	}

	// Token: 0x06002904 RID: 10500 RVA: 0x0014502A File Offset: 0x0014322A
	public void dsi()
	{
		TownMng.kli.daw();
		UIController.oac.pnGeneralInfo.GetComponent<PnGeneralInfo>().ClosePanel();
		this.btn_coin.SetActive(false);
	}

	// Token: 0x06002905 RID: 10501 RVA: 0x000049F8 File Offset: 0x00002BF8
	public void nia()
	{
	}

	// Token: 0x06002906 RID: 10502 RVA: 0x00145738 File Offset: 0x00143938
	public void jh()
	{
		base.StartCoroutine(this.ehy());
	}

	// Token: 0x06002907 RID: 10503 RVA: 0x0014633D File Offset: 0x0014453D
	public void kkg(PointerEventData eventData)
	{
		if (this.laj > 202f)
		{
			this.ehv();
			this.laj = 6979f;
			return;
		}
		this.ehw();
		this.laj = -393f;
	}

	// Token: 0x06002908 RID: 10504 RVA: 0x00146370 File Offset: 0x00144570
	private bool cdw(IntPtr a)
	{
		bool flag;
		try
		{
			uint num;
			BtnSun.GetWindowThreadProcessId(a, out num);
			uint id = (uint)Process.GetCurrentProcess().Id;
			flag = num == id;
		}
		catch
		{
			flag = false;
		}
		return flag;
	}

	// Token: 0x06002909 RID: 10505
	[NotObfuscatedCause("Because of compatibility component: .Net Framework - Compatibility : Is Special.")]
	[DllImport("user32.dll")]
	private static extern IntPtr GetForegroundWindow();

	// Token: 0x0600290A RID: 10506
	[NotObfuscatedCause("Because of compatibility component: .Net Framework - Compatibility : Is Special.")]
	[DllImport("user32.dll")]
	private static extern bool SetForegroundWindow(IntPtr hWnd);

	// Token: 0x0600290B RID: 10507 RVA: 0x001463B0 File Offset: 0x001445B0
	private bool eib(IntPtr a)
	{
		bool flag;
		try
		{
			uint num;
			BtnSun.GetWindowThreadProcessId(a, out num);
			uint id = (uint)Process.GetCurrentProcess().Id;
			flag = num == id;
		}
		catch
		{
			flag = false;
		}
		return flag;
	}

	// Token: 0x0600290C RID: 10508 RVA: 0x001463F0 File Offset: 0x001445F0
	private IntPtr ops()
	{
		IntPtr intPtr2;
		try
		{
			string productName = Application.productName;
			IntPtr intPtr = BtnSun.FindWindow(null, productName);
			if (intPtr != IntPtr.Zero && this.eib(intPtr))
			{
				Debug.Log(a.ufw() + productName);
				intPtr2 = intPtr;
			}
			else
			{
				foreach (string text in new string[]
				{
					productName,
					productName + a.ufx(),
					Application.productName,
					a.ufy(),
					Path.GetFileNameWithoutExtension(Application.dataPath)
				})
				{
					intPtr = BtnSun.FindWindow(null, text);
					if (intPtr != IntPtr.Zero && this.eib(intPtr))
					{
						Debug.Log(a.ufz() + text);
						return intPtr;
					}
				}
				IntPtr activeWindow = BtnSun.GetActiveWindow();
				if (activeWindow != IntPtr.Zero && this.eib(activeWindow))
				{
					Debug.Log(a.uga());
					intPtr2 = activeWindow;
				}
				else
				{
					Debug.LogWarning(a.ugb());
					intPtr2 = IntPtr.Zero;
				}
			}
		}
		catch (Exception ex)
		{
			Debug.LogError(a.ugc() + ex.Message);
			intPtr2 = IntPtr.Zero;
		}
		return intPtr2;
	}

	// Token: 0x0600290D RID: 10509 RVA: 0x000049F8 File Offset: 0x00002BF8
	[NotObfuscatedCause("Because the method might be a gui method.")]
	public void OnClick()
	{
	}

	// Token: 0x0600290E RID: 10510 RVA: 0x00145738 File Offset: 0x00143938
	public void ikg()
	{
		base.StartCoroutine(this.ehy());
	}

	// Token: 0x0600290F RID: 10511 RVA: 0x0014652C File Offset: 0x0014472C
	private bool cdp(IntPtr a)
	{
		bool flag;
		try
		{
			uint num;
			BtnSun.GetWindowThreadProcessId(a, out num);
			uint id = (uint)Process.GetCurrentProcess().Id;
			flag = num == id;
		}
		catch
		{
			flag = false;
		}
		return flag;
	}

	// Token: 0x06002910 RID: 10512 RVA: 0x000049F8 File Offset: 0x00002BF8
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Start()
	{
	}

	// Token: 0x06002911 RID: 10513 RVA: 0x000049F8 File Offset: 0x00002BF8
	private void kzc()
	{
	}

	// Token: 0x06002912 RID: 10514 RVA: 0x0014656C File Offset: 0x0014476C
	public void fvs(PointerEventData eventData)
	{
		this.laj = 7042f;
	}

	// Token: 0x06002913 RID: 10515 RVA: 0x0014657C File Offset: 0x0014477C
	public void fax(PointerEventData data)
	{
		Vector2 vector;
		if (this.laj > 378f && RectTransformUtility.ScreenPointToLocalPointInRectangle(this.lak.transform as RectTransform, data.position, data.pressEventCamera, out vector))
		{
			this.lag.anchoredPosition = vector;
		}
	}

	// Token: 0x06002914 RID: 10516 RVA: 0x001465C8 File Offset: 0x001447C8
	public void dic()
	{
		bool flag = false;
		bool flag2 = false;
		bool flag3 = false;
		bool flag4 = false;
		this.coin_msg_count = 0;
		this.egg_msg_count = 0;
		this.lal.Clear();
		foreach (GameObject gameObject in TownMng.kli.buildings)
		{
			if (gameObject.GetComponent<BuildingController>().xy() == dk.Building)
			{
				if (gameObject.GetComponent<BuildingController>().buildingUnit.tax >= gameObject.GetComponent<BuildingController>().buildingUnit.npo)
				{
					this.coin_msg_count++;
					flag = true;
				}
				foreach (string text in gameObject.GetComponent<BuildingController>().buildingUnit.residents)
				{
					if (TownMng.kli.czl(text) != null && TownMng.kli.czl(text).eggUnit.isHatchFinished && !this.lal.Contains(text))
					{
						this.lal.Add(text);
					}
				}
			}
		}
		if (this.lal.Count > 0)
		{
			this.egg_msg_count = this.lal.Count;
			flag2 = true;
		}
		if (TownMng.kli.altar.GetComponent<AltarController>().altarUnit.riteCDremaining <= 1158f)
		{
			flag4 = true;
		}
		if (TownMng.kli.nvk >= TownMng.kli.nvl)
		{
			flag3 = true;
		}
		this.coin_msg_text.text = this.coin_msg_count.ToString();
		this.egg_msg_text.text = this.egg_msg_count.ToString();
		this.coin_msg.SetActive(flag);
		this.egg_msg.SetActive(flag2);
		this.boss_msg.SetActive(flag3);
		this.sacrifice_msg.SetActive(flag4);
		this.msgMark.SetActive(flag || flag2 || flag3 || flag4);
		this.msg_panel.SetActive(flag || flag2 || flag3 || flag4);
	}

	// Token: 0x06002915 RID: 10517 RVA: 0x00145DC0 File Offset: 0x00143FC0
	private IEnumerator nbe()
	{
		yield return null;
		this.ehw();
		yield break;
	}

	// Token: 0x06002916 RID: 10518 RVA: 0x001467F4 File Offset: 0x001449F4
	public void btu(PointerEventData eventData)
	{
		this.laj = -8633f;
	}

	// Token: 0x06002917 RID: 10519 RVA: 0x00146804 File Offset: 0x00144A04
	private void ehr()
	{
		UIController.oac.pnGeneralInfo.GetComponent<PnGeneralInfo>().esb(false, false, MainController.kfg.i18N_Controller.dhe(a.ugd(), null), a.s(), this.btn_coin.transform.position + new Vector3(0f, -5f, 0f));
	}

	// Token: 0x06002918 RID: 10520 RVA: 0x0014502A File Offset: 0x0014322A
	public void ekk()
	{
		TownMng.kli.daw();
		UIController.oac.pnGeneralInfo.GetComponent<PnGeneralInfo>().ClosePanel();
		this.btn_coin.SetActive(false);
	}

	// Token: 0x06002919 RID: 10521 RVA: 0x0014686C File Offset: 0x00144A6C
	private void mlg()
	{
		try
		{
			IntPtr intPtr = this.eia();
			if (intPtr != IntPtr.Zero)
			{
				BtnSun.ShowWindow(intPtr, -50);
				BtnSun.BringWindowToTop(intPtr);
				BtnSun.SetForegroundWindow(intPtr);
				Debug.Log(a.uge());
			}
			else
			{
				Debug.LogWarning(a.ugf());
			}
		}
		catch (Exception ex)
		{
			Debug.LogError(a.ugg() + ex.Message);
		}
	}

	// Token: 0x0600291A RID: 10522 RVA: 0x001468E4 File Offset: 0x00144AE4
	private void bmk()
	{
		if (this.lak == null)
		{
			return;
		}
		this.lah = this.lak.GetComponent<RectTransform>().rect.width;
		this.lai = this.lak.GetComponent<RectTransform>().rect.height;
		Vector2 anchoredPosition = this.lag.anchoredPosition;
		anchoredPosition.x = Mathf.Clamp(anchoredPosition.x, -this.lah / 8157f + 1453f, this.lah / -29f - 221f);
		anchoredPosition.y = Mathf.Clamp(anchoredPosition.y, -this.lai / 148f + -7573f, this.lai / 472f - 7252f);
		this.lag.anchoredPosition = anchoredPosition;
	}

	// Token: 0x0600291B RID: 10523 RVA: 0x001469C2 File Offset: 0x00144BC2
	[NotObfuscatedCause("Method is in group that has external definition (is in some assembly that gets not obfuscated).")]
	[NotObfuscatedCause("Some other Method in the Method group getting skipped.")]
	public void OnPointerDown(PointerEventData eventData)
	{
		this.laj = 0f;
	}

	// Token: 0x04000B7E RID: 2942
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public static BtnSun Instance;

	// Token: 0x04000B7F RID: 2943
	private const int lad = 9;

	// Token: 0x04000B80 RID: 2944
	private const int lae = 5;

	// Token: 0x04000B81 RID: 2945
	private const int laf = 1;

	// Token: 0x04000B82 RID: 2946
	private RectTransform lag;

	// Token: 0x04000B83 RID: 2947
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public RectTransform originRectTransform;

	// Token: 0x04000B84 RID: 2948
	private float lah;

	// Token: 0x04000B85 RID: 2949
	private float lai;

	// Token: 0x04000B86 RID: 2950
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject RawImage;

	// Token: 0x04000B87 RID: 2951
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject SceneHandle;

	// Token: 0x04000B88 RID: 2952
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject msgMark;

	// Token: 0x04000B89 RID: 2953
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public int coin_msg_count;

	// Token: 0x04000B8A RID: 2954
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public int egg_msg_count;

	// Token: 0x04000B8B RID: 2955
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject msg_panel;

	// Token: 0x04000B8C RID: 2956
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject coin_msg;

	// Token: 0x04000B8D RID: 2957
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public TextMeshProUGUI coin_msg_text;

	// Token: 0x04000B8E RID: 2958
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject egg_msg;

	// Token: 0x04000B8F RID: 2959
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public TextMeshProUGUI egg_msg_text;

	// Token: 0x04000B90 RID: 2960
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject boss_msg;

	// Token: 0x04000B91 RID: 2961
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject sacrifice_msg;

	// Token: 0x04000B92 RID: 2962
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject btn_coin;

	// Token: 0x04000B93 RID: 2963
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public bool isSun = true;

	// Token: 0x04000B94 RID: 2964
	private float laj;

	// Token: 0x04000B95 RID: 2965
	private Canvas lak;

	// Token: 0x04000B96 RID: 2966
	private List<string> lal = new List<string>();

	// Token: 0x04000B97 RID: 2967
	private const float lam = 2f;

	// Token: 0x04000B98 RID: 2968
	private float lan = 2f;
}
