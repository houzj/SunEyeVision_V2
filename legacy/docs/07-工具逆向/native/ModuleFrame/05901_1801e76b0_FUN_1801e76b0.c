
void FUN_1801e76b0(void)

{
  longlong *plVar1;
  void *pvVar2;
  void *_Memory;
  longlong lVar3;
  HANDLE hHandle;
  longlong **pplVar4;
  HANDLE pvVar5;
  bool bVar6;
  longlong *local_28;
  longlong local_20;
  HANDLE local_18;
  undefined8 local_10;
  
  if (DAT_1802b1998 == 0) {
    return;
  }
  if (DAT_1802b19a0 != 0) {
    FUN_1801e4510();
    DAT_1802b19a0 = 0;
  }
  if (DAT_1802b19a8 != 0) {
    FUN_1801e4510();
    DAT_1802b19a8 = 0;
  }
  lVar3 = (longlong)DAT_1802b19d0;
  local_10 = 0;
  local_18 = (HANDLE)0x0;
  local_20 = 0;
  local_28 = (longlong *)&DAT_1802b19d0;
  LOCK();
  UNLOCK();
  _Memory = DAT_1802a61e8;
  pplVar4 = &local_28;
  if (DAT_1802b19d0 != (longlong **)0x0) {
    plVar1 = (longlong *)((longlong)DAT_1802b19d0 + 8);
    DAT_1802b19d0 = &local_28;
    *plVar1 = (longlong)&local_28;
    LOCK();
    pvVar5 = *(HANDLE *)(lVar3 + 0x18);
    bVar6 = pvVar5 == (HANDLE)0x0;
    if (bVar6) {
      *(longlong *)(lVar3 + 0x18) = -1;
      pvVar5 = (HANDLE)0x0;
    }
    UNLOCK();
    if (!bVar6) {
      SetEvent(pvVar5);
    }
    LOCK();
    UNLOCK();
    _Memory = DAT_1802a61e8;
    pplVar4 = DAT_1802b19d0;
    if (local_18 == (HANDLE)0x0) {
      hHandle = CreateEventA((LPSECURITY_ATTRIBUTES)0x0,0,0,(LPCSTR)0x0);
      LOCK();
      bVar6 = local_18 == (HANDLE)0x0;
      pvVar5 = hHandle;
      if (!bVar6) {
        pvVar5 = local_18;
      }
      local_18 = pvVar5;
      UNLOCK();
      if (bVar6) {
        WaitForSingleObject(hHandle,0xffffffff);
      }
      CloseHandle(hHandle);
      _Memory = DAT_1802a61e8;
      pplVar4 = DAT_1802b19d0;
    }
  }
  while (DAT_1802b19d0 = pplVar4, _Memory != (void *)0x1) {
    pvVar2 = *(void **)((longlong)_Memory + 0x20);
    free(_Memory);
    _Memory = pvVar2;
    pplVar4 = DAT_1802b19d0;
  }
  LOCK();
  UNLOCK();
  if (local_20 == 0) {
    LOCK();
    pplVar4 = (longlong **)*local_28;
    if (&local_28 == pplVar4) {
      *local_28 = 0;
      pplVar4 = &local_28;
    }
    UNLOCK();
    if (&local_28 == pplVar4) {
      DAT_1802b1998 = 0;
      return;
    }
    FUN_1801e71b0(&local_10);
    LOCK();
    UNLOCK();
  }
  LOCK();
  pvVar5 = *(HANDLE *)(local_20 + 0x10);
  bVar6 = pvVar5 == (HANDLE)0x0;
  if (bVar6) {
    *(longlong *)(local_20 + 0x10) = -1;
    pvVar5 = (HANDLE)0x0;
  }
  UNLOCK();
  if (!bVar6) {
    SetEvent(pvVar5);
  }
  DAT_1802b1998 = 0;
  return;
}

