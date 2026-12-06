
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1806f0fc0(undefined8 *param_1)

{
  int iVar1;
  longlong lVar2;
  int iVar3;
  int *piVar4;
  undefined1 auStack_48 [32];
  int iStack_28;
  undefined8 *puStack_20;
  ulonglong uStack_18;
  
  uStack_18 = _DAT_1808559e0 ^ (ulonglong)auStack_48;
  iStack_28 = 0;
  puStack_20 = param_1;
  iVar1 = func_0x0001806e3770();
  if (0 < iVar1) {
    lVar2 = 0;
    do {
      piVar4 = (int *)(*(longlong *)*param_1 + lVar2);
      iVar1 = piVar4[1];
      if (iVar1 == 0) {
        if (0x7f < (uint)(*piVar4 << 3)) {
          func_0x0001806f88b0();
        }
        func_0x0001806f88f0(*(undefined8 *)(piVar4 + 2));
      }
      else if (iVar1 == 1) {
        if (0x7f < (*piVar4 << 3 | 5U)) {
          func_0x0001806f88b0();
        }
      }
      else if (iVar1 == 2) {
        if (0x7f < (*piVar4 << 3 | 1U)) {
          func_0x0001806f88b0();
        }
      }
      else if (iVar1 == 3) {
        if (0x7f < (*piVar4 << 3 | 2U)) {
          func_0x0001806f88b0();
        }
        if (0x7f < (uint)*(undefined8 *)(*(longlong *)(piVar4 + 2) + 0x10)) {
          func_0x0001806f88b0();
        }
      }
      else if (iVar1 == 4) {
        if (0x7f < (*piVar4 << 3 | 3U)) {
          func_0x0001806f88b0();
        }
        FUN_1806f0fc0(*(undefined8 *)(piVar4 + 2));
        if (0x7f < (*piVar4 << 3 | 4U)) {
          func_0x0001806f88b0();
        }
      }
      lVar2 = lVar2 + 0x10;
      iVar3 = iStack_28 + 1;
      iStack_28 = iVar3;
      iVar1 = func_0x0001806e3770(puStack_20);
      param_1 = puStack_20;
    } while (iVar3 < iVar1);
  }
  FUN_180745b60(uStack_18 ^ (ulonglong)auStack_48);
  return;
}

