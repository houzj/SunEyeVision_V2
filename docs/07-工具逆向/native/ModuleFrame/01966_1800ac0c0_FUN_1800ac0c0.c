
void FUN_1800ac0c0(undefined8 *param_1)

{
  longlong *plVar1;
  int *piVar2;
  longlong *plVar3;
  
  *param_1 = CLoopNode::vftable;
  FUN_18001ee90();
  operator_delete((void *)param_1[0x34]);
  FUN_18001ee90(param_1 + 0x32);
  operator_delete((void *)param_1[0x32]);
  FUN_18001ee90(param_1 + 0x30);
  operator_delete((void *)param_1[0x30]);
  FUN_18001ee90(param_1 + 0x2e);
  operator_delete((void *)param_1[0x2e]);
  if (0xf < (ulonglong)param_1[0x2b]) {
    operator_delete((void *)param_1[0x28]);
  }
  param_1[0x2b] = 0xf;
  param_1[0x2a] = 0;
  *(undefined1 *)(param_1 + 0x28) = 0;
  plVar3 = (longlong *)param_1[0x27];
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
  FUN_18001de70(param_1);
  return;
}

