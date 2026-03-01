using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;
using UnityEngine.AI;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityNavMeshAgent
{
	// Token: 0x020003D4 RID: 980
	[TaskCategory("Unity/NavMeshAgent")]
	[TaskDescription("Stop movement of this agent along its current path. Returns Success.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class Stop : Action
	{
		// Token: 0x060041AA RID: 16810 RVA: 0x001B3B0D File Offset: 0x001B1D0D
		public virtual void fss()
		{
			this.targetGameObject = null;
		}

		// Token: 0x060041AB RID: 16811 RVA: 0x001B3B18 File Offset: 0x001B1D18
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

		// Token: 0x060041AC RID: 16812 RVA: 0x001B3B58 File Offset: 0x001B1D58
		public virtual void luc()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.navMeshAgent = defaultGameObject.GetComponent<NavMeshAgent>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x060041AD RID: 16813 RVA: 0x001B3B98 File Offset: 0x001B1D98
		public virtual void be()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.navMeshAgent = defaultGameObject.GetComponent<NavMeshAgent>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x060041AE RID: 16814 RVA: 0x001B3BD8 File Offset: 0x001B1DD8
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.navMeshAgent == null)
			{
				Debug.LogWarning(a.ybb());
				return TaskStatus.Failure;
			}
			this.navMeshAgent.isStopped = true;
			return TaskStatus.Success;
		}

		// Token: 0x060041AF RID: 16815 RVA: 0x001B3B0D File Offset: 0x001B1D0D
		public virtual void jqz()
		{
			this.targetGameObject = null;
		}

		// Token: 0x060041B1 RID: 16817 RVA: 0x001B3C01 File Offset: 0x001B1E01
		public virtual TaskStatus fd()
		{
			if (this.navMeshAgent == null)
			{
				Debug.LogWarning(a.yby());
				return TaskStatus.Failure;
			}
			this.navMeshAgent.isStopped = true;
			return TaskStatus.Success;
		}

		// Token: 0x060041B2 RID: 16818 RVA: 0x001B3C2C File Offset: 0x001B1E2C
		public virtual void jgz()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.navMeshAgent = defaultGameObject.GetComponent<NavMeshAgent>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x060041B3 RID: 16819 RVA: 0x001B3B0D File Offset: 0x001B1D0D
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetGameObject = null;
		}

		// Token: 0x060041B4 RID: 16820 RVA: 0x001B3C6C File Offset: 0x001B1E6C
		public virtual void nhe()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.navMeshAgent = defaultGameObject.GetComponent<NavMeshAgent>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x040013CA RID: 5066
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetGameObject;

		// Token: 0x040013CB RID: 5067
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private NavMeshAgent navMeshAgent;

		// Token: 0x040013CC RID: 5068
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private GameObject prevGameObject;
	}
}
