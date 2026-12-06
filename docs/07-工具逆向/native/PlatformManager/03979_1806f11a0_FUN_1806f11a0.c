
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1806f11a0(undefined8 *param_1)

{
  uint uVar1;
  longlong lVar2;
  int iVar3;
  int iVar4;
  longlong lVar5;
  undefined1 auStack_48 [32];
  undefined4 uStack_28;
  ulonglong uStack_20;
  
  uStack_20 = _DAT_1808559e0 ^ (ulonglong)auStack_48;
  uStack_28 = 0;
  iVar4 = 0;
  iVar3 = func_0x0001806e3770();
  if (0 < iVar3) {
    lVar5 = 0;
    do {
      lVar2 = *(longlong *)*param_1;
      if (*(int *)(lVar2 + 4 + lVar5) == 3) {
        if (0x7f < *(uint *)(lVar2 + lVar5)) {
          func_0x0001806f88b0();
        }
        uVar1 = *(uint *)(*(longlong *)(lVar2 + 8 + lVar5) + 0x10);
        if (0x7f < uVar1) {
          func_0x0001806f88b0(uVar1);
        }
      }
      iVar4 = iVar4 + 1;
      lVar5 = lVar5 + 0x10;
      iVar3 = func_0x0001806e3770(param_1);
    } while (iVar4 < iVar3);
  }
  FUN_180745b60(uStack_20 ^ (ulonglong)auStack_48);
  return;
}

