
void FUN_1805d3100(undefined8 *param_1)

{
  longlong *plVar1;
  int *piVar2;
  longlong *plVar3;
  undefined1 auStackX_8 [8];
  undefined1 auStackX_10 [8];
  
  *param_1 = &UNK_1807d44d8;
  DeleteCriticalSection();
  if (7 < (ulonglong)param_1[0xfaa7]) {
    __3_YAXPEAX_Z(param_1[0xfaa4]);
  }
  param_1[0xfaa7] = 7;
  param_1[0xfaa6] = 0;
  *(undefined2 *)(param_1 + 0xfaa4) = 0;
  param_1[0xfa92] = &UNK_1807e9900;
  FUN_18059fb00(param_1 + 0xfa98,auStackX_8,*(undefined8 *)param_1[0xfa98],
                (undefined8 *)param_1[0xfa98]);
  __3_YAXPEAX_Z(param_1[0xfa98]);
  DeleteCriticalSection(param_1 + 0xfa93);
  plVar3 = (longlong *)param_1[0xfa91];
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
  if (0xf < (ulonglong)param_1[0xfa8e]) {
    __3_YAXPEAX_Z(param_1[0xfa8b]);
  }
  param_1[0xfa8e] = 0xf;
  param_1[0xfa8d] = 0;
  *(undefined1 *)(param_1 + 0xfa8b) = 0;
  if (0xf < (ulonglong)param_1[0xfa8a]) {
    __3_YAXPEAX_Z(param_1[0xfa87]);
  }
  param_1[0xfa8a] = 0xf;
  param_1[0xfa89] = 0;
  *(undefined1 *)(param_1 + 0xfa87) = 0;
  DeleteCriticalSection(param_1 + 0xfa7f);
  FUN_18059fb00(param_1 + 0xfa7d,auStackX_10,*(undefined8 *)param_1[0xfa7d],
                (undefined8 *)param_1[0xfa7d]);
  __3_YAXPEAX_Z(param_1[0xfa7d]);
  DeleteCriticalSection(param_1 + 0xfa78);
  if (param_1[0xd] != 0) {
    WaitForSingleObject(param_1[0xd],0xffffffff);
    CloseHandle(param_1[0xd]);
    param_1[0xd] = 0;
  }
  DeleteCriticalSection(param_1 + 8);
  if (param_1[5] != 0) {
    WaitForSingleObject(param_1[5],0xffffffff);
    CloseHandle(param_1[5]);
    param_1[5] = 0;
  }
  return;
}

