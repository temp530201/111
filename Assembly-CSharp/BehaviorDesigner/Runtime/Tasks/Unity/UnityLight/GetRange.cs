using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityLight
{
	// Token: 0x020003F3 RID: 1011
	[TaskCategory("Unity/Light")]
	[TaskDescription("Stores the range of the light.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class GetRange : Action
	{
		// Token: 0x0600426C RID: 17004 RVA: 0x001B5D73 File Offset: 0x001B3F73
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.light == null)
			{
				Debug.LogWarning(a.ycd());
				return TaskStatus.Failure;
			}
			this.storeValue = this.light.range;
			return TaskStatus.Success;
		}

		// Token: 0x0600426D RID: 17005 RVA: 0x001B5DA6 File Offset: 0x001B3FA6
		public virtual TaskStatus uz()
		{
			if (this.light == null)
			{
				Debug.LogWarning(a.yck());
				return TaskStatus.Failure;
			}
			this.storeValue = this.light.range;
			return TaskStatus.Success;
		}

		// Token: 0x0600426E RID: 17006 RVA: 0x001B5DD9 File Offset: 0x001B3FD9
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.storeValue = 0f;
		}

		// Token: 0x06004270 RID: 17008 RVA: 0x001B5DF4 File Offset: 0x001B3FF4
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

		// Token: 0x06004271 RID: 17009 RVA: 0x001B5E34 File Offset: 0x001B4034
		public virtual TaskStatus cda()
		{
			if (this.light == null)
			{
				Debug.LogWarning(a.ycl());
				return TaskStatus.Failure;
			}
			this.storeValue = this.light.range;
			return TaskStatus.Success;
		}

		// Token: 0x04001436 RID: 5174
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetGameObject;

		// Token: 0x04001437 RID: 5175
		[RequiredField]
		[Tooltip("The range to store")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedFloat storeValue;

		// Token: 0x04001438 RID: 5176
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private Light light;

		// Token: 0x04001439 RID: 5177
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private GameObject prevGameObject;
	}
}
