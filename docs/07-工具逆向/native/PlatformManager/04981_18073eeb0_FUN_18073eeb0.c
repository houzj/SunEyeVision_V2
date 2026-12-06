
void FUN_18073eeb0(longlong *param_1,longlong param_2,int param_3,int param_4)

{
  char cVar1;
  int iVar2;
  short sVar3;
  undefined4 uVar4;
  int iVar5;
  uint uVar6;
  uint uVar7;
  undefined *puVar8;
  longlong *plVar9;
  longlong lVar10;
  
  iVar5 = 0;
  if (*(int *)((longlong)param_1 + 0xac) < 1) {
    uVar7 = param_3 + 5;
  }
  else {
    lVar10 = *param_1;
    if (*(int *)(lVar10 + 0x48) == 2) {
      uVar4 = func_0x00018073fac0();
      *(undefined4 *)(lVar10 + 0x48) = uVar4;
    }
    FUN_18073f420(param_1,param_1 + 0x168);
    FUN_18073f420(param_1,param_1 + 0x16b);
    iVar5 = FUN_18073f350(param_1);
    uVar6 = (int)param_1[0x2e0] + 10U >> 3;
    uVar7 = *(int *)((longlong)param_1 + 0x1704) + 10U >> 3;
    if (uVar6 < uVar7) goto code_r0x00018073ef3c;
  }
  uVar6 = uVar7;
  uVar7 = uVar6;
code_r0x00018073ef3c:
  if ((uVar6 < param_3 + 4U) || (param_2 == 0)) {
    sVar3 = (short)param_4;
    if (((int)param_1[0x16] == 4) || (uVar7 == uVar6)) {
      iVar5 = *(int *)((longlong)param_1 + 0x1714);
      if (iVar5 < 0xe) {
        *(ushort *)(param_1 + 0x2e2) =
             *(ushort *)(param_1 + 0x2e2) | sVar3 + 2 << ((byte)iVar5 & 0x1f);
        *(int *)((longlong)param_1 + 0x1714) = iVar5 + 3;
      }
      else {
        *(ushort *)(param_1 + 0x2e2) =
             *(ushort *)(param_1 + 0x2e2) | sVar3 + 2U << ((byte)iVar5 & 0x1f);
        *(char *)((ulonglong)*(uint *)(param_1 + 5) + param_1[2]) = (char)param_1[0x2e2];
        *(int *)(param_1 + 5) = (int)param_1[5] + 1;
        *(undefined1 *)((ulonglong)*(uint *)(param_1 + 5) + param_1[2]) =
             *(undefined1 *)((longlong)param_1 + 0x1711);
        *(int *)(param_1 + 5) = (int)param_1[5] + 1;
        cVar1 = *(char *)((longlong)param_1 + 0x1714);
        *(int *)((longlong)param_1 + 0x1714) = *(int *)((longlong)param_1 + 0x1714) + -0xd;
        *(ushort *)(param_1 + 0x2e2) = (ushort)(sVar3 + 2U) >> (0x10U - cVar1 & 0x1f);
      }
      plVar9 = (longlong *)&UNK_1807763c0;
      puVar8 = &UNK_180775f40;
    }
    else {
      iVar2 = *(int *)((longlong)param_1 + 0x1714);
      if (iVar2 < 0xe) {
        *(ushort *)(param_1 + 0x2e2) =
             *(ushort *)(param_1 + 0x2e2) | sVar3 + 4 << ((byte)iVar2 & 0x1f);
        *(int *)((longlong)param_1 + 0x1714) = iVar2 + 3;
      }
      else {
        *(ushort *)(param_1 + 0x2e2) =
             *(ushort *)(param_1 + 0x2e2) | sVar3 + 4U << ((byte)iVar2 & 0x1f);
        *(char *)((ulonglong)*(uint *)(param_1 + 5) + param_1[2]) = (char)param_1[0x2e2];
        *(int *)(param_1 + 5) = (int)param_1[5] + 1;
        *(undefined1 *)((ulonglong)*(uint *)(param_1 + 5) + param_1[2]) =
             *(undefined1 *)((longlong)param_1 + 0x1711);
        *(int *)(param_1 + 5) = (int)param_1[5] + 1;
        cVar1 = *(char *)((longlong)param_1 + 0x1714);
        *(int *)((longlong)param_1 + 0x1714) = *(int *)((longlong)param_1 + 0x1714) + -0xd;
        *(ushort *)(param_1 + 0x2e2) = (ushort)(sVar3 + 4U) >> (0x10U - cVar1 & 0x1f);
      }
      FUN_180740040(param_1,(int)param_1[0x169] + 1,(int)param_1[0x16c] + 1,iVar5 + 1);
      plVar9 = param_1 + 0x136;
      puVar8 = (undefined *)((longlong)param_1 + 0xbc);
    }
    FUN_18073f670(param_1,puVar8,plVar9);
  }
  else {
    FUN_18073f150(param_1,param_2,param_3,param_4);
  }
  func_0x00018073fde0(param_1);
  if (param_4 != 0) {
    func_0x00018073f2f0();
  }
  return;
}

