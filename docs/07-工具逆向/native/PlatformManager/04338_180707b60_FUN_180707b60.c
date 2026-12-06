
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180707b60(longlong param_1)

{
  ulonglong uVar1;
  longlong lVar2;
  uint uVar3;
  int iVar4;
  int iVar5;
  int iVar6;
  longlong lVar7;
  undefined1 auStack_48 [32];
  ulonglong uStack_28;
  ulonglong uStack_20;
  ulonglong uStack_18;
  
  uStack_18 = _DAT_1808559e0 ^ (ulonglong)auStack_48;
  iVar5 = 0;
  uStack_28 = uStack_28 & 0xffffffff00000000;
  uStack_20 = 0;
  if ((*(byte *)(param_1 + 0x10) & 0x81) != 0) {
    iVar5 = 0;
    if ((*(byte *)(param_1 + 0x10) & 1) != 0) {
      lVar7 = *(longlong *)(param_1 + 0x18);
      uVar1 = *(ulonglong *)(lVar7 + 0x10);
      if ((uint)uVar1 < 0x80) {
        iVar5 = 1;
      }
      else {
        iVar5 = func_0x0001806f88b0(uVar1 & 0xffffffff);
      }
      iVar5 = *(int *)(lVar7 + 0x10) + 1 + iVar5;
    }
    if ((*(uint *)(param_1 + 0x10) >> 7 & 1) != 0) {
      uVar3 = FUN_180708ff0();
      if (uVar3 < 0x80) {
        iVar6 = 1;
      }
      else {
        iVar6 = func_0x0001806f88b0();
      }
      iVar5 = iVar5 + 1 + iVar6 + uVar3;
    }
  }
  iVar6 = 0;
  iVar5 = iVar5 + *(int *)(param_1 + 0x28);
  if (0 < *(int *)(param_1 + 0x28)) {
    uStack_28 = 0;
    do {
      uVar3 = FUN_180708350(*(undefined8 *)(uStack_28 + 8 + *(longlong *)(param_1 + 0x30)));
      if (uVar3 < 0x80) {
        iVar4 = 1;
      }
      else {
        iVar4 = func_0x0001806f88b0(uVar3);
      }
      iVar6 = iVar6 + 1;
      uStack_28 = uStack_28 + 8;
      iVar5 = iVar5 + iVar4 + uVar3;
    } while (iVar6 < *(int *)(param_1 + 0x28));
  }
  iVar6 = 0;
  iVar5 = iVar5 + *(int *)(param_1 + 0x40);
  if (0 < *(int *)(param_1 + 0x40)) {
    uStack_28 = 0;
    do {
      uVar3 = FUN_180708350(*(undefined8 *)(uStack_28 + 8 + *(longlong *)(param_1 + 0x48)));
      if (uVar3 < 0x80) {
        iVar4 = 1;
      }
      else {
        iVar4 = func_0x0001806f88b0(uVar3);
      }
      iVar6 = iVar6 + 1;
      uStack_28 = uStack_28 + 8;
      iVar5 = iVar5 + iVar4 + uVar3;
    } while (iVar6 < *(int *)(param_1 + 0x40));
  }
  iVar6 = 0;
  iVar5 = iVar5 + *(int *)(param_1 + 0x58);
  if (0 < *(int *)(param_1 + 0x58)) {
    uStack_28 = 0;
    do {
      uVar3 = FUN_180707b60(*(undefined8 *)(uStack_28 + 8 + *(longlong *)(param_1 + 0x60)));
      if (uVar3 < 0x80) {
        iVar4 = 1;
      }
      else {
        iVar4 = func_0x0001806f88b0(uVar3);
      }
      iVar6 = iVar6 + 1;
      uStack_28 = uStack_28 + 8;
      iVar5 = iVar5 + iVar4 + uVar3;
    } while (iVar6 < *(int *)(param_1 + 0x58));
  }
  iVar6 = 0;
  iVar5 = iVar5 + *(int *)(param_1 + 0x70);
  if (0 < *(int *)(param_1 + 0x70)) {
    uStack_28 = 0;
    do {
      uVar3 = FUN_180707fa0(*(undefined8 *)(uStack_28 + 8 + *(longlong *)(param_1 + 0x78)));
      if (uVar3 < 0x80) {
        iVar4 = 1;
      }
      else {
        iVar4 = func_0x0001806f88b0(uVar3);
      }
      iVar6 = iVar6 + 1;
      uStack_28 = uStack_28 + 8;
      iVar5 = iVar5 + iVar4 + uVar3;
    } while (iVar6 < *(int *)(param_1 + 0x70));
  }
  iVar6 = 0;
  iVar5 = iVar5 + *(int *)(param_1 + 0x88);
  if (0 < *(int *)(param_1 + 0x88)) {
    uStack_28 = 0;
    do {
      uVar3 = FUN_180707f00(*(undefined8 *)(uStack_28 + 8 + *(longlong *)(param_1 + 0x90)));
      if (uVar3 < 0x80) {
        iVar4 = 1;
      }
      else {
        iVar4 = func_0x0001806f88b0(uVar3);
      }
      iVar6 = iVar6 + 1;
      uStack_28 = uStack_28 + 8;
      iVar5 = iVar5 + iVar4 + uVar3;
    } while (iVar6 < *(int *)(param_1 + 0x88));
  }
  iVar6 = 0;
  iVar5 = iVar5 + *(int *)(param_1 + 0xa0);
  if (0 < *(int *)(param_1 + 0xa0)) {
    uStack_28 = 0;
    do {
      uVar3 = FUN_1807092f0(*(undefined8 *)(uStack_28 + 8 + *(longlong *)(param_1 + 0xa8)));
      if (uVar3 < 0x80) {
        iVar4 = 1;
      }
      else {
        iVar4 = func_0x0001806f88b0(uVar3);
      }
      iVar6 = iVar6 + 1;
      uStack_28 = uStack_28 + 8;
      iVar5 = iVar5 + iVar4 + uVar3;
    } while (iVar6 < *(int *)(param_1 + 0xa0));
  }
  iVar6 = 0;
  iVar5 = iVar5 + *(int *)(param_1 + 0xc0);
  if (0 < *(int *)(param_1 + 0xc0)) {
    uStack_28 = 0;
    do {
      uVar3 = FUN_180707f00(*(undefined8 *)(uStack_28 + 8 + *(longlong *)(param_1 + 200)));
      if (uVar3 < 0x80) {
        iVar4 = 1;
      }
      else {
        iVar4 = func_0x0001806f88b0(uVar3);
      }
      iVar6 = iVar6 + 1;
      uStack_28 = uStack_28 + 8;
      iVar5 = iVar5 + iVar4 + uVar3;
    } while (iVar6 < *(int *)(param_1 + 0xc0));
  }
  lVar7 = 0;
  iVar5 = iVar5 + *(int *)(param_1 + 0xd8);
  if (0 < *(int *)(param_1 + 0xd8)) {
    do {
      lVar2 = *(longlong *)(lVar7 + 8 + *(longlong *)(param_1 + 0xe0));
      uVar1 = *(ulonglong *)(lVar2 + 0x10);
      if ((uint)uVar1 < 0x80) {
        iVar6 = 1;
      }
      else {
        iVar6 = func_0x0001806f88b0(uVar1 & 0xffffffff);
      }
      lVar7 = lVar7 + 8;
      uVar3 = (int)uStack_20 + 1;
      uStack_20 = (ulonglong)uVar3;
      iVar5 = iVar5 + *(int *)(lVar2 + 0x10) + iVar6;
    } while ((int)uVar3 < *(int *)(param_1 + 0xd8));
  }
  if ((*(byte *)(param_1 + 8) & 1) != 0) {
    iVar6 = FUN_1806f0fc0(*(ulonglong *)(param_1 + 8) & 0xfffffffffffffffe);
    iVar5 = iVar5 + iVar6;
  }
  *(int *)(param_1 + 0x14) = iVar5;
  FUN_180745b60(uStack_18 ^ (ulonglong)auStack_48);
  return;
}

