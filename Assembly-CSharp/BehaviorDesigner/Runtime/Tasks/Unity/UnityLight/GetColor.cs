using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityLight
{
	// Token: 0x020003F0 RID: 1008
	[TaskCategory("Unity/Light")]
	[TaskDescription("Stores the color of the light.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class GetColor : Action
	{
		// Token: 0x06004251 RID: 16977 RVA: 0x001B59A8 File Offset: 0x001B3BA8
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.light = defaultGameObject.GetComponent<Light>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06004252 RID: 16978 RVA: 0x001B59E8 File Offset: 0x001B3BE8
		public virtual void crx()
		{
			this.targetGameObject = null;
			this.storeValue = Color.white;
		}

		// Token: 0x06004253 RID: 16979 RVA: 0x001B59E8 File Offset: 0x001B3BE8
		public virtual void htj()
		{
			this.targetGameObject = null;
			this.storeValue = Color.white;
		}

		// Token: 0x06004254 RID: 16980 RVA: 0x001B5A01 File Offset: 0x001B3C01
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.light == null)
			{
				Debug.LogWarning(a.ycd());
				return TaskStatus.Failure;
			}
			this.storeValue = this.light.color;
			return TaskStatus.Success;
		}

		// Token: 0x06004255 RID: 16981 RVA: 0x001B5A34 File Offset: 0x001B3C34
		public virtual TaskStatus kzj()
		{
			if (this.light == null)
			{
				Debug.LogWarning(a.yce());
				return TaskStatus.Failure;
			}
			this.storeValue = this.light.color;
			return TaskStatus.Success;
		}

		// Token: 0x06004256 RID: 16982 RVA: 0x001B5A67 File Offset: 0x001B3C67
		public virtual TaskStatus hzz()
		{
			if (this.light == null)
			{
				Debug.LogWarning(a.ycf());
				return TaskStatus.Failure;
			}
			this.storeValue = this.light.color;
			return TaskStatus.Success;
		}

		// Token: 0x06004258 RID: 16984 RVA: 0x001B59E8 File Offset: 0x001B3BE8
		public virtual void jsc()
		{
			this.targetGameObject = null;
			this.storeValue = Color.white;
		}

		// Token: 0x06004259 RID: 16985 RVA: 0x001B59E8 File Offset: 0x001B3BE8
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.storeValue = Color.white;
		}

		// Token: 0x0600425A RID: 16986 RVA: 0x001B59E8 File Offset: 0x001B3BE8
		public virtual void ltj()
		{
			this.targetGameObject = null;
			this.storeValue = Color.white;
		}

		// Token: 0x0600425B RID: 16987 RVA: 0x001B5A9A File Offset: 0x001B3C9A
		public virtual TaskStatus nsp()
		{
			if (this.light == null)
			{
				Debug.LogWarning(a.ycg());
				return TaskStatus.Failure;
			}
			this.storeValue = this.light.color;
			return TaskStatus.Success;
		}

		// Token: 0x0400142A RID: 5162
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetGameObject;

		// Token: 0x0400142B RID: 5163
		[RequiredField]
		[Tooltip("The color to store")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedColor storeValue;

		// Token: 0x0400142C RID: 5164
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private Light light;

		// Token: 0x0400142D RID: 5165
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private GameObject prevGameObject;
	}
}
