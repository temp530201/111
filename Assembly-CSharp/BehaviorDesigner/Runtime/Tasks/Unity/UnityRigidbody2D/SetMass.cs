using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityRigidbody2D
{
	// Token: 0x02000365 RID: 869
	[TaskCategory("Unity/Rigidbody2D")]
	[TaskDescription("Sets the mass of the Rigidbody2D. Returns Success.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class SetMass : Action
	{
		// Token: 0x06003D98 RID: 15768 RVA: 0x001A9CD4 File Offset: 0x001A7ED4
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.rigidbody2D = defaultGameObject.GetComponent<Rigidbody2D>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06003D99 RID: 15769 RVA: 0x001A9D14 File Offset: 0x001A7F14
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.rigidbody2D == null)
			{
				Debug.LogWarning(a.xub());
				return TaskStatus.Failure;
			}
			this.rigidbody2D.mass = this.mass.Value;
			return TaskStatus.Success;
		}

		// Token: 0x06003D9A RID: 15770 RVA: 0x001A9D48 File Offset: 0x001A7F48
		public virtual void fsx()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.rigidbody2D = defaultGameObject.GetComponent<Rigidbody2D>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06003D9B RID: 15771 RVA: 0x001A9D88 File Offset: 0x001A7F88
		public virtual void grz()
		{
			this.targetGameObject = null;
			this.mass = 5770f;
		}

		// Token: 0x06003D9C RID: 15772 RVA: 0x001A9DA4 File Offset: 0x001A7FA4
		public virtual void eks()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.rigidbody2D = defaultGameObject.GetComponent<Rigidbody2D>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06003D9E RID: 15774 RVA: 0x001A9DE4 File Offset: 0x001A7FE4
		public virtual void oih()
		{
			this.targetGameObject = null;
			this.mass = 8152f;
		}

		// Token: 0x06003D9F RID: 15775 RVA: 0x001A9DFD File Offset: 0x001A7FFD
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.mass = 0f;
		}

		// Token: 0x04001222 RID: 4642
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetGameObject;

		// Token: 0x04001223 RID: 4643
		[Tooltip("The mass of the Rigidbody2D")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedFloat mass;

		// Token: 0x04001224 RID: 4644
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private Rigidbody2D rigidbody2D;

		// Token: 0x04001225 RID: 4645
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private GameObject prevGameObject;
	}
}
