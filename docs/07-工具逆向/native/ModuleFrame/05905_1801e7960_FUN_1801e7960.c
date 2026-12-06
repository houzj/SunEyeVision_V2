
undefined4 FUN_1801e7960(longlong *param_1)

{
  longlong *plVar1;
  longlong lVar2;
  undefined4 uVar3;
  HANDLE hHandle;
  longlong **pplVar4;
  HANDLE pvVar5;
  bool bVar6;
  longlong *local_28;
  longlong local_20;
  HANDLE local_18;
  undefined8 local_10;
  
  lVar2 = (longlong)DAT_1802b19f0;
  uVar3 = 0;
  local_28 = (longlong *)&DAT_1802b19f0;
  local_10 = 0;
  local_18 = (HANDLE)0x0;
  local_20 = 0;
  LOCK();
  UNLOCK();
  pplVar4 = &local_28;
  if (DAT_1802b19f0 != (longlong **)0x0) {
    plVar1 = (longlong *)((longlong)DAT_1802b19f0 + 8);
    DAT_1802b19f0 = &local_28;
    *plVar1 = (longlong)&local_28;
    LOCK();
    pvVar5 = *(HANDLE *)(lVar2 + 0x18);
    bVar6 = pvVar5 == (HANDLE)0x0;
    if (bVar6) {
      *(longlong *)(lVar2 + 0x18) = -1;
      pvVar5 = (HANDLE)0x0;
    }
    UNLOCK();
    if (!bVar6) {
      SetEvent(pvVar5);
    }
    LOCK();
    UNLOCK();
    pplVar4 = DAT_1802b19f0;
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
      pplVar4 = DAT_1802b19f0;
    }
  }
  DAT_1802b19f0 = pplVar4;
  if (*param_1 == -1) {
    uVar3 = FUN_1801e5520(param_1,0);
  }
  else if (*param_1 == 0) {
    uVar3 = 0x16;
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
      return uVar3;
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
  return uVar3;
}

