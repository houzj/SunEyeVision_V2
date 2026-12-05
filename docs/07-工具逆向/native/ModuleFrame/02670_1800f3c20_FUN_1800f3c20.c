
void FUN_1800f3c20(longlong param_1)

{
  longlong *plVar1;
  longlong *plVar2;
  ulonglong uVar3;
  
  uVar3 = *(longlong *)(param_1 + 0x10) - 1U & *(ulonglong *)(param_1 + 0x18);
  plVar1 = *(longlong **)(*(longlong *)(param_1 + 8) + uVar3 * 8);
  plVar2 = (longlong *)plVar1[3];
  if (plVar2 != (longlong *)0x0) {
    (**(code **)(*plVar2 + 0x20))(plVar2,CONCAT71((int7)(uVar3 >> 8),plVar2 != plVar1));
    plVar1[3] = 0;
  }
  plVar2 = (longlong *)plVar1[3];
  if (plVar2 != (longlong *)0x0) {
    (**(code **)(*plVar2 + 0x20))(plVar2,plVar2 != plVar1);
    plVar1[3] = 0;
  }
  plVar1 = (longlong *)(param_1 + 0x20);
  *plVar1 = *plVar1 + -1;
  if (*plVar1 == 0) {
    *(undefined8 *)(param_1 + 0x18) = 0;
    return;
  }
  *(longlong *)(param_1 + 0x18) = *(longlong *)(param_1 + 0x18) + 1;
  return;
}

