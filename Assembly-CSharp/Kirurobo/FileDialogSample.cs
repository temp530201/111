using System;
using System.Runtime.CompilerServices;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Kirurobo
{
	// Token: 0x0200027B RID: 635
	[NotObfuscatedCause("Class: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	[NotObfuscatedCause("Namespace: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
	public class FileDialogSample : MonoBehaviour
	{
		// Token: 0x0600352E RID: 13614 RVA: 0x0019637C File Offset: 0x0019457C
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
		private void Start()
		{
			this.openFileButton.onClick.AddListener(new UnityAction(this.fkd));
			this.openMultipleFilesButton.onClick.AddListener(new UnityAction(this.fke));
			this.saveFileButton.onClick.AddListener(new UnityAction(this.fkf));
			this.messageText.text = a.xfn();
		}

		// Token: 0x0600352F RID: 13615 RVA: 0x001963F0 File Offset: 0x001945F0
		private void hix()
		{
			tw.Settings settings = default(tw.Settings);
			settings.filters = new tw.tv[]
			{
				new tw.tv(a.xfo(), new string[]
				{
					a.xfp(),
					a.xfq(),
					a.xfr(),
					a.xfs(),
					a.xft(),
					a.xfu()
				}),
				new tw.tv(a.xfv(), new string[]
				{
					a.xfw(),
					a.xfx(),
					a.xfy(),
					a.xfz()
				}),
				new tw.tv(a.xga(), new string[] { a.xgb() })
			};
			settings.flags = tw.tu.AllowMultipleSelection;
			settings.title = a.xgc();
			settings.initialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
			this.messageText.text = a.xgd();
			tw.ixa(settings, new Action<string[]>(this.fkh));
		}

		// Token: 0x06003530 RID: 13616 RVA: 0x001964E8 File Offset: 0x001946E8
		private void itl()
		{
			tw.Settings settings = default(tw.Settings);
			settings.filters = new tw.tv[]
			{
				new tw.tv(a.xge(), new string[] { a.xgf() }),
				new tw.tv(a.xgg(), new string[]
				{
					a.xgh(),
					a.xgi(),
					a.xgj(),
					a.xgk(),
					a.xgl(),
					a.xgm()
				}),
				new tw.tv(a.xgn(), new string[]
				{
					a.xgo(),
					a.xgp(),
					a.xgq(),
					a.xgr()
				})
			};
			settings.title = a.xgs();
			settings.initialDirectory = Environment.GetFolderPath((Environment.SpecialFolder)(-37));
			this.messageText.text = a.xgt();
			tw.ixa(settings, new Action<string[]>(this.fkg));
		}

		// Token: 0x06003531 RID: 13617 RVA: 0x001965D8 File Offset: 0x001947D8
		private void fni()
		{
			this.openFileButton.onClick.AddListener(new UnityAction(this.fkd));
			this.openMultipleFilesButton.onClick.AddListener(new UnityAction(this.fke));
			this.saveFileButton.onClick.AddListener(new UnityAction(this.fkf));
			this.messageText.text = a.xgu();
		}

		// Token: 0x06003532 RID: 13618 RVA: 0x0019664C File Offset: 0x0019484C
		private void fkf()
		{
			tw.Settings settings = default(tw.Settings);
			settings.filters = new tw.tv[]
			{
				new tw.tv(a.xgv(), new string[]
				{
					a.xgw(),
					a.sli()
				}),
				new tw.tv(a.xgx(), new string[]
				{
					a.xgy(),
					a.xgz(),
					a.xha(),
					a.xhb(),
					a.xhc(),
					a.xhd()
				}),
				new tw.tv(a.xhe(), new string[] { a.xhf() })
			};
			settings.title = a.xhg();
			settings.initialFile = a.xhh();
			this.messageText.text = a.s();
			tw.ixb(settings, new Action<string[]>(this.fki));
		}

		// Token: 0x06003533 RID: 13619 RVA: 0x0019672C File Offset: 0x0019492C
		private void fdc()
		{
			tw.Settings settings = default(tw.Settings);
			settings.filters = new tw.tv[]
			{
				new tw.tv(a.xhi(), new string[]
				{
					a.xhj(),
					a.xhk()
				}),
				new tw.tv(a.xhl(), new string[]
				{
					a.xhm(),
					a.xhn(),
					a.xho(),
					a.xhp(),
					a.xhq(),
					a.xhr()
				}),
				new tw.tv(a.xhs(), new string[] { a.xht() })
			};
			settings.title = a.xhu();
			settings.initialFile = a.xhv();
			this.messageText.text = a.xhw();
			tw.ixb(settings, new Action<string[]>(this.fki));
		}

		// Token: 0x06003534 RID: 13620 RVA: 0x00196809 File Offset: 0x00194A09
		[CompilerGenerated]
		private void dnp(string[] a)
		{
			this.messageText.text = a.xhx() + string.Join(a.xhy(), a);
		}

		// Token: 0x06003535 RID: 13621 RVA: 0x0019682C File Offset: 0x00194A2C
		private void ncd()
		{
			this.openFileButton.onClick.AddListener(new UnityAction(this.fkd));
			this.openMultipleFilesButton.onClick.AddListener(new UnityAction(this.fke));
			this.saveFileButton.onClick.AddListener(new UnityAction(this.fkf));
			this.messageText.text = a.xhz();
		}

		// Token: 0x06003536 RID: 13622 RVA: 0x0019689D File Offset: 0x00194A9D
		[CompilerGenerated]
		private void fkg(string[] a)
		{
			this.messageText.text = a.xia() + string.Join(a.hvq(), a);
		}

		// Token: 0x06003537 RID: 13623 RVA: 0x001968C0 File Offset: 0x00194AC0
		private void oec()
		{
			this.openFileButton.onClick.AddListener(new UnityAction(this.fkd));
			this.openMultipleFilesButton.onClick.AddListener(new UnityAction(this.fke));
			this.saveFileButton.onClick.AddListener(new UnityAction(this.fkf));
			this.messageText.text = a.xib();
		}

		// Token: 0x06003538 RID: 13624 RVA: 0x00196934 File Offset: 0x00194B34
		private void fke()
		{
			tw.Settings settings = default(tw.Settings);
			settings.filters = new tw.tv[]
			{
				new tw.tv(a.xgx(), new string[]
				{
					a.xgy(),
					a.xgz(),
					a.xha(),
					a.xhb(),
					a.xhc(),
					a.xhd()
				}),
				new tw.tv(a.xic(), new string[]
				{
					a.xgw(),
					a.xid(),
					a.xie(),
					a.xif()
				}),
				new tw.tv(a.xhe(), new string[] { a.xhf() })
			};
			settings.flags = tw.tu.AllowMultipleSelection;
			settings.title = a.xig();
			settings.initialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
			this.messageText.text = a.s();
			tw.ixa(settings, new Action<string[]>(this.fkh));
		}

		// Token: 0x06003539 RID: 13625 RVA: 0x00196A2A File Offset: 0x00194C2A
		[CompilerGenerated]
		private void era(string[] a)
		{
			this.messageText.text = a.xih() + string.Join(a.xii(), a);
		}

		// Token: 0x0600353A RID: 13626 RVA: 0x00196A4C File Offset: 0x00194C4C
		private void nls()
		{
			tw.Settings settings = default(tw.Settings);
			settings.filters = new tw.tv[]
			{
				new tw.tv(a.xij(), new string[] { a.xik() }),
				new tw.tv(a.xil(), new string[]
				{
					a.xim(),
					a.xin(),
					a.xio(),
					a.xip(),
					a.xiq(),
					a.xir()
				}),
				new tw.tv(a.xis(), new string[]
				{
					a.xit(),
					a.xiu(),
					a.xiv(),
					a.xiw()
				})
			};
			settings.title = a.xix();
			settings.initialDirectory = Environment.GetFolderPath((Environment.SpecialFolder)(-74));
			this.messageText.text = a.xiy();
			tw.ixa(settings, new Action<string[]>(this.fkg));
		}

		// Token: 0x0600353B RID: 13627 RVA: 0x00196B3C File Offset: 0x00194D3C
		private void gpm()
		{
			tw.Settings settings = default(tw.Settings);
			settings.filters = new tw.tv[]
			{
				new tw.tv(a.xiz(), new string[]
				{
					a.xja(),
					a.xjb()
				}),
				new tw.tv(a.xjc(), new string[]
				{
					a.xjd(),
					a.xje(),
					a.xjf(),
					a.xjg(),
					a.xjh(),
					a.xji()
				}),
				new tw.tv(a.xjj(), new string[] { a.xjk() })
			};
			settings.title = a.xjl();
			settings.initialFile = a.xjm();
			this.messageText.text = a.xjn();
			tw.ixb(settings, new Action<string[]>(this.fki));
		}

		// Token: 0x0600353C RID: 13628 RVA: 0x00196C19 File Offset: 0x00194E19
		[CompilerGenerated]
		private void lam(string[] a)
		{
			this.messageText.text = a.xjo() + string.Join(a.xjp(), a);
		}

		// Token: 0x0600353D RID: 13629 RVA: 0x000049F8 File Offset: 0x00002BF8
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
		private void Update()
		{
		}

		// Token: 0x0600353E RID: 13630 RVA: 0x00196C3B File Offset: 0x00194E3B
		[CompilerGenerated]
		private void bay(string[] a)
		{
			this.messageText.text = a.xjq() + string.Join(a.xjr(), a);
		}

		// Token: 0x0600353F RID: 13631 RVA: 0x00196C5D File Offset: 0x00194E5D
		[CompilerGenerated]
		private void fkh(string[] a)
		{
			this.messageText.text = a.xjs() + string.Join(a.hvq(), a);
		}

		// Token: 0x06003541 RID: 13633 RVA: 0x00196C80 File Offset: 0x00194E80
		private void fkd()
		{
			tw.Settings settings = default(tw.Settings);
			settings.filters = new tw.tv[]
			{
				new tw.tv(a.xhe(), new string[] { a.xhf() }),
				new tw.tv(a.xgx(), new string[]
				{
					a.xgy(),
					a.xgz(),
					a.xha(),
					a.xhb(),
					a.xhc(),
					a.xhd()
				}),
				new tw.tv(a.xic(), new string[]
				{
					a.xgw(),
					a.xid(),
					a.xie(),
					a.xif()
				})
			};
			settings.title = a.xjt();
			settings.initialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyPictures);
			this.messageText.text = a.s();
			tw.ixa(settings, new Action<string[]>(this.fkg));
		}

		// Token: 0x06003542 RID: 13634 RVA: 0x00196D70 File Offset: 0x00194F70
		private void iyd()
		{
			tw.Settings settings = default(tw.Settings);
			settings.filters = new tw.tv[]
			{
				new tw.tv(a.xju(), new string[] { a.xjv() }),
				new tw.tv(a.xjw(), new string[]
				{
					a.xjx(),
					a.xjy(),
					a.xjz(),
					a.xka(),
					a.xkb(),
					a.xkc()
				}),
				new tw.tv(a.xkd(), new string[]
				{
					a.xke(),
					a.xkf(),
					a.xkg(),
					a.xkh()
				})
			};
			settings.title = a.xki();
			settings.initialDirectory = Environment.GetFolderPath((Environment.SpecialFolder)(-90));
			this.messageText.text = a.xkj();
			tw.ixa(settings, new Action<string[]>(this.fkg));
		}

		// Token: 0x06003543 RID: 13635 RVA: 0x00196E5F File Offset: 0x0019505F
		[CompilerGenerated]
		private void fki(string[] a)
		{
			this.messageText.text = a.xkk() + string.Join(a.hvq(), a);
		}

		// Token: 0x06003544 RID: 13636 RVA: 0x00196E81 File Offset: 0x00195081
		[CompilerGenerated]
		private void iem(string[] a)
		{
			this.messageText.text = a.xkl() + string.Join(a.xkm(), a);
		}

		// Token: 0x04000F87 RID: 3975
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		public Button openFileButton;

		// Token: 0x04000F88 RID: 3976
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		public Button openMultipleFilesButton;

		// Token: 0x04000F89 RID: 3977
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		public Button saveFileButton;

		// Token: 0x04000F8A RID: 3978
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		public Text messageText;
	}
}
