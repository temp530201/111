using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityRigidbody2D
{
	// Token: 0x02000351 RID: 849
	[TaskCategory("Unity/Rigidbody2D")]
	[TaskDescription("Applies a force at the specified position to the Rigidbody2D. Returns Success.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class AddForceAtPosition : Action
	{
		// Token: 0x06003CCD RID: 15565 RVA: 0x001A7D5B File Offset: 0x001A5F5B
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.force = Vector2.zero;
			this.position = Vector2.zero;
		}

		// Token: 0x06003CCE RID: 15566 RVA: 0x001A7D84 File Offset: 0x001A5F84
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.rigidbody2D == null)
			{
				Debug.LogWarning(a.xub());
				return TaskStatus.Failure;
			}
			this.rigidbody2D.AddForceAtPosition(this.force.Value, this.position.Value);
			return TaskStatus.Success;
		}

		// Token: 0x06003CD0 RID: 15568 RVA: 0x001A7DC2 File Offset: 0x001A5FC2
		public virtual TaskStatus jpd()
		{
			if (this.rigidbody2D == null)
			{
				Debug.LogWarning(a.xuf());
				return TaskStatus.Failure;
			}
			this.rigidbody2D.AddForceAtPosition(this.force.Value, this.position.Value);
			return TaskStatus.Success;
		}

		// Token: 0x06003CD1 RID: 15569 RVA: 0x001A7E00 File Offset: 0x001A6000
		public virtual TaskStatus pk()
		{
			if (this.rigidbody2D == null)
			{
				Debug.LogWarning(a.xug());
				return TaskStatus.Failure;
			}
			this.rigidbody2D.AddForceAtPosition(this.force.Value, this.position.Value);
			return TaskStatus.Success;
		}

		// Token: 0x06003CD2 RID: 15570 RVA: 0x001A7E40 File Offset: 0x001A6040
		public virtual void jas()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.rigidbody2D = defaultGameObject.GetComponent<Rigidbody2D>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06003CD3 RID: 15571 RVA: 0x001A7E80 File Offset: 0x001A6080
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

		// Token: 0x06003CD4 RID: 15572 RVA: 0x001A7EC0 File Offset: 0x001A60C0
		public virtual TaskStatus bje()
		{
			if (this.rigidbody2D == null)
			{
				Debug.LogWarning(a.xuh());
				return TaskStatus.Failure;
			}
			this.rigidbody2D.AddForceAtPosition(this.force.Value, this.position.Value);
			return TaskStatus.Success;
		}

		// Token: 0x06003CD5 RID: 15573 RVA: 0x001A7F00 File Offset: 0x001A6100
		public virtual void hua()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.rigidbody2D = defaultGameObject.GetComponent<Rigidbody2D>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x040011D3 RID: 4563
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetGameObject;

		// Token: 0x040011D4 RID: 4564
		[Tooltip("The amount of force to apply")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedVector2 force;

		// Token: 0x040011D5 RID: 4565
		[Tooltip("The position of the force")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedVector2 position;

		// Token: 0x040011D6 RID: 4566
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private Rigidbody2D rigidbody2D;

		// Token: 0x040011D7 RID: 4567
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private GameObject prevGameObject;
	}
}
