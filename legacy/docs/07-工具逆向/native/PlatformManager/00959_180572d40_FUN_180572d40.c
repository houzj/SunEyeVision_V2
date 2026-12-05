
void FUN_180572d40(longlong param_1)

{
  int iVar1;
  longlong lVar2;
  longlong *plVar3;
  longlong lVar4;
  longlong *plVar5;
  longlong lVar6;
  
  iVar1 = *(int *)(param_1 + 0x20);
  if (0 < iVar1) {
    lVar6 = *(longlong *)(param_1 + 0x28);
    lVar4 = 0;
    do {
      (**(code **)(**(longlong **)(lVar6 + 8 + lVar4 * 8) + 0x30))();
      lVar4 = lVar4 + 1;
    } while (lVar4 < iVar1);
    *(undefined4 *)(param_1 + 0x20) = 0;
  }
  *(undefined4 *)(param_1 + 0x10) = 0;
  if (((*(byte *)(param_1 + 8) & 1) == 0) ||
     (plVar3 = (longlong *)(*(ulonglong *)(param_1 + 8) & 0xfffffffffffffffe), *plVar3 == 0)) {
    return;
  }
  lVar4 = (longlong)(int)(((longlong *)*plVar3)[1] - *(longlong *)*plVar3 >> 4);
  lVar6 = lVar4 << 4;
  do {
    lVar6 = lVar6 + -0x10;
    lVar4 = lVar4 + -1;
    lVar2 = *(longlong *)*plVar3;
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
    if (lVar4 < 1) {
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

