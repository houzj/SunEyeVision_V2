
void FUN_1800dcac0(undefined8 *param_1)

{
  int *piVar1;
  longlong *plVar2;
  BOOL BVar3;
  longlong *plVar4;
  undefined1 local_res8 [8];
  undefined1 local_res10 [8];
  undefined1 local_res18 [8];
  
  *param_1 = CProcedure::vftable;
  param_1[6] = CProcedure::vftable;
  if ((void *)param_1[0x28] != (void *)0x0) {
    operator_delete__((void *)param_1[0x28]);
    param_1[0x28] = 0;
    *(undefined4 *)((longlong)param_1 + 0x13c) = 0;
    *(undefined4 *)(param_1 + 0x29) = 0;
  }
  if ((HANDLE)param_1[0x10] != (HANDLE)0x0) {
    BVar3 = CloseHandle((HANDLE)param_1[0x10]);
    if (BVar3 == 0) {
      GetLastError();
    }
  }
  if ((HANDLE)param_1[0x11] != (HANDLE)0x0) {
    BVar3 = CloseHandle((HANDLE)param_1[0x11]);
    if (BVar3 == 0) {
      GetLastError();
    }
  }
  if ((HANDLE)param_1[0x12] != (HANDLE)0x0) {
    BVar3 = CloseHandle((HANDLE)param_1[0x12]);
    if (BVar3 == 0) {
      GetLastError();
    }
  }
  if ((HANDLE)param_1[0x13] != (HANDLE)0x0) {
    BVar3 = CloseHandle((HANDLE)param_1[0x13]);
    if (BVar3 == 0) {
      GetLastError();
    }
  }
  if ((HANDLE)param_1[0x14] != (HANDLE)0x0) {
    BVar3 = CloseHandle((HANDLE)param_1[0x14]);
    if (BVar3 == 0) {
      GetLastError();
    }
  }
  FUN_1800a8850(param_1 + 0x48,local_res8,*(undefined8 *)param_1[0x48],(undefined8 *)param_1[0x48]);
  operator_delete((void *)param_1[0x48]);
  plVar2 = (longlong *)param_1[0x46];
  if (plVar2 != (longlong *)0x0) {
    LOCK();
    plVar4 = plVar2 + 1;
    *(int *)plVar4 = (int)*plVar4 + -1;
    UNLOCK();
    if ((int)*plVar4 == 0) {
      (**(code **)*plVar2)(plVar2);
      LOCK();
      piVar1 = (int *)((longlong)plVar2 + 0xc);
      *piVar1 = *piVar1 + -1;
      UNLOCK();
      if (*piVar1 == 0) {
        (**(code **)(*plVar2 + 8))(plVar2);
      }
    }
  }
  plVar2 = (longlong *)param_1[0x43];
  if (plVar2 != (longlong *)0x0) {
    LOCK();
    plVar4 = plVar2 + 1;
    *(int *)plVar4 = (int)*plVar4 + -1;
    UNLOCK();
    if ((int)*plVar4 == 0) {
      (**(code **)*plVar2)(plVar2);
      LOCK();
      piVar1 = (int *)((longlong)plVar2 + 0xc);
      *piVar1 = *piVar1 + -1;
      UNLOCK();
      if (*piVar1 == 0) {
        (**(code **)(*plVar2 + 8))(plVar2);
      }
    }
  }
  FUN_18006f0c0(param_1 + 0x40,local_res10,*(undefined8 *)param_1[0x40],(undefined8 *)param_1[0x40])
  ;
  operator_delete((void *)param_1[0x40]);
  plVar2 = (longlong *)param_1[0x3e];
  plVar4 = (longlong *)*plVar2;
  *plVar2 = (longlong)plVar2;
  *(undefined8 *)(param_1[0x3e] + 8) = param_1[0x3e];
  param_1[0x3f] = 0;
  if (plVar4 != (longlong *)param_1[0x3e]) {
    do {
      plVar2 = (longlong *)*plVar4;
      operator_delete(plVar4);
      plVar4 = plVar2;
    } while (plVar2 != (longlong *)param_1[0x3e]);
  }
  operator_delete((void *)param_1[0x3e]);
  plVar2 = (longlong *)param_1[0x39];
  if (plVar2 != (longlong *)0x0) {
    (**(code **)(*plVar2 + 0x20))(plVar2,plVar2 != param_1 + 0x36);
    param_1[0x39] = 0;
  }
  plVar2 = (longlong *)param_1[0x39];
  if (plVar2 != (longlong *)0x0) {
    (**(code **)(*plVar2 + 0x20))(plVar2,plVar2 != param_1 + 0x36);
    param_1[0x39] = 0;
  }
  plVar2 = (longlong *)param_1[0x31];
  if (plVar2 != (longlong *)0x0) {
    LOCK();
    plVar4 = plVar2 + 1;
    *(int *)plVar4 = (int)*plVar4 + -1;
    UNLOCK();
    if ((int)*plVar4 == 0) {
      (**(code **)*plVar2)(plVar2);
      LOCK();
      piVar1 = (int *)((longlong)plVar2 + 0xc);
      *piVar1 = *piVar1 + -1;
      UNLOCK();
      if (*piVar1 == 0) {
        (**(code **)(*plVar2 + 8))(plVar2);
      }
    }
  }
  FUN_18006f040(param_1 + 0x2c);
  operator_delete((void *)param_1[0x2c]);
  FUN_18006f040(param_1 + 0x2a);
  operator_delete((void *)param_1[0x2a]);
  FUN_18001ee90(param_1 + 0x23);
  operator_delete((void *)param_1[0x23]);
  _Mtx_destroy(param_1 + 0x21);
  _Mtx_destroy(param_1 + 0x20);
  plVar2 = (longlong *)param_1[0x1f];
  if (plVar2 != (longlong *)0x0) {
    LOCK();
    plVar4 = plVar2 + 1;
    *(int *)plVar4 = (int)*plVar4 + -1;
    UNLOCK();
    if ((int)*plVar4 == 0) {
      (**(code **)*plVar2)(plVar2);
      LOCK();
      piVar1 = (int *)((longlong)plVar2 + 0xc);
      *piVar1 = *piVar1 + -1;
      UNLOCK();
      if (*piVar1 == 0) {
        (**(code **)(*plVar2 + 8))(plVar2);
      }
    }
  }
  plVar2 = (longlong *)param_1[0x1a];
  if (plVar2 != (longlong *)0x0) {
    LOCK();
    plVar4 = plVar2 + 1;
    *(int *)plVar4 = (int)*plVar4 + -1;
    UNLOCK();
    if ((int)*plVar4 == 0) {
      (**(code **)*plVar2)(plVar2);
      LOCK();
      piVar1 = (int *)((longlong)plVar2 + 0xc);
      *piVar1 = *piVar1 + -1;
      UNLOCK();
      if (*piVar1 == 0) {
        (**(code **)(*plVar2 + 8))(plVar2);
      }
    }
  }
  if (0xf < (ulonglong)param_1[0x18]) {
    operator_delete((void *)param_1[0x15]);
  }
  param_1[0x18] = 0xf;
  param_1[0x17] = 0;
  *(undefined1 *)(param_1 + 0x15) = 0;
  if (0xf < (ulonglong)param_1[0xe]) {
    operator_delete((void *)param_1[0xb]);
  }
  param_1[0xe] = 0xf;
  param_1[0xd] = 0;
  *(undefined1 *)(param_1 + 0xb) = 0;
  param_1[6] = CAbstractUserInput::vftable;
  FUN_1801e5300(param_1 + 9);
  FUN_1800201d0(param_1 + 7,local_res18,*(undefined8 *)param_1[7],(undefined8 *)param_1[7]);
  operator_delete((void *)param_1[7]);
  *param_1 = CAbstractIOObject::vftable;
  if (0xf < (ulonglong)param_1[5]) {
    operator_delete((void *)param_1[2]);
  }
  param_1[5] = 0xf;
  param_1[4] = 0;
  *(undefined1 *)(param_1 + 2) = 0;
  return;
}

