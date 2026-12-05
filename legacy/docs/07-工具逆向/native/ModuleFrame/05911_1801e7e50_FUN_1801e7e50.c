
undefined8 * FUN_1801e7e50(undefined8 *param_1)

{
  longlong *plVar1;
  undefined8 *puVar2;
  undefined4 uVar3;
  undefined4 uVar4;
  undefined4 uVar5;
  longlong lVar6;
  HANDLE hHandle;
  longlong **pplVar7;
  HANDLE pvVar8;
  bool bVar9;
  longlong *local_28;
  longlong local_20;
  HANDLE local_18;
  undefined8 local_10;
  
  *param_1 = 0;
  *(undefined4 *)(param_1 + 1) = 0;
  lVar6 = (longlong)DAT_1802b19d0;
  local_28 = (longlong *)&DAT_1802b19d0;
  local_10 = 0;
  local_18 = (HANDLE)0x0;
  local_20 = 0;
  LOCK();
  UNLOCK();
  pplVar7 = &local_28;
  if (DAT_1802b19d0 != (longlong **)0x0) {
    plVar1 = (longlong *)((longlong)DAT_1802b19d0 + 8);
    DAT_1802b19d0 = &local_28;
    *plVar1 = (longlong)&local_28;
    LOCK();
    pvVar8 = *(HANDLE *)(lVar6 + 0x18);
    bVar9 = pvVar8 == (HANDLE)0x0;
    if (bVar9) {
      *(longlong *)(lVar6 + 0x18) = -1;
      pvVar8 = (HANDLE)0x0;
    }
    UNLOCK();
    if (!bVar9) {
      SetEvent(pvVar8);
    }
    LOCK();
    UNLOCK();
    pplVar7 = DAT_1802b19d0;
    if (local_18 == (HANDLE)0x0) {
      hHandle = CreateEventA((LPSECURITY_ATTRIBUTES)0x0,0,0,(LPCSTR)0x0);
      LOCK();
      bVar9 = local_18 == (HANDLE)0x0;
      pvVar8 = hHandle;
      if (!bVar9) {
        pvVar8 = local_18;
      }
      local_18 = pvVar8;
      UNLOCK();
      if (bVar9) {
        WaitForSingleObject(hHandle,0xffffffff);
      }
      CloseHandle(hHandle);
      pplVar7 = DAT_1802b19d0;
    }
  }
  DAT_1802b19d0 = pplVar7;
  lVar6 = DAT_1802a61e8;
  if (DAT_1802a61e8 != 1) {
    if (*(longlong *)(DAT_1802a61e8 + 0x20) == 1) {
      DAT_1802a61f0 = 1;
    }
    puVar2 = (undefined8 *)(DAT_1802a61e8 + 0x20);
    DAT_1802a61e8 = *(longlong *)(DAT_1802a61e8 + 0x20);
    *puVar2 = 0;
    uVar3 = *(undefined4 *)(lVar6 + 0x14);
    uVar4 = *(undefined4 *)(lVar6 + 0x18);
    uVar5 = *(undefined4 *)(lVar6 + 0x1c);
    *(undefined4 *)param_1 = *(undefined4 *)(lVar6 + 0x10);
    *(undefined4 *)((longlong)param_1 + 4) = uVar3;
    *(undefined4 *)(param_1 + 1) = uVar4;
    *(undefined4 *)((longlong)param_1 + 0xc) = uVar5;
  }
  LOCK();
  UNLOCK();
  if (local_20 == 0) {
    LOCK();
    pplVar7 = (longlong **)*local_28;
    if (&local_28 == pplVar7) {
      *local_28 = 0;
      pplVar7 = &local_28;
    }
    UNLOCK();
    if (&local_28 == pplVar7) {
      return param_1;
    }
    FUN_1801e71b0(&local_10);
    LOCK();
    UNLOCK();
  }
  LOCK();
  pvVar8 = *(HANDLE *)(local_20 + 0x10);
  bVar9 = pvVar8 == (HANDLE)0x0;
  if (bVar9) {
    *(longlong *)(local_20 + 0x10) = -1;
    pvVar8 = (HANDLE)0x0;
  }
  UNLOCK();
  if (!bVar9) {
    SetEvent(pvVar8);
  }
  return param_1;
}

