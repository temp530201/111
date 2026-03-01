using System;
using System.Runtime.CompilerServices;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Serialization;
using UnityEngine.UI;

namespace Kirurobo
{
	// Token: 0x02000279 RID: 633
	[NotObfuscatedCause("Class: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	[NotObfuscatedCause("Namespace: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
	public class UiSampleController : MonoBehaviour
	{
		// Token: 0x06003494 RID: 13460 RVA: 0x00192C41 File Offset: 0x00190E41
		public void mke(string a)
		{
			if (this.messageText)
			{
				this.messageText.text = a;
				return;
			}
			Debug.Log(a);
		}

		// Token: 0x06003495 RID: 13461 RVA: 0x00192C63 File Offset: 0x00190E63
		[CompilerGenerated]
		private void fix(float a)
		{
			this.lmx.oip = a;
		}

		// Token: 0x06003496 RID: 13462 RVA: 0x00192C74 File Offset: 0x00190E74
		public void bav()
		{
			if (this.lmx)
			{
				if (this.clickThroughToggle)
				{
					this.clickThroughToggle.SetIsOnWithoutNotify(this.lmx.oin);
					if (this.lmx.hitTestType == UniWindowController.ub.None)
					{
						this.clickThroughToggle.interactable = true;
					}
					else
					{
						this.clickThroughToggle.interactable = false;
					}
				}
				if (this.lmx.hitTestType == UniWindowController.ub.Opacity && this.lmx.oio)
				{
					if (this.pickedColorImage)
					{
						this.pickedColorImage.color = this.lmx.pickedColor;
					}
					if (this.pickedColorText)
					{
						this.pickedColorText.text = string.Format(a.xdl(), this.lmx.pickedColor.a);
						this.pickedColorText.color = Color.black;
						return;
					}
				}
				else
				{
					if (this.pickedColorImage)
					{
						this.pickedColorImage.color = Color.gray;
					}
					if (this.pickedColorText)
					{
						this.pickedColorText.text = a.xdm();
						this.pickedColorText.color = Color.gray;
					}
				}
			}
		}

		// Token: 0x06003497 RID: 13463 RVA: 0x00192DB1 File Offset: 0x00190FB1
		[CompilerGenerated]
		private void ihu(bool a)
		{
			this.lmy.enabled = a;
		}

		// Token: 0x06003498 RID: 13464 RVA: 0x00192DC0 File Offset: 0x00190FC0
		private void fio()
		{
			if (this.lmx)
			{
				Vector2 vector = this.lmx.oiw;
				string[] array = new string[8];
				array[0] = a.xdn();
				int num = 1;
				Vector2 vector2 = vector;
				array[num] = vector2.ToString();
				array[2] = a.xdo();
				array[3] = this.lmx.oix.ToString();
				array[4] = a.xdp();
				array[5] = (this.lmx.oiz - vector).ToString();
				array[6] = a.xdq();
				array[7] = Input.mousePosition.ToString();
				this.fiu(string.Concat(array));
				this.fiv();
			}
		}

		// Token: 0x06003499 RID: 13465 RVA: 0x00192E8B File Offset: 0x0019108B
		[CompilerGenerated]
		private void mip(UniWindowController.uc a)
		{
			this.fir();
			this.fim(a.xdr() + a.ToString());
			this.fiv();
		}

		// Token: 0x0600349A RID: 13466 RVA: 0x00192EB6 File Offset: 0x001910B6
		[CompilerGenerated]
		private void fji(int a)
		{
			this.lmx.jav((UniWindowController.ua)a);
		}

		// Token: 0x0600349B RID: 13467 RVA: 0x00192EC4 File Offset: 0x001910C4
		public void hhy()
		{
			if (!this.lmx)
			{
				return;
			}
			string text = a.xds() + this.lmx.oiy.ToString();
			if (this.clientSizeText)
			{
				this.clientSizeText.text = text;
			}
		}

		// Token: 0x0600349C RID: 13468 RVA: 0x00192C63 File Offset: 0x00190E63
		[CompilerGenerated]
		private void gru(float a)
		{
			this.lmx.oip = a;
		}

		// Token: 0x0600349D RID: 13469 RVA: 0x00192F1C File Offset: 0x0019111C
		[CompilerGenerated]
		private void fjl(UniWindowController.uc a)
		{
			this.fir();
			this.fim(a.xdt() + a.ToString());
			this.fiv();
		}

		// Token: 0x0600349E RID: 13470 RVA: 0x00192F48 File Offset: 0x00191148
		private void nhs(Vector2 a)
		{
			if (this.menuPanel)
			{
				Vector2 vector = a * (this.lmz.sizeDelta.x / (float)Screen.width);
				float width = this.menuPanel.rect.width;
				float height = this.menuPanel.rect.height;
				vector.y = Mathf.Max(Mathf.Min(vector.y, (float)Screen.height - height / -4570f), height / -4641f);
				vector.x = Mathf.Max(Mathf.Min(vector.x, (float)Screen.width - width / 948f), width / -8917f);
				this.menuPanel.pivot = Vector2.one * -40f;
				this.menuPanel.anchorMin = Vector2.zero;
				this.menuPanel.anchorMax = Vector2.zero;
				this.menuPanel.anchoredPosition = vector;
				this.menuPanel.gameObject.SetActive(true);
			}
		}

		// Token: 0x0600349F RID: 13471 RVA: 0x0019305A File Offset: 0x0019125A
		[CompilerGenerated]
		private void erj(UniWindowController.uc a)
		{
			this.fir();
			this.fim(a.xdu() + a.ToString());
			this.fiv();
		}

		// Token: 0x060034A0 RID: 13472 RVA: 0x00193085 File Offset: 0x00191285
		[CompilerGenerated]
		private void nqk()
		{
			this.lmx.oix += new Vector2(4495f, -5295f);
		}

		// Token: 0x060034A1 RID: 13473 RVA: 0x001930AC File Offset: 0x001912AC
		private void kfg(bool hasFocus)
		{
			if (hasFocus)
			{
				this.fir();
				if (this.lmx)
				{
					this.fiu(a.xdv());
					return;
				}
				this.fiu(a.xdw());
			}
		}

		// Token: 0x060034A2 RID: 13474 RVA: 0x001930DB File Offset: 0x001912DB
		[CompilerGenerated]
		private void nfe(bool a)
		{
			this.lmx.oiq = a;
		}

		// Token: 0x060034A3 RID: 13475 RVA: 0x001930EC File Offset: 0x001912EC
		private void kxl()
		{
			this.lmx = UniWindowController.oim;
			this.lmy = global::UnityEngine.Object.FindObjectOfType<UniWindowMoveHandle>();
			if (this.menuPanel)
			{
				this.lmz = this.menuPanel.GetComponentInParent<Canvas>().GetComponent<RectTransform>();
			}
			this.fit();
			this.fir();
			if (this.lmx)
			{
				Toggle toggle = this.transparentToggle;
				if (toggle != null)
				{
					toggle.onValueChanged.AddListener(new UnityAction<bool>(this.fiw));
				}
				Slider slider = this.alphaSlider;
				if (slider != null)
				{
					slider.onValueChanged.AddListener(new UnityAction<float>(this.fix));
				}
				Toggle toggle2 = this.topmostToggle;
				if (toggle2 != null)
				{
					toggle2.onValueChanged.AddListener(new UnityAction<bool>(this.fiy));
				}
				Toggle toggle3 = this.bottommostToggle;
				if (toggle3 != null)
				{
					toggle3.onValueChanged.AddListener(new UnityAction<bool>(this.fiz));
				}
				Toggle toggle4 = this.zoomedToggle;
				if (toggle4 != null)
				{
					toggle4.onValueChanged.AddListener(new UnityAction<bool>(this.fja));
				}
				Toggle toggle5 = this.allowDropToggle;
				if (toggle5 != null)
				{
					toggle5.onValueChanged.AddListener(new UnityAction<bool>(this.fjb));
				}
				TMP_Dropdown tmp_Dropdown = this.fitWindowDropdown;
				if (tmp_Dropdown != null)
				{
					tmp_Dropdown.onValueChanged.AddListener(new UnityAction<int>(this.fjc));
				}
				Button button = this.widthDownButton;
				if (button != null)
				{
					button.onClick.AddListener(new UnityAction(this.fjd));
				}
				Button button2 = this.widthUpButton;
				if (button2 != null)
				{
					button2.onClick.AddListener(new UnityAction(this.fje));
				}
				Button button3 = this.heightDownButton;
				if (button3 != null)
				{
					button3.onClick.AddListener(new UnityAction(this.fjf));
				}
				Button button4 = this.heightUpButton;
				if (button4 != null)
				{
					button4.onClick.AddListener(new UnityAction(this.fjg));
				}
				Toggle toggle6 = this.clickThroughToggle;
				if (toggle6 != null)
				{
					toggle6.onValueChanged.AddListener(new UnityAction<bool>(this.fjh));
				}
				Dropdown dropdown = this.transparentTypeDropdown;
				if (dropdown != null)
				{
					dropdown.onValueChanged.AddListener(new UnityAction<int>(this.fji));
				}
				Dropdown dropdown2 = this.hitTestTypeDropdown;
				if (dropdown2 != null)
				{
					dropdown2.onValueChanged.AddListener(new UnityAction<int>(this.fjj));
				}
				Button button5 = this.menuCloseButton;
				if (button5 != null)
				{
					button5.onClick.AddListener(new UnityAction(this.fiq));
				}
				if (this.lmy)
				{
					Toggle toggle7 = this.dragMoveToggle;
					if (toggle7 != null)
					{
						toggle7.onValueChanged.AddListener(new UnityAction<bool>(this.fjk));
					}
				}
				this.lmx.OnStateChanged += this.fjl;
				this.lmx.OnMonitorChanged += this.fjm;
				this.lmx.OnDropFiles += this.fjn;
			}
			Toggle toggle8 = this.showBorderlineToggle;
			if (toggle8 == null)
			{
				return;
			}
			toggle8.onValueChanged.AddListener(new UnityAction<bool>(this.fjo));
		}

		// Token: 0x060034A4 RID: 13476 RVA: 0x001933E4 File Offset: 0x001915E4
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
		private void Update()
		{
			this.fis();
			if (this.lnf + this.lng < Time.time)
			{
				this.fio();
			}
			if (this.lmx)
			{
				if (Input.GetKeyUp(KeyCode.F))
				{
					this.lmx.oiq = !this.lmx.oiq;
				}
				if (Input.GetKeyUp(KeyCode.B))
				{
					this.lmx.oir = !this.lmx.oir;
				}
			}
		}

		// Token: 0x060034A5 RID: 13477 RVA: 0x00193462 File Offset: 0x00191662
		[CompilerGenerated]
		private void fja(bool a)
		{
			this.lmx.ois = a;
		}

		// Token: 0x060034A6 RID: 13478 RVA: 0x00192C41 File Offset: 0x00190E41
		public void fiu(string a)
		{
			if (this.messageText)
			{
				this.messageText.text = a;
				return;
			}
			Debug.Log(a);
		}

		// Token: 0x060034A7 RID: 13479 RVA: 0x00193470 File Offset: 0x00191670
		[CompilerGenerated]
		private void fnq(int a)
		{
			this.fin(a);
		}

		// Token: 0x060034A8 RID: 13480 RVA: 0x00193479 File Offset: 0x00191679
		[CompilerGenerated]
		private void fjm()
		{
			this.fit();
			this.fir();
			this.fim(a.xdx());
			this.fiv();
		}

		// Token: 0x060034A9 RID: 13481 RVA: 0x00193498 File Offset: 0x00191698
		[CompilerGenerated]
		private void mdx()
		{
			this.fit();
			this.fir();
			this.fim(a.xdy());
			this.fiv();
		}

		// Token: 0x060034AA RID: 13482 RVA: 0x001934B7 File Offset: 0x001916B7
		[CompilerGenerated]
		private void fmv(bool a)
		{
			this.lmx.oir = a;
		}

		// Token: 0x060034AB RID: 13483 RVA: 0x001934B7 File Offset: 0x001916B7
		[CompilerGenerated]
		private void juk(bool a)
		{
			this.lmx.oir = a;
		}

		// Token: 0x060034AC RID: 13484 RVA: 0x001934C5 File Offset: 0x001916C5
		[CompilerGenerated]
		private void fjg()
		{
			this.lmx.oix += new Vector2(0f, 100f);
		}

		// Token: 0x060034AD RID: 13485 RVA: 0x001934EC File Offset: 0x001916EC
		[CompilerGenerated]
		private void fjh(bool a)
		{
			this.lmx.oin = a;
		}

		// Token: 0x060034AE RID: 13486 RVA: 0x001934B7 File Offset: 0x001916B7
		[CompilerGenerated]
		private void fiz(bool a)
		{
			this.lmx.oir = a;
		}

		// Token: 0x060034AF RID: 13487 RVA: 0x001934FA File Offset: 0x001916FA
		[CompilerGenerated]
		private void fjn(string[] a)
		{
			this.fim(string.Join(Environment.NewLine, a));
		}

		// Token: 0x060034B0 RID: 13488 RVA: 0x00193510 File Offset: 0x00191710
		private void lcn()
		{
			this.lmx = UniWindowController.oim;
			this.lmy = global::UnityEngine.Object.FindObjectOfType<UniWindowMoveHandle>();
			if (this.menuPanel)
			{
				this.lmz = this.menuPanel.GetComponentInParent<Canvas>().GetComponent<RectTransform>();
			}
			this.fit();
			this.fir();
			if (this.lmx)
			{
				Toggle toggle = this.transparentToggle;
				if (toggle != null)
				{
					toggle.onValueChanged.AddListener(new UnityAction<bool>(this.fiw));
				}
				Slider slider = this.alphaSlider;
				if (slider != null)
				{
					slider.onValueChanged.AddListener(new UnityAction<float>(this.fix));
				}
				Toggle toggle2 = this.topmostToggle;
				if (toggle2 != null)
				{
					toggle2.onValueChanged.AddListener(new UnityAction<bool>(this.fiy));
				}
				Toggle toggle3 = this.bottommostToggle;
				if (toggle3 != null)
				{
					toggle3.onValueChanged.AddListener(new UnityAction<bool>(this.fiz));
				}
				Toggle toggle4 = this.zoomedToggle;
				if (toggle4 != null)
				{
					toggle4.onValueChanged.AddListener(new UnityAction<bool>(this.fja));
				}
				Toggle toggle5 = this.allowDropToggle;
				if (toggle5 != null)
				{
					toggle5.onValueChanged.AddListener(new UnityAction<bool>(this.fjb));
				}
				TMP_Dropdown tmp_Dropdown = this.fitWindowDropdown;
				if (tmp_Dropdown != null)
				{
					tmp_Dropdown.onValueChanged.AddListener(new UnityAction<int>(this.fjc));
				}
				Button button = this.widthDownButton;
				if (button != null)
				{
					button.onClick.AddListener(new UnityAction(this.fjd));
				}
				Button button2 = this.widthUpButton;
				if (button2 != null)
				{
					button2.onClick.AddListener(new UnityAction(this.fje));
				}
				Button button3 = this.heightDownButton;
				if (button3 != null)
				{
					button3.onClick.AddListener(new UnityAction(this.fjf));
				}
				Button button4 = this.heightUpButton;
				if (button4 != null)
				{
					button4.onClick.AddListener(new UnityAction(this.fjg));
				}
				Toggle toggle6 = this.clickThroughToggle;
				if (toggle6 != null)
				{
					toggle6.onValueChanged.AddListener(new UnityAction<bool>(this.fjh));
				}
				Dropdown dropdown = this.transparentTypeDropdown;
				if (dropdown != null)
				{
					dropdown.onValueChanged.AddListener(new UnityAction<int>(this.fji));
				}
				Dropdown dropdown2 = this.hitTestTypeDropdown;
				if (dropdown2 != null)
				{
					dropdown2.onValueChanged.AddListener(new UnityAction<int>(this.fjj));
				}
				Button button5 = this.menuCloseButton;
				if (button5 != null)
				{
					button5.onClick.AddListener(new UnityAction(this.fiq));
				}
				if (this.lmy)
				{
					Toggle toggle7 = this.dragMoveToggle;
					if (toggle7 != null)
					{
						toggle7.onValueChanged.AddListener(new UnityAction<bool>(this.fjk));
					}
				}
				this.lmx.OnStateChanged += this.fjl;
				this.lmx.OnMonitorChanged += this.fjm;
				this.lmx.OnDropFiles += this.fjn;
			}
			Toggle toggle8 = this.showBorderlineToggle;
			if (toggle8 == null)
			{
				return;
			}
			toggle8.onValueChanged.AddListener(new UnityAction<bool>(this.fjo));
		}

		// Token: 0x060034B1 RID: 13489 RVA: 0x00193470 File Offset: 0x00191670
		[CompilerGenerated]
		private void ojv(int a)
		{
			this.fin(a);
		}

		// Token: 0x060034B2 RID: 13490 RVA: 0x00193805 File Offset: 0x00191A05
		[CompilerGenerated]
		private void fje()
		{
			this.lmx.oix += new Vector2(100f, 0f);
		}

		// Token: 0x060034B3 RID: 13491 RVA: 0x0019382C File Offset: 0x00191A2C
		private void ty()
		{
			if (this.lmx)
			{
				Vector2 vector = this.lmx.oiw;
				string[] array = new string[8];
				array[0] = a.xdz();
				int num = 1;
				Vector2 vector2 = vector;
				array[num] = vector2.ToString();
				array[2] = a.xea();
				array[3] = this.lmx.oix.ToString();
				array[4] = a.xeb();
				array[5] = (this.lmx.oiz - vector).ToString();
				array[6] = a.xec();
				array[7] = Input.mousePosition.ToString();
				this.fiu(string.Concat(array));
				this.fiv();
			}
		}

		// Token: 0x060034B4 RID: 13492 RVA: 0x001938F7 File Offset: 0x00191AF7
		[CompilerGenerated]
		private void fjo(bool a)
		{
			this.borderlinePanel.gameObject.SetActive(a);
		}

		// Token: 0x060034B5 RID: 13493 RVA: 0x00192DB1 File Offset: 0x00190FB1
		[CompilerGenerated]
		private void fjk(bool a)
		{
			this.lmy.enabled = a;
		}

		// Token: 0x060034B6 RID: 13494 RVA: 0x0019390A File Offset: 0x00191B0A
		[CompilerGenerated]
		private void fjb(bool a)
		{
			this.lmx.oiv = a;
		}

		// Token: 0x060034B7 RID: 13495 RVA: 0x00192C63 File Offset: 0x00190E63
		[CompilerGenerated]
		private void ipj(float a)
		{
			this.lmx.oip = a;
		}

		// Token: 0x060034B8 RID: 13496 RVA: 0x00193918 File Offset: 0x00191B18
		private void fip(Vector2 a)
		{
			if (this.menuPanel)
			{
				Vector2 vector = a * (this.lmz.sizeDelta.x / (float)Screen.width);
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

		// Token: 0x060034B9 RID: 13497 RVA: 0x00193A2A File Offset: 0x00191C2A
		private void vi(bool hasFocus)
		{
			if (hasFocus)
			{
				this.fir();
				if (this.lmx)
				{
					this.fiu(a.xed());
					return;
				}
				this.fiu(a.xee());
			}
		}

		// Token: 0x060034BA RID: 13498 RVA: 0x00192EB6 File Offset: 0x001910B6
		[CompilerGenerated]
		private void doo(int a)
		{
			this.lmx.jav((UniWindowController.ua)a);
		}

		// Token: 0x060034BB RID: 13499 RVA: 0x00193A59 File Offset: 0x00191C59
		private void fro(string a)
		{
			this.lnf = Time.time;
			if (this.messageText)
			{
				this.messageText.text = a;
			}
			Debug.Log(a);
		}

		// Token: 0x060034BC RID: 13500 RVA: 0x00193A85 File Offset: 0x00191C85
		private void ets(bool hasFocus)
		{
			if (hasFocus)
			{
				this.fir();
				if (this.lmx)
				{
					this.fiu(a.xef());
					return;
				}
				this.fiu(a.xeg());
			}
		}

		// Token: 0x060034BD RID: 13501 RVA: 0x00193AB4 File Offset: 0x00191CB4
		private void fin(int a)
		{
			if (!this.lmx)
			{
				return;
			}
			if (a < 1)
			{
				this.lmx.oit = false;
				if (this.zoomedToggle)
				{
					this.zoomedToggle.interactable = true;
					return;
				}
			}
			else
			{
				this.lmx.oiu = a - 1;
				this.lmx.oit = true;
				if (this.zoomedToggle)
				{
					this.zoomedToggle.interactable = false;
				}
			}
		}

		// Token: 0x060034BE RID: 13502 RVA: 0x00193B2C File Offset: 0x00191D2C
		[CompilerGenerated]
		private void fjd()
		{
			this.lmx.oix += new Vector2(-100f, 0f);
		}

		// Token: 0x060034BF RID: 13503 RVA: 0x001938F7 File Offset: 0x00191AF7
		[CompilerGenerated]
		private void ful(bool a)
		{
			this.borderlinePanel.gameObject.SetActive(a);
		}

		// Token: 0x060034C0 RID: 13504 RVA: 0x00193B53 File Offset: 0x00191D53
		private void ebq()
		{
			if (this.menuPanel)
			{
				this.menuPanel.gameObject.SetActive(false);
			}
		}

		// Token: 0x060034C1 RID: 13505 RVA: 0x00192C63 File Offset: 0x00190E63
		[CompilerGenerated]
		private void lhz(float a)
		{
			this.lmx.oip = a;
		}

		// Token: 0x060034C2 RID: 13506 RVA: 0x00193A59 File Offset: 0x00191C59
		private void ciu(string a)
		{
			this.lnf = Time.time;
			if (this.messageText)
			{
				this.messageText.text = a;
			}
			Debug.Log(a);
		}

		// Token: 0x060034C3 RID: 13507 RVA: 0x00193470 File Offset: 0x00191670
		[CompilerGenerated]
		private void fjc(int a)
		{
			this.fin(a);
		}

		// Token: 0x060034C4 RID: 13508 RVA: 0x00192EB6 File Offset: 0x001910B6
		[CompilerGenerated]
		private void cjj(int a)
		{
			this.lmx.jav((UniWindowController.ua)a);
		}

		// Token: 0x060034C5 RID: 13509 RVA: 0x00193B74 File Offset: 0x00191D74
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
		private void Start()
		{
			this.lmx = UniWindowController.oim;
			this.lmy = global::UnityEngine.Object.FindObjectOfType<UniWindowMoveHandle>();
			if (this.menuPanel)
			{
				this.lmz = this.menuPanel.GetComponentInParent<Canvas>().GetComponent<RectTransform>();
			}
			this.fit();
			this.fir();
			if (this.lmx)
			{
				Toggle toggle = this.transparentToggle;
				if (toggle != null)
				{
					toggle.onValueChanged.AddListener(new UnityAction<bool>(this.fiw));
				}
				Slider slider = this.alphaSlider;
				if (slider != null)
				{
					slider.onValueChanged.AddListener(new UnityAction<float>(this.fix));
				}
				Toggle toggle2 = this.topmostToggle;
				if (toggle2 != null)
				{
					toggle2.onValueChanged.AddListener(new UnityAction<bool>(this.fiy));
				}
				Toggle toggle3 = this.bottommostToggle;
				if (toggle3 != null)
				{
					toggle3.onValueChanged.AddListener(new UnityAction<bool>(this.fiz));
				}
				Toggle toggle4 = this.zoomedToggle;
				if (toggle4 != null)
				{
					toggle4.onValueChanged.AddListener(new UnityAction<bool>(this.fja));
				}
				Toggle toggle5 = this.allowDropToggle;
				if (toggle5 != null)
				{
					toggle5.onValueChanged.AddListener(new UnityAction<bool>(this.fjb));
				}
				TMP_Dropdown tmp_Dropdown = this.fitWindowDropdown;
				if (tmp_Dropdown != null)
				{
					tmp_Dropdown.onValueChanged.AddListener(new UnityAction<int>(this.fjc));
				}
				Button button = this.widthDownButton;
				if (button != null)
				{
					button.onClick.AddListener(new UnityAction(this.fjd));
				}
				Button button2 = this.widthUpButton;
				if (button2 != null)
				{
					button2.onClick.AddListener(new UnityAction(this.fje));
				}
				Button button3 = this.heightDownButton;
				if (button3 != null)
				{
					button3.onClick.AddListener(new UnityAction(this.fjf));
				}
				Button button4 = this.heightUpButton;
				if (button4 != null)
				{
					button4.onClick.AddListener(new UnityAction(this.fjg));
				}
				Toggle toggle6 = this.clickThroughToggle;
				if (toggle6 != null)
				{
					toggle6.onValueChanged.AddListener(new UnityAction<bool>(this.fjh));
				}
				Dropdown dropdown = this.transparentTypeDropdown;
				if (dropdown != null)
				{
					dropdown.onValueChanged.AddListener(new UnityAction<int>(this.fji));
				}
				Dropdown dropdown2 = this.hitTestTypeDropdown;
				if (dropdown2 != null)
				{
					dropdown2.onValueChanged.AddListener(new UnityAction<int>(this.fjj));
				}
				Button button5 = this.menuCloseButton;
				if (button5 != null)
				{
					button5.onClick.AddListener(new UnityAction(this.fiq));
				}
				if (this.lmy)
				{
					Toggle toggle7 = this.dragMoveToggle;
					if (toggle7 != null)
					{
						toggle7.onValueChanged.AddListener(new UnityAction<bool>(this.fjk));
					}
				}
				this.lmx.OnStateChanged += this.fjl;
				this.lmx.OnMonitorChanged += this.fjm;
				this.lmx.OnDropFiles += this.fjn;
			}
			Toggle toggle8 = this.showBorderlineToggle;
			if (toggle8 == null)
			{
				return;
			}
			toggle8.onValueChanged.AddListener(new UnityAction<bool>(this.fjo));
		}

		// Token: 0x060034C6 RID: 13510 RVA: 0x00193E6C File Offset: 0x0019206C
		private void fit()
		{
			if (!this.fitWindowDropdown)
			{
				return;
			}
			this.fitWindowDropdown.options.RemoveRange(1, this.fitWindowDropdown.options.Count - 1);
			if (!this.lmx)
			{
				this.fitWindowDropdown.value = 0;
				return;
			}
			int num = UniWindowController.jbb();
			for (int i = 0; i < num; i++)
			{
				this.fitWindowDropdown.options.Add(new TMP_Dropdown.OptionData(MainController.kfg.i18N_Controller.dhi(a.xeh(), null) + i.ToString()));
			}
			if (this.lmx.oiu >= num)
			{
				this.lmx.oiu = num - 1;
			}
		}

		// Token: 0x060034C7 RID: 13511 RVA: 0x00193A59 File Offset: 0x00191C59
		private void gwt(string a)
		{
			this.lnf = Time.time;
			if (this.messageText)
			{
				this.messageText.text = a;
			}
			Debug.Log(a);
		}

		// Token: 0x060034C9 RID: 13513 RVA: 0x00193F5C File Offset: 0x0019215C
		private void fhv()
		{
			this.fis();
			if (this.lnf + this.lng < Time.time)
			{
				this.fio();
			}
			if (this.lmx)
			{
				if (Input.GetKeyUp(KeyCode.Exclaim))
				{
					this.lmx.oiq = !this.lmx.oiq;
				}
				if (Input.GetKeyUp((KeyCode)23))
				{
					this.lmx.oir = !this.lmx.oir;
				}
			}
		}

		// Token: 0x060034CA RID: 13514 RVA: 0x00193FDC File Offset: 0x001921DC
		public void fis()
		{
			if (this.lmx)
			{
				if (this.clickThroughToggle)
				{
					this.clickThroughToggle.SetIsOnWithoutNotify(this.lmx.oin);
					if (this.lmx.hitTestType == UniWindowController.ub.None)
					{
						this.clickThroughToggle.interactable = true;
					}
					else
					{
						this.clickThroughToggle.interactable = false;
					}
				}
				if (this.lmx.hitTestType == UniWindowController.ub.Opacity && this.lmx.oio)
				{
					if (this.pickedColorImage)
					{
						this.pickedColorImage.color = this.lmx.pickedColor;
					}
					if (this.pickedColorText)
					{
						this.pickedColorText.text = string.Format(a.xei(), this.lmx.pickedColor.a);
						this.pickedColorText.color = Color.black;
						return;
					}
				}
				else
				{
					if (this.pickedColorImage)
					{
						this.pickedColorImage.color = Color.gray;
					}
					if (this.pickedColorText)
					{
						this.pickedColorText.text = a.xej();
						this.pickedColorText.color = Color.gray;
					}
				}
			}
		}

		// Token: 0x060034CB RID: 13515 RVA: 0x001930DB File Offset: 0x001912DB
		[CompilerGenerated]
		private void fiy(bool a)
		{
			this.lmx.oiq = a;
		}

		// Token: 0x060034CC RID: 13516 RVA: 0x00194119 File Offset: 0x00192319
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
		private void OnApplicationFocus(bool hasFocus)
		{
			if (hasFocus)
			{
				this.fir();
				if (this.lmx)
				{
					this.fiu(a.xek());
					return;
				}
				this.fiu(a.xel());
			}
		}

		// Token: 0x060034CD RID: 13517 RVA: 0x00194148 File Offset: 0x00192348
		[CompilerGenerated]
		private void fjf()
		{
			this.lmx.oix += new Vector2(0f, -100f);
		}

		// Token: 0x060034CE RID: 13518 RVA: 0x00194170 File Offset: 0x00192370
		private void nyj()
		{
			if (this.lmx)
			{
				Vector2 vector = this.lmx.oiw;
				string[] array = new string[8];
				array[0] = a.xem();
				int num = 1;
				Vector2 vector2 = vector;
				array[num] = vector2.ToString();
				array[2] = a.xen();
				array[3] = this.lmx.oix.ToString();
				array[4] = a.xeo();
				array[5] = (this.lmx.oiz - vector).ToString();
				array[6] = a.xep();
				array[7] = Input.mousePosition.ToString();
				this.fiu(string.Concat(array));
				this.fiv();
			}
		}

		// Token: 0x060034CF RID: 13519 RVA: 0x0019423B File Offset: 0x0019243B
		[CompilerGenerated]
		private void fiw(bool a)
		{
			this.lmx.oio = a;
		}

		// Token: 0x060034D0 RID: 13520 RVA: 0x001930DB File Offset: 0x001912DB
		[CompilerGenerated]
		private void cxz(bool a)
		{
			this.lmx.oiq = a;
		}

		// Token: 0x060034D1 RID: 13521 RVA: 0x0019424C File Offset: 0x0019244C
		private void tu()
		{
			if (!this.fitWindowDropdown)
			{
				return;
			}
			this.fitWindowDropdown.options.RemoveRange(1, this.fitWindowDropdown.options.Count - 1);
			if (!this.lmx)
			{
				this.fitWindowDropdown.value = 0;
				return;
			}
			int num = UniWindowController.jbb();
			for (int i = 0; i < num; i++)
			{
				this.fitWindowDropdown.options.Add(new TMP_Dropdown.OptionData(MainController.kfg.i18N_Controller.dhi(a.xeq(), null) + i.ToString()));
			}
			if (this.lmx.oiu >= num)
			{
				this.lmx.oiu = num - 1;
			}
		}

		// Token: 0x060034D2 RID: 13522 RVA: 0x00193B53 File Offset: 0x00191D53
		private void fiq()
		{
			if (this.menuPanel)
			{
				this.menuPanel.gameObject.SetActive(false);
			}
		}

		// Token: 0x060034D3 RID: 13523 RVA: 0x00194308 File Offset: 0x00192508
		private void dkp()
		{
			if (!this.fitWindowDropdown)
			{
				return;
			}
			this.fitWindowDropdown.options.RemoveRange(1, this.fitWindowDropdown.options.Count - 1);
			if (!this.lmx)
			{
				this.fitWindowDropdown.value = 0;
				return;
			}
			int num = UniWindowController.jbb();
			for (int i = 0; i < num; i++)
			{
				this.fitWindowDropdown.options.Add(new TMP_Dropdown.OptionData(MainController.kfg.i18N_Controller.dhi(a.xer(), null) + i.ToString()));
			}
			if (this.lmx.oiu >= num)
			{
				this.lmx.oiu = num - 1;
			}
		}

		// Token: 0x060034D4 RID: 13524 RVA: 0x001943C4 File Offset: 0x001925C4
		private void kuc()
		{
			this.fis();
			if (this.lnf + this.lng < Time.time)
			{
				this.fio();
			}
			if (this.lmx)
			{
				if (Input.GetKeyUp((KeyCode)(-65)))
				{
					this.lmx.oiq = !this.lmx.oiq;
				}
				if (Input.GetKeyUp((KeyCode)(-75)))
				{
					this.lmx.oir = !this.lmx.oir;
				}
			}
		}

		// Token: 0x060034D5 RID: 13525 RVA: 0x00194442 File Offset: 0x00192642
		[CompilerGenerated]
		private void klz(UniWindowController.uc a)
		{
			this.fir();
			this.fim(a.xes() + a.ToString());
			this.fiv();
		}

		// Token: 0x060034D6 RID: 13526 RVA: 0x0019423B File Offset: 0x0019243B
		[CompilerGenerated]
		private void lai(bool a)
		{
			this.lmx.oio = a;
		}

		// Token: 0x060034D7 RID: 13527 RVA: 0x00194470 File Offset: 0x00192670
		private void kfp(Vector2 a)
		{
			if (this.menuPanel)
			{
				Vector2 vector = a * (this.lmz.sizeDelta.x / (float)Screen.width);
				float width = this.menuPanel.rect.width;
				float height = this.menuPanel.rect.height;
				vector.y = Mathf.Max(Mathf.Min(vector.y, (float)Screen.height - height / 862f), height / -7642f);
				vector.x = Mathf.Max(Mathf.Min(vector.x, (float)Screen.width - width / 1705f), width / 8077f);
				this.menuPanel.pivot = Vector2.one * 5554f;
				this.menuPanel.anchorMin = Vector2.zero;
				this.menuPanel.anchorMax = Vector2.zero;
				this.menuPanel.anchoredPosition = vector;
				this.menuPanel.gameObject.SetActive(true);
			}
		}

		// Token: 0x060034D8 RID: 13528 RVA: 0x00193A59 File Offset: 0x00191C59
		private void fnj(string a)
		{
			this.lnf = Time.time;
			if (this.messageText)
			{
				this.messageText.text = a;
			}
			Debug.Log(a);
		}

		// Token: 0x060034D9 RID: 13529 RVA: 0x001930DB File Offset: 0x001912DB
		[CompilerGenerated]
		private void cfb(bool a)
		{
			this.lmx.oiq = a;
		}

		// Token: 0x060034DA RID: 13530 RVA: 0x00194584 File Offset: 0x00192784
		public void hxo()
		{
			if (this.lmx)
			{
				if (this.clickThroughToggle)
				{
					this.clickThroughToggle.SetIsOnWithoutNotify(this.lmx.oin);
					if (this.lmx.hitTestType == UniWindowController.ub.None)
					{
						this.clickThroughToggle.interactable = true;
					}
					else
					{
						this.clickThroughToggle.interactable = false;
					}
				}
				if (this.lmx.hitTestType == UniWindowController.ub.Opacity && this.lmx.oio)
				{
					if (this.pickedColorImage)
					{
						this.pickedColorImage.color = this.lmx.pickedColor;
					}
					if (this.pickedColorText)
					{
						this.pickedColorText.text = string.Format(a.xet(), this.lmx.pickedColor.a);
						this.pickedColorText.color = Color.black;
						return;
					}
				}
				else
				{
					if (this.pickedColorImage)
					{
						this.pickedColorImage.color = Color.gray;
					}
					if (this.pickedColorText)
					{
						this.pickedColorText.text = a.xeu();
						this.pickedColorText.color = Color.gray;
					}
				}
			}
		}

		// Token: 0x060034DB RID: 13531 RVA: 0x0019423B File Offset: 0x0019243B
		[CompilerGenerated]
		private void nxu(bool a)
		{
			this.lmx.oio = a;
		}

		// Token: 0x060034DC RID: 13532 RVA: 0x001930DB File Offset: 0x001912DB
		[CompilerGenerated]
		private void nes(bool a)
		{
			this.lmx.oiq = a;
		}

		// Token: 0x060034DD RID: 13533 RVA: 0x001946C4 File Offset: 0x001928C4
		private void fir()
		{
			if (this.lmx)
			{
				if (this.transparentToggle)
				{
					this.transparentToggle.SetIsOnWithoutNotify(this.lmx.oio);
				}
				if (this.alphaSlider)
				{
					this.alphaSlider.SetValueWithoutNotify(this.lmx.oip);
				}
				if (this.topmostToggle)
				{
					this.topmostToggle.SetIsOnWithoutNotify(this.lmx.oiq);
				}
				if (this.bottommostToggle)
				{
					this.bottommostToggle.SetIsOnWithoutNotify(this.lmx.oir);
				}
				if (this.zoomedToggle)
				{
					this.zoomedToggle.SetIsOnWithoutNotify(this.lmx.ois);
				}
				if (this.allowDropToggle)
				{
					this.allowDropToggle.SetIsOnWithoutNotify(this.lmx.oiv);
				}
				if (this.dragMoveToggle)
				{
					this.dragMoveToggle.isOn = this.lmy && this.lmy.isActiveAndEnabled;
				}
				if (this.fitWindowDropdown)
				{
					if (this.lmx.oit)
					{
						this.fitWindowDropdown.value = this.lmx.oiu + 1;
						if (this.zoomedToggle)
						{
							this.zoomedToggle.interactable = false;
						}
					}
					else
					{
						this.fitWindowDropdown.value = 0;
						if (this.zoomedToggle)
						{
							this.zoomedToggle.interactable = true;
						}
					}
					this.fitWindowDropdown.RefreshShownValue();
				}
				if (this.transparentTypeDropdown)
				{
					this.transparentTypeDropdown.value = (int)this.lmx.transparentType;
					this.transparentTypeDropdown.RefreshShownValue();
				}
				if (this.hitTestTypeDropdown)
				{
					this.hitTestTypeDropdown.value = (int)this.lmx.hitTestType;
					this.hitTestTypeDropdown.RefreshShownValue();
				}
				this.fis();
			}
			if (this.showBorderlineToggle && this.borderlinePanel)
			{
				this.borderlinePanel.gameObject.SetActive(this.showBorderlineToggle.isOn);
			}
		}

		// Token: 0x060034DE RID: 13534 RVA: 0x001948FA File Offset: 0x00192AFA
		[CompilerGenerated]
		private void lit()
		{
			this.fit();
			this.fir();
			this.fim(a.xev());
			this.fiv();
		}

		// Token: 0x060034DF RID: 13535 RVA: 0x00193A59 File Offset: 0x00191C59
		private void fim(string a)
		{
			this.lnf = Time.time;
			if (this.messageText)
			{
				this.messageText.text = a;
			}
			Debug.Log(a);
		}

		// Token: 0x060034E0 RID: 13536 RVA: 0x00194919 File Offset: 0x00192B19
		[CompilerGenerated]
		private void kjc(int a)
		{
			this.lmx.hitTestType = (UniWindowController.ub)a;
		}

		// Token: 0x060034E1 RID: 13537 RVA: 0x00194928 File Offset: 0x00192B28
		private void lvr(Vector2 a)
		{
			if (this.menuPanel)
			{
				Vector2 vector = a * (this.lmz.sizeDelta.x / (float)Screen.width);
				float width = this.menuPanel.rect.width;
				float height = this.menuPanel.rect.height;
				vector.y = Mathf.Max(Mathf.Min(vector.y, (float)Screen.height - height / -3617f), height / 3108f);
				vector.x = Mathf.Max(Mathf.Min(vector.x, (float)Screen.width - width / 6424f), width / -2562f);
				this.menuPanel.pivot = Vector2.one * -4640f;
				this.menuPanel.anchorMin = Vector2.zero;
				this.menuPanel.anchorMax = Vector2.zero;
				this.menuPanel.anchoredPosition = vector;
				this.menuPanel.gameObject.SetActive(true);
			}
		}

		// Token: 0x060034E2 RID: 13538 RVA: 0x00192EB6 File Offset: 0x001910B6
		[CompilerGenerated]
		private void ntz(int a)
		{
			this.lmx.jav((UniWindowController.ua)a);
		}

		// Token: 0x060034E3 RID: 13539 RVA: 0x00194A3C File Offset: 0x00192C3C
		private void nc(int a)
		{
			if (!this.lmx)
			{
				return;
			}
			if (a < 1)
			{
				this.lmx.oit = false;
				if (this.zoomedToggle)
				{
					this.zoomedToggle.interactable = true;
					return;
				}
			}
			else
			{
				this.lmx.oiu = a - 1;
				this.lmx.oit = true;
				if (this.zoomedToggle)
				{
					this.zoomedToggle.interactable = false;
				}
			}
		}

		// Token: 0x060034E4 RID: 13540 RVA: 0x00194AB4 File Offset: 0x00192CB4
		private void bk(Vector2 a)
		{
			if (this.menuPanel)
			{
				Vector2 vector = a * (this.lmz.sizeDelta.x / (float)Screen.width);
				float width = this.menuPanel.rect.width;
				float height = this.menuPanel.rect.height;
				vector.y = Mathf.Max(Mathf.Min(vector.y, (float)Screen.height - height / 7000f), height / -5632f);
				vector.x = Mathf.Max(Mathf.Min(vector.x, (float)Screen.width - width / 7963f), width / -1213f);
				this.menuPanel.pivot = Vector2.one * 9255f;
				this.menuPanel.anchorMin = Vector2.zero;
				this.menuPanel.anchorMax = Vector2.zero;
				this.menuPanel.anchoredPosition = vector;
				this.menuPanel.gameObject.SetActive(true);
			}
		}

		// Token: 0x060034E5 RID: 13541 RVA: 0x00194BC8 File Offset: 0x00192DC8
		private void jhn()
		{
			if (!this.fitWindowDropdown)
			{
				return;
			}
			this.fitWindowDropdown.options.RemoveRange(1, this.fitWindowDropdown.options.Count - 1);
			if (!this.lmx)
			{
				this.fitWindowDropdown.value = 0;
				return;
			}
			int num = UniWindowController.jbb();
			for (int i = 0; i < num; i++)
			{
				this.fitWindowDropdown.options.Add(new TMP_Dropdown.OptionData(MainController.kfg.i18N_Controller.dhi(a.xew(), null) + i.ToString()));
			}
			if (this.lmx.oiu >= num)
			{
				this.lmx.oiu = num - 1;
			}
		}

		// Token: 0x060034E6 RID: 13542 RVA: 0x00192DB1 File Offset: 0x00190FB1
		[CompilerGenerated]
		private void glb(bool a)
		{
			this.lmy.enabled = a;
		}

		// Token: 0x060034E7 RID: 13543 RVA: 0x00194C84 File Offset: 0x00192E84
		[CompilerGenerated]
		private void fqz(UniWindowController.uc a)
		{
			this.fir();
			this.fim(a.xex() + a.ToString());
			this.fiv();
		}

		// Token: 0x060034E8 RID: 13544 RVA: 0x00192EB6 File Offset: 0x001910B6
		[CompilerGenerated]
		private void cgq(int a)
		{
			this.lmx.jav((UniWindowController.ua)a);
		}

		// Token: 0x060034E9 RID: 13545 RVA: 0x00192C63 File Offset: 0x00190E63
		[CompilerGenerated]
		private void gfn(float a)
		{
			this.lmx.oip = a;
		}

		// Token: 0x060034EA RID: 13546 RVA: 0x00193462 File Offset: 0x00191662
		[CompilerGenerated]
		private void okw(bool a)
		{
			this.lmx.ois = a;
		}

		// Token: 0x060034EB RID: 13547 RVA: 0x001934B7 File Offset: 0x001916B7
		[CompilerGenerated]
		private void bov(bool a)
		{
			this.lmx.oir = a;
		}

		// Token: 0x060034EC RID: 13548 RVA: 0x00194CAF File Offset: 0x00192EAF
		private void ezm(bool hasFocus)
		{
			if (hasFocus)
			{
				this.fir();
				if (this.lmx)
				{
					this.fiu(a.xey());
					return;
				}
				this.fiu(a.xez());
			}
		}

		// Token: 0x060034ED RID: 13549 RVA: 0x00194CE0 File Offset: 0x00192EE0
		private void dom()
		{
			if (this.lmx)
			{
				Vector2 vector = this.lmx.oiw;
				string[] array = new string[8];
				array[0] = a.xfa();
				int num = 1;
				Vector2 vector2 = vector;
				array[num] = vector2.ToString();
				array[2] = a.xfb();
				array[3] = this.lmx.oix.ToString();
				array[4] = a.xfc();
				array[5] = (this.lmx.oiz - vector).ToString();
				array[6] = a.xfd();
				array[7] = Input.mousePosition.ToString();
				this.fiu(string.Concat(array));
				this.fiv();
			}
		}

		// Token: 0x060034EE RID: 13550 RVA: 0x00194DAC File Offset: 0x00192FAC
		private void ngg()
		{
			if (this.lmx)
			{
				Vector2 vector = this.lmx.oiw;
				string[] array = new string[8];
				array[0] = a.xfe();
				int num = 1;
				Vector2 vector2 = vector;
				array[num] = vector2.ToString();
				array[2] = a.xff();
				array[3] = this.lmx.oix.ToString();
				array[4] = a.xfg();
				array[5] = (this.lmx.oiz - vector).ToString();
				array[6] = a.xfh();
				array[7] = Input.mousePosition.ToString();
				this.fiu(string.Concat(array));
				this.fiv();
			}
		}

		// Token: 0x060034EF RID: 13551 RVA: 0x00194E78 File Offset: 0x00193078
		public void fiv()
		{
			if (!this.lmx)
			{
				return;
			}
			string text = a.xfi() + this.lmx.oiy.ToString();
			if (this.clientSizeText)
			{
				this.clientSizeText.text = text;
			}
		}

		// Token: 0x060034F0 RID: 13552 RVA: 0x00193B53 File Offset: 0x00191D53
		private void oud()
		{
			if (this.menuPanel)
			{
				this.menuPanel.gameObject.SetActive(false);
			}
		}

		// Token: 0x060034F1 RID: 13553 RVA: 0x001938F7 File Offset: 0x00191AF7
		[CompilerGenerated]
		private void mdk(bool a)
		{
			this.borderlinePanel.gameObject.SetActive(a);
		}

		// Token: 0x060034F2 RID: 13554 RVA: 0x00194ED0 File Offset: 0x001930D0
		public void ltt()
		{
			if (this.lmx)
			{
				if (this.clickThroughToggle)
				{
					this.clickThroughToggle.SetIsOnWithoutNotify(this.lmx.oin);
					if (this.lmx.hitTestType == UniWindowController.ub.None)
					{
						this.clickThroughToggle.interactable = true;
					}
					else
					{
						this.clickThroughToggle.interactable = false;
					}
				}
				if (this.lmx.hitTestType == UniWindowController.ub.Opacity && this.lmx.oio)
				{
					if (this.pickedColorImage)
					{
						this.pickedColorImage.color = this.lmx.pickedColor;
					}
					if (this.pickedColorText)
					{
						this.pickedColorText.text = string.Format(a.xfj(), this.lmx.pickedColor.a);
						this.pickedColorText.color = Color.black;
						return;
					}
				}
				else
				{
					if (this.pickedColorImage)
					{
						this.pickedColorImage.color = Color.gray;
					}
					if (this.pickedColorText)
					{
						this.pickedColorText.text = a.xfk();
						this.pickedColorText.color = Color.gray;
					}
				}
			}
		}

		// Token: 0x060034F3 RID: 13555 RVA: 0x001934FA File Offset: 0x001916FA
		[CompilerGenerated]
		private void kqt(string[] a)
		{
			this.fim(string.Join(Environment.NewLine, a));
		}

		// Token: 0x060034F4 RID: 13556 RVA: 0x00195010 File Offset: 0x00193210
		private void mqo()
		{
			this.lmx = UniWindowController.oim;
			this.lmy = global::UnityEngine.Object.FindObjectOfType<UniWindowMoveHandle>();
			if (this.menuPanel)
			{
				this.lmz = this.menuPanel.GetComponentInParent<Canvas>().GetComponent<RectTransform>();
			}
			this.fit();
			this.fir();
			if (this.lmx)
			{
				Toggle toggle = this.transparentToggle;
				if (toggle != null)
				{
					toggle.onValueChanged.AddListener(new UnityAction<bool>(this.fiw));
				}
				Slider slider = this.alphaSlider;
				if (slider != null)
				{
					slider.onValueChanged.AddListener(new UnityAction<float>(this.fix));
				}
				Toggle toggle2 = this.topmostToggle;
				if (toggle2 != null)
				{
					toggle2.onValueChanged.AddListener(new UnityAction<bool>(this.fiy));
				}
				Toggle toggle3 = this.bottommostToggle;
				if (toggle3 != null)
				{
					toggle3.onValueChanged.AddListener(new UnityAction<bool>(this.fiz));
				}
				Toggle toggle4 = this.zoomedToggle;
				if (toggle4 != null)
				{
					toggle4.onValueChanged.AddListener(new UnityAction<bool>(this.fja));
				}
				Toggle toggle5 = this.allowDropToggle;
				if (toggle5 != null)
				{
					toggle5.onValueChanged.AddListener(new UnityAction<bool>(this.fjb));
				}
				TMP_Dropdown tmp_Dropdown = this.fitWindowDropdown;
				if (tmp_Dropdown != null)
				{
					tmp_Dropdown.onValueChanged.AddListener(new UnityAction<int>(this.fjc));
				}
				Button button = this.widthDownButton;
				if (button != null)
				{
					button.onClick.AddListener(new UnityAction(this.fjd));
				}
				Button button2 = this.widthUpButton;
				if (button2 != null)
				{
					button2.onClick.AddListener(new UnityAction(this.fje));
				}
				Button button3 = this.heightDownButton;
				if (button3 != null)
				{
					button3.onClick.AddListener(new UnityAction(this.fjf));
				}
				Button button4 = this.heightUpButton;
				if (button4 != null)
				{
					button4.onClick.AddListener(new UnityAction(this.fjg));
				}
				Toggle toggle6 = this.clickThroughToggle;
				if (toggle6 != null)
				{
					toggle6.onValueChanged.AddListener(new UnityAction<bool>(this.fjh));
				}
				Dropdown dropdown = this.transparentTypeDropdown;
				if (dropdown != null)
				{
					dropdown.onValueChanged.AddListener(new UnityAction<int>(this.fji));
				}
				Dropdown dropdown2 = this.hitTestTypeDropdown;
				if (dropdown2 != null)
				{
					dropdown2.onValueChanged.AddListener(new UnityAction<int>(this.fjj));
				}
				Button button5 = this.menuCloseButton;
				if (button5 != null)
				{
					button5.onClick.AddListener(new UnityAction(this.fiq));
				}
				if (this.lmy)
				{
					Toggle toggle7 = this.dragMoveToggle;
					if (toggle7 != null)
					{
						toggle7.onValueChanged.AddListener(new UnityAction<bool>(this.fjk));
					}
				}
				this.lmx.OnStateChanged += this.fjl;
				this.lmx.OnMonitorChanged += this.fjm;
				this.lmx.OnDropFiles += this.fjn;
			}
			Toggle toggle8 = this.showBorderlineToggle;
			if (toggle8 == null)
			{
				return;
			}
			toggle8.onValueChanged.AddListener(new UnityAction<bool>(this.fjo));
		}

		// Token: 0x060034F5 RID: 13557 RVA: 0x00194919 File Offset: 0x00192B19
		[CompilerGenerated]
		private void fjj(int a)
		{
			this.lmx.hitTestType = (UniWindowController.ub)a;
		}

		// Token: 0x060034F6 RID: 13558 RVA: 0x001938F7 File Offset: 0x00191AF7
		[CompilerGenerated]
		private void lrm(bool a)
		{
			this.borderlinePanel.gameObject.SetActive(a);
		}

		// Token: 0x04000F58 RID: 3928
		private UniWindowController lmx;

		// Token: 0x04000F59 RID: 3929
		private UniWindowMoveHandle lmy;

		// Token: 0x04000F5A RID: 3930
		private RectTransform lmz;

		// Token: 0x04000F5B RID: 3931
		private float lna;

		// Token: 0x04000F5C RID: 3932
		private float lnb = 36f;

		// Token: 0x04000F5D RID: 3933
		private Vector3 lnc;

		// Token: 0x04000F5E RID: 3934
		private float lnd;

		// Token: 0x04000F5F RID: 3935
		private float lne = 0.5f;

		// Token: 0x04000F60 RID: 3936
		private float lnf = -5f;

		// Token: 0x04000F61 RID: 3937
		private float lng = 1f;

		// Token: 0x04000F62 RID: 3938
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		public Toggle transparentToggle;

		// Token: 0x04000F63 RID: 3939
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		public Slider alphaSlider;

		// Token: 0x04000F64 RID: 3940
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		public Toggle topmostToggle;

		// Token: 0x04000F65 RID: 3941
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		public Toggle bottommostToggle;

		// Token: 0x04000F66 RID: 3942
		[FormerlySerializedAs("maximizedToggle")]
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		public Toggle zoomedToggle;

		// Token: 0x04000F67 RID: 3943
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		public Toggle dragMoveToggle;

		// Token: 0x04000F68 RID: 3944
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		public Toggle allowDropToggle;

		// Token: 0x04000F69 RID: 3945
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		public TMP_Dropdown fitWindowDropdown;

		// Token: 0x04000F6A RID: 3946
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		public Toggle showBorderlineToggle;

		// Token: 0x04000F6B RID: 3947
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		public Button widthDownButton;

		// Token: 0x04000F6C RID: 3948
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		public Button widthUpButton;

		// Token: 0x04000F6D RID: 3949
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		public Button heightDownButton;

		// Token: 0x04000F6E RID: 3950
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		public Button heightUpButton;

		// Token: 0x04000F6F RID: 3951
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		public Dropdown transparentTypeDropdown;

		// Token: 0x04000F70 RID: 3952
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		public Dropdown hitTestTypeDropdown;

		// Token: 0x04000F71 RID: 3953
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		public Toggle clickThroughToggle;

		// Token: 0x04000F72 RID: 3954
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		public Image pickedColorImage;

		// Token: 0x04000F73 RID: 3955
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		public Text pickedColorText;

		// Token: 0x04000F74 RID: 3956
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		public Text messageText;

		// Token: 0x04000F75 RID: 3957
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		public Text clientSizeText;

		// Token: 0x04000F76 RID: 3958
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		public Button menuCloseButton;

		// Token: 0x04000F77 RID: 3959
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		public RectTransform menuPanel;

		// Token: 0x04000F78 RID: 3960
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		public RectTransform borderlinePanel;
	}
}
