
ulonglong FUN_1801e4350(longlong *param_1,undefined8 *param_2)

{
  longlong lVar1;
  longlong lVar2;
  int iVar3;
  HANDLE hHandle;
  longlong **pplVar4;
  HANDLE pvVar5;
  longlong *plVar6;
  ulonglong uVar7;
  uint uVar8;
  bool bVar9;
  int iStack_60;
  longlong local_58;
  longlong lStack_50;
  undefined1 local_48 [16];
  longlong *local_38;
  longlong local_30;
  HANDLE local_28;
  undefined8 local_20;
  
  lVar2 = (longlong)DAT_1802b19d0;
  lVar1 = *param_1;
  uVar8 = 0;
  local_20 = 0;
  local_28 = (HANDLE)0x0;
  local_38 = (longlong *)&DAT_1802b19d0;
  local_30 = 0;
  LOCK();
  UNLOCK();
  pplVar4 = &local_38;
  if (DAT_1802b19d0 != (longlong **)0x0) {
    plVar6 = (longlong *)((longlong)DAT_1802b19d0 + 8);
    DAT_1802b19d0 = &local_38;
    *plVar6 = (longlong)&local_38;
    LOCK();
    pvVar5 = *(HANDLE *)(lVar2 + 0x18);
    bVar9 = pvVar5 == (HANDLE)0x0;
    if (bVar9) {
      *(longlong *)(lVar2 + 0x18) = -1;
      pvVar5 = (HANDLE)0x0;
    }
    UNLOCK();
    if (!bVar9) {
      SetEvent(pvVar5);
    }
    LOCK();
    UNLOCK();
    pplVar4 = DAT_1802b19d0;
    if (local_28 == (HANDLE)0x0) {
      hHandle = CreateEventA((LPSECURITY_ATTRIBUTES)0x0,0,0,(LPCSTR)0x0);
      LOCK();
      bVar9 = local_28 == (HANDLE)0x0;
      pvVar5 = hHandle;
      if (!bVar9) {
        pvVar5 = local_28;
      }
      local_28 = pvVar5;
      UNLOCK();
      if (bVar9) {
        WaitForSingleObject(hHandle,0xffffffff);
      }
      CloseHandle(hHandle);
      pplVar4 = DAT_1802b19d0;
    }
  }
  DAT_1802b19d0 = pplVar4;
  if ((lVar1 == 0) || ((int)param_1[1] != *(int *)(lVar1 + 0x18))) {
    uVar8 = 3;
  }
  else if (*(int *)(lVar1 + 0x184) == 1) {
    uVar8 = 0x16;
  }
  LOCK();
  UNLOCK();
  if (local_30 == 0) {
    LOCK();
    pplVar4 = (longlong **)*local_38;
    if (&local_38 == pplVar4) {
      *local_38 = 0;
      pplVar4 = &local_38;
    }
    UNLOCK();
    if (&local_38 == pplVar4) goto LAB_1801e4471;
    FUN_1801e71b0(&local_20);
    LOCK();
    UNLOCK();
  }
  LOCK();
  pvVar5 = *(HANDLE *)(local_30 + 0x10);
  bVar9 = pvVar5 == (HANDLE)0x0;
  if (bVar9) {
    *(longlong *)(local_30 + 0x10) = -1;
    pvVar5 = (HANDLE)0x0;
  }
  UNLOCK();
  if (!bVar9) {
    SetEvent(pvVar5);
  }
LAB_1801e4471:
  if (uVar8 == 0) {
    plVar6 = (longlong *)FUN_1801e5980(local_48);
    local_58 = *plVar6;
    lStack_50 = plVar6[1];
    if (local_58 == 0) {
      uVar7 = 2;
    }
    else {
      if (local_58 == *param_1) {
        iStack_60 = (int)param_1[1];
        if ((int)lStack_50 == iStack_60) {
          return 0x24;
        }
      }
      iVar3 = FUN_1801e6b10(*(undefined8 *)(lVar1 + 8),0xffffffff);
      if (iVar3 == 0) {
        if (param_2 != (undefined8 *)0x0) {
          *param_2 = *(undefined8 *)(lVar1 + 0x48);
        }
        local_58 = *param_1;
        lStack_50 = param_1[1];
        uVar7 = FUN_1801e40e0(&local_58);
      }
      else {
        uVar7 = 3;
      }
    }
  }
  else {
    uVar7 = (ulonglong)uVar8;
  }
  return uVar7;
}

