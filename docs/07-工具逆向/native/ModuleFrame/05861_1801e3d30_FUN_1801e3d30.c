
int FUN_1801e3d30(undefined8 *param_1,undefined8 *param_2)

{
  longlong **pplVar1;
  int iVar2;
  undefined8 *_Memory;
  int *piVar3;
  longlong *hEvent;
  HANDLE hHandle;
  longlong **pplVar4;
  HANDLE pvVar5;
  int iVar6;
  undefined8 *puVar7;
  bool bVar8;
  longlong *local_38;
  longlong local_30;
  HANDLE local_28;
  undefined8 local_20;
  
  puVar7 = (undefined8 *)0x0;
  iVar6 = 0;
  if (param_1 == (undefined8 *)0x0) {
    return 0x16;
  }
  if (((param_2 != (undefined8 *)0x0) && ((int *)*param_2 != (int *)0x0)) && (*(int *)*param_2 == 1)
     ) {
    iVar6 = 0x28;
    _Memory = puVar7;
    goto LAB_1801e3f3c;
  }
  _Memory = calloc(1,0x38);
  if (_Memory == (undefined8 *)0x0) {
    iVar6 = 0xc;
    goto LAB_1801e3f3c;
  }
  *_Memory = 0;
  *(undefined4 *)(_Memory + 1) = 0;
  iVar2 = FUN_1801e8660(_Memory + 3,0,1);
  if (iVar2 == 0) {
    iVar2 = FUN_1801e8660(_Memory + 2,0,0);
    if (iVar2 != 0) {
      piVar3 = _errno();
      iVar6 = *piVar3;
LAB_1801e3df8:
      FUN_1801e85a0(_Memory + 3);
      goto LAB_1801e3e01;
    }
    iVar2 = FUN_1801e4ac0(_Memory + 4,0);
    if (iVar2 != 0) {
      FUN_1801e85a0(_Memory + 2);
      iVar6 = iVar2;
      goto LAB_1801e3df8;
    }
  }
  else {
    piVar3 = _errno();
    iVar6 = *piVar3;
LAB_1801e3e01:
    free(_Memory);
    _Memory = puVar7;
    if (iVar6 != 0) goto LAB_1801e3f3c;
  }
  pplVar4 = DAT_1802b19e0;
  local_20 = 0;
  local_28 = (HANDLE)0x0;
  local_30 = 0;
  local_38 = (longlong *)&DAT_1802b19e0;
  LOCK();
  UNLOCK();
  pplVar1 = &local_38;
  if (DAT_1802b19e0 != (longlong **)0x0) {
    pplVar1 = DAT_1802b19e0 + 1;
    DAT_1802b19e0 = &local_38;
    *pplVar1 = (longlong *)&local_38;
    LOCK();
    hEvent = pplVar4[3];
    bVar8 = hEvent == (longlong *)0x0;
    if (bVar8) {
      pplVar4[3] = (longlong *)0xffffffffffffffff;
      hEvent = (longlong *)0x0;
    }
    UNLOCK();
    if (!bVar8) {
      SetEvent(hEvent);
    }
    LOCK();
    UNLOCK();
    pplVar1 = DAT_1802b19e0;
    if (local_28 == (HANDLE)0x0) {
      hHandle = CreateEventA((LPSECURITY_ATTRIBUTES)0x0,0,0,(LPCSTR)0x0);
      LOCK();
      bVar8 = local_28 == (HANDLE)0x0;
      pvVar5 = hHandle;
      if (!bVar8) {
        pvVar5 = local_28;
      }
      local_28 = pvVar5;
      UNLOCK();
      if (bVar8) {
        WaitForSingleObject(hHandle,0xffffffff);
      }
      CloseHandle(hHandle);
      pplVar1 = DAT_1802b19e0;
    }
  }
  DAT_1802b19e0 = pplVar1;
  _Memory[5] = 0;
  _Memory[6] = DAT_1802b19b8;
  if (DAT_1802b19b8 != (undefined8 *)0x0) {
    DAT_1802b19b8[5] = _Memory;
  }
  if (DAT_1802b19b0 == (undefined8 *)0x0) {
    DAT_1802b19b0 = _Memory;
  }
  LOCK();
  UNLOCK();
  DAT_1802b19b8 = _Memory;
  if (local_30 == 0) {
    LOCK();
    pplVar4 = (longlong **)*local_38;
    if (&local_38 == pplVar4) {
      *local_38 = 0;
      pplVar4 = &local_38;
    }
    UNLOCK();
    if (&local_38 == pplVar4) goto LAB_1801e3f3c;
    FUN_1801e71b0(&local_20);
    LOCK();
    UNLOCK();
  }
  LOCK();
  pvVar5 = *(HANDLE *)(local_30 + 0x10);
  bVar8 = pvVar5 == (HANDLE)0x0;
  if (bVar8) {
    *(longlong *)(local_30 + 0x10) = -1;
    pvVar5 = (HANDLE)0x0;
  }
  UNLOCK();
  if (!bVar8) {
    SetEvent(pvVar5);
  }
LAB_1801e3f3c:
  *param_1 = _Memory;
  return iVar6;
}

