using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityLight
{
	// Token: 0x02000400 RID: 1024
	[TaskCategory("Unity/Light")]
	[TaskDescription("Sets the spot angle of the light.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class SetSpotAngle : Action
	{
		// Token: 0x060042EC RID: 17132 RVA: 0x001B71F4 File Offset: 0x001B53F4
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.spotAngle = 0f;
		}

		// Token: 0x060042ED RID: 17133 RVA: 0x001B720D File Offset: 0x001B540D
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.light == null)
			{
				Debug.LogWarning(a.ycd());
				return TaskStatus.Failure;
			}
			this.light.spotAngle = this.spotAngle.Value;
			return TaskStatus.Success;
		}

		// Token: 0x060042EE RID: 17134 RVA: 0x001B7240 File Offset: 0x001B5440
		public virtual void ebb()
		{
			this.targetGameObject = null;
			this.spotAngle = 8499f;
		}

		// Token: 0x060042EF RID: 17135 RVA: 0x001B7259 File Offset: 0x001B5459
		public virtual TaskStatus kyc()
		{
			if (this.light == null)
			{
				Debug.LogWarning(a.ydj());
				return TaskStatus.Failure;
			}
			this.light.spotAngle = this.spotAngle.Value;
			return TaskStatus.Success;
		}

		// Token: 0x060042F0 RID: 17136 RVA: 0x001B728C File Offset: 0x001B548C
		public virtual TaskStatus bxm()
		{
			if (this.light == null)
			{
				Debug.LogWarning(a.ydk());
				return TaskStatus.Failure;
			}
			this.light.spotAngle = this.spotAngle.Value;
			return TaskStatus.Success;
		}

		// Token: 0x060042F2 RID: 17138 RVA: 0x001B72C0 File Offset: 0x001B54C0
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

		// Token: 0x0400146A RID: 5226
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetGameObject;

		// Token: 0x0400146B RID: 5227
		[Tooltip("The spot angle to set")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedFloat spotAngle;

		// Token: 0x0400146C RID: 5228
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private Light light;

		// Token: 0x0400146D RID: 5229
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private GameObject prevGameObject;
	}
}
