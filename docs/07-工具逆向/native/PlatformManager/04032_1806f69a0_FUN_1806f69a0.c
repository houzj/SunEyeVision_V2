
void FUN_1806f69a0(longlong *param_1)

{
  int iVar1;
  longlong lVar2;
  longlong *plVar3;
  longlong lVar4;
  longlong lVar5;
  
  lVar5 = (longlong)(int)(((longlong *)*param_1)[1] - *(longlong *)*param_1 >> 4);
  lVar4 = lVar5 << 4;
  do {
    lVar4 = lVar4 + -0x10;
    lVar5 = lVar5 + -1;
    lVar2 = *(longlong *)*param_1;
    iVar1 = *(int *)(lVar2 + 4 + lVar4);
    if (iVar1 == 3) {
      plVar3 = *(longlong **)(lVar2 + 8 + lVar4);
      if (plVar3 != (longlong *)0x0) {
        if (0xf < (ulonglong)plVar3[3]) {
          func_0x000180745cac(*plVar3);
        }
        plVar3[3] = 0xf;
        plVar3[2] = 0;
        *(undefined1 *)plVar3 = 0;
        goto code_r0x0001806f6a41;
      }
    }
    else if ((iVar1 == 4) && (plVar3 = *(longlong **)(lVar2 + 8 + lVar4), plVar3 != (longlong *)0x0)
            ) {
      if (*plVar3 != 0) {
        FUN_1806f69a0(plVar3);
      }
code_r0x0001806f6a41:
      func_0x000180745cac(plVar3);
    }
    if (lVar5 < 1) {
      plVar3 = (longlong *)*param_1;
      if (plVar3 == (longlong *)0x0) {
        *param_1 = 0;
      }
      else if (*plVar3 == 0) {
        func_0x000180745cac(plVar3);
        *param_1 = 0;
      }
      else {
        func_0x000180745cac();
        *plVar3 = 0;
        plVar3[1] = 0;
        plVar3[2] = 0;
        func_0x000180745cac(plVar3);
        *param_1 = 0;
      }
      return;
    }
  } while( true );
}

