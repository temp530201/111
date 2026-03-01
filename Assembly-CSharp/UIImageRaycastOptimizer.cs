using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x02000255 RID: 597
[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
[NotObfuscatedCause("Class: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[NotObfuscatedCause("Namespace: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
public class UIImageRaycastOptimizer : MonoBehaviour
{
	// Token: 0x0600323D RID: 12861 RVA: 0x00189530 File Offset: 0x00187730
	[ContextMenu("恢复所有RaycastTarget")]
	public void fdp()
	{
		Canvas[] array = global::UnityEngine.Object.FindObjectsOfType<Canvas>(true);
		int num = 0;
		foreach (Canvas canvas in array)
		{
			foreach (Image image in canvas.GetComponentsInChildren<Image>(true))
			{
				if (!image.raycastTarget)
				{
					image.raycastTarget = true;
					num++;
				}
			}
			foreach (Text text in canvas.GetComponentsInChildren<Text>(true))
			{
				if (!text.raycastTarget)
				{
					text.raycastTarget = true;
					num++;
				}
			}
		}
		Debug.Log(string.Format(a.wst(), num));
	}

	// Token: 0x0600323E RID: 12862 RVA: 0x001895E4 File Offset: 0x001877E4
	[ContextMenu("优化所有RaycastTarget")]
	public void fdn()
	{
		this.totalImagesChecked = 0;
		this.imagesOptimized = 0;
		this.textsOptimized = 0;
		Canvas[] array;
		if (this.targetCanvases != null && this.targetCanvases.Length != 0)
		{
			array = this.targetCanvases;
		}
		else
		{
			array = global::UnityEngine.Object.FindObjectsOfType<Canvas>(true);
		}
		foreach (Canvas canvas in array)
		{
			this.fdo(canvas);
		}
		Debug.Log(a.wsu() + string.Format(a.wsv(), this.totalImagesChecked) + string.Format(a.wsw(), this.imagesOptimized) + string.Format(a.wsx(), this.textsOptimized));
	}

	// Token: 0x0600323F RID: 12863 RVA: 0x00189690 File Offset: 0x00187890
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Start()
	{
		if (this.optimizeOnStart)
		{
			this.fdn();
		}
	}

	// Token: 0x06003240 RID: 12864 RVA: 0x001896A0 File Offset: 0x001878A0
	private void gvb(Canvas a)
	{
		if (a == null)
		{
			return;
		}
		foreach (Image image in a.GetComponentsInChildren<Image>(true))
		{
			this.totalImagesChecked++;
			if (!(image.GetComponent<Selectable>() != null) && !(image.GetComponent<Button>() != null) && !(image.GetComponent<Toggle>() != null) && !(image.GetComponent<Slider>() != null) && !(image.GetComponent<Scrollbar>() != null) && !(image.GetComponent<Dropdown>() != null) && !(image.GetComponent<InputField>() != null) && !(image.GetComponent<ScrollRect>() != null) && image.raycastTarget)
			{
				image.raycastTarget = false;
				this.imagesOptimized++;
			}
		}
		foreach (Text text in a.GetComponentsInChildren<Text>(true))
		{
			this.totalImagesChecked++;
			if (!(text.GetComponentInParent<Button>() != null) && text.raycastTarget)
			{
				text.raycastTarget = false;
				this.textsOptimized++;
			}
		}
	}

	// Token: 0x06003241 RID: 12865 RVA: 0x001897D0 File Offset: 0x001879D0
	private void gxz(Canvas a)
	{
		if (a == null)
		{
			return;
		}
		foreach (Image image in a.GetComponentsInChildren<Image>(true))
		{
			this.totalImagesChecked++;
			if (!(image.GetComponent<Selectable>() != null) && !(image.GetComponent<Button>() != null) && !(image.GetComponent<Toggle>() != null) && !(image.GetComponent<Slider>() != null) && !(image.GetComponent<Scrollbar>() != null) && !(image.GetComponent<Dropdown>() != null) && !(image.GetComponent<InputField>() != null) && !(image.GetComponent<ScrollRect>() != null) && image.raycastTarget)
			{
				image.raycastTarget = false;
				this.imagesOptimized++;
			}
		}
		foreach (Text text in a.GetComponentsInChildren<Text>(true))
		{
			this.totalImagesChecked++;
			if (!(text.GetComponentInParent<Button>() != null) && text.raycastTarget)
			{
				text.raycastTarget = false;
				this.textsOptimized++;
			}
		}
	}

	// Token: 0x06003243 RID: 12867 RVA: 0x00189910 File Offset: 0x00187B10
	private void fdo(Canvas a)
	{
		if (a == null)
		{
			return;
		}
		foreach (Image image in a.GetComponentsInChildren<Image>(true))
		{
			this.totalImagesChecked++;
			if (!(image.GetComponent<Selectable>() != null) && !(image.GetComponent<Button>() != null) && !(image.GetComponent<Toggle>() != null) && !(image.GetComponent<Slider>() != null) && !(image.GetComponent<Scrollbar>() != null) && !(image.GetComponent<Dropdown>() != null) && !(image.GetComponent<InputField>() != null) && !(image.GetComponent<ScrollRect>() != null) && image.raycastTarget)
			{
				image.raycastTarget = false;
				this.imagesOptimized++;
			}
		}
		foreach (Text text in a.GetComponentsInChildren<Text>(true))
		{
			this.totalImagesChecked++;
			if (!(text.GetComponentInParent<Button>() != null) && text.raycastTarget)
			{
				text.raycastTarget = false;
				this.textsOptimized++;
			}
		}
	}

	// Token: 0x06003244 RID: 12868 RVA: 0x00189A40 File Offset: 0x00187C40
	private void go(Canvas a)
	{
		if (a == null)
		{
			return;
		}
		foreach (Image image in a.GetComponentsInChildren<Image>(true))
		{
			this.totalImagesChecked++;
			if (!(image.GetComponent<Selectable>() != null) && !(image.GetComponent<Button>() != null) && !(image.GetComponent<Toggle>() != null) && !(image.GetComponent<Slider>() != null) && !(image.GetComponent<Scrollbar>() != null) && !(image.GetComponent<Dropdown>() != null) && !(image.GetComponent<InputField>() != null) && !(image.GetComponent<ScrollRect>() != null) && image.raycastTarget)
			{
				image.raycastTarget = false;
				this.imagesOptimized++;
			}
		}
		foreach (Text text in a.GetComponentsInChildren<Text>(true))
		{
			this.totalImagesChecked++;
			if (!(text.GetComponentInParent<Button>() != null) && text.raycastTarget)
			{
				text.raycastTarget = false;
				this.textsOptimized++;
			}
		}
	}

	// Token: 0x06003245 RID: 12869 RVA: 0x00189B70 File Offset: 0x00187D70
	private void hcu(Canvas a)
	{
		if (a == null)
		{
			return;
		}
		foreach (Image image in a.GetComponentsInChildren<Image>(true))
		{
			this.totalImagesChecked++;
			if (!(image.GetComponent<Selectable>() != null) && !(image.GetComponent<Button>() != null) && !(image.GetComponent<Toggle>() != null) && !(image.GetComponent<Slider>() != null) && !(image.GetComponent<Scrollbar>() != null) && !(image.GetComponent<Dropdown>() != null) && !(image.GetComponent<InputField>() != null) && !(image.GetComponent<ScrollRect>() != null) && image.raycastTarget)
			{
				image.raycastTarget = false;
				this.imagesOptimized++;
			}
		}
		foreach (Text text in a.GetComponentsInChildren<Text>(true))
		{
			this.totalImagesChecked++;
			if (!(text.GetComponentInParent<Button>() != null) && text.raycastTarget)
			{
				text.raycastTarget = false;
				this.textsOptimized++;
			}
		}
	}

	// Token: 0x04000E9C RID: 3740
	[Header("优化设置")]
	[Tooltip("启动时自动优化")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public bool optimizeOnStart = true;

	// Token: 0x04000E9D RID: 3741
	[Tooltip("优化的Canvas列表，留空则优化所有Canvas")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Canvas[] targetCanvases;

	// Token: 0x04000E9E RID: 3742
	[Header("优化统计")]
	[SerializeField]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	private int totalImagesChecked;

	// Token: 0x04000E9F RID: 3743
	[SerializeField]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	private int imagesOptimized;

	// Token: 0x04000EA0 RID: 3744
	[SerializeField]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	private int textsOptimized;
}
