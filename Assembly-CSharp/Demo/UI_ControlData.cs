using System;
using System.Collections.Generic;
using System.Linq;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Demo
{
	// Token: 0x02000275 RID: 629
	[NotObfuscatedCause("Class: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	[NotObfuscatedCause("Namespace: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
	public class UI_ControlData : MonoBehaviour
	{
		// Token: 0x06003456 RID: 13398 RVA: 0x0019135C File Offset: 0x0018F55C
		private void fie()
		{
			List<io> list = this.lmv.fgm();
			list = list.OrderByDescending(new Func<io, int>(UI_ControlData.<>c.<>9.fhy)).ToList<io>();
			this.lmv.fgn(list);
			if (this.m_InitOnStart.m_LoopListBank.fgk() > 0)
			{
				this.m_InitOnStart.m_ClickUniqueID = this.m_InitOnStart.m_LoopListBank.fgl(0).lmk;
				this.m_InitOnStart.m_ClickObject = this.m_InitOnStart.m_LoopListBank.fgl(0).lmj;
			}
			else
			{
				this.m_InitOnStart.m_ClickUniqueID = a.s();
				this.m_InitOnStart.m_ClickObject = null;
			}
			this.m_InitOnStart.m_LoopScrollRect.iuv();
			this.m_InitOnStart.m_LoopScrollRect.totalCount = this.m_InitOnStart.m_LoopListBank.fgk();
			this.m_InitOnStart.m_LoopScrollRect.ivd(0, 0f);
		}

		// Token: 0x06003457 RID: 13399 RVA: 0x00191465 File Offset: 0x0018F665
		private void opc()
		{
			this.m_InitOnStart.m_LoopScrollRect.totalCount = -1;
			this.m_InitOnStart.m_LoopScrollRect.ivd(0, -1324f);
		}

		// Token: 0x06003458 RID: 13400 RVA: 0x00191490 File Offset: 0x0018F690
		private void mfr()
		{
			List<io> list = this.lmv.fgm();
			list = list.OrderByDescending(new Func<io, int>(UI_ControlData.<>c.<>9.fhy)).ToList<io>();
			this.lmv.fgn(list);
			if (this.m_InitOnStart.m_LoopListBank.fgk() > 0)
			{
				this.m_InitOnStart.m_ClickUniqueID = this.m_InitOnStart.m_LoopListBank.fgl(0).lmk;
				this.m_InitOnStart.m_ClickObject = this.m_InitOnStart.m_LoopListBank.fgl(0).lmj;
			}
			else
			{
				this.m_InitOnStart.m_ClickUniqueID = a.xcw();
				this.m_InitOnStart.m_ClickObject = null;
			}
			this.m_InitOnStart.m_LoopScrollRect.iuv();
			this.m_InitOnStart.m_LoopScrollRect.totalCount = this.m_InitOnStart.m_LoopListBank.fgk();
			this.m_InitOnStart.m_LoopScrollRect.ivd(0, -84f);
		}

		// Token: 0x06003459 RID: 13401 RVA: 0x0019159C File Offset: 0x0018F79C
		private void fhz()
		{
			int num = 0;
			int.TryParse(this.m_InputFieldSrollToCell_AddCount.text, out num);
			int num2 = Mathf.Max(1, num);
			for (int i = 0; i < num2; i++)
			{
				int num3 = global::UnityEngine.Random.Range(0, 10);
				this.lmv.fgp(num3);
			}
			this.m_InitOnStart.m_LoopScrollRect.totalCount = this.m_InitOnStart.m_LoopListBank.fgk();
			this.m_InitOnStart.m_LoopScrollRect.ivb();
		}

		// Token: 0x0600345A RID: 13402 RVA: 0x0019161C File Offset: 0x0018F81C
		private void fib()
		{
			List<int> list = new List<int> { 3, 4, 5, 6, 7 };
			this.lmv.fgr(list);
			if (this.m_InitOnStart.m_LoopListBank.fgk() > 0)
			{
				this.m_InitOnStart.m_ClickUniqueID = this.m_InitOnStart.m_LoopListBank.fgl(0).lmk;
				this.m_InitOnStart.m_ClickObject = this.m_InitOnStart.m_LoopListBank.fgl(0).lmj;
			}
			else
			{
				this.m_InitOnStart.m_ClickUniqueID = a.s();
				this.m_InitOnStart.m_ClickObject = null;
			}
			this.m_InitOnStart.m_LoopScrollRect.totalCount = this.m_InitOnStart.m_LoopListBank.fgk();
			this.m_InitOnStart.m_LoopScrollRect.ivd(0, 0f);
		}

		// Token: 0x0600345B RID: 13403 RVA: 0x00191708 File Offset: 0x0018F908
		private void lcw()
		{
			string lmk = this.m_InitOnStart.m_LoopListBank.fgl(0).lmk;
			this.lmv.fgq(0);
			float num2;
			int num = this.m_InitOnStart.m_LoopScrollRect.iuw(out num2);
			this.m_InitOnStart.m_LoopScrollRect.iuv();
			this.m_InitOnStart.m_LoopScrollRect.totalCount = this.m_InitOnStart.m_LoopListBank.fgk();
			if (num > 0)
			{
				this.m_InitOnStart.m_LoopScrollRect.ivd(num - 1, num2);
				return;
			}
			if (this.m_InitOnStart.m_LoopListBank.fgk() > 0)
			{
				if (this.m_InitOnStart.m_ClickUniqueID == lmk)
				{
					this.m_InitOnStart.m_ClickUniqueID = this.m_InitOnStart.m_LoopListBank.fgl(0).lmk;
					this.m_InitOnStart.m_ClickObject = this.m_InitOnStart.m_LoopListBank.fgl(0).lmj;
				}
			}
			else
			{
				this.m_InitOnStart.m_ClickUniqueID = a.xcx();
				this.m_InitOnStart.m_ClickObject = null;
			}
			this.m_InitOnStart.m_LoopScrollRect.ivd(0, 2511f);
		}

		// Token: 0x0600345C RID: 13404 RVA: 0x00191830 File Offset: 0x0018FA30
		private void msu()
		{
			this.m_InitOnStart.m_LoopScrollRect.totalCount = -1;
			this.m_InitOnStart.m_LoopScrollRect.ivd(0, -4817f);
		}

		// Token: 0x0600345D RID: 13405 RVA: 0x0019185C File Offset: 0x0018FA5C
		private void mss()
		{
			this.m_ButtonAddData.onClick.RemoveListener(new UnityAction(this.fhz));
			this.m_ButtonSetData.onClick.RemoveListener(new UnityAction(this.fib));
			this.m_ButtonDelData.onClick.RemoveListener(new UnityAction(this.fic));
			this.m_ButtonSortData.onClick.RemoveListener(new UnityAction(this.fid));
			this.m_ButtonReverseSortData.onClick.RemoveListener(new UnityAction(this.fie));
			this.m_ButtonSrollToCell.onClick.RemoveListener(new UnityAction(this.fif));
			this.m_ButtonSrollToCellWithTime.onClick.RemoveListener(new UnityAction(this.fig));
		}

		// Token: 0x0600345E RID: 13406 RVA: 0x00191930 File Offset: 0x0018FB30
		private void dhp()
		{
			this.lmv = this.m_InitOnStart.m_LoopListBank as CustomListBank;
			this.m_ButtonAddData.onClick.AddListener(new UnityAction(this.fhz));
			this.m_ButtonSetInfinity.onClick.AddListener(new UnityAction(this.fia));
			this.m_ButtonSetData.onClick.AddListener(new UnityAction(this.fib));
			this.m_ButtonDelData.onClick.AddListener(new UnityAction(this.fic));
			this.m_ButtonSortData.onClick.AddListener(new UnityAction(this.fid));
			this.m_ButtonReverseSortData.onClick.AddListener(new UnityAction(this.fie));
			this.m_ButtonSrollToCell.onClick.AddListener(new UnityAction(this.fif));
			this.m_ButtonSrollToCellWithTime.onClick.AddListener(new UnityAction(this.fig));
		}

		// Token: 0x0600345F RID: 13407 RVA: 0x00191A34 File Offset: 0x0018FC34
		private void fig()
		{
			int num = 0;
			int.TryParse(this.m_InputFieldSrollToCellWithTime_CellIndex.text, out num);
			float num2 = 0f;
			float.TryParse(this.m_InputButtonSrollToCellWithTime_MoveSpeed.text, out num2);
			this.m_InitOnStart.m_LoopScrollRect.iuz(num, num2, 0f, LoopScrollRectBase.tp.ToStart);
		}

		// Token: 0x06003461 RID: 13409 RVA: 0x00191A88 File Offset: 0x0018FC88
		private void kxo()
		{
			string lmk = this.m_InitOnStart.m_LoopListBank.fgl(0).lmk;
			this.lmv.fgq(0);
			float num2;
			int num = this.m_InitOnStart.m_LoopScrollRect.iuw(out num2);
			this.m_InitOnStart.m_LoopScrollRect.iuv();
			this.m_InitOnStart.m_LoopScrollRect.totalCount = this.m_InitOnStart.m_LoopListBank.fgk();
			if (num > 0)
			{
				this.m_InitOnStart.m_LoopScrollRect.ivd(num - 1, num2);
				return;
			}
			if (this.m_InitOnStart.m_LoopListBank.fgk() > 0)
			{
				if (this.m_InitOnStart.m_ClickUniqueID == lmk)
				{
					this.m_InitOnStart.m_ClickUniqueID = this.m_InitOnStart.m_LoopListBank.fgl(0).lmk;
					this.m_InitOnStart.m_ClickObject = this.m_InitOnStart.m_LoopListBank.fgl(0).lmj;
				}
			}
			else
			{
				this.m_InitOnStart.m_ClickUniqueID = a.xcy();
				this.m_InitOnStart.m_ClickObject = null;
			}
			this.m_InitOnStart.m_LoopScrollRect.ivd(0, -9563f);
		}

		// Token: 0x06003462 RID: 13410 RVA: 0x00191BB0 File Offset: 0x0018FDB0
		private void fia()
		{
			this.m_InitOnStart.m_LoopScrollRect.totalCount = -1;
			this.m_InitOnStart.m_LoopScrollRect.ivd(0, 0f);
		}

		// Token: 0x06003463 RID: 13411 RVA: 0x00191BDC File Offset: 0x0018FDDC
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
		private void OnDestroy()
		{
			this.m_ButtonAddData.onClick.RemoveListener(new UnityAction(this.fhz));
			this.m_ButtonSetData.onClick.RemoveListener(new UnityAction(this.fib));
			this.m_ButtonDelData.onClick.RemoveListener(new UnityAction(this.fic));
			this.m_ButtonSortData.onClick.RemoveListener(new UnityAction(this.fid));
			this.m_ButtonReverseSortData.onClick.RemoveListener(new UnityAction(this.fie));
			this.m_ButtonSrollToCell.onClick.RemoveListener(new UnityAction(this.fif));
			this.m_ButtonSrollToCellWithTime.onClick.RemoveListener(new UnityAction(this.fig));
		}

		// Token: 0x06003464 RID: 13412 RVA: 0x00191CB0 File Offset: 0x0018FEB0
		private void dwt()
		{
			this.m_ButtonAddData.onClick.RemoveListener(new UnityAction(this.fhz));
			this.m_ButtonSetData.onClick.RemoveListener(new UnityAction(this.fib));
			this.m_ButtonDelData.onClick.RemoveListener(new UnityAction(this.fic));
			this.m_ButtonSortData.onClick.RemoveListener(new UnityAction(this.fid));
			this.m_ButtonReverseSortData.onClick.RemoveListener(new UnityAction(this.fie));
			this.m_ButtonSrollToCell.onClick.RemoveListener(new UnityAction(this.fif));
			this.m_ButtonSrollToCellWithTime.onClick.RemoveListener(new UnityAction(this.fig));
		}

		// Token: 0x06003465 RID: 13413 RVA: 0x00191D84 File Offset: 0x0018FF84
		private void fid()
		{
			List<io> list = this.lmv.fgm();
			list = list.OrderBy(new Func<io, int>(UI_ControlData.<>c.<>9.fhx)).ToList<io>();
			this.lmv.fgn(list);
			if (this.m_InitOnStart.m_LoopListBank.fgk() > 0)
			{
				this.m_InitOnStart.m_ClickUniqueID = this.m_InitOnStart.m_LoopListBank.fgl(0).lmk;
				this.m_InitOnStart.m_ClickObject = this.m_InitOnStart.m_LoopListBank.fgl(0).lmj;
			}
			else
			{
				this.m_InitOnStart.m_ClickUniqueID = a.s();
				this.m_InitOnStart.m_ClickObject = null;
			}
			this.m_InitOnStart.m_LoopScrollRect.iuv();
			this.m_InitOnStart.m_LoopScrollRect.totalCount = this.m_InitOnStart.m_LoopListBank.fgk();
			this.m_InitOnStart.m_LoopScrollRect.ivd(0, 0f);
		}

		// Token: 0x06003466 RID: 13414 RVA: 0x00191E90 File Offset: 0x00190090
		private void dnz()
		{
			this.lmv = this.m_InitOnStart.m_LoopListBank as CustomListBank;
			this.m_ButtonAddData.onClick.AddListener(new UnityAction(this.fhz));
			this.m_ButtonSetInfinity.onClick.AddListener(new UnityAction(this.fia));
			this.m_ButtonSetData.onClick.AddListener(new UnityAction(this.fib));
			this.m_ButtonDelData.onClick.AddListener(new UnityAction(this.fic));
			this.m_ButtonSortData.onClick.AddListener(new UnityAction(this.fid));
			this.m_ButtonReverseSortData.onClick.AddListener(new UnityAction(this.fie));
			this.m_ButtonSrollToCell.onClick.AddListener(new UnityAction(this.fif));
			this.m_ButtonSrollToCellWithTime.onClick.AddListener(new UnityAction(this.fig));
		}

		// Token: 0x06003467 RID: 13415 RVA: 0x00191F94 File Offset: 0x00190194
		private void eky()
		{
			int num = 0;
			int.TryParse(this.m_InputFieldSrollToCell_AddCount.text, out num);
			int num2 = Mathf.Max(1, num);
			for (int i = 0; i < num2; i++)
			{
				int num3 = global::UnityEngine.Random.Range(0, 97);
				this.lmv.fgp(num3);
			}
			this.m_InitOnStart.m_LoopScrollRect.totalCount = this.m_InitOnStart.m_LoopListBank.fgk();
			this.m_InitOnStart.m_LoopScrollRect.ivb();
		}

		// Token: 0x06003468 RID: 13416 RVA: 0x00192014 File Offset: 0x00190214
		private void gwa()
		{
			this.m_InitOnStart.m_LoopScrollRect.totalCount = -1;
			this.m_InitOnStart.m_LoopScrollRect.ivd(0, -5820f);
		}

		// Token: 0x06003469 RID: 13417 RVA: 0x00192040 File Offset: 0x00190240
		private void nwi()
		{
			int num = 0;
			int.TryParse(this.m_InputFieldSrollToCell_CellIndex.text, out num);
			float num2 = -3784f;
			float.TryParse(this.m_InputButtonSrollToCell_MoveSpeed.text, out num2);
			this.m_InitOnStart.m_LoopScrollRect.iuy(num, num2, 9281f, LoopScrollRectBase.tp.ToStart);
		}

		// Token: 0x0600346A RID: 13418 RVA: 0x00192094 File Offset: 0x00190294
		private void kbp()
		{
			List<int> list = new List<int> { 3, 4, 5, 6, 7 };
			this.lmv.fgr(list);
			if (this.m_InitOnStart.m_LoopListBank.fgk() > 0)
			{
				this.m_InitOnStart.m_ClickUniqueID = this.m_InitOnStart.m_LoopListBank.fgl(0).lmk;
				this.m_InitOnStart.m_ClickObject = this.m_InitOnStart.m_LoopListBank.fgl(0).lmj;
			}
			else
			{
				this.m_InitOnStart.m_ClickUniqueID = a.xcz();
				this.m_InitOnStart.m_ClickObject = null;
			}
			this.m_InitOnStart.m_LoopScrollRect.totalCount = this.m_InitOnStart.m_LoopListBank.fgk();
			this.m_InitOnStart.m_LoopScrollRect.ivd(0, -675f);
		}

		// Token: 0x0600346B RID: 13419 RVA: 0x00192180 File Offset: 0x00190380
		private void dws()
		{
			string lmk = this.m_InitOnStart.m_LoopListBank.fgl(0).lmk;
			this.lmv.fgq(0);
			float num2;
			int num = this.m_InitOnStart.m_LoopScrollRect.iuw(out num2);
			this.m_InitOnStart.m_LoopScrollRect.iuv();
			this.m_InitOnStart.m_LoopScrollRect.totalCount = this.m_InitOnStart.m_LoopListBank.fgk();
			if (num > 0)
			{
				this.m_InitOnStart.m_LoopScrollRect.ivd(num - 1, num2);
				return;
			}
			if (this.m_InitOnStart.m_LoopListBank.fgk() > 0)
			{
				if (this.m_InitOnStart.m_ClickUniqueID == lmk)
				{
					this.m_InitOnStart.m_ClickUniqueID = this.m_InitOnStart.m_LoopListBank.fgl(0).lmk;
					this.m_InitOnStart.m_ClickObject = this.m_InitOnStart.m_LoopListBank.fgl(0).lmj;
				}
			}
			else
			{
				this.m_InitOnStart.m_ClickUniqueID = a.xda();
				this.m_InitOnStart.m_ClickObject = null;
			}
			this.m_InitOnStart.m_LoopScrollRect.ivd(0, -8084f);
		}

		// Token: 0x0600346C RID: 13420 RVA: 0x001922A8 File Offset: 0x001904A8
		private void cny()
		{
			this.lmv = this.m_InitOnStart.m_LoopListBank as CustomListBank;
			this.m_ButtonAddData.onClick.AddListener(new UnityAction(this.fhz));
			this.m_ButtonSetInfinity.onClick.AddListener(new UnityAction(this.fia));
			this.m_ButtonSetData.onClick.AddListener(new UnityAction(this.fib));
			this.m_ButtonDelData.onClick.AddListener(new UnityAction(this.fic));
			this.m_ButtonSortData.onClick.AddListener(new UnityAction(this.fid));
			this.m_ButtonReverseSortData.onClick.AddListener(new UnityAction(this.fie));
			this.m_ButtonSrollToCell.onClick.AddListener(new UnityAction(this.fif));
			this.m_ButtonSrollToCellWithTime.onClick.AddListener(new UnityAction(this.fig));
		}

		// Token: 0x0600346D RID: 13421 RVA: 0x001923AC File Offset: 0x001905AC
		private void fif()
		{
			int num = 0;
			int.TryParse(this.m_InputFieldSrollToCell_CellIndex.text, out num);
			float num2 = 0f;
			float.TryParse(this.m_InputButtonSrollToCell_MoveSpeed.text, out num2);
			this.m_InitOnStart.m_LoopScrollRect.iuy(num, num2, 0f, LoopScrollRectBase.tp.ToStart);
		}

		// Token: 0x0600346E RID: 13422 RVA: 0x00192400 File Offset: 0x00190600
		private void mck()
		{
			List<int> list = new List<int> { 3, 4, 5, 6, 7 };
			this.lmv.fgr(list);
			if (this.m_InitOnStart.m_LoopListBank.fgk() > 0)
			{
				this.m_InitOnStart.m_ClickUniqueID = this.m_InitOnStart.m_LoopListBank.fgl(0).lmk;
				this.m_InitOnStart.m_ClickObject = this.m_InitOnStart.m_LoopListBank.fgl(0).lmj;
			}
			else
			{
				this.m_InitOnStart.m_ClickUniqueID = a.xdb();
				this.m_InitOnStart.m_ClickObject = null;
			}
			this.m_InitOnStart.m_LoopScrollRect.totalCount = this.m_InitOnStart.m_LoopListBank.fgk();
			this.m_InitOnStart.m_LoopScrollRect.ivd(0, 7292f);
		}

		// Token: 0x0600346F RID: 13423 RVA: 0x001924EC File Offset: 0x001906EC
		private void iib()
		{
			List<int> list = new List<int> { 3, 4, 5, 6, 7 };
			this.lmv.fgr(list);
			if (this.m_InitOnStart.m_LoopListBank.fgk() > 0)
			{
				this.m_InitOnStart.m_ClickUniqueID = this.m_InitOnStart.m_LoopListBank.fgl(0).lmk;
				this.m_InitOnStart.m_ClickObject = this.m_InitOnStart.m_LoopListBank.fgl(0).lmj;
			}
			else
			{
				this.m_InitOnStart.m_ClickUniqueID = a.xdc();
				this.m_InitOnStart.m_ClickObject = null;
			}
			this.m_InitOnStart.m_LoopScrollRect.totalCount = this.m_InitOnStart.m_LoopListBank.fgk();
			this.m_InitOnStart.m_LoopScrollRect.ivd(0, 8835f);
		}

		// Token: 0x06003470 RID: 13424 RVA: 0x001925D8 File Offset: 0x001907D8
		private void loz()
		{
			List<int> list = new List<int> { 3, 4, 5, 6, 7 };
			this.lmv.fgr(list);
			if (this.m_InitOnStart.m_LoopListBank.fgk() > 0)
			{
				this.m_InitOnStart.m_ClickUniqueID = this.m_InitOnStart.m_LoopListBank.fgl(0).lmk;
				this.m_InitOnStart.m_ClickObject = this.m_InitOnStart.m_LoopListBank.fgl(0).lmj;
			}
			else
			{
				this.m_InitOnStart.m_ClickUniqueID = a.xdd();
				this.m_InitOnStart.m_ClickObject = null;
			}
			this.m_InitOnStart.m_LoopScrollRect.totalCount = this.m_InitOnStart.m_LoopListBank.fgk();
			this.m_InitOnStart.m_LoopScrollRect.ivd(0, -4178f);
		}

		// Token: 0x06003471 RID: 13425 RVA: 0x001926C4 File Offset: 0x001908C4
		private void fic()
		{
			string lmk = this.m_InitOnStart.m_LoopListBank.fgl(0).lmk;
			this.lmv.fgq(0);
			float num2;
			int num = this.m_InitOnStart.m_LoopScrollRect.iuw(out num2);
			this.m_InitOnStart.m_LoopScrollRect.iuv();
			this.m_InitOnStart.m_LoopScrollRect.totalCount = this.m_InitOnStart.m_LoopListBank.fgk();
			if (num > 0)
			{
				this.m_InitOnStart.m_LoopScrollRect.ivd(num - 1, num2);
				return;
			}
			if (this.m_InitOnStart.m_LoopListBank.fgk() > 0)
			{
				if (this.m_InitOnStart.m_ClickUniqueID == lmk)
				{
					this.m_InitOnStart.m_ClickUniqueID = this.m_InitOnStart.m_LoopListBank.fgl(0).lmk;
					this.m_InitOnStart.m_ClickObject = this.m_InitOnStart.m_LoopListBank.fgl(0).lmj;
				}
			}
			else
			{
				this.m_InitOnStart.m_ClickUniqueID = a.s();
				this.m_InitOnStart.m_ClickObject = null;
			}
			this.m_InitOnStart.m_LoopScrollRect.ivd(0, 0f);
		}

		// Token: 0x06003472 RID: 13426 RVA: 0x001927EC File Offset: 0x001909EC
		private void fam()
		{
			List<io> list = this.lmv.fgm();
			list = list.OrderBy(new Func<io, int>(UI_ControlData.<>c.<>9.fhx)).ToList<io>();
			this.lmv.fgn(list);
			if (this.m_InitOnStart.m_LoopListBank.fgk() > 0)
			{
				this.m_InitOnStart.m_ClickUniqueID = this.m_InitOnStart.m_LoopListBank.fgl(0).lmk;
				this.m_InitOnStart.m_ClickObject = this.m_InitOnStart.m_LoopListBank.fgl(0).lmj;
			}
			else
			{
				this.m_InitOnStart.m_ClickUniqueID = a.xde();
				this.m_InitOnStart.m_ClickObject = null;
			}
			this.m_InitOnStart.m_LoopScrollRect.iuv();
			this.m_InitOnStart.m_LoopScrollRect.totalCount = this.m_InitOnStart.m_LoopListBank.fgk();
			this.m_InitOnStart.m_LoopScrollRect.ivd(0, -4794f);
		}

		// Token: 0x06003473 RID: 13427 RVA: 0x001928F8 File Offset: 0x00190AF8
		private void chv()
		{
			int num = 0;
			int.TryParse(this.m_InputFieldSrollToCell_CellIndex.text, out num);
			float num2 = -7269f;
			float.TryParse(this.m_InputButtonSrollToCell_MoveSpeed.text, out num2);
			this.m_InitOnStart.m_LoopScrollRect.iuy(num, num2, -5828f, LoopScrollRectBase.tp.ToStart);
		}

		// Token: 0x06003474 RID: 13428 RVA: 0x0019294C File Offset: 0x00190B4C
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
		private void Awake()
		{
			this.lmv = this.m_InitOnStart.m_LoopListBank as CustomListBank;
			this.m_ButtonAddData.onClick.AddListener(new UnityAction(this.fhz));
			this.m_ButtonSetInfinity.onClick.AddListener(new UnityAction(this.fia));
			this.m_ButtonSetData.onClick.AddListener(new UnityAction(this.fib));
			this.m_ButtonDelData.onClick.AddListener(new UnityAction(this.fic));
			this.m_ButtonSortData.onClick.AddListener(new UnityAction(this.fid));
			this.m_ButtonReverseSortData.onClick.AddListener(new UnityAction(this.fie));
			this.m_ButtonSrollToCell.onClick.AddListener(new UnityAction(this.fif));
			this.m_ButtonSrollToCellWithTime.onClick.AddListener(new UnityAction(this.fig));
		}

		// Token: 0x04000F42 RID: 3906
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		public Button m_ButtonAddData;

		// Token: 0x04000F43 RID: 3907
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		public Button m_ButtonSetInfinity;

		// Token: 0x04000F44 RID: 3908
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		public Button m_ButtonSetData;

		// Token: 0x04000F45 RID: 3909
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		public Button m_ButtonDelData;

		// Token: 0x04000F46 RID: 3910
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		public Button m_ButtonSortData;

		// Token: 0x04000F47 RID: 3911
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		public Button m_ButtonReverseSortData;

		// Token: 0x04000F48 RID: 3912
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		public Button m_ButtonSrollToCell;

		// Token: 0x04000F49 RID: 3913
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		public Button m_ButtonSrollToCellWithTime;

		// Token: 0x04000F4A RID: 3914
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		public InputField m_InputFieldSrollToCell_AddCount;

		// Token: 0x04000F4B RID: 3915
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		public InputField m_InputFieldSrollToCell_CellIndex;

		// Token: 0x04000F4C RID: 3916
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		public InputField m_InputButtonSrollToCell_MoveSpeed;

		// Token: 0x04000F4D RID: 3917
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		public InputField m_InputFieldSrollToCellWithTime_CellIndex;

		// Token: 0x04000F4E RID: 3918
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		public InputField m_InputButtonSrollToCellWithTime_MoveSpeed;

		// Token: 0x04000F4F RID: 3919
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		public InitOnStartMulti m_InitOnStart;

		// Token: 0x04000F50 RID: 3920
		private CustomListBank lmv;
	}
}
