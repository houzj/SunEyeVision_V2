
ulonglong FUN_1801e8100(longlong *param_1)

{
  longlong lVar1;
  HANDLE pvVar2;
  int iVar3;
  longlong **pplVar4;
  ulonglong uVar5;
  bool bVar6;
  longlong *local_a8;
  longlong local_a0;
  HANDLE local_98;
  undefined8 local_90;
  longlong local_88;
  HANDLE local_80;
  longlong local_78;
  ulonglong local_70;
  longlong *local_68;
  longlong local_60;
  code *local_58;
  longlong local_50;
  longlong lStack_48;
  longlong *local_40;
  longlong **local_38;
  HANDLE local_30;
  HANDLE *local_28;
  longlong *local_20;
  HANDLE local_18;
  longlong local_10;
  
  lVar1 = *param_1;
  lStack_48 = param_1[1];
  local_58 = (code *)param_1[2];
  local_78 = param_1[3];
  local_70 = 0;
  local_88 = lVar1;
  local_50 = lVar1;
  local_40 = param_1;
  free(param_1);
  FUN_1801e5ce0(DAT_1802b19a0,lVar1);
  local_a8 = (longlong *)(lVar1 + 0x38);
  local_90 = 0;
  local_98 = (HANDLE)0x0;
  local_a0 = 0;
  LOCK();
  local_10 = *local_a8;
  *local_a8 = (longlong)&local_a8;
  UNLOCK();
  uVar5 = 0xffffffffffffffff;
  local_20 = local_a8;
  if (local_10 != 0) {
    *(longlong ***)(local_10 + 8) = &local_a8;
    LOCK();
    local_18 = *(HANDLE *)(local_10 + 0x18);
    bVar6 = local_18 == (HANDLE)0x0;
    if (bVar6) {
      *(longlong *)(local_10 + 0x18) = -1;
      local_18 = (HANDLE)0x0;
    }
    UNLOCK();
    if (!bVar6) {
      SetEvent(local_18);
    }
    local_28 = &local_98;
    LOCK();
    UNLOCK();
    if (local_98 == (HANDLE)0x0) {
      local_80 = CreateEventA((LPSECURITY_ATTRIBUTES)0x0,0,0,(LPCSTR)0x0);
      LOCK();
      bVar6 = local_98 == (HANDLE)0x0;
      pvVar2 = local_80;
      if (!bVar6) {
        pvVar2 = local_98;
      }
      local_98 = pvVar2;
      UNLOCK();
      if (bVar6) {
        WaitForSingleObject(local_80,0xffffffff);
      }
      CloseHandle(local_80);
    }
  }
  *(undefined4 *)(local_50 + 0x28) = 1;
  local_38 = &local_a8;
  local_68 = local_a8;
  LOCK();
  UNLOCK();
  local_60 = local_a0;
  if (local_a0 == 0) {
    LOCK();
    pplVar4 = (longlong **)*local_a8;
    if (&local_a8 == pplVar4) {
      *local_a8 = 0;
      pplVar4 = &local_a8;
    }
    UNLOCK();
    if (&local_a8 == pplVar4) goto LAB_1801e825f;
    FUN_1801e71b0(&local_90);
    LOCK();
    UNLOCK();
  }
  LOCK();
  local_30 = *(HANDLE *)(local_a0 + 0x10);
  bVar6 = local_30 == (HANDLE)0x0;
  if (bVar6) {
    *(longlong *)(local_a0 + 0x10) = -1;
    local_30 = (HANDLE)0x0;
  }
  UNLOCK();
  local_60 = local_a0;
  if (!bVar6) {
    SetEvent(local_30);
  }
LAB_1801e825f:
  iVar3 = _setjmp((_JBTYPE *)(local_50 + 0x70));
  if (iVar3 == 0) {
    uVar5 = (*local_58)(local_78);
    *(ulonglong *)(local_88 + 0x48) = uVar5;
    *(undefined4 *)(local_88 + 0x28) = 5;
    local_70 = uVar5;
  }
  else if (iVar3 == 1) {
    uVar5 = *(ulonglong *)(local_88 + 0x48);
  }
  else {
    *(undefined8 *)(local_88 + 0x48) = 0xffffffffffffffff;
  }
  FUN_1801e6240();
  _endthreadex((uint)uVar5);
  return uVar5 & 0xffffffff;
}

