
int FUN_1801e47a0(longlong *param_1,int param_2)

{
  longlong *plVar1;
  longlong lVar2;
  HANDLE hHandle;
  longlong **pplVar3;
  HANDLE pvVar4;
  int iVar5;
  bool bVar6;
  longlong *local_38;
  longlong local_30;
  HANDLE local_28;
  undefined8 local_20;
  
  lVar2 = (longlong)DAT_1802b19d0;
  iVar5 = 0;
  local_20 = 0;
  local_28 = (HANDLE)0x0;
  local_30 = 0;
  local_38 = (longlong *)&DAT_1802b19d0;
  LOCK();
  UNLOCK();
  pplVar3 = &local_38;
  if (DAT_1802b19d0 != (longlong **)0x0) {
    plVar1 = (longlong *)((longlong)DAT_1802b19d0 + 8);
    DAT_1802b19d0 = &local_38;
    *plVar1 = (longlong)&local_38;
    LOCK();
    pvVar4 = *(HANDLE *)(lVar2 + 0x18);
    bVar6 = pvVar4 == (HANDLE)0x0;
    if (bVar6) {
      *(longlong *)(lVar2 + 0x18) = -1;
      pvVar4 = (HANDLE)0x0;
    }
    UNLOCK();
    if (!bVar6) {
      SetEvent(pvVar4);
    }
    LOCK();
    UNLOCK();
    pplVar3 = DAT_1802b19d0;
    if (local_28 == (HANDLE)0x0) {
      hHandle = CreateEventA((LPSECURITY_ATTRIBUTES)0x0,0,0,(LPCSTR)0x0);
      LOCK();
      bVar6 = local_28 == (HANDLE)0x0;
      pvVar4 = hHandle;
      if (!bVar6) {
        pvVar4 = local_28;
      }
      local_28 = pvVar4;
      UNLOCK();
      if (bVar6) {
        WaitForSingleObject(hHandle,0xffffffff);
      }
      CloseHandle(hHandle);
      pplVar3 = DAT_1802b19d0;
    }
  }
  DAT_1802b19d0 = pplVar3;
  lVar2 = *param_1;
  if (((lVar2 == 0) || ((int)param_1[1] != *(int *)(lVar2 + 0x18))) ||
     (*(longlong *)(lVar2 + 8) == 0)) {
    iVar5 = 3;
  }
  LOCK();
  UNLOCK();
  if (local_30 == 0) {
    LOCK();
    pplVar3 = (longlong **)*local_38;
    if (&local_38 == pplVar3) {
      *local_38 = 0;
      pplVar3 = &local_38;
    }
    UNLOCK();
    if (&local_38 == pplVar3) goto LAB_1801e48c1;
    FUN_1801e71b0(&local_20);
    LOCK();
    UNLOCK();
  }
  LOCK();
  pvVar4 = *(HANDLE *)(local_30 + 0x10);
  bVar6 = pvVar4 == (HANDLE)0x0;
  if (bVar6) {
    *(longlong *)(local_30 + 0x10) = -1;
    pvVar4 = (HANDLE)0x0;
  }
  UNLOCK();
  if (!bVar6) {
    SetEvent(pvVar4);
  }
LAB_1801e48c1:
  if ((iVar5 == 0) && (param_2 != 0)) {
    iVar5 = 0x16;
  }
  return iVar5;
}

