using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityLight
{
	// Token: 0x020003FB RID: 1019
	[TaskCategory("Unity/Light")]
	[TaskDescription("Sets the intensity of the light.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class SetIntensity : Action
	{
		// Token: 0x060042B6 RID: 17078 RVA: 0x001B68F8 File Offset: 0x001B4AF8
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.light == null)
			{
				Debug.LogWarning(a.ycd());
				return TaskStatus.Failure;
			}
			this.light.intensity = this.intensity.Value;
			return TaskStatus.Success;
		}

		// Token: 0x060042B7 RID: 17079 RVA: 0x001B692B File Offset: 0x001B4B2B
		public virtual void lmv()
		{
			this.targetGameObject = null;
			this.intensity = -7582f;
		}

		// Token: 0x060042B8 RID: 17080 RVA: 0x001B6944 File Offset: 0x001B4B44
		public virtual void jlc()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.light = defaultGameObject.GetComponent<Light>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x060042B9 RID: 17081 RVA: 0x001B6984 File Offset: 0x001B4B84
		public virtual void kch()
		{
			this.targetGameObject = null;
			this.intensity = -3146f;
		}

		// Token: 0x060042BA RID: 17082 RVA: 0x001B69A0 File Offset: 0x001B4BA0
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

		// Token: 0x060042BB RID: 17083 RVA: 0x001B69E0 File Offset: 0x001B4BE0
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.intensity = 0f;
		}

		// Token: 0x060042BC RID: 17084 RVA: 0x001B69F9 File Offset: 0x001B4BF9
		public virtual TaskStatus gzi()
		{
			if (this.light == null)
			{
				Debug.LogWarning(a.ycy());
				return TaskStatus.Failure;
			}
			this.light.intensity = this.intensity.Value;
			return TaskStatus.Success;
		}

		// Token: 0x060042BD RID: 17085 RVA: 0x001B6A2C File Offset: 0x001B4C2C
		public virtual void oky()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.light = defaultGameObject.GetComponent<Light>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x060042BE RID: 17086 RVA: 0x001B6A6C File Offset: 0x001B4C6C
		public virtual void mxg()
		{
			this.targetGameObject = null;
			this.intensity = -4726f;
		}

		// Token: 0x060042BF RID: 17087 RVA: 0x001B6A85 File Offset: 0x001B4C85
		public virtual TaskStatus kr()
		{
			if (this.light == null)
			{
				Debug.LogWarning(a.ycz());
				return TaskStatus.Failure;
			}
			this.light.intensity = this.intensity.Value;
			return TaskStatus.Success;
		}

		// Token: 0x04001456 RID: 5206
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetGameObject;

		// Token: 0x04001457 RID: 5207
		[Tooltip("The intensity to set")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedFloat intensity;

		// Token: 0x04001458 RID: 5208
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private Light light;

		// Token: 0x04001459 RID: 5209
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private GameObject prevGameObject;
	}
}
