
void FUN_180641920(longlong param_1)

{
  longlong *plVar1;
  int *piVar2;
  longlong *plVar3;
  
  plVar3 = *(longlong **)(param_1 + 0x108);
  if (plVar3 != (longlong *)0x0) {
    LOCK();
    plVar1 = plVar3 + 1;
    *(int *)plVar1 = (int)*plVar1 + -1;
    UNLOCK();
    if ((int)*plVar1 == 0) {
      (**(code **)*plVar3)(plVar3);
      LOCK();
      piVar2 = (int *)((longlong)plVar3 + 0xc);
      *piVar2 = *piVar2 + -1;
      UNLOCK();
      if (*piVar2 == 0) {
        (**(code **)(*plVar3 + 8))(plVar3);
      }
    }
  }
  *(undefined **)(param_1 + 0x18) = &UNK_1807e43e8;
  if (*(longlong *)(param_1 + 0x20) != param_1 + 0x38) {
    __3_YAXPEAX_Z();
  }
  *(undefined **)(param_1 + 0x18) = &UNK_1807c9078;
  return;
}

