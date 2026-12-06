
void FUN_180602600(undefined8 *param_1)

{
  longlong *plVar1;
  int *piVar2;
  longlong *plVar3;
  undefined1 auStackX_8 [8];
  undefined1 auStackX_10 [8];
  
  *param_1 = &UNK_1807e3880;
  if (0xf < (ulonglong)param_1[0xff92]) {
    __3_YAXPEAX_Z(param_1[0xff8f]);
  }
  param_1[0xff92] = 0xf;
  param_1[0xff91] = 0;
  *(undefined1 *)(param_1 + 0xff8f) = 0;
  FUN_180639430(param_1 + 0xff85,auStackX_8,*(undefined8 *)param_1[0xff85],
                (undefined8 *)param_1[0xff85]);
  __3_YAXPEAX_Z(param_1[0xff85]);
  plVar3 = (longlong *)param_1[0xff82];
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
  FUN_1805fe1a0(param_1 + 0x45);
  if (0xf < (ulonglong)param_1[0x43]) {
    __3_YAXPEAX_Z(param_1[0x40]);
  }
  param_1[0x43] = 0xf;
  param_1[0x42] = 0;
  *(undefined1 *)(param_1 + 0x40) = 0;
  FUN_180639430(param_1 + 0x3b,auStackX_10,*(undefined8 *)param_1[0x3b],(undefined8 *)param_1[0x3b])
  ;
  __3_YAXPEAX_Z(param_1[0x3b]);
  DeleteCriticalSection(param_1 + 0x36);
  if (param_1[0x34] != 0) {
    WaitForSingleObject(param_1[0x34],0xffffffff);
    CloseHandle(param_1[0x34]);
    param_1[0x34] = 0;
  }
  DeleteCriticalSection(param_1 + 0xf);
  DeleteCriticalSection(param_1 + 7);
  if (param_1[5] != 0) {
    WaitForSingleObject(param_1[5],0xffffffff);
    CloseHandle(param_1[5]);
    param_1[5] = 0;
  }
  return;
}

