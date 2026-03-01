using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityTransform
{
	// Token: 0x0200030E RID: 782
	[TaskCategory("Unity/Transform")]
	[TaskDescription("Sets the parent of the Transform. Returns Success.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class SetParent : Action
	{
		// Token: 0x06003AB6 RID: 15030 RVA: 0x001A4190 File Offset: 0x001A2390
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.targetTransform == null)
			{
				Debug.LogWarning(a.xpg());
				return TaskStatus.Failure;
			}
			this.targetTransform.parent = this.parent.Value;
			return TaskStatus.Success;
		}

		// Token: 0x06003AB7 RID: 15031 RVA: 0x001A41C3 File Offset: 0x001A23C3
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.parent = null;
		}

		// Token: 0x06003AB8 RID: 15032 RVA: 0x001A41D4 File Offset: 0x001A23D4
		public virtual void mtt()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.targetTransform = defaultGameObject.GetComponent<Transform>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06003AB9 RID: 15033 RVA: 0x001A41C3 File Offset: 0x001A23C3
		public virtual void fpc()
		{
			this.targetGameObject = null;
			this.parent = null;
		}

		// Token: 0x06003ABA RID: 15034 RVA: 0x001A4214 File Offset: 0x001A2414
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.targetTransform = defaultGameObject.GetComponent<Transform>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06003ABB RID: 15035 RVA: 0x001A4254 File Offset: 0x001A2454
		public virtual TaskStatus els()
		{
			if (this.targetTransform == null)
			{
				Debug.LogWarning(a.xrd());
				return TaskStatus.Failure;
			}
			this.targetTransform.parent = this.parent.Value;
			return TaskStatus.Success;
		}

		// Token: 0x06003ABC RID: 15036 RVA: 0x001A41C3 File Offset: 0x001A23C3
		public virtual void mla()
		{
			this.targetGameObject = null;
			this.parent = null;
		}

		// Token: 0x06003ABD RID: 15037 RVA: 0x001A4288 File Offset: 0x001A2488
		public virtual void etd()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.targetTransform = defaultGameObject.GetComponent<Transform>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06003ABE RID: 15038 RVA: 0x001A42C8 File Offset: 0x001A24C8
		public virtual TaskStatus iio()
		{
			if (this.targetTransform == null)
			{
				Debug.LogWarning(a.xre());
				return TaskStatus.Failure;
			}
			this.targetTransform.parent = this.parent.Value;
			return TaskStatus.Success;
		}

		// Token: 0x06003ABF RID: 15039 RVA: 0x001A41C3 File Offset: 0x001A23C3
		public virtual void hey()
		{
			this.targetGameObject = null;
			this.parent = null;
		}

		// Token: 0x06003AC0 RID: 15040 RVA: 0x001A42FB File Offset: 0x001A24FB
		public virtual TaskStatus fft()
		{
			if (this.targetTransform == null)
			{
				Debug.LogWarning(a.xrf());
				return TaskStatus.Failure;
			}
			this.targetTransform.parent = this.parent.Value;
			return TaskStatus.Success;
		}

		// Token: 0x06003AC2 RID: 15042 RVA: 0x001A41C3 File Offset: 0x001A23C3
		public virtual void fmh()
		{
			this.targetGameObject = null;
			this.parent = null;
		}

		// Token: 0x04001129 RID: 4393
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetGameObject;

		// Token: 0x0400112A RID: 4394
		[Tooltip("The parent of the Transform")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedTransform parent;

		// Token: 0x0400112B RID: 4395
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private Transform targetTransform;

		// Token: 0x0400112C RID: 4396
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private GameObject prevGameObject;
	}
}
