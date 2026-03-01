using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;
using UnityEngine.AI;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityNavMeshAgent
{
	// Token: 0x020003CC RID: 972
	[TaskCategory("Unity/NavMeshAgent")]
	[TaskDescription("Apply relative movement to the current position. Returns Success.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class Move : Action
	{
		// Token: 0x06004154 RID: 16724 RVA: 0x001B2ED8 File Offset: 0x001B10D8
		public virtual void dyu()
		{
			this.targetGameObject = null;
			this.offset = Vector3.zero;
		}

		// Token: 0x06004155 RID: 16725 RVA: 0x001B2EF4 File Offset: 0x001B10F4
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.navMeshAgent = defaultGameObject.GetComponent<NavMeshAgent>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06004156 RID: 16726 RVA: 0x001B2ED8 File Offset: 0x001B10D8
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.offset = Vector3.zero;
		}

		// Token: 0x06004157 RID: 16727 RVA: 0x001B2ED8 File Offset: 0x001B10D8
		public virtual void hyo()
		{
			this.targetGameObject = null;
			this.offset = Vector3.zero;
		}

		// Token: 0x06004158 RID: 16728 RVA: 0x001B2F34 File Offset: 0x001B1134
		public virtual void jjy()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.navMeshAgent = defaultGameObject.GetComponent<NavMeshAgent>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06004159 RID: 16729 RVA: 0x001B2F74 File Offset: 0x001B1174
		public virtual void jvs()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.navMeshAgent = defaultGameObject.GetComponent<NavMeshAgent>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x0600415B RID: 16731 RVA: 0x001B2FB4 File Offset: 0x001B11B4
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.navMeshAgent == null)
			{
				Debug.LogWarning(a.ybb());
				return TaskStatus.Failure;
			}
			this.navMeshAgent.Move(this.offset.Value);
			return TaskStatus.Success;
		}

		// Token: 0x0600415C RID: 16732 RVA: 0x001B2ED8 File Offset: 0x001B10D8
		public virtual void oah()
		{
			this.targetGameObject = null;
			this.offset = Vector3.zero;
		}

		// Token: 0x0600415D RID: 16733 RVA: 0x001B2ED8 File Offset: 0x001B10D8
		public virtual void oqq()
		{
			this.targetGameObject = null;
			this.offset = Vector3.zero;
		}

		// Token: 0x040013AC RID: 5036
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetGameObject;

		// Token: 0x040013AD RID: 5037
		[Tooltip("The relative movement vector")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedVector3 offset;

		// Token: 0x040013AE RID: 5038
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private NavMeshAgent navMeshAgent;

		// Token: 0x040013AF RID: 5039
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private GameObject prevGameObject;
	}
}
