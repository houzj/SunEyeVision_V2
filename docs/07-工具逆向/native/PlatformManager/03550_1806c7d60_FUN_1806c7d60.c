
void FUN_1806c7d60(longlong *param_1)

{
  undefined8 *puVar1;
  undefined8 *puVar2;
  longlong *plVar3;
  longlong lVar4;
  longlong *plVar5;
  longlong *plVar6;
  longlong *plVar7;
  longlong *plVar8;
  ulonglong uVar9;
  undefined8 *puVar10;
  uint uVar11;
  ulonglong uVar12;
  longlong *plStack_48;
  undefined4 uStack_40;
  undefined8 uStack_38;
  
  uStack_38 = 0xfffffffffffffffe;
  uVar9 = 0;
  uStack_40 = 0;
  plVar5 = param_1 + 0x1e;
  plStack_48 = param_1;
  if (plVar5 != (longlong *)0x0) {
    plVar7 = (longlong *)param_1[0x1f];
    plVar8 = (longlong *)*plVar5;
    while (plVar8 != plVar7) {
      puVar1 = (undefined8 *)*plVar8;
      plVar8 = plVar8 + 1;
      if (puVar1 != (undefined8 *)0x0) {
        (**(code **)*puVar1)(puVar1,1);
      }
    }
    param_1[0x1f] = *plVar5;
  }
  uVar12 = uVar9;
  if (param_1[0x25] - param_1[0x24] >> 3 != 0) {
    do {
      func_0x000180745cac(*(undefined8 *)(uVar9 + param_1[0x24]));
      uVar11 = (int)uVar12 + 1;
      uVar9 = uVar9 + 8;
      uVar12 = (ulonglong)uVar11;
    } while ((ulonglong)(longlong)(int)uVar11 < (ulonglong)(param_1[0x25] - param_1[0x24] >> 3));
  }
  plVar7 = param_1 + 0x1b;
  if (plVar7 != (longlong *)0x0) {
    puVar1 = (undefined8 *)param_1[0x1c];
    puVar10 = (undefined8 *)*plVar7;
    while (puVar10 != puVar1) {
      puVar2 = (undefined8 *)*puVar10;
      puVar10 = puVar10 + 1;
      if (puVar2 != (undefined8 *)0x0) {
        if (0xf < (ulonglong)puVar2[3]) {
          func_0x000180745cac(*puVar2);
        }
        puVar2[3] = 0xf;
        puVar2[2] = 0;
        *(undefined1 *)puVar2 = 0;
        func_0x000180745cac(puVar2);
      }
    }
    param_1[0x1c] = *plVar7;
  }
  plVar8 = param_1 + 0x21;
  if (plVar8 != (longlong *)0x0) {
    plVar3 = (longlong *)param_1[0x22];
    plVar6 = (longlong *)*plVar8;
    while (plVar6 != plVar3) {
      lVar4 = *plVar6;
      plVar6 = plVar6 + 1;
      if (lVar4 != 0) {
        FUN_1806c7b40(lVar4);
        func_0x000180745cac(lVar4);
      }
    }
    param_1[0x22] = *plVar8;
  }
  if (param_1[0x42] != 0) {
    func_0x000180745cac();
    param_1[0x42] = 0;
    param_1[0x43] = 0;
    param_1[0x44] = 0;
  }
  if (param_1[0x3f] != 0) {
    func_0x000180745cac();
    param_1[0x3f] = 0;
    param_1[0x40] = 0;
    param_1[0x41] = 0;
  }
  if (param_1[0x3c] != 0) {
    func_0x000180745cac();
    param_1[0x3c] = 0;
    param_1[0x3d] = 0;
    param_1[0x3e] = 0;
  }
  if (param_1[0x39] != 0) {
    func_0x000180745cac();
    param_1[0x39] = 0;
    param_1[0x3a] = 0;
    param_1[0x3b] = 0;
  }
  FUN_180727b40(param_1 + 0x37,&plStack_48,*(undefined8 *)param_1[0x37],(undefined8 *)param_1[0x37])
  ;
  func_0x000180745cac(param_1[0x37]);
  if (param_1[0x31] != 0) {
    func_0x000180745cac();
    param_1[0x31] = 0;
    param_1[0x32] = 0;
    param_1[0x33] = 0;
  }
  plVar3 = (longlong *)param_1[0x2f];
  plVar6 = (longlong *)*plVar3;
  *plVar3 = (longlong)plVar3;
  *(longlong *)(param_1[0x2f] + 8) = param_1[0x2f];
  param_1[0x30] = 0;
  if (plVar6 != (longlong *)param_1[0x2f]) {
    do {
      plVar6 = (longlong *)*plVar6;
      func_0x000180745cac();
    } while (plVar6 != (longlong *)param_1[0x2f]);
  }
  func_0x000180745cac(param_1[0x2f]);
  if (param_1[0x29] != 0) {
    func_0x000180745cac();
    param_1[0x29] = 0;
    param_1[0x2a] = 0;
    param_1[0x2b] = 0;
  }
  plVar3 = (longlong *)param_1[0x27];
  plVar6 = (longlong *)*plVar3;
  *plVar3 = (longlong)plVar3;
  *(longlong *)(param_1[0x27] + 8) = param_1[0x27];
  param_1[0x28] = 0;
  if (plVar6 != (longlong *)param_1[0x27]) {
    do {
      plVar6 = (longlong *)*plVar6;
      func_0x000180745cac();
    } while (plVar6 != (longlong *)param_1[0x27]);
  }
  func_0x000180745cac(param_1[0x27]);
  if (param_1[0x24] != 0) {
    func_0x000180745cac();
    param_1[0x24] = 0;
    param_1[0x25] = 0;
    param_1[0x26] = 0;
  }
  if (*plVar8 != 0) {
    func_0x000180745cac();
    *plVar8 = 0;
    param_1[0x22] = 0;
    param_1[0x23] = 0;
  }
  if (*plVar5 != 0) {
    func_0x000180745cac();
    *plVar5 = 0;
    param_1[0x1f] = 0;
    param_1[0x20] = 0;
  }
  if (*plVar7 != 0) {
    func_0x000180745cac();
    *plVar7 = 0;
    param_1[0x1c] = 0;
    param_1[0x1d] = 0;
  }
  if (param_1[0x15] != 0) {
    func_0x000180745cac();
    param_1[0x15] = 0;
    param_1[0x16] = 0;
    param_1[0x17] = 0;
  }
  plVar5 = (longlong *)param_1[0x13];
  plVar7 = (longlong *)*plVar5;
  *plVar5 = (longlong)plVar5;
  *(longlong *)(param_1[0x13] + 8) = param_1[0x13];
  param_1[0x14] = 0;
  if (plVar7 != (longlong *)param_1[0x13]) {
    do {
      plVar7 = (longlong *)*plVar7;
      func_0x000180745cac();
    } while (plVar7 != (longlong *)param_1[0x13]);
  }
  func_0x000180745cac(param_1[0x13]);
  if (param_1[0xd] != 0) {
    func_0x000180745cac();
    param_1[0xd] = 0;
    param_1[0xe] = 0;
    param_1[0xf] = 0;
  }
  plVar5 = (longlong *)param_1[0xb];
  plVar7 = (longlong *)*plVar5;
  *plVar5 = (longlong)plVar5;
  *(longlong *)(param_1[0xb] + 8) = param_1[0xb];
  param_1[0xc] = 0;
  if (plVar7 != (longlong *)param_1[0xb]) {
    do {
      plVar5 = (longlong *)*plVar7;
      if (0xf < (ulonglong)plVar7[5]) {
        func_0x000180745cac(plVar7[2]);
      }
      plVar7[5] = 0xf;
      plVar7[4] = 0;
      *(undefined1 *)(plVar7 + 2) = 0;
      func_0x000180745cac(plVar7);
      plVar7 = plVar5;
    } while (plVar5 != (longlong *)param_1[0xb]);
  }
  func_0x000180745cac(param_1[0xb]);
  if (param_1[5] != 0) {
    func_0x000180745cac();
    param_1[5] = 0;
    param_1[6] = 0;
    param_1[7] = 0;
  }
  plVar5 = (longlong *)param_1[3];
  plVar7 = (longlong *)*plVar5;
  *plVar5 = (longlong)plVar5;
  *(longlong *)(param_1[3] + 8) = param_1[3];
  param_1[4] = 0;
  if (plVar7 != (longlong *)param_1[3]) {
    do {
      plVar5 = (longlong *)*plVar7;
      if (0xf < (ulonglong)plVar7[5]) {
        func_0x000180745cac(plVar7[2]);
      }
      plVar7[5] = 0xf;
      plVar7[4] = 0;
      *(undefined1 *)(plVar7 + 2) = 0;
      func_0x000180745cac(plVar7);
      plVar7 = plVar5;
    } while (plVar5 != (longlong *)param_1[3]);
  }
  func_0x000180745cac(param_1[3]);
  if (*param_1 != 0) {
    __Orphan_all__Container_base0_std__QEAAXXZ(param_1);
    puVar1 = (undefined8 *)param_1[1];
    for (puVar10 = (undefined8 *)*param_1; puVar10 != puVar1; puVar10 = puVar10 + 4) {
      if (0xf < (ulonglong)puVar10[3]) {
        func_0x000180745cac(*puVar10);
      }
      puVar10[3] = 0xf;
      puVar10[2] = 0;
      *(undefined1 *)puVar10 = 0;
    }
    func_0x000180745cac(*param_1);
    *param_1 = 0;
    param_1[1] = 0;
    param_1[2] = 0;
  }
  return;
}

