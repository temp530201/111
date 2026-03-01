using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityRigidbody
{
	// Token: 0x0200038B RID: 907
	[TaskCategory("Unity/Rigidbody")]
	[TaskDescription("Returns Success if the Rigidbody is using gravity, otherwise Failure.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class UseGravity : Conditional
	{
		// Token: 0x06003F18 RID: 16152 RVA: 0x001AD50C File Offset: 0x001AB70C
		public virtual void hre()
		{
			this.targetGameObject = null;
		}

		// Token: 0x06003F19 RID: 16153 RVA: 0x001AD50C File Offset: 0x001AB70C
		public virtual void dbm()
		{
			this.targetGameObject = null;
		}

		// Token: 0x06003F1A RID: 16154 RVA: 0x001AD50C File Offset: 0x001AB70C
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetGameObject = null;
		}

		// Token: 0x06003F1B RID: 16155 RVA: 0x001AD50C File Offset: 0x001AB70C
		public virtual void ipj()
		{
			this.targetGameObject = null;
		}

		// Token: 0x06003F1C RID: 16156 RVA: 0x001AD518 File Offset: 0x001AB718
		public virtual void @for()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.rigidbody = defaultGameObject.GetComponent<Rigidbody>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06003F1D RID: 16157 RVA: 0x001AD558 File Offset: 0x001AB758
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.rigidbody == null)
			{
				Debug.LogWarning(a.xvf());
				return TaskStatus.Failure;
			}
			if (!this.rigidbody.useGravity)
			{
				return TaskStatus.Failure;
			}
			return TaskStatus.Success;
		}

		// Token: 0x06003F1E RID: 16158 RVA: 0x001AD584 File Offset: 0x001AB784
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.rigidbody = defaultGameObject.GetComponent<Rigidbody>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06003F20 RID: 16160 RVA: 0x001AD5C4 File Offset: 0x001AB7C4
		public virtual void ida()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.rigidbody = defaultGameObject.GetComponent<Rigidbody>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06003F21 RID: 16161 RVA: 0x001AD50C File Offset: 0x001AB70C
		public virtual void mgv()
		{
			this.targetGameObject = null;
		}

		// Token: 0x040012BF RID: 4799
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetGameObject;

		// Token: 0x040012C0 RID: 4800
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private Rigidbody rigidbody;

		// Token: 0x040012C1 RID: 4801
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private GameObject prevGameObject;
	}
}
