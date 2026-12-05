
undefined8 * FUN_1801e72a0(longlong *param_1)

{
  longlong *plVar1;
  longlong lVar2;
  HANDLE hHandle;
  undefined8 *_Memory;
  HANDLE pvVar3;
  ulonglong uVar4;
  longlong **pplVar5;
  undefined8 *puVar6;
  bool bVar7;
  longlong *local_28;
  longlong local_20;
  HANDLE local_18;
  undefined8 local_10;
  
  lVar2 = (longlong)DAT_1802b19d8;
  local_28 = (longlong *)&DAT_1802b19d8;
  local_10 = 0;
  local_18 = (HANDLE)0x0;
  local_20 = 0;
  LOCK();
  UNLOCK();
  pplVar5 = &local_28;
  if (DAT_1802b19d8 != (longlong **)0x0) {
    plVar1 = (longlong *)((longlong)DAT_1802b19d8 + 8);
    DAT_1802b19d8 = &local_28;
    *plVar1 = (longlong)&local_28;
    LOCK();
    pvVar3 = *(HANDLE *)(lVar2 + 0x18);
    bVar7 = pvVar3 == (HANDLE)0x0;
    if (bVar7) {
      *(longlong *)(lVar2 + 0x18) = -1;
      pvVar3 = (HANDLE)0x0;
    }
    UNLOCK();
    if (!bVar7) {
      SetEvent(pvVar3);
    }
    LOCK();
    UNLOCK();
    pplVar5 = DAT_1802b19d8;
    if (local_18 == (HANDLE)0x0) {
      hHandle = CreateEventA((LPSECURITY_ATTRIBUTES)0x0,0,0,(LPCSTR)0x0);
      LOCK();
      bVar7 = local_18 == (HANDLE)0x0;
      pvVar3 = hHandle;
      if (!bVar7) {
        pvVar3 = local_18;
      }
      local_18 = pvVar3;
      UNLOCK();
      if (bVar7) {
        WaitForSingleObject(hHandle,0xffffffff);
      }
      CloseHandle(hHandle);
      pplVar5 = DAT_1802b19d8;
    }
  }
  DAT_1802b19d8 = pplVar5;
  lVar2 = *param_1;
  if (lVar2 == -1) {
    _Memory = calloc(1,0x30);
    if (_Memory == (undefined8 *)0x0) {
      puVar6 = (undefined8 *)0xc;
      *param_1 = 0;
    }
    else {
      *_Memory = 0;
      _Memory[5] = 0;
      *(undefined4 *)(_Memory + 1) = 0;
      _Memory[2] = 0;
      pvVar3 = CreateEventA((LPSECURITY_ATTRIBUTES)0x0,0,0,(LPCSTR)0x0);
      _Memory[4] = pvVar3;
      puVar6 = (undefined8 *)0x0;
      if (pvVar3 == (HANDLE)0x0) {
        puVar6 = (undefined8 *)0x1c;
        free(_Memory);
        _Memory = (undefined8 *)0x0;
      }
      *param_1 = (longlong)_Memory;
    }
  }
  else if (lVar2 == -2) {
    uVar4 = FUN_1801e4ac0(param_1,&PTR_DAT_1802a6218);
    puVar6 = (undefined8 *)(uVar4 & 0xffffffff);
  }
  else if (lVar2 == -3) {
    uVar4 = FUN_1801e4ac0(param_1,&PTR_DAT_1802a6220);
    puVar6 = (undefined8 *)(uVar4 & 0xffffffff);
  }
  else {
    puVar6 = (undefined8 *)0x0;
    if (lVar2 == 0) {
      puVar6 = (undefined8 *)0x16;
    }
  }
  LOCK();
  UNLOCK();
  if (local_20 == 0) {
    LOCK();
    pplVar5 = (longlong **)*local_28;
    if (&local_28 == pplVar5) {
      *local_28 = 0;
      pplVar5 = &local_28;
    }
    UNLOCK();
    if (&local_28 == pplVar5) {
      return puVar6;
    }
    FUN_1801e71b0(&local_10);
    LOCK();
    UNLOCK();
  }
  LOCK();
  pvVar3 = *(HANDLE *)(local_20 + 0x10);
  bVar7 = pvVar3 == (HANDLE)0x0;
  if (bVar7) {
    *(longlong *)(local_20 + 0x10) = -1;
    pvVar3 = (HANDLE)0x0;
  }
  UNLOCK();
  if (!bVar7) {
    SetEvent(pvVar3);
  }
  return puVar6;
}

