using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityLight
{
	// Token: 0x020003F7 RID: 1015
	[TaskCategory("Unity/Light")]
	[TaskDescription("Sets the color of the light.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class SetColor : Action
	{
		// Token: 0x0600428B RID: 17035 RVA: 0x001B629C File Offset: 0x001B449C
		public virtual void cmo()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.light = defaultGameObject.GetComponent<Light>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x0600428C RID: 17036 RVA: 0x001B62DC File Offset: 0x001B44DC
		public virtual void hou()
		{
			this.targetGameObject = null;
			this.color = Color.white;
		}

		// Token: 0x0600428D RID: 17037 RVA: 0x001B62DC File Offset: 0x001B44DC
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.color = Color.white;
		}

		// Token: 0x0600428F RID: 17039 RVA: 0x001B62DC File Offset: 0x001B44DC
		public virtual void ilm()
		{
			this.targetGameObject = null;
			this.color = Color.white;
		}

		// Token: 0x06004290 RID: 17040 RVA: 0x001B62F5 File Offset: 0x001B44F5
		public virtual TaskStatus dnj()
		{
			if (this.light == null)
			{
				Debug.LogWarning(a.yco());
				return TaskStatus.Failure;
			}
			this.light.color = this.color.Value;
			return TaskStatus.Success;
		}

		// Token: 0x06004291 RID: 17041 RVA: 0x001B6328 File Offset: 0x001B4528
		public virtual TaskStatus hqh()
		{
			if (this.light == null)
			{
				Debug.LogWarning(a.ycp());
				return TaskStatus.Failure;
			}
			this.light.color = this.color.Value;
			return TaskStatus.Success;
		}

		// Token: 0x06004292 RID: 17042 RVA: 0x001B635B File Offset: 0x001B455B
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.light == null)
			{
				Debug.LogWarning(a.ycd());
				return TaskStatus.Failure;
			}
			this.light.color = this.color.Value;
			return TaskStatus.Success;
		}

		// Token: 0x06004293 RID: 17043 RVA: 0x001B6390 File Offset: 0x001B4590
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

		// Token: 0x06004294 RID: 17044 RVA: 0x001B63D0 File Offset: 0x001B45D0
		public virtual TaskStatus jbl()
		{
			if (this.light == null)
			{
				Debug.LogWarning(a.ycq());
				return TaskStatus.Failure;
			}
			this.light.color = this.color.Value;
			return TaskStatus.Success;
		}

		// Token: 0x06004295 RID: 17045 RVA: 0x001B6403 File Offset: 0x001B4603
		public virtual TaskStatus gba()
		{
			if (this.light == null)
			{
				Debug.LogWarning(a.ycr());
				return TaskStatus.Failure;
			}
			this.light.color = this.color.Value;
			return TaskStatus.Success;
		}

		// Token: 0x04001446 RID: 5190
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetGameObject;

		// Token: 0x04001447 RID: 5191
		[Tooltip("The color to set")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedColor color;

		// Token: 0x04001448 RID: 5192
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private Light light;

		// Token: 0x04001449 RID: 5193
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private GameObject prevGameObject;
	}
}
