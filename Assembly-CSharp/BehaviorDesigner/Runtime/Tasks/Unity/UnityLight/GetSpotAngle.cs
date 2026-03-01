using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityLight
{
	// Token: 0x020003F6 RID: 1014
	[TaskCategory("Unity/Light")]
	[TaskDescription("Stores the spot angle of the light.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class GetSpotAngle : Action
	{
		// Token: 0x06004283 RID: 17027 RVA: 0x001B615C File Offset: 0x001B435C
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

		// Token: 0x06004284 RID: 17028 RVA: 0x001B619C File Offset: 0x001B439C
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.light == null)
			{
				Debug.LogWarning(a.ycd());
				return TaskStatus.Failure;
			}
			this.storeValue = this.light.spotAngle;
			return TaskStatus.Success;
		}

		// Token: 0x06004285 RID: 17029 RVA: 0x001B61CF File Offset: 0x001B43CF
		public virtual void bpn()
		{
			this.targetGameObject = null;
			this.storeValue = -1983f;
		}

		// Token: 0x06004286 RID: 17030 RVA: 0x001B61E8 File Offset: 0x001B43E8
		public virtual void ihx()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.light = defaultGameObject.GetComponent<Light>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06004287 RID: 17031 RVA: 0x001B6228 File Offset: 0x001B4428
		public virtual void dmq()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.light = defaultGameObject.GetComponent<Light>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06004288 RID: 17032 RVA: 0x001B6268 File Offset: 0x001B4468
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.storeValue = 0f;
		}

		// Token: 0x06004289 RID: 17033 RVA: 0x001B6281 File Offset: 0x001B4481
		public virtual void epa()
		{
			this.targetGameObject = null;
			this.storeValue = -6893f;
		}

		// Token: 0x04001442 RID: 5186
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetGameObject;

		// Token: 0x04001443 RID: 5187
		[RequiredField]
		[Tooltip("The spot angle to store")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedFloat storeValue;

		// Token: 0x04001444 RID: 5188
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private Light light;

		// Token: 0x04001445 RID: 5189
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private GameObject prevGameObject;
	}
}
