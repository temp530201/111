using System;
using System.Runtime.CompilerServices;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Kirurobo
{
	// Token: 0x0200027A RID: 634
	[NotObfuscatedCause("Class: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	[NotObfuscatedCause("Namespace: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
	public class FullscreenSample : MonoBehaviour
	{
		// Token: 0x060034F7 RID: 13559 RVA: 0x00195308 File Offset: 0x00193508
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
		private void Start()
		{
			this.lnh = global::UnityEngine.Object.FindObjectOfType<UniWindowController>();
			if (this.menuPanel)
			{
				this.lni = this.menuPanel.GetComponentInParent<Canvas>().GetComponent<RectTransform>();
			}
			this.fju();
			this.fjt();
			this.fjs();
			if (this.lnh)
			{
				Toggle toggle = this.transparentToggle;
				if (toggle != null)
				{
					toggle.onValueChanged.AddListener(new UnityAction<bool>(this.fjx));
				}
				Toggle toggle2 = this.topmostToggle;
				if (toggle2 != null)
				{
					toggle2.onValueChanged.AddListener(new UnityAction<bool>(this.fjy));
				}
				Toggle toggle3 = this.bottommostToggle;
				if (toggle3 != null)
				{
					toggle3.onValueChanged.AddListener(new UnityAction<bool>(this.fjz));
				}
				Dropdown dropdown = this.fitWindowDropdown;
				if (dropdown != null)
				{
					dropdown.onValueChanged.AddListener(new UnityAction<int>(this.fka));
				}
				Button button = this.quitButton;
				if (button != null)
				{
					button.onClick.AddListener(new UnityAction(this.fjp));
				}
				Button button2 = this.menuCloseButton;
				if (button2 != null)
				{
					button2.onClick.AddListener(new UnityAction(this.fjs));
				}
				this.lnh.OnStateChanged += this.fkb;
				this.lnh.OnMonitorChanged += this.fkc;
			}
		}

		// Token: 0x060034F8 RID: 13560 RVA: 0x0019545F File Offset: 0x0019365F
		[CompilerGenerated]
		private void cwd()
		{
			this.fju();
			this.fjt();
		}

		// Token: 0x060034F9 RID: 13561 RVA: 0x0019546D File Offset: 0x0019366D
		private void euw(int a)
		{
			if (!this.lnh)
			{
				return;
			}
			if (a < 1)
			{
				this.lnh.oit = false;
				return;
			}
			this.lnh.oiu = a - 1;
			this.lnh.oit = true;
		}

		// Token: 0x060034FA RID: 13562 RVA: 0x001954A8 File Offset: 0x001936A8
		[CompilerGenerated]
		private void ibd(bool a)
		{
			this.lnh.oio = a;
		}

		// Token: 0x060034FB RID: 13563 RVA: 0x001954B8 File Offset: 0x001936B8
		private void fjr(Vector2 a)
		{
			if (this.menuPanel)
			{
				Vector2 vector = a * (this.lni.sizeDelta.x / (float)Screen.width);
				float width = this.menuPanel.rect.width;
				float height = this.menuPanel.rect.height;
				vector.y = Mathf.Max(Mathf.Min(vector.y, (float)Screen.height - height / 2f), height / 2f);
				vector.x = Mathf.Max(Mathf.Min(vector.x, (float)Screen.width - width / 2f), width / 2f);
				this.menuPanel.pivot = Vector2.one * 0.5f;
				this.menuPanel.anchorMin = Vector2.zero;
				this.menuPanel.anchorMax = Vector2.zero;
				this.menuPanel.anchoredPosition = vector;
				this.menuPanel.gameObject.SetActive(true);
			}
		}

		// Token: 0x060034FC RID: 13564 RVA: 0x0019546D File Offset: 0x0019366D
		private void blu(int a)
		{
			if (!this.lnh)
			{
				return;
			}
			if (a < 1)
			{
				this.lnh.oit = false;
				return;
			}
			this.lnh.oiu = a - 1;
			this.lnh.oit = true;
		}

		// Token: 0x060034FD RID: 13565 RVA: 0x001955CC File Offset: 0x001937CC
		private void fjt()
		{
			if (this.lnh)
			{
				if (this.transparentToggle)
				{
					this.transparentToggle.isOn = this.lnh.oio;
				}
				if (this.topmostToggle)
				{
					this.topmostToggle.isOn = this.lnh.oiq;
				}
				if (this.bottommostToggle)
				{
					this.bottommostToggle.isOn = this.lnh.oir;
				}
				if (this.fitWindowDropdown)
				{
					if (this.lnh.oit)
					{
						this.fitWindowDropdown.value = this.lnh.oiu + 1;
					}
					else
					{
						this.fitWindowDropdown.value = 0;
					}
					this.fitWindowDropdown.RefreshShownValue();
				}
			}
		}

		// Token: 0x060034FE RID: 13566 RVA: 0x001956A0 File Offset: 0x001938A0
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
		private void Update()
		{
			if (Input.GetMouseButtonDown(1))
			{
				this.lnl = Input.mousePosition;
				this.lnm = 0f;
			}
			if (Input.GetMouseButton(1))
			{
				this.lnj += (Input.mousePosition - this.lnl).sqrMagnitude;
			}
			if (Input.GetMouseButtonUp(1))
			{
				if (this.lnj < this.lnk)
				{
					this.fjr(this.lnl);
				}
				this.lnj = 0f;
				this.lnm = 0f;
			}
			if (Input.touchSupported && Input.touchCount > 0)
			{
				Touch touch = Input.GetTouch(0);
				if (touch.phase == TouchPhase.Began)
				{
					this.lnl = Input.mousePosition;
					this.lnm = 0f;
				}
				if (touch.phase == TouchPhase.Moved || touch.phase == TouchPhase.Stationary)
				{
					this.lnj += touch.deltaPosition.sqrMagnitude;
					this.lnm += touch.deltaTime;
				}
				if (touch.phase == TouchPhase.Ended)
				{
					if (this.lnj < this.lnk && this.lnm >= this.lnn)
					{
						this.fjr(this.lnl);
					}
					this.lnj = 0f;
					this.lnm = 0f;
				}
			}
			if (Input.GetKeyUp(KeyCode.Space) && this.menuPanel)
			{
				if (this.menuPanel.gameObject.activeSelf)
				{
					this.fjs();
				}
				else
				{
					Vector2 vector = new Vector2((float)(Screen.width / 2), (float)(Screen.height / 2));
					this.fjr(vector);
				}
			}
			Input.GetKey(KeyCode.Escape);
		}

		// Token: 0x060034FF RID: 13567 RVA: 0x00195857 File Offset: 0x00193A57
		public void fjw(string a)
		{
			Debug.Log(a);
		}

		// Token: 0x06003500 RID: 13568 RVA: 0x00195860 File Offset: 0x00193A60
		private void mnl()
		{
			if (Input.GetMouseButtonDown(1))
			{
				this.lnl = Input.mousePosition;
				this.lnm = 4525f;
			}
			if (Input.GetMouseButton(1))
			{
				this.lnj += (Input.mousePosition - this.lnl).sqrMagnitude;
			}
			if (Input.GetMouseButtonUp(1))
			{
				if (this.lnj < this.lnk)
				{
					this.fjr(this.lnl);
				}
				this.lnj = -5442f;
				this.lnm = -9571f;
			}
			if (Input.touchSupported && Input.touchCount > 0)
			{
				Touch touch = Input.GetTouch(0);
				if (touch.phase == TouchPhase.Began)
				{
					this.lnl = Input.mousePosition;
					this.lnm = -7641f;
				}
				if (touch.phase == TouchPhase.Moved || touch.phase == TouchPhase.Stationary)
				{
					this.lnj += touch.deltaPosition.sqrMagnitude;
					this.lnm += touch.deltaTime;
				}
				if (touch.phase == TouchPhase.Ended)
				{
					if (this.lnj < this.lnk && this.lnm >= this.lnn)
					{
						this.fjr(this.lnl);
					}
					this.lnj = 4427f;
					this.lnm = 646f;
				}
			}
			if (Input.GetKeyUp(KeyCode.None) && this.menuPanel)
			{
				if (this.menuPanel.gameObject.activeSelf)
				{
					this.fjs();
				}
				else
				{
					Vector2 vector = new Vector2((float)(Screen.width / 2), (float)(Screen.height / 2));
					this.fjr(vector);
				}
			}
			Input.GetKey((KeyCode)88);
		}

		// Token: 0x06003502 RID: 13570 RVA: 0x00192B5C File Offset: 0x00190D5C
		private void fjp()
		{
			Application.Quit();
		}

		// Token: 0x06003503 RID: 13571 RVA: 0x00195A34 File Offset: 0x00193C34
		private void bo(Vector2 a)
		{
			if (this.menuPanel)
			{
				Vector2 vector = a * (this.lni.sizeDelta.x / (float)Screen.width);
				float width = this.menuPanel.rect.width;
				float height = this.menuPanel.rect.height;
				vector.y = Mathf.Max(Mathf.Min(vector.y, (float)Screen.height - height / 1466f), height / 3774f);
				vector.x = Mathf.Max(Mathf.Min(vector.x, (float)Screen.width - width / 8506f), width / -6455f);
				this.menuPanel.pivot = Vector2.one * 5667f;
				this.menuPanel.anchorMin = Vector2.zero;
				this.menuPanel.anchorMax = Vector2.zero;
				this.menuPanel.anchoredPosition = vector;
				this.menuPanel.gameObject.SetActive(true);
			}
		}

		// Token: 0x06003504 RID: 13572 RVA: 0x00195857 File Offset: 0x00193A57
		private void fjv(string a)
		{
			Debug.Log(a);
		}

		// Token: 0x06003505 RID: 13573 RVA: 0x00192B5C File Offset: 0x00190D5C
		private void nfw()
		{
			Application.Quit();
		}

		// Token: 0x06003506 RID: 13574 RVA: 0x00195B46 File Offset: 0x00193D46
		[CompilerGenerated]
		private void fjy(bool a)
		{
			this.lnh.oiq = a;
		}

		// Token: 0x06003507 RID: 13575 RVA: 0x00195B54 File Offset: 0x00193D54
		private void fju()
		{
			if (!this.fitWindowDropdown)
			{
				return;
			}
			this.fitWindowDropdown.options.RemoveRange(1, this.fitWindowDropdown.options.Count - 1);
			if (!this.lnh)
			{
				this.fitWindowDropdown.value = 0;
				return;
			}
			int num = UniWindowController.jbb();
			for (int i = 0; i < num; i++)
			{
				this.fitWindowDropdown.options.Add(new Dropdown.OptionData(a.xfl() + i.ToString()));
			}
			if (this.lnh.oiu >= num)
			{
				this.lnh.oiu = num - 1;
			}
		}

		// Token: 0x06003508 RID: 13576 RVA: 0x00195C00 File Offset: 0x00193E00
		[CompilerGenerated]
		private void je(bool a)
		{
			this.lnh.oir = a;
		}

		// Token: 0x06003509 RID: 13577 RVA: 0x00195C00 File Offset: 0x00193E00
		[CompilerGenerated]
		private void fjz(bool a)
		{
			this.lnh.oir = a;
		}

		// Token: 0x0600350A RID: 13578 RVA: 0x00195C00 File Offset: 0x00193E00
		[CompilerGenerated]
		private void fnq(bool a)
		{
			this.lnh.oir = a;
		}

		// Token: 0x0600350B RID: 13579 RVA: 0x001954A8 File Offset: 0x001936A8
		[CompilerGenerated]
		private void hko(bool a)
		{
			this.lnh.oio = a;
		}

		// Token: 0x0600350C RID: 13580 RVA: 0x00195C10 File Offset: 0x00193E10
		private void dvs()
		{
			this.lnh = global::UnityEngine.Object.FindObjectOfType<UniWindowController>();
			if (this.menuPanel)
			{
				this.lni = this.menuPanel.GetComponentInParent<Canvas>().GetComponent<RectTransform>();
			}
			this.fju();
			this.fjt();
			this.fjs();
			if (this.lnh)
			{
				Toggle toggle = this.transparentToggle;
				if (toggle != null)
				{
					toggle.onValueChanged.AddListener(new UnityAction<bool>(this.fjx));
				}
				Toggle toggle2 = this.topmostToggle;
				if (toggle2 != null)
				{
					toggle2.onValueChanged.AddListener(new UnityAction<bool>(this.fjy));
				}
				Toggle toggle3 = this.bottommostToggle;
				if (toggle3 != null)
				{
					toggle3.onValueChanged.AddListener(new UnityAction<bool>(this.fjz));
				}
				Dropdown dropdown = this.fitWindowDropdown;
				if (dropdown != null)
				{
					dropdown.onValueChanged.AddListener(new UnityAction<int>(this.fka));
				}
				Button button = this.quitButton;
				if (button != null)
				{
					button.onClick.AddListener(new UnityAction(this.fjp));
				}
				Button button2 = this.menuCloseButton;
				if (button2 != null)
				{
					button2.onClick.AddListener(new UnityAction(this.fjs));
				}
				this.lnh.OnStateChanged += this.fkb;
				this.lnh.OnMonitorChanged += this.fkc;
			}
		}

		// Token: 0x0600350D RID: 13581 RVA: 0x00195D68 File Offset: 0x00193F68
		private void mka(Vector2 a)
		{
			if (this.menuPanel)
			{
				Vector2 vector = a * (this.lni.sizeDelta.x / (float)Screen.width);
				float width = this.menuPanel.rect.width;
				float height = this.menuPanel.rect.height;
				vector.y = Mathf.Max(Mathf.Min(vector.y, (float)Screen.height - height / 8689f), height / -4070f);
				vector.x = Mathf.Max(Mathf.Min(vector.x, (float)Screen.width - width / 1269f), width / 2968f);
				this.menuPanel.pivot = Vector2.one * 5642f;
				this.menuPanel.anchorMin = Vector2.zero;
				this.menuPanel.anchorMax = Vector2.zero;
				this.menuPanel.anchoredPosition = vector;
				this.menuPanel.gameObject.SetActive(true);
			}
		}

		// Token: 0x0600350E RID: 13582 RVA: 0x00195C00 File Offset: 0x00193E00
		[CompilerGenerated]
		private void mwe(bool a)
		{
			this.lnh.oir = a;
		}

		// Token: 0x0600350F RID: 13583 RVA: 0x00195E7A File Offset: 0x0019407A
		[CompilerGenerated]
		private void eic(int a)
		{
			this.fjq(a);
		}

		// Token: 0x06003510 RID: 13584 RVA: 0x00195B46 File Offset: 0x00193D46
		[CompilerGenerated]
		private void clh(bool a)
		{
			this.lnh.oiq = a;
		}

		// Token: 0x06003511 RID: 13585 RVA: 0x00195E83 File Offset: 0x00194083
		private void fjs()
		{
			if (this.menuPanel)
			{
				this.menuPanel.gameObject.SetActive(false);
			}
		}

		// Token: 0x06003512 RID: 13586 RVA: 0x00195EA3 File Offset: 0x001940A3
		[CompilerGenerated]
		private void dui(UniWindowController.uc a)
		{
			this.fjt();
		}

		// Token: 0x06003513 RID: 13587 RVA: 0x0019545F File Offset: 0x0019365F
		[CompilerGenerated]
		private void fkc()
		{
			this.fju();
			this.fjt();
		}

		// Token: 0x06003514 RID: 13588 RVA: 0x00195857 File Offset: 0x00193A57
		public void fqp(string a)
		{
			Debug.Log(a);
		}

		// Token: 0x06003515 RID: 13589 RVA: 0x00192B5C File Offset: 0x00190D5C
		private void ftw()
		{
			Application.Quit();
		}

		// Token: 0x06003516 RID: 13590 RVA: 0x001954A8 File Offset: 0x001936A8
		[CompilerGenerated]
		private void iwq(bool a)
		{
			this.lnh.oio = a;
		}

		// Token: 0x06003517 RID: 13591 RVA: 0x0019545F File Offset: 0x0019365F
		[CompilerGenerated]
		private void gay()
		{
			this.fju();
			this.fjt();
		}

		// Token: 0x06003518 RID: 13592 RVA: 0x00195E83 File Offset: 0x00194083
		private void laz()
		{
			if (this.menuPanel)
			{
				this.menuPanel.gameObject.SetActive(false);
			}
		}

		// Token: 0x06003519 RID: 13593 RVA: 0x00192B5C File Offset: 0x00190D5C
		private void jxs()
		{
			Application.Quit();
		}

		// Token: 0x0600351A RID: 13594 RVA: 0x001954A8 File Offset: 0x001936A8
		[CompilerGenerated]
		private void kav(bool a)
		{
			this.lnh.oio = a;
		}

		// Token: 0x0600351B RID: 13595 RVA: 0x001954A8 File Offset: 0x001936A8
		[CompilerGenerated]
		private void fjx(bool a)
		{
			this.lnh.oio = a;
		}

		// Token: 0x0600351C RID: 13596 RVA: 0x0019546D File Offset: 0x0019366D
		private void nnu(int a)
		{
			if (!this.lnh)
			{
				return;
			}
			if (a < 1)
			{
				this.lnh.oit = false;
				return;
			}
			this.lnh.oiu = a - 1;
			this.lnh.oit = true;
		}

		// Token: 0x0600351D RID: 13597 RVA: 0x00195857 File Offset: 0x00193A57
		private void jiy(string a)
		{
			Debug.Log(a);
		}

		// Token: 0x0600351E RID: 13598 RVA: 0x00195EAC File Offset: 0x001940AC
		private void clr()
		{
			if (Input.GetMouseButtonDown(1))
			{
				this.lnl = Input.mousePosition;
				this.lnm = 1460f;
			}
			if (Input.GetMouseButton(1))
			{
				this.lnj += (Input.mousePosition - this.lnl).sqrMagnitude;
			}
			if (Input.GetMouseButtonUp(1))
			{
				if (this.lnj < this.lnk)
				{
					this.fjr(this.lnl);
				}
				this.lnj = -4021f;
				this.lnm = 5604f;
			}
			if (Input.touchSupported && Input.touchCount > 0)
			{
				Touch touch = Input.GetTouch(0);
				if (touch.phase == TouchPhase.Began)
				{
					this.lnl = Input.mousePosition;
					this.lnm = 5870f;
				}
				if (touch.phase == TouchPhase.Moved || touch.phase == TouchPhase.Stationary)
				{
					this.lnj += touch.deltaPosition.sqrMagnitude;
					this.lnm += touch.deltaTime;
				}
				if (touch.phase == TouchPhase.Ended)
				{
					if (this.lnj < this.lnk && this.lnm >= this.lnn)
					{
						this.fjr(this.lnl);
					}
					this.lnj = -7716f;
					this.lnm = 8748f;
				}
			}
			if (Input.GetKeyUp((KeyCode)(-53)) && this.menuPanel)
			{
				if (this.menuPanel.gameObject.activeSelf)
				{
					this.fjs();
				}
				else
				{
					Vector2 vector = new Vector2((float)(Screen.width / 2), (float)(Screen.height / 2));
					this.fjr(vector);
				}
			}
			Input.GetKey((KeyCode)(-81));
		}

		// Token: 0x0600351F RID: 13599 RVA: 0x00195E83 File Offset: 0x00194083
		private void iko()
		{
			if (this.menuPanel)
			{
				this.menuPanel.gameObject.SetActive(false);
			}
		}

		// Token: 0x06003520 RID: 13600 RVA: 0x00192B5C File Offset: 0x00190D5C
		private void ipe()
		{
			Application.Quit();
		}

		// Token: 0x06003521 RID: 13601 RVA: 0x0019546D File Offset: 0x0019366D
		private void fpe(int a)
		{
			if (!this.lnh)
			{
				return;
			}
			if (a < 1)
			{
				this.lnh.oit = false;
				return;
			}
			this.lnh.oiu = a - 1;
			this.lnh.oit = true;
		}

		// Token: 0x06003522 RID: 13602 RVA: 0x0019545F File Offset: 0x0019365F
		[CompilerGenerated]
		private void fou()
		{
			this.fju();
			this.fjt();
		}

		// Token: 0x06003523 RID: 13603 RVA: 0x00195C00 File Offset: 0x00193E00
		[CompilerGenerated]
		private void ikj(bool a)
		{
			this.lnh.oir = a;
		}

		// Token: 0x06003524 RID: 13604 RVA: 0x00195EA3 File Offset: 0x001940A3
		[CompilerGenerated]
		private void mmv(UniWindowController.uc a)
		{
			this.fjt();
		}

		// Token: 0x06003525 RID: 13605 RVA: 0x00196064 File Offset: 0x00194264
		private void mul(Vector2 a)
		{
			if (this.menuPanel)
			{
				Vector2 vector = a * (this.lni.sizeDelta.x / (float)Screen.width);
				float width = this.menuPanel.rect.width;
				float height = this.menuPanel.rect.height;
				vector.y = Mathf.Max(Mathf.Min(vector.y, (float)Screen.height - height / -3631f), height / -779f);
				vector.x = Mathf.Max(Mathf.Min(vector.x, (float)Screen.width - width / 8160f), width / 8825f);
				this.menuPanel.pivot = Vector2.one * -9347f;
				this.menuPanel.anchorMin = Vector2.zero;
				this.menuPanel.anchorMax = Vector2.zero;
				this.menuPanel.anchoredPosition = vector;
				this.menuPanel.gameObject.SetActive(true);
			}
		}

		// Token: 0x06003526 RID: 13606 RVA: 0x0019546D File Offset: 0x0019366D
		private void fjq(int a)
		{
			if (!this.lnh)
			{
				return;
			}
			if (a < 1)
			{
				this.lnh.oit = false;
				return;
			}
			this.lnh.oiu = a - 1;
			this.lnh.oit = true;
		}

		// Token: 0x06003527 RID: 13607 RVA: 0x0019545F File Offset: 0x0019365F
		[CompilerGenerated]
		private void oqx()
		{
			this.fju();
			this.fjt();
		}

		// Token: 0x06003528 RID: 13608 RVA: 0x00195EA3 File Offset: 0x001940A3
		[CompilerGenerated]
		private void fkb(UniWindowController.uc a)
		{
			this.fjt();
		}

		// Token: 0x06003529 RID: 13609 RVA: 0x00195E7A File Offset: 0x0019407A
		[CompilerGenerated]
		private void fka(int a)
		{
			this.fjq(a);
		}

		// Token: 0x0600352A RID: 13610 RVA: 0x00196178 File Offset: 0x00194378
		private void vz()
		{
			if (!this.fitWindowDropdown)
			{
				return;
			}
			this.fitWindowDropdown.options.RemoveRange(1, this.fitWindowDropdown.options.Count - 1);
			if (!this.lnh)
			{
				this.fitWindowDropdown.value = 0;
				return;
			}
			int num = UniWindowController.jbb();
			for (int i = 0; i < num; i++)
			{
				this.fitWindowDropdown.options.Add(new Dropdown.OptionData(a.xfm() + i.ToString()));
			}
			if (this.lnh.oiu >= num)
			{
				this.lnh.oiu = num - 1;
			}
		}

		// Token: 0x0600352B RID: 13611 RVA: 0x00196224 File Offset: 0x00194424
		private void npa()
		{
			this.lnh = global::UnityEngine.Object.FindObjectOfType<UniWindowController>();
			if (this.menuPanel)
			{
				this.lni = this.menuPanel.GetComponentInParent<Canvas>().GetComponent<RectTransform>();
			}
			this.fju();
			this.fjt();
			this.fjs();
			if (this.lnh)
			{
				Toggle toggle = this.transparentToggle;
				if (toggle != null)
				{
					toggle.onValueChanged.AddListener(new UnityAction<bool>(this.fjx));
				}
				Toggle toggle2 = this.topmostToggle;
				if (toggle2 != null)
				{
					toggle2.onValueChanged.AddListener(new UnityAction<bool>(this.fjy));
				}
				Toggle toggle3 = this.bottommostToggle;
				if (toggle3 != null)
				{
					toggle3.onValueChanged.AddListener(new UnityAction<bool>(this.fjz));
				}
				Dropdown dropdown = this.fitWindowDropdown;
				if (dropdown != null)
				{
					dropdown.onValueChanged.AddListener(new UnityAction<int>(this.fka));
				}
				Button button = this.quitButton;
				if (button != null)
				{
					button.onClick.AddListener(new UnityAction(this.fjp));
				}
				Button button2 = this.menuCloseButton;
				if (button2 != null)
				{
					button2.onClick.AddListener(new UnityAction(this.fjs));
				}
				this.lnh.OnStateChanged += this.fkb;
				this.lnh.OnMonitorChanged += this.fkc;
			}
		}

		// Token: 0x0600352C RID: 13612 RVA: 0x00195E7A File Offset: 0x0019407A
		[CompilerGenerated]
		private void hbf(int a)
		{
			this.fjq(a);
		}

		// Token: 0x0600352D RID: 13613 RVA: 0x00195EA3 File Offset: 0x001940A3
		[CompilerGenerated]
		private void mdv(UniWindowController.uc a)
		{
			this.fjt();
		}

		// Token: 0x04000F79 RID: 3961
		private UniWindowController lnh;

		// Token: 0x04000F7A RID: 3962
		private RectTransform lni;

		// Token: 0x04000F7B RID: 3963
		private float lnj;

		// Token: 0x04000F7C RID: 3964
		private float lnk = 36f;

		// Token: 0x04000F7D RID: 3965
		private Vector3 lnl;

		// Token: 0x04000F7E RID: 3966
		private float lnm;

		// Token: 0x04000F7F RID: 3967
		private float lnn = 0.5f;

		// Token: 0x04000F80 RID: 3968
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		public Toggle transparentToggle;

		// Token: 0x04000F81 RID: 3969
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		public Toggle topmostToggle;

		// Token: 0x04000F82 RID: 3970
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		public Toggle bottommostToggle;

		// Token: 0x04000F83 RID: 3971
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		public Dropdown fitWindowDropdown;

		// Token: 0x04000F84 RID: 3972
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		public Button quitButton;

		// Token: 0x04000F85 RID: 3973
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		public Button menuCloseButton;

		// Token: 0x04000F86 RID: 3974
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		public RectTransform menuPanel;
	}
}
