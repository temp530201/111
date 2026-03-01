using System;
using OPS.Obfuscator.Attribute;

namespace BehaviorDesigner.Runtime.Tasks.Unity.SharedVariables
{
	// Token: 0x0200034F RID: 847
	[TaskCategory("Unity/SharedVariable")]
	[TaskDescription("Gets the GameObject from the Transform component. Returns Success.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class SharedTransformToGameObject : Action
	{
		// Token: 0x06003CB7 RID: 15543 RVA: 0x001A7AFD File Offset: 0x001A5CFD
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.sharedTransform = null;
			this.sharedGameObject = null;
		}

		// Token: 0x06003CB8 RID: 15544 RVA: 0x001A7AFD File Offset: 0x001A5CFD
		public virtual void lbb()
		{
			this.sharedTransform = null;
			this.sharedGameObject = null;
		}

		// Token: 0x06003CBA RID: 15546 RVA: 0x001A7B0D File Offset: 0x001A5D0D
		public virtual TaskStatus nyi()
		{
			if (this.sharedTransform.Value == null)
			{
				return TaskStatus.Failure;
			}
			this.sharedGameObject.Value = this.sharedTransform.Value.gameObject;
			return TaskStatus.Success;
		}

		// Token: 0x06003CBB RID: 15547 RVA: 0x001A7AFD File Offset: 0x001A5CFD
		public virtual void gwe()
		{
			this.sharedTransform = null;
			this.sharedGameObject = null;
		}

		// Token: 0x06003CBC RID: 15548 RVA: 0x001A7B0D File Offset: 0x001A5D0D
		public virtual TaskStatus ja()
		{
			if (this.sharedTransform.Value == null)
			{
				return TaskStatus.Failure;
			}
			this.sharedGameObject.Value = this.sharedTransform.Value.gameObject;
			return TaskStatus.Success;
		}

		// Token: 0x06003CBD RID: 15549 RVA: 0x001A7B0D File Offset: 0x001A5D0D
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.sharedTransform.Value == null)
			{
				return TaskStatus.Failure;
			}
			this.sharedGameObject.Value = this.sharedTransform.Value.gameObject;
			return TaskStatus.Success;
		}

		// Token: 0x040011CD RID: 4557
		[Tooltip("The Transform component")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedTransform sharedTransform;

		// Token: 0x040011CE RID: 4558
		[RequiredField]
		[Tooltip("The GameObject to set")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject sharedGameObject;
	}
}
