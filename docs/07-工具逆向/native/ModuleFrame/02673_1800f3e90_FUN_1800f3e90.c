
void FUN_1800f3e90(longlong param_1)

{
  longlong *plVar1;
  longlong *plVar2;
  void *pvVar3;
  ulonglong uVar4;
  longlong lVar5;
  
  lVar5 = *(longlong *)(param_1 + 0x20);
  while (lVar5 != 0) {
    uVar4 = *(longlong *)(param_1 + 0x18) + *(longlong *)(param_1 + 0x20) + -1 &
            *(longlong *)(param_1 + 0x10) - 1U;
    plVar1 = *(longlong **)(*(longlong *)(param_1 + 8) + uVar4 * 8);
    plVar2 = (longlong *)plVar1[3];
    if (plVar2 != (longlong *)0x0) {
      (**(code **)(*plVar2 + 0x20))(plVar2,CONCAT71((int7)(uVar4 >> 8),plVar2 != plVar1));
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
    }
    lVar5 = *(longlong *)(param_1 + 0x20);
  }
  lVar5 = *(longlong *)(param_1 + 0x10);
  while (lVar5 != 0) {
    lVar5 = lVar5 + -1;
    pvVar3 = *(void **)(*(longlong *)(param_1 + 8) + lVar5 * 8);
    if (pvVar3 != (void *)0x0) {
      operator_delete(pvVar3);
    }
  }
  if (*(void **)(param_1 + 8) != (void *)0x0) {
    operator_delete(*(void **)(param_1 + 8));
  }
  *(undefined8 *)(param_1 + 8) = 0;
  *(undefined8 *)(param_1 + 0x10) = 0;
  return;
}

