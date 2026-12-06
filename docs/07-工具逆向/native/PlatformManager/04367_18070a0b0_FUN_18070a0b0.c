
void FUN_18070a0b0(longlong param_1)

{
  int iVar1;
  longlong lVar2;
  longlong *plVar3;
  longlong *plVar4;
  longlong lVar5;
  longlong lVar6;
  
  FUN_180730050(param_1 + 8);
  if ((*(byte *)(param_1 + 0x28) & 0x3f) != 0) {
    *(undefined8 *)(param_1 + 0x30) = 0;
    *(undefined4 *)(param_1 + 0x50) = 0;
  }
  iVar1 = *(int *)(param_1 + 0x40);
  if (0 < iVar1) {
    lVar6 = *(longlong *)(param_1 + 0x48);
    lVar5 = 0;
    do {
      (**(code **)(**(longlong **)(lVar6 + 8 + lVar5 * 8) + 0x30))();
      lVar5 = lVar5 + 1;
    } while (lVar5 < iVar1);
    *(undefined4 *)(param_1 + 0x40) = 0;
  }
  *(undefined4 *)(param_1 + 0x28) = 0;
  if (((*(byte *)(param_1 + 0x20) & 1) == 0) ||
     (plVar3 = (longlong *)(*(ulonglong *)(param_1 + 0x20) & 0xfffffffffffffffe), *plVar3 == 0)) {
    return;
  }
  lVar5 = (longlong)(int)(((longlong *)*plVar3)[1] - *(longlong *)*plVar3 >> 4);
  lVar6 = lVar5 << 4;
  do {
    lVar6 = lVar6 + -0x10;
    lVar5 = lVar5 + -1;
    lVar2 = *(longlong *)*plVar3;
    iVar1 = *(int *)(lVar2 + 4 + lVar6);
    if (iVar1 == 3) {
      plVar4 = *(longlong **)(lVar2 + 8 + lVar6);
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
    else if ((iVar1 == 4) && (plVar4 = *(longlong **)(lVar2 + 8 + lVar6), plVar4 != (longlong *)0x0)
            ) {
      if (*plVar4 != 0) {
        FUN_1806f69a0(plVar4);
      }
code_r0x0001806f6a41:
      func_0x000180745cac(plVar4);
    }
    if (lVar5 < 1) {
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

