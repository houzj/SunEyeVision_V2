
int FUN_1801e5ac0(longlong *param_1,undefined8 param_2,ulonglong *param_3)

{
  longlong *plVar1;
  longlong lVar2;
  int iVar3;
  HANDLE hHandle;
  DWORD_PTR DVar4;
  longlong **pplVar5;
  HANDLE pvVar6;
  int iVar7;
  bool bVar8;
  int local_res8 [2];
  ulonglong local_res20;
  longlong *local_48;
  longlong local_40;
  HANDLE local_38;
  undefined8 local_30;
  
  lVar2 = (longlong)DAT_1802b19d0;
  iVar7 = 0;
  local_48 = (longlong *)&DAT_1802b19d0;
  local_30 = 0;
  local_38 = (HANDLE)0x0;
  local_40 = 0;
  LOCK();
  UNLOCK();
  pplVar5 = &local_48;
  if (DAT_1802b19d0 != (longlong **)0x0) {
    plVar1 = (longlong *)((longlong)DAT_1802b19d0 + 8);
    DAT_1802b19d0 = &local_48;
    *plVar1 = (longlong)&local_48;
    LOCK();
    pvVar6 = *(HANDLE *)(lVar2 + 0x18);
    bVar8 = pvVar6 == (HANDLE)0x0;
    if (bVar8) {
      *(longlong *)(lVar2 + 0x18) = -1;
      pvVar6 = (HANDLE)0x0;
    }
    UNLOCK();
    if (!bVar8) {
      SetEvent(pvVar6);
    }
    LOCK();
    UNLOCK();
    pplVar5 = DAT_1802b19d0;
    if (local_38 == (HANDLE)0x0) {
      hHandle = CreateEventA((LPSECURITY_ATTRIBUTES)0x0,0,0,(LPCSTR)0x0);
      LOCK();
      bVar8 = local_38 == (HANDLE)0x0;
      pvVar6 = hHandle;
      if (!bVar8) {
        pvVar6 = local_38;
      }
      local_38 = pvVar6;
      UNLOCK();
      if (bVar8) {
        WaitForSingleObject(hHandle,0xffffffff);
      }
      CloseHandle(hHandle);
      pplVar5 = DAT_1802b19d0;
    }
  }
  DAT_1802b19d0 = pplVar5;
  lVar2 = *param_1;
  if (((lVar2 == 0) || ((int)param_1[1] != *(int *)(lVar2 + 0x18))) ||
     (*(longlong *)(lVar2 + 8) == 0)) {
    iVar7 = 3;
  }
  else if (param_3 == (ulonglong *)0x0) {
    iVar7 = 0xe;
  }
  else {
    iVar3 = FUN_1801e84e0(0,8,&local_res20);
    if (iVar3 == 0) {
      if ((*param_3 & local_res20) == 0) {
        iVar7 = 0x16;
      }
      else {
        DVar4 = SetThreadAffinityMask(*(HANDLE *)(lVar2 + 8),*param_3 & local_res20);
        if (DVar4 == 0) {
          iVar7 = 0xb;
        }
      }
    }
    else {
      local_res8[0] = 0;
      _get_errno(local_res8);
      iVar7 = local_res8[0];
    }
  }
  LOCK();
  UNLOCK();
  if (local_40 == 0) {
    LOCK();
    pplVar5 = (longlong **)*local_48;
    if (&local_48 == pplVar5) {
      *local_48 = 0;
      pplVar5 = &local_48;
    }
    UNLOCK();
    if (&local_48 == pplVar5) {
      return iVar7;
    }
    FUN_1801e71b0(&local_30);
    LOCK();
    UNLOCK();
  }
  LOCK();
  pvVar6 = *(HANDLE *)(local_40 + 0x10);
  bVar8 = pvVar6 == (HANDLE)0x0;
  if (bVar8) {
    *(longlong *)(local_40 + 0x10) = -1;
    pvVar6 = (HANDLE)0x0;
  }
  UNLOCK();
  if (!bVar8) {
    SetEvent(pvVar6);
  }
  return iVar7;
}

