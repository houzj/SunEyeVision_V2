
ulonglong FUN_1801e48f0(ulonglong *param_1)

{
  void *_Memory;
  longlong **pplVar1;
  int iVar2;
  BOOL BVar3;
  ulonglong uVar4;
  longlong *hEvent;
  HANDLE hHandle;
  longlong **pplVar5;
  HANDLE pvVar6;
  ulonglong uVar7;
  bool bVar8;
  void *local_res8;
  longlong *local_38;
  longlong local_30;
  HANDLE local_28;
  undefined8 local_20;
  
  pplVar5 = DAT_1802b19d8;
  local_res8 = (void *)*param_1;
  uVar7 = 0;
  if (local_res8 < (void *)0xfffffffffffffffd) {
    uVar4 = FUN_1801e4fa0(&local_res8);
    _Memory = local_res8;
    iVar2 = (int)uVar4;
    if ((iVar2 == 0) || (iVar2 == 0x7f)) {
      if ((*(int *)((longlong)local_res8 + 8) == 1) && (*(int *)((longlong)local_res8 + 4) != 1)) {
        *(int *)((longlong)local_res8 + 4) = *(int *)((longlong)local_res8 + 4) + -1;
        return 0x10;
      }
      *param_1 = 0;
      if (iVar2 == 0) {
        uVar4 = FUN_1801e51b0(&local_res8);
        uVar7 = uVar4 & 0xffffffff;
        if ((int)uVar4 != 0) {
          *param_1 = (ulonglong)_Memory;
          return uVar4;
        }
      }
      if (*(void **)((longlong)_Memory + 0x28) != (void *)0x0) {
        free(*(void **)((longlong)_Memory + 0x28));
      }
      BVar3 = CloseHandle(*(HANDLE *)((longlong)_Memory + 0x20));
      if (BVar3 == 0) {
        *param_1 = (ulonglong)_Memory;
        return 0x16;
      }
      free(_Memory);
      return uVar7;
    }
  }
  else {
    local_20 = 0;
    local_28 = (HANDLE)0x0;
    local_30 = 0;
    local_38 = (longlong *)&DAT_1802b19d8;
    LOCK();
    UNLOCK();
    pplVar1 = &local_38;
    if (DAT_1802b19d8 != (longlong **)0x0) {
      pplVar1 = DAT_1802b19d8 + 1;
      DAT_1802b19d8 = &local_38;
      *pplVar1 = (longlong *)&local_38;
      LOCK();
      hEvent = pplVar5[3];
      bVar8 = hEvent == (longlong *)0x0;
      if (bVar8) {
        pplVar5[3] = (longlong *)0xffffffffffffffff;
        hEvent = (longlong *)0x0;
      }
      UNLOCK();
      if (!bVar8) {
        SetEvent(hEvent);
      }
      LOCK();
      UNLOCK();
      pplVar1 = DAT_1802b19d8;
      if (local_28 == (HANDLE)0x0) {
        hHandle = CreateEventA((LPSECURITY_ATTRIBUTES)0x0,0,0,(LPCSTR)0x0);
        LOCK();
        bVar8 = local_28 == (HANDLE)0x0;
        pvVar6 = hHandle;
        if (!bVar8) {
          pvVar6 = local_28;
        }
        local_28 = pvVar6;
        UNLOCK();
        if (bVar8) {
          WaitForSingleObject(hHandle,0xffffffff);
        }
        CloseHandle(hHandle);
        pplVar1 = DAT_1802b19d8;
      }
    }
    DAT_1802b19d8 = pplVar1;
    if (*param_1 < 0xfffffffffffffffd) {
      uVar4 = 0x10;
    }
    else {
      *param_1 = 0;
      uVar4 = uVar7;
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
      if (&local_38 == pplVar5) {
        return uVar4;
      }
      FUN_1801e71b0(&local_20);
      LOCK();
      UNLOCK();
    }
    LOCK();
    pvVar6 = *(HANDLE *)(local_30 + 0x10);
    bVar8 = pvVar6 == (HANDLE)0x0;
    if (bVar8) {
      *(longlong *)(local_30 + 0x10) = -1;
      pvVar6 = (HANDLE)0x0;
    }
    UNLOCK();
    if (!bVar8) {
      SetEvent(pvVar6);
    }
  }
  return uVar4;
}

