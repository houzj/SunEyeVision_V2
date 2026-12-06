
void FUN_18070aa40(longlong param_1)

{
  int iVar1;
  longlong lVar2;
  undefined8 *puVar3;
  longlong *plVar4;
  longlong lVar5;
  longlong *plVar6;
  longlong lVar7;
  
  lVar5 = 0;
  if ((*(uint *)(param_1 + 0x10) & 0xc) != 0) {
    if (((*(uint *)(param_1 + 0x10) >> 2 & 1) != 0) &&
       (puVar3 = *(undefined8 **)(param_1 + 0x48), puVar3 != puRam000000018085ce30)) {
      puVar3[2] = 0;
      if (0xf < (ulonglong)puVar3[3]) {
        puVar3 = (undefined8 *)*puVar3;
      }
      *(undefined1 *)puVar3 = 0;
    }
    if (((*(uint *)(param_1 + 0x10) >> 3 & 1) != 0) &&
       (puVar3 = *(undefined8 **)(param_1 + 0x50), puVar3 != puRam000000018085ce30)) {
      puVar3[2] = 0;
      if (0xf < (ulonglong)puVar3[3]) {
        puVar3 = (undefined8 *)*puVar3;
      }
      *(undefined1 *)puVar3 = 0;
    }
  }
  *(undefined4 *)(param_1 + 0x18) = 0;
  *(undefined4 *)(param_1 + 0x30) = 0;
  iVar1 = *(int *)(param_1 + 0x60);
  if (0 < iVar1) {
    lVar7 = *(longlong *)(param_1 + 0x68);
    do {
      puVar3 = *(undefined8 **)(lVar7 + 8 + lVar5 * 8);
      puVar3[2] = 0;
      if (0xf < (ulonglong)puVar3[3]) {
        puVar3 = (undefined8 *)*puVar3;
      }
      lVar5 = lVar5 + 1;
      *(undefined1 *)puVar3 = 0;
    } while (lVar5 < iVar1);
    *(undefined4 *)(param_1 + 0x60) = 0;
  }
  *(undefined4 *)(param_1 + 0x10) = 0;
  if (((*(byte *)(param_1 + 8) & 1) == 0) ||
     (plVar4 = (longlong *)(*(ulonglong *)(param_1 + 8) & 0xfffffffffffffffe), *plVar4 == 0)) {
    return;
  }
  lVar7 = (longlong)(int)(((longlong *)*plVar4)[1] - *(longlong *)*plVar4 >> 4);
  lVar5 = lVar7 << 4;
  do {
    lVar5 = lVar5 + -0x10;
    lVar7 = lVar7 + -1;
    lVar2 = *(longlong *)*plVar4;
    iVar1 = *(int *)(lVar2 + 4 + lVar5);
    if (iVar1 == 3) {
      plVar6 = *(longlong **)(lVar2 + 8 + lVar5);
      if (plVar6 != (longlong *)0x0) {
        if (0xf < (ulonglong)plVar6[3]) {
          func_0x000180745cac(*plVar6);
        }
        plVar6[3] = 0xf;
        plVar6[2] = 0;
        *(undefined1 *)plVar6 = 0;
        goto code_r0x0001806f6a41;
      }
    }
    else if ((iVar1 == 4) && (plVar6 = *(longlong **)(lVar2 + 8 + lVar5), plVar6 != (longlong *)0x0)
            ) {
      if (*plVar6 != 0) {
        FUN_1806f69a0(plVar6);
      }
code_r0x0001806f6a41:
      func_0x000180745cac(plVar6);
    }
    if (lVar7 < 1) {
      plVar6 = (longlong *)*plVar4;
      if (plVar6 == (longlong *)0x0) {
        *plVar4 = 0;
      }
      else if (*plVar6 == 0) {
        func_0x000180745cac(plVar6);
        *plVar4 = 0;
      }
      else {
        func_0x000180745cac();
        *plVar6 = 0;
        plVar6[1] = 0;
        plVar6[2] = 0;
        func_0x000180745cac(plVar6);
        *plVar4 = 0;
      }
      return;
    }
  } while( true );
}

