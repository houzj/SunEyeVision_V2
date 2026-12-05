
void FUN_18070a160(longlong param_1)

{
  int iVar1;
  undefined8 *puVar2;
  longlong *plVar3;
  longlong lVar4;
  longlong *plVar5;
  longlong lVar6;
  longlong lVar7;
  
  lVar7 = 0;
  if ((*(byte *)(param_1 + 0x10) & 3) != 0) {
    if (((*(byte *)(param_1 + 0x10) & 1) != 0) &&
       (puVar2 = *(undefined8 **)(param_1 + 0x18), puVar2 != puRam000000018085ce30)) {
      puVar2[2] = 0;
      if (0xf < (ulonglong)puVar2[3]) {
        puVar2 = (undefined8 *)*puVar2;
      }
      *(undefined1 *)puVar2 = 0;
    }
    if (((*(uint *)(param_1 + 0x10) >> 1 & 1) != 0) &&
       (puVar2 = *(undefined8 **)(param_1 + 0x20), puVar2 != puRam000000018085ce30)) {
      puVar2[2] = 0;
      if (0xf < (ulonglong)puVar2[3]) {
        puVar2 = (undefined8 *)*puVar2;
      }
      *(undefined1 *)puVar2 = 0;
    }
  }
  if ((*(uint *)(param_1 + 0x10) & 0xe00) != 0) {
    if (((*(uint *)(param_1 + 0x10) >> 9 & 1) != 0) && (*(longlong *)(param_1 + 0xc0) != 0)) {
      FUN_18070a3a0();
    }
    if (((*(uint *)(param_1 + 0x10) >> 10 & 1) != 0) && (*(longlong *)(param_1 + 200) != 0)) {
      FUN_18070a9b0();
    }
    if (((*(uint *)(param_1 + 0x10) >> 0xb & 1) != 0) &&
       (puVar2 = *(undefined8 **)(param_1 + 0xd0), puVar2 != puRam000000018085ce30)) {
      puVar2[2] = 0;
      if (0xf < (ulonglong)puVar2[3]) {
        puVar2 = (undefined8 *)*puVar2;
      }
      *(undefined1 *)puVar2 = 0;
    }
  }
  iVar1 = *(int *)(param_1 + 0x30);
  if (0 < iVar1) {
    lVar6 = *(longlong *)(param_1 + 0x38);
    lVar4 = lVar7;
    do {
      puVar2 = *(undefined8 **)(lVar6 + 8 + lVar4 * 8);
      puVar2[2] = 0;
      if (0xf < (ulonglong)puVar2[3]) {
        puVar2 = (undefined8 *)*puVar2;
      }
      lVar4 = lVar4 + 1;
      *(undefined1 *)puVar2 = 0;
    } while (lVar4 < iVar1);
    *(undefined4 *)(param_1 + 0x30) = 0;
  }
  *(undefined4 *)(param_1 + 0x40) = 0;
  *(undefined4 *)(param_1 + 0x50) = 0;
  iVar1 = *(int *)(param_1 + 0x68);
  if (0 < iVar1) {
    lVar6 = *(longlong *)(param_1 + 0x70);
    lVar4 = lVar7;
    do {
      (**(code **)(**(longlong **)(lVar6 + 8 + lVar4 * 8) + 0x30))();
      lVar4 = lVar4 + 1;
    } while (lVar4 < iVar1);
    *(undefined4 *)(param_1 + 0x68) = 0;
  }
  iVar1 = *(int *)(param_1 + 0x80);
  if (0 < iVar1) {
    lVar6 = *(longlong *)(param_1 + 0x88);
    lVar4 = lVar7;
    do {
      (**(code **)(**(longlong **)(lVar6 + 8 + lVar4 * 8) + 0x30))();
      lVar4 = lVar4 + 1;
    } while (lVar4 < iVar1);
    *(undefined4 *)(param_1 + 0x80) = 0;
  }
  iVar1 = *(int *)(param_1 + 0x98);
  if (0 < iVar1) {
    lVar6 = *(longlong *)(param_1 + 0xa0);
    lVar4 = lVar7;
    do {
      (**(code **)(**(longlong **)(lVar6 + 8 + lVar4 * 8) + 0x30))();
      lVar4 = lVar4 + 1;
    } while (lVar4 < iVar1);
    *(undefined4 *)(param_1 + 0x98) = 0;
  }
  iVar1 = *(int *)(param_1 + 0xb0);
  if (0 < iVar1) {
    lVar6 = *(longlong *)(param_1 + 0xb8);
    do {
      (**(code **)(**(longlong **)(lVar6 + 8 + lVar7 * 8) + 0x30))();
      lVar7 = lVar7 + 1;
    } while (lVar7 < iVar1);
    *(undefined4 *)(param_1 + 0xb0) = 0;
  }
  *(undefined4 *)(param_1 + 0x10) = 0;
  if (((*(byte *)(param_1 + 8) & 1) == 0) ||
     (plVar3 = (longlong *)(*(ulonglong *)(param_1 + 8) & 0xfffffffffffffffe), *plVar3 == 0)) {
    return;
  }
  lVar6 = (longlong)(int)(((longlong *)*plVar3)[1] - *(longlong *)*plVar3 >> 4);
  lVar7 = lVar6 << 4;
  do {
    lVar7 = lVar7 + -0x10;
    lVar6 = lVar6 + -1;
    lVar4 = *(longlong *)*plVar3;
    iVar1 = *(int *)(lVar4 + 4 + lVar7);
    if (iVar1 == 3) {
      plVar5 = *(longlong **)(lVar4 + 8 + lVar7);
      if (plVar5 != (longlong *)0x0) {
        if (0xf < (ulonglong)plVar5[3]) {
          func_0x000180745cac(*plVar5);
        }
        plVar5[3] = 0xf;
        plVar5[2] = 0;
        *(undefined1 *)plVar5 = 0;
        goto code_r0x0001806f6a41;
      }
    }
    else if ((iVar1 == 4) && (plVar5 = *(longlong **)(lVar4 + 8 + lVar7), plVar5 != (longlong *)0x0)
            ) {
      if (*plVar5 != 0) {
        FUN_1806f69a0(plVar5);
      }
code_r0x0001806f6a41:
      func_0x000180745cac(plVar5);
    }
    if (lVar6 < 1) {
      plVar5 = (longlong *)*plVar3;
      if (plVar5 == (longlong *)0x0) {
        *plVar3 = 0;
      }
      else if (*plVar5 == 0) {
        func_0x000180745cac(plVar5);
        *plVar3 = 0;
      }
      else {
        func_0x000180745cac();
        *plVar5 = 0;
        plVar5[1] = 0;
        plVar5[2] = 0;
        func_0x000180745cac(plVar5);
        *plVar3 = 0;
      }
      return;
    }
  } while( true );
}

