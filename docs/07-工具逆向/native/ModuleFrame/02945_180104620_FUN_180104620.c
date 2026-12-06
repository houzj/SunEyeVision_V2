
void FUN_180104620(longlong param_1,longlong param_2)

{
  longlong *plVar1;
  ulonglong uVar2;
  ulonglong uVar3;
  
  uVar2 = 0;
  if (0 < *(int *)(param_1 + 0x104)) {
    plVar1 = *(longlong **)(param_1 + 0xa8);
    uVar3 = uVar2;
    while (param_2 != *plVar1) {
      uVar2 = uVar2 + 1;
      uVar3 = (ulonglong)((int)uVar3 + 1);
      plVar1 = plVar1 + 1;
      if ((longlong)*(int *)(param_1 + 0x104) <= (longlong)uVar2) {
        return;
      }
    }
    *(undefined8 *)(*(longlong *)(param_1 + 0xa8) + (longlong)(int)uVar3 * 8) =
         *(undefined8 *)
          (*(longlong *)(param_1 + 0xa8) + -8 + (longlong)*(int *)(param_1 + 0x104) * 8);
    *(int *)(param_1 + 0x104) = *(int *)(param_1 + 0x104) + -1;
  }
  return;
}

