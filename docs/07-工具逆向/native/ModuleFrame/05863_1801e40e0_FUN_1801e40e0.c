
int FUN_1801e40e0(longlong *param_1)

{
  longlong *plVar1;
  longlong lVar2;
  bool bVar3;
  longlong lVar4;
  HANDLE hHandle;
  longlong **pplVar5;
  HANDLE pvVar6;
  int iVar7;
  bool bVar8;
  undefined4 local_68;
  undefined4 uStack_64;
  undefined4 uStack_60;
  undefined4 uStack_5c;
  longlong *local_58;
  longlong local_50;
  HANDLE local_48;
  undefined8 local_40;
  longlong *local_38;
  longlong local_30;
  undefined1 local_20 [8];
  
  lVar4 = (longlong)DAT_1802b19d0;
  lVar2 = *param_1;
  local_40 = 0;
  local_48 = (HANDLE)0x0;
  local_58 = (longlong *)&DAT_1802b19d0;
  local_50 = 0;
  LOCK();
  UNLOCK();
  bVar3 = false;
  pplVar5 = &local_58;
  if (DAT_1802b19d0 != (longlong **)0x0) {
    plVar1 = (longlong *)((longlong)DAT_1802b19d0 + 8);
    DAT_1802b19d0 = &local_58;
    *plVar1 = (longlong)&local_58;
    LOCK();
    pvVar6 = *(HANDLE *)(lVar4 + 0x18);
    bVar8 = pvVar6 == (HANDLE)0x0;
    if (bVar8) {
      *(longlong *)(lVar4 + 0x18) = -1;
      pvVar6 = (HANDLE)0x0;
    }
    UNLOCK();
    if (!bVar8) {
      SetEvent(pvVar6);
    }
    LOCK();
    UNLOCK();
    pplVar5 = DAT_1802b19d0;
    if (local_48 == (HANDLE)0x0) {
      hHandle = CreateEventA((LPSECURITY_ATTRIBUTES)0x0,0,0,(LPCSTR)0x0);
      LOCK();
      bVar8 = local_48 == (HANDLE)0x0;
      pvVar6 = hHandle;
      if (!bVar8) {
        pvVar6 = local_48;
      }
      local_48 = pvVar6;
      UNLOCK();
      if (bVar8) {
        WaitForSingleObject(hHandle,0xffffffff);
      }
      CloseHandle(hHandle);
      pplVar5 = DAT_1802b19d0;
    }
  }
  DAT_1802b19d0 = pplVar5;
  if ((lVar2 == 0) || ((int)param_1[1] != *(int *)(lVar2 + 0x18))) {
    iVar7 = 3;
  }
  else if (*(int *)(lVar2 + 0x184) == 1) {
    iVar7 = 0x16;
  }
  else {
    iVar7 = 0;
    FUN_1801e7210(lVar2 + 0x38,&local_38);
    if (*(int *)(lVar2 + 0x28) == 6) {
      bVar3 = false;
      if (*(int *)(lVar2 + 0x184) != 1) {
        bVar3 = true;
      }
    }
    else {
      *(undefined4 *)(lVar2 + 0x184) = 1;
      bVar3 = false;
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
      if (&local_38 == pplVar5) goto LAB_1801e4236;
      FUN_1801e71b0(local_20);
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
LAB_1801e4236:
  LOCK();
  UNLOCK();
  if (local_50 == 0) {
    LOCK();
    pplVar5 = (longlong **)*local_58;
    if (&local_58 == pplVar5) {
      *local_58 = 0;
      pplVar5 = &local_58;
    }
    UNLOCK();
    if (&local_58 == pplVar5) goto LAB_1801e427f;
    FUN_1801e71b0(&local_40);
    LOCK();
    UNLOCK();
  }
  LOCK();
  pvVar6 = *(HANDLE *)(local_50 + 0x10);
  bVar8 = pvVar6 == (HANDLE)0x0;
  if (bVar8) {
    *(longlong *)(local_50 + 0x10) = -1;
    pvVar6 = (HANDLE)0x0;
  }
  UNLOCK();
  if (!bVar8) {
    SetEvent(pvVar6);
  }
LAB_1801e427f:
  if ((iVar7 == 0) && (bVar3)) {
    WaitForSingleObject(*(HANDLE *)(lVar2 + 8),0xffffffff);
    local_68 = (undefined4)*param_1;
    uStack_64 = *(undefined4 *)((longlong)param_1 + 4);
    uStack_60 = (undefined4)param_1[1];
    uStack_5c = *(undefined4 *)((longlong)param_1 + 0xc);
    FUN_1801e7d80(&local_68);
  }
  return iVar7;
}

