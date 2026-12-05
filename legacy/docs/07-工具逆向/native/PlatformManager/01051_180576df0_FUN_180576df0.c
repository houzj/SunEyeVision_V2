
void FUN_180576df0(longlong param_1)

{
  int iVar1;
  undefined8 *puVar2;
  longlong *plVar3;
  longlong *plVar4;
  longlong lVar5;
  longlong lVar6;
  longlong lVar7;
  
  lVar6 = 0;
  if (((*(uint *)(param_1 + 0x10) >> 4 & 1) != 0) &&
     (puVar2 = *(undefined8 **)(param_1 + 0x78), puVar2 != puRam000000018085ce30)) {
    puVar2[2] = 0;
    if (0xf < (ulonglong)puVar2[3]) {
      puVar2 = (undefined8 *)*puVar2;
    }
    *(undefined1 *)puVar2 = 0;
  }
  iVar1 = *(int *)(param_1 + 0x20);
  if (0 < iVar1) {
    lVar7 = *(longlong *)(param_1 + 0x28);
    lVar5 = lVar6;
    do {
      (**(code **)(**(longlong **)(lVar7 + 8 + lVar5 * 8) + 0x30))();
      lVar5 = lVar5 + 1;
    } while (lVar5 < iVar1);
    *(undefined4 *)(param_1 + 0x20) = 0;
  }
  iVar1 = *(int *)(param_1 + 0x38);
  if (0 < iVar1) {
    lVar7 = *(longlong *)(param_1 + 0x40);
    lVar5 = lVar6;
    do {
      (**(code **)(**(longlong **)(lVar7 + 8 + lVar5 * 8) + 0x30))();
      lVar5 = lVar5 + 1;
    } while (lVar5 < iVar1);
    *(undefined4 *)(param_1 + 0x38) = 0;
  }
  iVar1 = *(int *)(param_1 + 0x50);
  if (0 < iVar1) {
    lVar7 = *(longlong *)(param_1 + 0x58);
    lVar5 = lVar6;
    do {
      (**(code **)(**(longlong **)(lVar7 + 8 + lVar5 * 8) + 0x30))();
      lVar5 = lVar5 + 1;
    } while (lVar5 < iVar1);
    *(undefined4 *)(param_1 + 0x50) = 0;
  }
  iVar1 = *(int *)(param_1 + 0x68);
  if (0 < iVar1) {
    lVar7 = *(longlong *)(param_1 + 0x70);
    do {
      (**(code **)(**(longlong **)(lVar7 + 8 + lVar6 * 8) + 0x30))();
      lVar6 = lVar6 + 1;
    } while (lVar6 < iVar1);
    *(undefined4 *)(param_1 + 0x68) = 0;
  }
  *(undefined4 *)(param_1 + 0x10) = 0;
  if (((*(byte *)(param_1 + 8) & 1) == 0) ||
     (plVar3 = (longlong *)(*(ulonglong *)(param_1 + 8) & 0xfffffffffffffffe), *plVar3 == 0)) {
    return;
  }
  lVar7 = (longlong)(int)(((longlong *)*plVar3)[1] - *(longlong *)*plVar3 >> 4);
  lVar6 = lVar7 << 4;
  do {
    lVar6 = lVar6 + -0x10;
    lVar7 = lVar7 + -1;
    lVar5 = *(longlong *)*plVar3;
    iVar1 = *(int *)(lVar5 + 4 + lVar6);
    if (iVar1 == 3) {
      plVar4 = *(longlong **)(lVar5 + 8 + lVar6);
      if (plVar4 != (longlong *)0x0) {
        if (0xf < (ulonglong)plVar4[3]) {
          func_0x000180745cac(*plVar4);
        }
        plVar4[3] = 0xf;
        plVar4[2] = 0;
        *(undefined1 *)plVar4 = 0;
        goto code_r0x0001806f6a41;
      }
    }
    else if ((iVar1 == 4) && (plVar4 = *(longlong **)(lVar5 + 8 + lVar6), plVar4 != (longlong *)0x0)
            ) {
      if (*plVar4 != 0) {
        FUN_1806f69a0(plVar4);
      }
code_r0x0001806f6a41:
      func_0x000180745cac(plVar4);
    }
    if (lVar7 < 1) {
      plVar4 = (longlong *)*plVar3;
      if (plVar4 == (longlong *)0x0) {
        *plVar3 = 0;
      }
      else if (*plVar4 == 0) {
        func_0x000180745cac(plVar4);
        *plVar3 = 0;
      }
      else {
        func_0x000180745cac();
        *plVar4 = 0;
        plVar4[1] = 0;
        plVar4[2] = 0;
        func_0x000180745cac(plVar4);
        *plVar3 = 0;
      }
      return;
    }
  } while( true );
}

