using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityRigidbody2D
{
	// Token: 0x02000356 RID: 854
	[TaskCategory("Unity/Rigidbody2D")]
	[TaskDescription("Stores the gravity scale of the Rigidbody2D. Returns Success.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class GetGravityScale : Action
	{
		// Token: 0x06003CFD RID: 15613 RVA: 0x001A8579 File Offset: 0x001A6779
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.rigidbody2D == null)
			{
				Debug.LogWarning(a.xub());
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.rigidbody2D.gravityScale;
			return TaskStatus.Success;
		}

		// Token: 0x06003CFE RID: 15614 RVA: 0x001A85AC File Offset: 0x001A67AC
		public virtual void ddl()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.rigidbody2D = defaultGameObject.GetComponent<Rigidbody2D>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06003D00 RID: 15616 RVA: 0x001A85EC File Offset: 0x001A67EC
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

		// Token: 0x06003D01 RID: 15617 RVA: 0x001A862C File Offset: 0x001A682C
		public virtual void nou()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.rigidbody2D = defaultGameObject.GetComponent<Rigidbody2D>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06003D02 RID: 15618 RVA: 0x001A866C File Offset: 0x001A686C
		public virtual void jd()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.rigidbody2D = defaultGameObject.GetComponent<Rigidbody2D>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06003D03 RID: 15619 RVA: 0x001A86AC File Offset: 0x001A68AC
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.storeValue = 0f;
		}

		// Token: 0x06003D04 RID: 15620 RVA: 0x001A86C5 File Offset: 0x001A68C5
		public virtual void gsu()
		{
			this.targetGameObject = null;
			this.storeValue = 4855f;
		}

		// Token: 0x06003D05 RID: 15621 RVA: 0x001A86DE File Offset: 0x001A68DE
		public virtual void dgm()
		{
			this.targetGameObject = null;
			this.storeValue = 1712f;
		}

		// Token: 0x06003D06 RID: 15622 RVA: 0x001A86F7 File Offset: 0x001A68F7
		public virtual TaskStatus bji()
		{
			if (this.rigidbody2D == null)
			{
				Debug.LogWarning(a.xup());
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.rigidbody2D.gravityScale;
			return TaskStatus.Success;
		}

		// Token: 0x06003D07 RID: 15623 RVA: 0x001A872A File Offset: 0x001A692A
		public virtual TaskStatus ius()
		{
			if (this.rigidbody2D == null)
			{
				Debug.LogWarning(a.xuq());
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.rigidbody2D.gravityScale;
			return TaskStatus.Success;
		}

		// Token: 0x06003D08 RID: 15624 RVA: 0x001A875D File Offset: 0x001A695D
		public virtual TaskStatus nry()
		{
			if (this.rigidbody2D == null)
			{
				Debug.LogWarning(a.xur());
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.rigidbody2D.gravityScale;
			return TaskStatus.Success;
		}

		// Token: 0x040011E8 RID: 4584
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetGameObject;

		// Token: 0x040011E9 RID: 4585
		[Tooltip("The gravity scale of the Rigidbody2D")]
		[RequiredField]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedFloat storeValue;

		// Token: 0x040011EA RID: 4586
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private Rigidbody2D rigidbody2D;

		// Token: 0x040011EB RID: 4587
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private GameObject prevGameObject;
	}
}
