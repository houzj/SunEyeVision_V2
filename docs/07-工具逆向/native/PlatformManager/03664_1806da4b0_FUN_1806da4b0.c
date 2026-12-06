
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1806da4b0(longlong param_1)

{
  longlong lVar1;
  longlong *plVar2;
  longlong *plVar3;
  undefined8 *puVar4;
  undefined8 *puVar5;
  uint uVar6;
  ulonglong uVar7;
  undefined8 *puVar8;
  longlong *plVar9;
  longlong lVar10;
  ulonglong uVar11;
  undefined1 auStack_68 [32];
  undefined4 auStack_48 [2];
  longlong *plStack_40;
  longlong *plStack_38;
  ulonglong uStack_30;
  
  uStack_30 = _DAT_1808559e0 ^ (ulonglong)auStack_68;
  plVar9 = (longlong *)(param_1 + 0x1e0);
  auStack_48[0] = 0;
  lVar1 = *(longlong *)(param_1 + 0x1d0);
  uVar7 = (ulonglong)*(int *)(lVar1 + -0xc);
  uVar11 = uVar7;
  if (uVar7 < (ulonglong)(*(longlong *)(param_1 + 0x1e8) - *plVar9 >> 3)) {
    do {
      FUN_1806e29a0(param_1 + 0x138,&plStack_40,*plVar9 + uVar7 * 8);
      for (plVar2 = plStack_40; plVar2 != plStack_38; plVar2 = (longlong *)*plVar2) {
      }
      FUN_1806e2e20(param_1 + 0x138,auStack_48);
      uVar6 = (int)uVar11 + 1;
      uVar11 = (ulonglong)uVar6;
      uVar7 = (ulonglong)(int)uVar6;
    } while (uVar7 < (ulonglong)(*(longlong *)(param_1 + 0x1e8) - *plVar9 >> 3));
  }
  uVar7 = (ulonglong)*(int *)(lVar1 + -8);
  plVar2 = (longlong *)(param_1 + 0x1f8);
  uVar11 = uVar7;
  if (uVar7 < (ulonglong)(*(longlong *)(param_1 + 0x200) - *plVar2 >> 3)) {
    do {
      FUN_1806e29a0(param_1 + 0x178,&plStack_40,*plVar2 + uVar7 * 8);
      for (plVar3 = plStack_40; plVar3 != plStack_38; plVar3 = (longlong *)*plVar3) {
      }
      FUN_1806e2c80(param_1 + 0x178,auStack_48);
      uVar6 = (int)uVar11 + 1;
      uVar11 = (ulonglong)uVar6;
      uVar7 = (ulonglong)(int)uVar6;
    } while (uVar7 < (ulonglong)(*(longlong *)(param_1 + 0x200) - *plVar2 >> 3));
  }
  uVar7 = (ulonglong)*(int *)(lVar1 + -4);
  plVar3 = (longlong *)(param_1 + 0x210);
  uVar11 = uVar7;
  if (uVar7 < (ulonglong)(*(longlong *)(param_1 + 0x218) - *plVar3 >> 4)) {
    do {
      FUN_1806e2fc0(param_1 + 0x1b8,uVar7 * 0x10 + *plVar3);
      uVar6 = (int)uVar11 + 1;
      uVar11 = (ulonglong)uVar6;
      uVar7 = (ulonglong)(int)uVar6;
    } while (uVar7 < (ulonglong)(*(longlong *)(param_1 + 0x218) - *plVar3 >> 4));
  }
  FUN_1806e4eb0(plVar9,(longlong)*(int *)(lVar1 + -0xc));
  FUN_1806e4eb0(plVar2,(longlong)*(int *)(lVar1 + -8));
  FUN_1806e4fb0(plVar3,(longlong)*(int *)(lVar1 + -4));
  puVar4 = *(undefined8 **)(param_1 + 0xe0);
  puVar8 = (undefined8 *)(*(longlong *)(param_1 + 0xd8) + (longlong)*(int *)(lVar1 + -0x1c) * 8);
  while (puVar8 != puVar4) {
    puVar5 = (undefined8 *)*puVar8;
    puVar8 = puVar8 + 1;
    if (puVar5 != (undefined8 *)0x0) {
      if (0xf < (ulonglong)puVar5[3]) {
        func_0x000180745cac(*puVar5);
      }
      puVar5[3] = 0xf;
      puVar5[2] = 0;
      *(undefined1 *)puVar5 = 0;
      func_0x000180745cac(puVar5);
    }
  }
  plVar2 = *(longlong **)(param_1 + 0xf8);
  plVar9 = (longlong *)(*(longlong *)(param_1 + 0xf0) + (longlong)*(int *)(lVar1 + -0x18) * 8);
  while (plVar9 != plVar2) {
    puVar8 = (undefined8 *)*plVar9;
    plVar9 = plVar9 + 1;
    if (puVar8 != (undefined8 *)0x0) {
      (**(code **)*puVar8)(puVar8,1);
    }
  }
  plVar2 = *(longlong **)(param_1 + 0x110);
  plVar9 = (longlong *)(*(longlong *)(param_1 + 0x108) + (longlong)*(int *)(lVar1 + -0x14) * 8);
  while (plVar9 != plVar2) {
    lVar10 = *plVar9;
    plVar9 = plVar9 + 1;
    if (lVar10 != 0) {
      FUN_1806c7b40(lVar10);
      func_0x000180745cac(lVar10);
    }
  }
  uVar11 = (ulonglong)*(int *)(lVar1 + -0x10);
  plVar9 = (longlong *)(param_1 + 0x120);
  if (uVar11 < (ulonglong)(*(longlong *)(param_1 + 0x128) - *plVar9 >> 3)) {
    lVar10 = uVar11 * 8;
    do {
      func_0x000180745cac(*(undefined8 *)(lVar10 + *plVar9));
      uVar6 = (int)uVar11 + 1;
      uVar11 = (ulonglong)uVar6;
      lVar10 = lVar10 + 8;
    } while ((ulonglong)(longlong)(int)uVar6 <
             (ulonglong)(*(longlong *)(param_1 + 0x128) - *plVar9 >> 3));
  }
  FUN_1806e4ab0(param_1 + 0xd8,(longlong)*(int *)(lVar1 + -0x1c));
  FUN_1806e4cb0(param_1 + 0xf0,(longlong)*(int *)(lVar1 + -0x18));
  FUN_1806e4bb0(param_1 + 0x108,(longlong)*(int *)(lVar1 + -0x14));
  FUN_1806e4db0(plVar9,(longlong)*(int *)(lVar1 + -0x10));
  *(longlong *)(param_1 + 0x1d0) = *(longlong *)(param_1 + 0x1d0) + -0x1c;
  FUN_180745b60(uStack_30 ^ (ulonglong)auStack_68);
  return;
}

