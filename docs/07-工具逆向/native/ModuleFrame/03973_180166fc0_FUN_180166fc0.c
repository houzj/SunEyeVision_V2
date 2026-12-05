
void FUN_180166fc0(longlong param_1,int param_2,int param_3,uint param_4)

{
  char cVar1;
  short sVar2;
  int iVar3;
  ushort uVar4;
  byte *pbVar5;
  ulonglong uVar6;
  
  iVar3 = *(int *)(param_1 + 0x1714);
  uVar6 = (ulonglong)param_4;
  if (iVar3 < 0xc) {
    *(ushort *)(param_1 + 0x1710) =
         *(ushort *)(param_1 + 0x1710) | (short)param_2 + -0x101 << ((byte)iVar3 & 0x1f);
    *(int *)(param_1 + 0x1714) = iVar3 + 5;
  }
  else {
    uVar4 = (short)param_2 - 0x101;
    *(ushort *)(param_1 + 0x1710) = *(ushort *)(param_1 + 0x1710) | uVar4 << ((byte)iVar3 & 0x1f);
    *(undefined1 *)((ulonglong)*(uint *)(param_1 + 0x28) + *(longlong *)(param_1 + 0x10)) =
         *(undefined1 *)(param_1 + 0x1710);
    *(int *)(param_1 + 0x28) = *(int *)(param_1 + 0x28) + 1;
    *(undefined1 *)((ulonglong)*(uint *)(param_1 + 0x28) + *(longlong *)(param_1 + 0x10)) =
         *(undefined1 *)(param_1 + 0x1711);
    *(int *)(param_1 + 0x28) = *(int *)(param_1 + 0x28) + 1;
    cVar1 = *(char *)(param_1 + 0x1714);
    *(int *)(param_1 + 0x1714) = *(int *)(param_1 + 0x1714) + -0xb;
    *(ushort *)(param_1 + 0x1710) = uVar4 >> (0x10U - cVar1 & 0x1f);
  }
  iVar3 = *(int *)(param_1 + 0x1714);
  if (iVar3 < 0xc) {
    *(ushort *)(param_1 + 0x1710) =
         *(ushort *)(param_1 + 0x1710) | (short)param_3 + -1 << ((byte)iVar3 & 0x1f);
    *(int *)(param_1 + 0x1714) = iVar3 + 5;
  }
  else {
    uVar4 = (short)param_3 - 1;
    *(ushort *)(param_1 + 0x1710) = *(ushort *)(param_1 + 0x1710) | uVar4 << ((byte)iVar3 & 0x1f);
    *(undefined1 *)((ulonglong)*(uint *)(param_1 + 0x28) + *(longlong *)(param_1 + 0x10)) =
         *(undefined1 *)(param_1 + 0x1710);
    *(int *)(param_1 + 0x28) = *(int *)(param_1 + 0x28) + 1;
    *(undefined1 *)((ulonglong)*(uint *)(param_1 + 0x28) + *(longlong *)(param_1 + 0x10)) =
         *(undefined1 *)(param_1 + 0x1711);
    *(int *)(param_1 + 0x28) = *(int *)(param_1 + 0x28) + 1;
    cVar1 = *(char *)(param_1 + 0x1714);
    *(int *)(param_1 + 0x1714) = *(int *)(param_1 + 0x1714) + -0xb;
    *(ushort *)(param_1 + 0x1710) = uVar4 >> (0x10U - cVar1 & 0x1f);
  }
  iVar3 = *(int *)(param_1 + 0x1714);
  if (iVar3 < 0xd) {
    *(ushort *)(param_1 + 0x1710) =
         *(ushort *)(param_1 + 0x1710) | (short)param_4 + -4 << ((byte)iVar3 & 0x1f);
    *(int *)(param_1 + 0x1714) = iVar3 + 4;
  }
  else {
    uVar4 = (short)param_4 - 4;
    *(ushort *)(param_1 + 0x1710) = *(ushort *)(param_1 + 0x1710) | uVar4 << ((byte)iVar3 & 0x1f);
    *(undefined1 *)((ulonglong)*(uint *)(param_1 + 0x28) + *(longlong *)(param_1 + 0x10)) =
         *(undefined1 *)(param_1 + 0x1710);
    *(int *)(param_1 + 0x28) = *(int *)(param_1 + 0x28) + 1;
    *(undefined1 *)((ulonglong)*(uint *)(param_1 + 0x28) + *(longlong *)(param_1 + 0x10)) =
         *(undefined1 *)(param_1 + 0x1711);
    *(int *)(param_1 + 0x28) = *(int *)(param_1 + 0x28) + 1;
    cVar1 = *(char *)(param_1 + 0x1714);
    *(int *)(param_1 + 0x1714) = *(int *)(param_1 + 0x1714) + -0xc;
    *(ushort *)(param_1 + 0x1710) = uVar4 >> (0x10U - cVar1 & 0x1f);
  }
  if (0 < (int)param_4) {
    pbVar5 = &DAT_180207d20;
    do {
      iVar3 = *(int *)(param_1 + 0x1714);
      if (iVar3 < 0xe) {
        sVar2 = *(short *)(param_1 + 0xaa6 + (ulonglong)*pbVar5 * 4);
        *(int *)(param_1 + 0x1714) = iVar3 + 3;
        *(ushort *)(param_1 + 0x1710) =
             *(ushort *)(param_1 + 0x1710) | sVar2 << ((byte)iVar3 & 0x1f);
      }
      else {
        uVar4 = *(ushort *)(param_1 + 0xaa6 + (ulonglong)*pbVar5 * 4);
        *(ushort *)(param_1 + 0x1710) =
             *(ushort *)(param_1 + 0x1710) | uVar4 << ((byte)iVar3 & 0x1f);
        *(undefined1 *)((ulonglong)*(uint *)(param_1 + 0x28) + *(longlong *)(param_1 + 0x10)) =
             *(undefined1 *)(param_1 + 0x1710);
        *(int *)(param_1 + 0x28) = *(int *)(param_1 + 0x28) + 1;
        *(undefined1 *)((ulonglong)*(uint *)(param_1 + 0x28) + *(longlong *)(param_1 + 0x10)) =
             *(undefined1 *)(param_1 + 0x1711);
        *(int *)(param_1 + 0x28) = *(int *)(param_1 + 0x28) + 1;
        cVar1 = *(char *)(param_1 + 0x1714);
        *(int *)(param_1 + 0x1714) = *(int *)(param_1 + 0x1714) + -0xd;
        *(ushort *)(param_1 + 0x1710) = uVar4 >> (0x10U - cVar1 & 0x1f);
      }
      pbVar5 = pbVar5 + 1;
      uVar6 = uVar6 - 1;
    } while (uVar6 != 0);
  }
  FUN_180167240(param_1,param_1 + 0xbc,param_2 + -1);
  FUN_180167240(param_1,param_1 + 0x9b0,param_3 + -1);
  return;
}

