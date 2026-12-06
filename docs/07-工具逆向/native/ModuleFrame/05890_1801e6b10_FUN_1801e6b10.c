
undefined8 FUN_1801e6b10(HANDLE param_1,DWORD param_2)

{
  longlong lVar1;
  longlong lVar2;
  longlong *plVar3;
  HANDLE hHandle;
  longlong **pplVar4;
  HANDLE pvVar5;
  DWORD DVar6;
  bool bVar7;
  HANDLE local_48;
  HANDLE local_40;
  undefined1 local_38 [16];
  longlong *local_28;
  longlong local_20;
  HANDLE local_18;
  undefined8 local_10;
  
  DVar6 = 1;
  local_48 = param_1;
  plVar3 = (longlong *)FUN_1801e5980(local_38);
  lVar2 = *plVar3;
  if (lVar2 == 0) {
    local_40 = (HANDLE)0x0;
  }
  else if ((*(int *)(lVar2 + 0x18c) == 0) &&
          (local_40 = *(HANDLE *)(lVar2 + 0x40), local_40 != (HANDLE)0x0)) {
    DVar6 = 2;
  }
  DVar6 = WaitForMultipleObjects(DVar6,&local_48,0,param_2);
  if (DVar6 == 0) {
    return 0;
  }
  if (DVar6 != 1) {
    if (DVar6 == 0x102) {
      return 0x8a;
    }
    return 0x16;
  }
  ResetEvent(local_40);
  if (lVar2 == 0) {
    return 0x16;
  }
  local_28 = (longlong *)(lVar2 + 0x38);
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
    pvVar5 = *(HANDLE *)(lVar1 + 0x18);
    bVar7 = pvVar5 == (HANDLE)0x0;
    if (bVar7) {
      *(longlong *)(lVar1 + 0x18) = -1;
      pvVar5 = (HANDLE)0x0;
    }
    UNLOCK();
    if (!bVar7) {
      SetEvent(pvVar5);
    }
    LOCK();
    UNLOCK();
    if (local_18 == (HANDLE)0x0) {
      hHandle = CreateEventA((LPSECURITY_ATTRIBUTES)0x0,0,0,(LPCSTR)0x0);
      LOCK();
      bVar7 = local_18 == (HANDLE)0x0;
      pvVar5 = hHandle;
      if (!bVar7) {
        pvVar5 = local_18;
      }
      local_18 = pvVar5;
      UNLOCK();
      if (bVar7) {
        WaitForSingleObject(hHandle,0xffffffff);
      }
      CloseHandle(hHandle);
    }
  }
  if (3 < *(int *)(lVar2 + 0x28)) {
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
        return 0x16;
      }
      FUN_1801e71b0(&local_10);
      LOCK();
      UNLOCK();
    }
    LOCK();
    pvVar5 = *(HANDLE *)(local_20 + 0x10);
    bVar7 = pvVar5 == (HANDLE)0x0;
    if (bVar7) {
      *(longlong *)(local_20 + 0x10) = -1;
      pvVar5 = (HANDLE)0x0;
    }
    UNLOCK();
    if (bVar7) {
      return 0x16;
    }
    SetEvent(pvVar5);
    return 0x16;
  }
  *(undefined4 *)(lVar2 + 0x28) = 4;
  *(undefined4 *)(lVar2 + 0x18c) = 1;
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
    if (&local_28 == pplVar4) goto LAB_1801e6cfd;
    FUN_1801e71b0(&local_10);
    LOCK();
    UNLOCK();
  }
  LOCK();
  pvVar5 = *(HANDLE *)(local_20 + 0x10);
  bVar7 = pvVar5 == (HANDLE)0x0;
  if (bVar7) {
    *(longlong *)(local_20 + 0x10) = -1;
    pvVar5 = (HANDLE)0x0;
  }
  UNLOCK();
  if (!bVar7) {
    SetEvent(pvVar5);
  }
LAB_1801e6cfd:
                    /* WARNING: Subroutine does not return */
  FUN_1801e82d0(2);
}

