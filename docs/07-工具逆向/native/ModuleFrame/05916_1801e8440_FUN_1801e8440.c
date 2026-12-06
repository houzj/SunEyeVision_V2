
void FUN_1801e8440(longlong *param_1)

{
  longlong lVar1;
  longlong lVar2;
  
  if (param_1 != (longlong *)0x0) {
    lVar1 = param_1[4];
    lVar2 = param_1[2];
    if (lVar1 != 0) {
      *(longlong *)(lVar1 + 0x10) = lVar2;
    }
    if (lVar2 != 0) {
      *(longlong *)(lVar2 + 0x20) = lVar1;
    }
    if (*(longlong **)(*param_1 + 0x58) == param_1) {
      *(longlong *)(*param_1 + 0x58) = lVar2;
    }
    if (*(longlong **)(*param_1 + 0x60) == param_1) {
      *(longlong *)(*param_1 + 0x60) = lVar2;
    }
    lVar1 = param_1[5];
    lVar2 = param_1[3];
    if (lVar1 != 0) {
      *(longlong *)(lVar1 + 0x18) = lVar2;
    }
    if (lVar2 != 0) {
      *(longlong *)(lVar2 + 0x28) = lVar1;
    }
    if (*(longlong **)(param_1[1] + 0x18) == param_1) {
      *(longlong *)(param_1[1] + 0x18) = lVar2;
    }
                    /* WARNING: Could not recover jumptable at 0x0001801e84a1. Too many branches */
                    /* WARNING: Treating indirect jump as call */
    free(param_1);
    return;
  }
  return;
}

