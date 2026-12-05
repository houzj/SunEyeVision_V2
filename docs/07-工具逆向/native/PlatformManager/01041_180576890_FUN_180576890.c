
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180576890(longlong param_1,undefined8 param_2,byte *param_3)

{
  int iVar1;
  byte *pbVar2;
  uint uVar3;
  byte bVar4;
  int iVar5;
  longlong lVar6;
  undefined1 auStack_38 [32];
  undefined4 uStack_18;
  ulonglong uStack_10;
  
  uStack_10 = _DAT_1808559e0 ^ (ulonglong)auStack_38;
  iVar5 = 0;
  uStack_18 = 0;
  if ((*(byte *)(param_1 + 0x10) & 1) != 0) {
    param_3 = (byte *)func_0x000180571870(1,*(undefined4 *)(param_1 + 0x28));
  }
  if (0 < *(int *)(param_1 + 0x18)) {
    lVar6 = 8;
    do {
      iVar1 = *(int *)(lVar6 + *(longlong *)(param_1 + 0x20));
      *param_3 = 0x10;
      uVar3 = iVar1 >> 0x1f ^ iVar1 * 2;
      while( true ) {
        pbVar2 = param_3 + 1;
        bVar4 = (byte)uVar3;
        if (uVar3 < 0x80) break;
        uVar3 = uVar3 >> 7;
        *pbVar2 = bVar4 | 0x80;
        param_3 = pbVar2;
      }
      iVar5 = iVar5 + 1;
      *pbVar2 = bVar4;
      lVar6 = lVar6 + 4;
      param_3 = param_3 + 2;
    } while (iVar5 < *(int *)(param_1 + 0x18));
  }
  if ((*(byte *)(param_1 + 8) & 1) != 0) {
    FUN_1806f3c90(*(ulonglong *)(param_1 + 8) & 0xfffffffffffffffe,param_3);
  }
  FUN_180745b60(uStack_10 ^ (ulonglong)auStack_38);
  return;
}

