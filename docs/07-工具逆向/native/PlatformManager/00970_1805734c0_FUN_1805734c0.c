
void FUN_1805734c0(longlong param_1)

{
  int iVar1;
  longlong lVar2;
  longlong *plVar3;
  longlong *plVar4;
  longlong lVar5;
  longlong lVar6;
  
  if ((((*(byte *)(param_1 + 0x10) & 7) != 0) &&
      (*(undefined8 *)(param_1 + 0x18) = 0, (*(uint *)(param_1 + 0x10) >> 2 & 1) != 0)) &&
     (*(longlong *)(param_1 + 0x20) != 0)) {
    FUN_180572d40();
  }
  *(undefined4 *)(param_1 + 0x10) = 0;
  if (((*(byte *)(param_1 + 8) & 1) == 0) ||
     (plVar3 = (longlong *)(*(ulonglong *)(param_1 + 8) & 0xfffffffffffffffe), *plVar3 == 0)) {
    return;
  }
  lVar6 = (longlong)(int)(((longlong *)*plVar3)[1] - *(longlong *)*plVar3 >> 4);
  lVar5 = lVar6 << 4;
  do {
    lVar5 = lVar5 + -0x10;
    lVar6 = lVar6 + -1;
    lVar2 = *(longlong *)*plVar3;
    iVar1 = *(int *)(lVar2 + 4 + lVar5);
    if (iVar1 == 3) {
      plVar4 = *(longlong **)(lVar2 + 8 + lVar5);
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
    else if ((iVar1 == 4) && (plVar4 = *(longlong **)(lVar2 + 8 + lVar5), plVar4 != (longlong *)0x0)
            ) {
      if (*plVar4 != 0) {
        FUN_1806f69a0(plVar4);
      }
code_r0x0001806f6a41:
      func_0x000180745cac(plVar4);
    }
    if (lVar6 < 1) {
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

