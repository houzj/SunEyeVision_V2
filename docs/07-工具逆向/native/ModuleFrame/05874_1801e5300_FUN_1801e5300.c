
ulonglong FUN_1801e5300(longlong *param_1)

{
  void *_Memory;
  longlong **pplVar1;
  uint uVar2;
  uint uVar3;
  ulonglong uVar4;
  longlong *hEvent;
  HANDLE hHandle;
  longlong **pplVar5;
  HANDLE pvVar6;
  bool bVar7;
  longlong *local_38;
  longlong local_30;
  HANDLE local_28;
  undefined8 local_20;
  
  pplVar5 = DAT_1802b19f0;
  uVar4 = 0;
  uVar3 = 0;
  uVar2 = 0;
  if ((param_1 != (longlong *)0x0) && (_Memory = (void *)*param_1, _Memory != (void *)0x0)) {
    if (_Memory == (void *)0xffffffffffffffff) {
      local_20 = 0;
      local_28 = (HANDLE)0x0;
      local_30 = 0;
      local_38 = (longlong *)&DAT_1802b19f0;
      LOCK();
      UNLOCK();
      pplVar1 = &local_38;
      if (DAT_1802b19f0 != (longlong **)0x0) {
        pplVar1 = DAT_1802b19f0 + 1;
        DAT_1802b19f0 = &local_38;
        *pplVar1 = (longlong *)&local_38;
        LOCK();
        hEvent = pplVar5[3];
        bVar7 = hEvent == (longlong *)0x0;
        if (bVar7) {
          pplVar5[3] = (longlong *)0xffffffffffffffff;
          hEvent = (longlong *)0x0;
        }
        UNLOCK();
        if (!bVar7) {
          SetEvent(hEvent);
        }
        LOCK();
        UNLOCK();
        pplVar1 = DAT_1802b19f0;
        if (local_28 == (HANDLE)0x0) {
          hHandle = CreateEventA((LPSECURITY_ATTRIBUTES)0x0,0,0,(LPCSTR)0x0);
          LOCK();
          bVar7 = local_28 == (HANDLE)0x0;
          pvVar6 = hHandle;
          if (!bVar7) {
            pvVar6 = local_28;
          }
          local_28 = pvVar6;
          UNLOCK();
          if (bVar7) {
            WaitForSingleObject(hHandle,0xffffffff);
          }
          CloseHandle(hHandle);
          pplVar1 = DAT_1802b19f0;
        }
      }
      DAT_1802b19f0 = pplVar1;
      if (*param_1 == -1) {
        *param_1 = 0;
      }
      else {
        uVar4 = 0x10;
      }
      LOCK();
      UNLOCK();
      if (local_30 == 0) {
        LOCK();
        pplVar5 = (longlong **)*local_38;
        if (&local_38 == pplVar5) {
          *local_38 = 0;
          pplVar5 = &local_38;
        }
        UNLOCK();
        if (&local_38 == pplVar5) goto LAB_1801e54eb;
        FUN_1801e71b0(&local_20);
        LOCK();
        UNLOCK();
      }
      LOCK();
      pvVar6 = *(HANDLE *)(local_30 + 0x10);
      bVar7 = pvVar6 == (HANDLE)0x0;
      if (bVar7) {
        *(longlong *)(local_30 + 0x10) = -1;
        pvVar6 = (HANDLE)0x0;
      }
      UNLOCK();
      if (!bVar7) {
        SetEvent(pvVar6);
      }
      goto LAB_1801e54eb;
    }
    if (*(int *)((longlong)_Memory + 0x24) == 0xfacade2) {
      uVar4 = FUN_1801e4bd0(_Memory);
      if ((int)uVar4 != 0) {
        return uVar4;
      }
      uVar2 = FUN_1801e4bd0((longlong)_Memory + 8);
      if (uVar2 == 0) {
        if ((*(int *)((longlong)_Memory + 0x1c) < 1) &&
           (*(int *)((longlong)_Memory + 0x18) <= *(int *)((longlong)_Memory + 0x20))) {
          *(undefined4 *)((longlong)_Memory + 0x24) = 0;
          uVar2 = FUN_1801e51b0((longlong)_Memory + 8);
          if (uVar2 != 0) goto LAB_1801e5369;
          uVar4 = FUN_1801e51b0(_Memory);
          if ((int)uVar4 != 0) {
            return uVar4;
          }
          *param_1 = 0;
          uVar2 = FUN_1801e39c0((longlong)_Memory + 0x10);
          uVar4 = (ulonglong)uVar2;
          uVar3 = FUN_1801e48f0((longlong)_Memory + 8);
          uVar2 = FUN_1801e48f0(_Memory);
          free(_Memory);
        }
        else {
          uVar2 = FUN_1801e51b0((longlong)_Memory + 8);
          uVar4 = (ulonglong)uVar2;
          uVar3 = FUN_1801e51b0(_Memory);
          uVar2 = 0x10;
        }
LAB_1801e54eb:
        if ((int)uVar4 != 0) {
          return uVar4;
        }
        if (uVar3 != 0) {
          uVar2 = uVar3;
        }
        return (ulonglong)uVar2;
      }
LAB_1801e5369:
      FUN_1801e51b0(_Memory);
      return (ulonglong)uVar2;
    }
  }
  return 0x16;
}

