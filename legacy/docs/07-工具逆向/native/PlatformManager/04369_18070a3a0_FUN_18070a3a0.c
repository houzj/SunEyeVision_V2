
void FUN_18070a3a0(longlong param_1)

{
  int iVar1;
  longlong lVar2;
  undefined8 *puVar3;
  longlong *plVar4;
  longlong *plVar5;
  longlong lVar6;
  longlong lVar7;
  
  lVar7 = 0;
  FUN_180730050(param_1 + 8);
  if (*(char *)(param_1 + 0x28) != '\0') {
    *(undefined4 *)(param_1 + 0x40) = 0;
    if (((*(byte *)(param_1 + 0x28) & 1) != 0) &&
       (puVar3 = *(undefined8 **)(param_1 + 0x30), puVar3 != puRam000000018085ce30)) {
      puVar3[2] = 0;
      if (0xf < (ulonglong)puVar3[3]) {
        puVar3 = (undefined8 *)*puVar3;
      }
      *(undefined1 *)puVar3 = 0;
    }
    if (((*(uint *)(param_1 + 0x28) >> 1 & 1) != 0) &&
       (puVar3 = *(undefined8 **)(param_1 + 0x38), puVar3 != puRam000000018085ce30)) {
      puVar3[2] = 0;
      if (0xf < (ulonglong)puVar3[3]) {
        puVar3 = (undefined8 *)*puVar3;
      }
      *(undefined1 *)puVar3 = 0;
    }
    *(undefined4 *)(param_1 + 0x44) = 1;
    if (((*(uint *)(param_1 + 0x28) >> 6 & 1) != 0) &&
       (puVar3 = *(undefined8 **)(param_1 + 0x48), puVar3 != puRam000000018085ce30)) {
      puVar3[2] = 0;
      if (0xf < (ulonglong)puVar3[3]) {
        puVar3 = (undefined8 *)*puVar3;
      }
      *(undefined1 *)puVar3 = 0;
    }
  }
  if ((*(uint *)(param_1 + 0x28) & 0x3f00) != 0) {
    *(undefined4 *)(param_1 + 0x78) = 0;
    if (((*(uint *)(param_1 + 0x28) >> 0xc & 1) != 0) &&
       (puVar3 = *(undefined8 **)(param_1 + 0x50), puVar3 != puRam000000018085ce30)) {
      puVar3[2] = 0;
      if (0xf < (ulonglong)puVar3[3]) {
        puVar3 = (undefined8 *)*puVar3;
      }
      *(undefined1 *)puVar3 = 0;
    }
    if (((*(uint *)(param_1 + 0x28) >> 0xd & 1) != 0) &&
       (puVar3 = *(undefined8 **)(param_1 + 0x58), puVar3 != puRam000000018085ce30)) {
      puVar3[2] = 0;
      if (0xf < (ulonglong)puVar3[3]) {
        puVar3 = (undefined8 *)*puVar3;
      }
      *(undefined1 *)puVar3 = 0;
    }
  }
  iVar1 = *(int *)(param_1 + 0x68);
  if (0 < iVar1) {
    lVar6 = *(longlong *)(param_1 + 0x70);
    do {
      (**(code **)(**(longlong **)(lVar6 + 8 + lVar7 * 8) + 0x30))();
      lVar7 = lVar7 + 1;
    } while (lVar7 < iVar1);
    *(undefined4 *)(param_1 + 0x68) = 0;
  }
  *(undefined4 *)(param_1 + 0x28) = 0;
  if (((*(byte *)(param_1 + 0x20) & 1) == 0) ||
     (plVar4 = (longlong *)(*(ulonglong *)(param_1 + 0x20) & 0xfffffffffffffffe), *plVar4 == 0)) {
    return;
  }
  lVar6 = (longlong)(int)(((longlong *)*plVar4)[1] - *(longlong *)*plVar4 >> 4);
  lVar7 = lVar6 << 4;
  do {
    lVar7 = lVar7 + -0x10;
    lVar6 = lVar6 + -1;
    lVar2 = *(longlong *)*plVar4;
    iVar1 = *(int *)(lVar2 + 4 + lVar7);
    if (iVar1 == 3) {
      plVar5 = *(longlong **)(lVar2 + 8 + lVar7);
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
    else if ((iVar1 == 4) && (plVar5 = *(longlong **)(lVar2 + 8 + lVar7), plVar5 != (longlong *)0x0)
            ) {
      if (*plVar5 != 0) {
        FUN_1806f69a0(plVar5);
      }
code_r0x0001806f6a41:
      func_0x000180745cac(plVar5);
    }
    if (lVar6 < 1) {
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

