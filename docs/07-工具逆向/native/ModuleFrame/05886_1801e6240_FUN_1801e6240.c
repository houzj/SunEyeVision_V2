
undefined8 FUN_1801e6240(void)

{
  longlong lVar1;
  longlong lVar2;
  longlong lVar3;
  DWORD *pDVar4;
  DWORD dwErrCode;
  LPVOID pvVar5;
  HANDLE hHandle;
  longlong **pplVar6;
  HANDLE pvVar7;
  bool bVar8;
  undefined4 local_48;
  undefined4 uStack_44;
  undefined4 uStack_40;
  undefined4 uStack_3c;
  undefined4 local_38;
  undefined4 uStack_34;
  undefined4 uStack_30;
  undefined4 uStack_2c;
  longlong *local_28;
  longlong local_20;
  HANDLE local_18;
  undefined8 local_10;
  
  pDVar4 = DAT_1802b19a0;
  if (DAT_1802b1998 == 0) {
    return 1;
  }
  if (DAT_1802b19a0 == (DWORD *)0x0) {
    return 1;
  }
  dwErrCode = GetLastError();
  pvVar5 = TlsGetValue(*pDVar4);
  SetLastError(dwErrCode);
  if (pvVar5 == (LPVOID)0x0) {
    return 1;
  }
  local_48 = *(undefined4 *)((longlong)pvVar5 + 0x10);
  uStack_44 = *(undefined4 *)((longlong)pvVar5 + 0x14);
  uStack_40 = *(undefined4 *)((longlong)pvVar5 + 0x18);
  uStack_3c = *(undefined4 *)((longlong)pvVar5 + 0x1c);
  FUN_1801e64f0(&local_48);
  local_28 = (longlong *)((longlong)pvVar5 + 0x38);
  local_10 = 0;
  local_18 = (HANDLE)0x0;
  local_20 = 0;
  LOCK();
  lVar1 = *local_28;
  *local_28 = (longlong)&local_28;
  UNLOCK();
  if (lVar1 != 0) {
    *(longlong ***)(lVar1 + 8) = &local_28;
    LOCK();
    pvVar7 = *(HANDLE *)(lVar1 + 0x18);
    bVar8 = pvVar7 == (HANDLE)0x0;
    if (bVar8) {
      *(longlong *)(lVar1 + 0x18) = -1;
      pvVar7 = (HANDLE)0x0;
    }
    UNLOCK();
    if (!bVar8) {
      SetEvent(pvVar7);
    }
    LOCK();
    UNLOCK();
    if (local_18 == (HANDLE)0x0) {
      hHandle = CreateEventA((LPSECURITY_ATTRIBUTES)0x0,0,0,(LPCSTR)0x0);
      LOCK();
      bVar8 = local_18 == (HANDLE)0x0;
      pvVar7 = hHandle;
      if (!bVar8) {
        pvVar7 = local_18;
      }
      local_18 = pvVar7;
      UNLOCK();
      if (bVar8) {
        WaitForSingleObject(hHandle,0xffffffff);
      }
      CloseHandle(hHandle);
    }
  }
  *(undefined4 *)((longlong)pvVar5 + 0x28) = 6;
  LOCK();
  UNLOCK();
  if (local_20 == 0) {
    LOCK();
    pplVar6 = (longlong **)*local_28;
    if (&local_28 == pplVar6) {
      *local_28 = 0;
      pplVar6 = &local_28;
    }
    UNLOCK();
    if (&local_28 == pplVar6) goto LAB_1801e6386;
    FUN_1801e71b0(&local_10);
    LOCK();
    UNLOCK();
  }
  LOCK();
  pvVar7 = *(HANDLE *)(local_20 + 0x10);
  bVar8 = pvVar7 == (HANDLE)0x0;
  if (bVar8) {
    *(longlong *)(local_20 + 0x10) = -1;
    pvVar7 = (HANDLE)0x0;
  }
  UNLOCK();
  if (!bVar8) {
    SetEvent(pvVar7);
  }
LAB_1801e6386:
  lVar1 = *(longlong *)((longlong)pvVar5 + 0x178);
  while (lVar1 != 0) {
    lVar1 = **(longlong **)((longlong)pvVar5 + 0x178);
    lVar2 = *(longlong *)(lVar1 + 0x28);
    lVar3 = *(longlong *)(lVar1 + 0x10);
    *(LPVOID *)(lVar1 + 0x10) = pvVar5;
    if (*(longlong *)(lVar2 + 0x18) != 0) {
      *(undefined8 *)(*(longlong *)(lVar2 + 0x18) + 0x10) = *(undefined8 *)(lVar2 + 0x10);
    }
    if (*(longlong *)(lVar2 + 0x10) != 0) {
      *(undefined8 *)(*(longlong *)(lVar2 + 0x10) + 0x18) = *(undefined8 *)(lVar2 + 0x18);
    }
    if (*(longlong *)(lVar3 + 0x178) == lVar2) {
      *(undefined8 *)(lVar3 + 0x178) = *(undefined8 *)(lVar2 + 0x18);
    }
    LOCK();
    *(undefined4 *)(*(longlong *)(lVar1 + 0x28) + 8) = 0xffffffff;
    UNLOCK();
    SetEvent(*(HANDLE *)(lVar1 + 0x20));
    lVar1 = *(longlong *)((longlong)pvVar5 + 0x178);
  }
  if (*(int *)((longlong)pvVar5 + 0x184) == 1) {
    local_38 = *(undefined4 *)((longlong)pvVar5 + 0x10);
    uStack_34 = *(undefined4 *)((longlong)pvVar5 + 0x14);
    uStack_30 = *(undefined4 *)((longlong)pvVar5 + 0x18);
    uStack_2c = *(undefined4 *)((longlong)pvVar5 + 0x1c);
    FUN_1801e7d80(&local_38);
    TlsSetValue(*DAT_1802b19a0,(LPVOID)0x0);
  }
  return 1;
}

