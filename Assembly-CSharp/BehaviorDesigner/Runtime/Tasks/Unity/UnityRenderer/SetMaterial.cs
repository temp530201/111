using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityRenderer
{
	// Token: 0x0200038E RID: 910
	[TaskCategory("Unity/Renderer")]
	[TaskDescription("Sets the material on the Renderer.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class SetMaterial : Action
	{
		// Token: 0x06003F38 RID: 16184 RVA: 0x001AD8D0 File Offset: 0x001ABAD0
		public virtual void ve()
		{
			this.targetGameObject = null;
			this.material = null;
		}

		// Token: 0x06003F39 RID: 16185 RVA: 0x001AD8E0 File Offset: 0x001ABAE0
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.renderer == null)
			{
				Debug.LogWarning(a.xxy());
				return TaskStatus.Failure;
			}
			this.renderer.material = this.material.Value;
			return TaskStatus.Success;
		}

		// Token: 0x06003F3A RID: 16186 RVA: 0x001AD8D0 File Offset: 0x001ABAD0
		public virtual void ktx()
		{
			this.targetGameObject = null;
			this.material = null;
		}

		// Token: 0x06003F3B RID: 16187 RVA: 0x001AD8D0 File Offset: 0x001ABAD0
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.material = null;
		}

		// Token: 0x06003F3C RID: 16188 RVA: 0x001AD913 File Offset: 0x001ABB13
		public virtual TaskStatus kli()
		{
			if (this.renderer == null)
			{
				Debug.LogWarning(a.xxz());
				return TaskStatus.Failure;
			}
			this.renderer.material = this.material.Value;
			return TaskStatus.Success;
		}

		// Token: 0x06003F3D RID: 16189 RVA: 0x001AD946 File Offset: 0x001ABB46
		public virtual TaskStatus dfq()
		{
			if (this.renderer == null)
			{
				Debug.LogWarning(a.xya());
				return TaskStatus.Failure;
			}
			this.renderer.material = this.material.Value;
			return TaskStatus.Success;
		}

		// Token: 0x06003F3E RID: 16190 RVA: 0x001AD8D0 File Offset: 0x001ABAD0
		public virtual void mm()
		{
			this.targetGameObject = null;
			this.material = null;
		}

		// Token: 0x06003F3F RID: 16191 RVA: 0x001AD97C File Offset: 0x001ABB7C
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.renderer = defaultGameObject.GetComponent<Renderer>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06003F41 RID: 16193 RVA: 0x001AD9BC File Offset: 0x001ABBBC
		public virtual TaskStatus lqd()
		{
			if (this.renderer == null)
			{
				Debug.LogWarning(a.xyb());
				return TaskStatus.Failure;
			}
			this.renderer.material = this.material.Value;
			return TaskStatus.Success;
		}

		// Token: 0x040012C8 RID: 4808
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetGameObject;

		// Token: 0x040012C9 RID: 4809
		[Tooltip("The material to set")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedMaterial material;

		// Token: 0x040012CA RID: 4810
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private Renderer renderer;

		// Token: 0x040012CB RID: 4811
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private GameObject prevGameObject;
	}
}
