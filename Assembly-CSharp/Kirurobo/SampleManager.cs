using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Kirurobo
{
	// Token: 0x02000278 RID: 632
	[NotObfuscatedCause("Class: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	[NotObfuscatedCause("Namespace: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
	public class SampleManager : MonoBehaviour
	{
		// Token: 0x06003483 RID: 13443 RVA: 0x00192B1C File Offset: 0x00190D1C
		private void nud()
		{
			if (this != SampleManager.oaj)
			{
				global::UnityEngine.Object.Destroy(base.gameObject);
				return;
			}
			global::UnityEngine.Object.DontDestroyOnLoad(SampleManager.oaj);
			global::UnityEngine.Object.DontDestroyOnLoad(UniWindowController.oim);
			SceneManager.sceneLoaded += this.fij;
		}

		// Token: 0x06003484 RID: 13444 RVA: 0x00192B5C File Offset: 0x00190D5C
		public void fil()
		{
			Application.Quit();
		}

		// Token: 0x06003485 RID: 13445 RVA: 0x00192B63 File Offset: 0x00190D63
		private void fij(Scene a, LoadSceneMode b)
		{
			UniWindowController.oim.jal(Camera.main);
		}

		// Token: 0x1700014F RID: 335
		// (get) Token: 0x06003486 RID: 13446 RVA: 0x00192B74 File Offset: 0x00190D74
		public static SampleManager oaj
		{
			get
			{
				SampleManager sampleManager;
				if ((sampleManager = SampleManager.lmw) == null)
				{
					sampleManager = (SampleManager.lmw = global::UnityEngine.Object.FindObjectOfType<SampleManager>() ?? new SampleManager());
				}
				return sampleManager;
			}
		}

		// Token: 0x06003487 RID: 13447 RVA: 0x00192B1C File Offset: 0x00190D1C
		private void luf()
		{
			if (this != SampleManager.oaj)
			{
				global::UnityEngine.Object.Destroy(base.gameObject);
				return;
			}
			global::UnityEngine.Object.DontDestroyOnLoad(SampleManager.oaj);
			global::UnityEngine.Object.DontDestroyOnLoad(UniWindowController.oim);
			SceneManager.sceneLoaded += this.fij;
		}

		// Token: 0x06003489 RID: 13449 RVA: 0x00192B1C File Offset: 0x00190D1C
		private void bhm()
		{
			if (this != SampleManager.oaj)
			{
				global::UnityEngine.Object.Destroy(base.gameObject);
				return;
			}
			global::UnityEngine.Object.DontDestroyOnLoad(SampleManager.oaj);
			global::UnityEngine.Object.DontDestroyOnLoad(UniWindowController.oim);
			SceneManager.sceneLoaded += this.fij;
		}

		// Token: 0x0600348A RID: 13450 RVA: 0x00192B74 File Offset: 0x00190D74
		public static SampleManager lzx()
		{
			SampleManager sampleManager;
			if ((sampleManager = SampleManager.lmw) == null)
			{
				sampleManager = (SampleManager.lmw = global::UnityEngine.Object.FindObjectOfType<SampleManager>() ?? new SampleManager());
			}
			return sampleManager;
		}

		// Token: 0x0600348B RID: 13451 RVA: 0x00192B63 File Offset: 0x00190D63
		private void npe(Scene a, LoadSceneMode b)
		{
			UniWindowController.oim.jal(Camera.main);
		}

		// Token: 0x0600348C RID: 13452 RVA: 0x00192B93 File Offset: 0x00190D93
		public void isq(string a)
		{
			if (a == a.xdf())
			{
				UniWindowController.oim.oio = true;
			}
			else if (a == a.xdg())
			{
				UniWindowController.oim.oit = true;
			}
			SceneManager.LoadScene(a);
		}

		// Token: 0x0600348D RID: 13453 RVA: 0x00192B63 File Offset: 0x00190D63
		private void mem(Scene a, LoadSceneMode b)
		{
			UniWindowController.oim.jal(Camera.main);
		}

		// Token: 0x0600348E RID: 13454 RVA: 0x00192B74 File Offset: 0x00190D74
		public static SampleManager igy()
		{
			SampleManager sampleManager;
			if ((sampleManager = SampleManager.lmw) == null)
			{
				sampleManager = (SampleManager.lmw = global::UnityEngine.Object.FindObjectOfType<SampleManager>() ?? new SampleManager());
			}
			return sampleManager;
		}

		// Token: 0x0600348F RID: 13455 RVA: 0x00192B63 File Offset: 0x00190D63
		private void lbr(Scene a, LoadSceneMode b)
		{
			UniWindowController.oim.jal(Camera.main);
		}

		// Token: 0x06003490 RID: 13456 RVA: 0x00192BCD File Offset: 0x00190DCD
		public void lbq(string a)
		{
			if (a == a.xdh())
			{
				UniWindowController.oim.oio = true;
			}
			else if (a == a.xdi())
			{
				UniWindowController.oim.oit = true;
			}
			SceneManager.LoadScene(a);
		}

		// Token: 0x06003491 RID: 13457 RVA: 0x00192C07 File Offset: 0x00190E07
		public void fik(string a)
		{
			if (a == a.xdj())
			{
				UniWindowController.oim.oio = true;
			}
			else if (a == a.xdk())
			{
				UniWindowController.oim.oit = true;
			}
			SceneManager.LoadScene(a);
		}

		// Token: 0x06003492 RID: 13458 RVA: 0x00192B1C File Offset: 0x00190D1C
		private void hah()
		{
			if (this != SampleManager.oaj)
			{
				global::UnityEngine.Object.Destroy(base.gameObject);
				return;
			}
			global::UnityEngine.Object.DontDestroyOnLoad(SampleManager.oaj);
			global::UnityEngine.Object.DontDestroyOnLoad(UniWindowController.oim);
			SceneManager.sceneLoaded += this.fij;
		}

		// Token: 0x06003493 RID: 13459 RVA: 0x00192B1C File Offset: 0x00190D1C
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
		private void Awake()
		{
			if (this != SampleManager.oaj)
			{
				global::UnityEngine.Object.Destroy(base.gameObject);
				return;
			}
			global::UnityEngine.Object.DontDestroyOnLoad(SampleManager.oaj);
			global::UnityEngine.Object.DontDestroyOnLoad(UniWindowController.oim);
			SceneManager.sceneLoaded += this.fij;
		}

		// Token: 0x04000F56 RID: 3926
		private static SampleManager lmw;

		// Token: 0x04000F57 RID: 3927
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		public Canvas canvas;
	}
}
