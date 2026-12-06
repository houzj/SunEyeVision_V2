
void FUN_180574300(longlong param_1)

{
  int iVar1;
  longlong lVar2;
  undefined8 *puVar3;
  undefined8 *puVar4;
  longlong *plVar5;
  longlong *plVar6;
  longlong lVar7;
  longlong lVar8;
  
  if ((*(byte *)(param_1 + 0x10) & 0x7f) != 0) {
    *(undefined8 *)(param_1 + 0x18) = 0;
    puVar3 = puRam000000018085ce30;
    if (((*(uint *)(param_1 + 0x10) >> 2 & 1) != 0) &&
       (puVar4 = *(undefined8 **)(param_1 + 0x20), puVar4 != puRam000000018085ce30)) {
      puVar4[2] = 0;
      if (0xf < (ulonglong)puVar4[3]) {
        puVar4 = (undefined8 *)*puVar4;
      }
      *(undefined1 *)puVar4 = 0;
    }
    if (((*(uint *)(param_1 + 0x10) >> 3 & 1) != 0) &&
       (puVar4 = *(undefined8 **)(param_1 + 0x28), puVar4 != puVar3)) {
      puVar4[2] = 0;
      if (0xf < (ulonglong)puVar4[3]) {
        puVar4 = (undefined8 *)*puVar4;
      }
      *(undefined1 *)puVar4 = 0;
    }
    if (((*(uint *)(param_1 + 0x10) >> 4 & 1) != 0) &&
       (puVar4 = *(undefined8 **)(param_1 + 0x30), puVar4 != puVar3)) {
      puVar4[2] = 0;
      if (0xf < (ulonglong)puVar4[3]) {
        puVar4 = (undefined8 *)*puVar4;
      }
      *(undefined1 *)puVar4 = 0;
    }
    *(undefined4 *)(param_1 + 0x40) = 0;
    if (((*(uint *)(param_1 + 0x10) >> 6 & 1) != 0) && (*(longlong *)(param_1 + 0x38) != 0)) {
      FUN_180572d40();
    }
  }
  *(undefined4 *)(param_1 + 0x10) = 0;
  if (((*(byte *)(param_1 + 8) & 1) == 0) ||
     (plVar5 = (longlong *)(*(ulonglong *)(param_1 + 8) & 0xfffffffffffffffe), *plVar5 == 0)) {
    return;
  }
  lVar8 = (longlong)(int)(((longlong *)*plVar5)[1] - *(longlong *)*plVar5 >> 4);
  lVar7 = lVar8 << 4;
  do {
    lVar7 = lVar7 + -0x10;
    lVar8 = lVar8 + -1;
    lVar2 = *(longlong *)*plVar5;
    iVar1 = *(int *)(lVar2 + 4 + lVar7);
    if (iVar1 == 3) {
      plVar6 = *(longlong **)(lVar2 + 8 + lVar7);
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
    else if ((iVar1 == 4) && (plVar6 = *(longlong **)(lVar2 + 8 + lVar7), plVar6 != (longlong *)0x0)
            ) {
      if (*plVar6 != 0) {
        FUN_1806f69a0(plVar6);
      }
code_r0x0001806f6a41:
      func_0x000180745cac(plVar6);
    }
    if (lVar8 < 1) {
      plVar6 = (longlong *)*plVar5;
      if (plVar6 == (longlong *)0x0) {
        *plVar5 = 0;
      }
      else if (*plVar6 == 0) {
        func_0x000180745cac(plVar6);
        *plVar5 = 0;
      }
      else {
        func_0x000180745cac();
        *plVar6 = 0;
        plVar6[1] = 0;
        plVar6[2] = 0;
        func_0x000180745cac(plVar6);
        *plVar5 = 0;
      }
      return;
    }
  } while( true );
}

