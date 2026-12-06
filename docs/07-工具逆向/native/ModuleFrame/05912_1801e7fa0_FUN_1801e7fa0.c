
void FUN_1801e7fa0(undefined8 *param_1)

{
  longlong *plVar1;
  void *_Dst;
  undefined8 uVar2;
  undefined8 uVar3;
  longlong lVar4;
  void *pvVar5;
  HANDLE hHandle;
  longlong **pplVar6;
  HANDLE pvVar7;
  bool bVar8;
  undefined4 local_38;
  undefined4 uStack_34;
  undefined4 uStack_30;
  undefined4 uStack_2c;
  longlong *local_28;
  longlong local_20;
  HANDLE local_18;
  undefined8 local_10;
  
  lVar4 = (longlong)DAT_1802b19d0;
  _Dst = (void *)*param_1;
  local_10 = 0;
  local_18 = (HANDLE)0x0;
  local_20 = 0;
  local_28 = (longlong *)&DAT_1802b19d0;
  LOCK();
  UNLOCK();
  pplVar6 = &local_28;
  if (DAT_1802b19d0 != (longlong **)0x0) {
    plVar1 = (longlong *)((longlong)DAT_1802b19d0 + 8);
    DAT_1802b19d0 = &local_28;
    *plVar1 = (longlong)&local_28;
    LOCK();
    pvVar7 = *(HANDLE *)(lVar4 + 0x18);
    bVar8 = pvVar7 == (HANDLE)0x0;
    if (bVar8) {
      *(longlong *)(lVar4 + 0x18) = -1;
      pvVar7 = (HANDLE)0x0;
    }
    UNLOCK();
    if (!bVar8) {
      SetEvent(pvVar7);
    }
    LOCK();
    UNLOCK();
    pplVar6 = DAT_1802b19d0;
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
      pplVar6 = DAT_1802b19d0;
    }
  }
  DAT_1802b19d0 = pplVar6;
  uVar2 = *(undefined8 *)((longlong)_Dst + 0x10);
  uVar3 = *(undefined8 *)((longlong)_Dst + 0x18);
  memset(_Dst,0,0x1b0);
  *(undefined8 *)((longlong)_Dst + 0x20) = 1;
  local_38 = (undefined4)uVar2;
  uStack_34 = (undefined4)((ulonglong)uVar2 >> 0x20);
  uStack_30 = (undefined4)uVar3;
  uStack_2c = (undefined4)((ulonglong)uVar3 >> 0x20);
  *(undefined4 *)((longlong)_Dst + 0x10) = local_38;
  *(undefined4 *)((longlong)_Dst + 0x14) = uStack_34;
  *(undefined4 *)((longlong)_Dst + 0x18) = uStack_30;
  *(undefined4 *)((longlong)_Dst + 0x1c) = uStack_2c;
  *(int *)((longlong)_Dst + 0x18) = *(int *)((longlong)_Dst + 0x18) + 1;
  *(undefined4 *)((longlong)_Dst + 0x28) = 7;
  pvVar5 = _Dst;
  if (DAT_1802a61f0 != (void *)0x1) {
    *(void **)((longlong)DAT_1802a61f0 + 0x20) = _Dst;
    pvVar5 = DAT_1802a61e8;
  }
  DAT_1802a61e8 = pvVar5;
  LOCK();
  UNLOCK();
  DAT_1802a61f0 = _Dst;
  if (local_20 == 0) {
    LOCK();
    pplVar6 = (longlong **)*local_28;
    if (&local_28 == pplVar6) {
      *local_28 = 0;
      pplVar6 = &local_28;
    }
    UNLOCK();
    if (&local_28 == pplVar6) {
      return;
    }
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
  return;
}

