
void FUN_180103050(undefined8 param_1,longlong param_2)

{
  longlong lVar1;
  longlong *plVar2;
  int iVar3;
  longlong lVar4;
  
  lVar1 = *(longlong *)(param_2 + 0x10);
  if (lVar1 != 0) {
    if (param_2 == *(longlong *)(lVar1 + 0x38)) {
      *(undefined8 *)(lVar1 + 0x38) = *(undefined8 *)(*(longlong *)(lVar1 + 0x38) + 0x50);
    }
    if (param_2 == *(longlong *)(lVar1 + 0x40)) {
      *(undefined8 *)(lVar1 + 0x40) = *(undefined8 *)(*(longlong *)(lVar1 + 0x40) + 0x48);
    }
    if (*(longlong *)(param_2 + 0x48) != 0) {
      *(undefined8 *)(*(longlong *)(param_2 + 0x48) + 0x50) = *(undefined8 *)(param_2 + 0x50);
    }
    if (*(longlong *)(param_2 + 0x50) != 0) {
      *(undefined8 *)(*(longlong *)(param_2 + 0x50) + 0x48) = *(undefined8 *)(param_2 + 0x48);
    }
    *(undefined8 *)(param_2 + 0x50) = 0;
    *(undefined8 *)(param_2 + 0x48) = 0;
    *(undefined8 *)(param_2 + 0x10) = 0;
    return;
  }
  lVar1 = *(longlong *)(param_2 + 8);
  iVar3 = 0;
  if (0 < *(int *)(lVar1 + 0x104)) {
    plVar2 = *(longlong **)(lVar1 + 0xa8);
    lVar4 = 0;
    while (param_2 != *plVar2) {
      lVar4 = lVar4 + 1;
      iVar3 = iVar3 + 1;
      plVar2 = plVar2 + 1;
      if (*(int *)(lVar1 + 0x104) <= lVar4) {
                    /* WARNING: Could not recover jumptable at 0x0001801030ea. Too many branches */
                    /* WARNING: Treating indirect jump as call */
        (**(code **)(**(longlong **)(param_2 + 0x60) + 0x20))();
        return;
      }
    }
    *(undefined8 *)(*(longlong *)(lVar1 + 0xa8) + (longlong)iVar3 * 8) =
         *(undefined8 *)(*(longlong *)(lVar1 + 0xa8) + -8 + (longlong)*(int *)(lVar1 + 0x104) * 8);
    *(int *)(lVar1 + 0x104) = *(int *)(lVar1 + 0x104) + -1;
  }
                    /* WARNING: Could not recover jumptable at 0x000180103116. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  (**(code **)(**(longlong **)(param_2 + 0x60) + 0x20))();
  return;
}

