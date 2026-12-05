
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1806f8c70(longlong param_1,ulonglong param_2)

{
  undefined8 uVar1;
  byte bVar2;
  int iVar3;
  byte *pbVar4;
  undefined1 auStack_48 [32];
  byte abStack_28 [16];
  ulonglong uStack_18;
  
  uStack_18 = _DAT_1808559e0 ^ (ulonglong)auStack_48;
  if (9 < *(int *)(param_1 + 0x10)) {
    uVar1 = *(undefined8 *)(param_1 + 8);
    iVar3 = func_0x0001806f8d40(param_2,uVar1);
    iVar3 = iVar3 - (int)uVar1;
    *(longlong *)(param_1 + 8) = *(longlong *)(param_1 + 8) + (longlong)iVar3;
    *(int *)(param_1 + 0x10) = *(int *)(param_1 + 0x10) - iVar3;
    FUN_180745b60(uStack_18 ^ (ulonglong)auStack_48);
    return;
  }
  iVar3 = 0;
  if (0x7f < param_2) {
    pbVar4 = abStack_28;
    do {
      bVar2 = (byte)param_2;
      param_2 = param_2 >> 7;
      iVar3 = iVar3 + 1;
      *pbVar4 = bVar2 | 0x80;
      pbVar4 = pbVar4 + 1;
    } while (0x7f < param_2);
  }
  abStack_28[iVar3] = (byte)param_2 & 0x7f;
  FUN_1806f8ae0(param_1,abStack_28,iVar3 + 1);
  FUN_180745b60(uStack_18 ^ (ulonglong)auStack_48);
  return;
}

