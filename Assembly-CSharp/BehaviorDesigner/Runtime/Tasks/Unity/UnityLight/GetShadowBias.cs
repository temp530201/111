using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityLight
{
	// Token: 0x020003F4 RID: 1012
	[TaskCategory("Unity/Light")]
	[TaskDescription("Stores the shadow bias of the light.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class GetShadowBias : Action
	{
		// Token: 0x06004273 RID: 17011 RVA: 0x001B5E67 File Offset: 0x001B4067
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.light == null)
			{
				Debug.LogWarning(a.ycd());
				return TaskStatus.Failure;
			}
			this.storeValue = this.light.shadowBias;
			return TaskStatus.Success;
		}

		// Token: 0x06004274 RID: 17012 RVA: 0x001B5E9A File Offset: 0x001B409A
		public virtual void fst()
		{
			this.targetGameObject = null;
			this.storeValue = 4726f;
		}

		// Token: 0x06004275 RID: 17013 RVA: 0x001B5EB4 File Offset: 0x001B40B4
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

		// Token: 0x06004276 RID: 17014 RVA: 0x001B5EF4 File Offset: 0x001B40F4
		public virtual TaskStatus lgl()
		{
			if (this.light == null)
			{
				Debug.LogWarning(a.ycm());
				return TaskStatus.Failure;
			}
			this.storeValue = this.light.shadowBias;
			return TaskStatus.Success;
		}

		// Token: 0x06004277 RID: 17015 RVA: 0x001B5F28 File Offset: 0x001B4128
		public virtual void ds()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.light = defaultGameObject.GetComponent<Light>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06004278 RID: 17016 RVA: 0x001B5F68 File Offset: 0x001B4168
		public virtual void cvk()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.light = defaultGameObject.GetComponent<Light>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06004279 RID: 17017 RVA: 0x001B5FA8 File Offset: 0x001B41A8
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.storeValue = 0f;
		}

		// Token: 0x0600427A RID: 17018 RVA: 0x001B5FC1 File Offset: 0x001B41C1
		public virtual TaskStatus hov()
		{
			if (this.light == null)
			{
				Debug.LogWarning(a.ycn());
				return TaskStatus.Failure;
			}
			this.storeValue = this.light.shadowBias;
			return TaskStatus.Success;
		}

		// Token: 0x0600427B RID: 17019 RVA: 0x001B5FF4 File Offset: 0x001B41F4
		public virtual void yy()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.light = defaultGameObject.GetComponent<Light>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x0600427C RID: 17020 RVA: 0x001B6034 File Offset: 0x001B4234
		public virtual void dmj()
		{
			this.targetGameObject = null;
			this.storeValue = -2127f;
		}

		// Token: 0x0400143A RID: 5178
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetGameObject;

		// Token: 0x0400143B RID: 5179
		[RequiredField]
		[Tooltip("The shadow bias to store")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedFloat storeValue;

		// Token: 0x0400143C RID: 5180
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private Light light;

		// Token: 0x0400143D RID: 5181
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private GameObject prevGameObject;
	}
}
