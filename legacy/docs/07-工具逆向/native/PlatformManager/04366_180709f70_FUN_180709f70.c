
void FUN_180709f70(longlong param_1)

{
  int iVar1;
  longlong lVar2;
  undefined8 *puVar3;
  longlong *plVar4;
  longlong *plVar5;
  longlong lVar6;
  longlong lVar7;
  
  if (*(char *)(param_1 + 0x10) != '\0') {
    if (((*(byte *)(param_1 + 0x10) & 1) != 0) &&
       (puVar3 = *(undefined8 **)(param_1 + 0x18), puVar3 != puRam000000018085ce30)) {
      puVar3[2] = 0;
      if (0xf < (ulonglong)puVar3[3]) {
        puVar3 = (undefined8 *)*puVar3;
      }
      *(undefined1 *)puVar3 = 0;
    }
    *(undefined4 *)(param_1 + 0x20) = 0;
    *(undefined4 *)(param_1 + 0x24) = 1;
    *(undefined4 *)(param_1 + 0x38) = 1;
    if (((*(uint *)(param_1 + 0x10) >> 4 & 1) != 0) &&
       (puVar3 = *(undefined8 **)(param_1 + 0x28), puVar3 != puRam000000018085ce30)) {
      puVar3[2] = 0;
      if (0xf < (ulonglong)puVar3[3]) {
        puVar3 = (undefined8 *)*puVar3;
      }
      *(undefined1 *)puVar3 = 0;
    }
    if (((*(uint *)(param_1 + 0x10) >> 5 & 1) != 0) &&
       (puVar3 = *(undefined8 **)(param_1 + 0x30), puVar3 != puRam000000018085ce30)) {
      puVar3[2] = 0;
      if (0xf < (ulonglong)puVar3[3]) {
        puVar3 = (undefined8 *)*puVar3;
      }
      *(undefined1 *)puVar3 = 0;
    }
    if (((*(uint *)(param_1 + 0x10) >> 6 & 1) != 0) &&
       (puVar3 = *(undefined8 **)(param_1 + 0x40), puVar3 != puRam000000018085ce30)) {
      puVar3[2] = 0;
      if (0xf < (ulonglong)puVar3[3]) {
        puVar3 = (undefined8 *)*puVar3;
      }
      *(undefined1 *)puVar3 = 0;
    }
    *(undefined4 *)(param_1 + 0x3c) = 0;
  }
  if ((*(uint *)(param_1 + 0x10) & 0x300) != 0) {
    if (((*(uint *)(param_1 + 0x10) >> 8 & 1) != 0) &&
       (puVar3 = *(undefined8 **)(param_1 + 0x48), puVar3 != puRam000000018085ce30)) {
      puVar3[2] = 0;
      if (0xf < (ulonglong)puVar3[3]) {
        puVar3 = (undefined8 *)*puVar3;
      }
      *(undefined1 *)puVar3 = 0;
    }
    if (((*(uint *)(param_1 + 0x10) >> 9 & 1) != 0) && (*(longlong *)(param_1 + 0x50) != 0)) {
      FUN_18070a0b0();
    }
  }
  *(undefined4 *)(param_1 + 0x10) = 0;
  if (((*(byte *)(param_1 + 8) & 1) == 0) ||
     (plVar4 = (longlong *)(*(ulonglong *)(param_1 + 8) & 0xfffffffffffffffe), *plVar4 == 0)) {
    return;
  }
  lVar7 = (longlong)(int)(((longlong *)*plVar4)[1] - *(longlong *)*plVar4 >> 4);
  lVar6 = lVar7 << 4;
  do {
    lVar6 = lVar6 + -0x10;
    lVar7 = lVar7 + -1;
    lVar2 = *(longlong *)*plVar4;
    iVar1 = *(int *)(lVar2 + 4 + lVar6);
    if (iVar1 == 3) {
      plVar5 = *(longlong **)(lVar2 + 8 + lVar6);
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
    else if ((iVar1 == 4) && (plVar5 = *(longlong **)(lVar2 + 8 + lVar6), plVar5 != (longlong *)0x0)
            ) {
      if (*plVar5 != 0) {
        FUN_1806f69a0(plVar5);
      }
code_r0x0001806f6a41:
      func_0x000180745cac(plVar5);
    }
    if (lVar7 < 1) {
      plVar5 = (longlong *)*plVar4;
      if (plVar5 == (longlong *)0x0) {
        *plVar4 = 0;
      }
      else if (*plVar5 == 0) {
        func_0x000180745cac(plVar5);
        *plVar4 = 0;
      }
      else {
        func_0x000180745cac();
        *plVar5 = 0;
        plVar5[1] = 0;
        plVar5[2] = 0;
        func_0x000180745cac(plVar5);
        *plVar4 = 0;
      }
      return;
    }
  } while( true );
}

