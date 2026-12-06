
undefined8 FUN_1801e4510(DWORD *param_1)

{
  longlong lVar1;
  longlong *plVar2;
  HANDLE pvVar3;
  longlong **pplVar4;
  DWORD **ppDVar5;
  HANDLE pvVar6;
  bool bVar7;
  DWORD *local_58;
  longlong local_50;
  HANDLE local_48;
  undefined8 local_40;
  longlong *local_38;
  longlong local_30;
  HANDLE local_28;
  undefined8 local_20;
  
  if (param_1 == (DWORD *)0x0) {
    return 0;
  }
  if ((*(longlong *)(param_1 + 6) != 0) && (*(longlong *)(param_1 + 2) != 0)) {
    FUN_1801e7210(param_1 + 4,&local_58);
    plVar2 = *(longlong **)(param_1 + 6);
    while (plVar2 != (longlong *)0x0) {
      local_20 = 0;
      local_38 = (longlong *)(*plVar2 + 0x30);
      local_28 = (HANDLE)0x0;
      local_30 = 0;
      LOCK();
      lVar1 = *local_38;
      *local_38 = (longlong)&local_38;
      UNLOCK();
      if (lVar1 != 0) {
        *(longlong ***)(lVar1 + 8) = &local_38;
        LOCK();
        pvVar6 = *(HANDLE *)(lVar1 + 0x18);
        bVar7 = pvVar6 == (HANDLE)0x0;
        if (bVar7) {
          *(longlong *)(lVar1 + 0x18) = -1;
          pvVar6 = (HANDLE)0x0;
        }
        UNLOCK();
        if (!bVar7) {
          SetEvent(pvVar6);
        }
        LOCK();
        UNLOCK();
        if (local_28 == (HANDLE)0x0) {
          pvVar3 = CreateEventA((LPSECURITY_ATTRIBUTES)0x0,0,0,(LPCSTR)0x0);
          LOCK();
          bVar7 = local_28 == (HANDLE)0x0;
          pvVar6 = pvVar3;
          if (!bVar7) {
            pvVar6 = local_28;
          }
          local_28 = pvVar6;
          UNLOCK();
          if (bVar7) {
            WaitForSingleObject(pvVar3,0xffffffff);
          }
          CloseHandle(pvVar3);
        }
      }
      FUN_1801e8440(plVar2);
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
        if (&local_38 != pplVar4) {
          FUN_1801e71b0(&local_20);
          LOCK();
          UNLOCK();
          goto LAB_1801e462d;
        }
      }
      else {
LAB_1801e462d:
        LOCK();
        pvVar6 = *(HANDLE *)(local_30 + 0x10);
        bVar7 = pvVar6 == (HANDLE)0x0;
        if (bVar7) {
          *(longlong *)(local_30 + 0x10) = -1;
          pvVar6 = (HANDLE)0x0;
        }
        UNLOCK();
        if (!bVar7) {
          SetEvent(pvVar6);
        }
      }
      LOCK();
      UNLOCK();
      if (local_50 == 0) {
        LOCK();
        ppDVar5 = *(DWORD ***)local_58;
        if (&local_58 == ppDVar5) {
          local_58[0] = 0;
          local_58[1] = 0;
          ppDVar5 = &local_58;
        }
        UNLOCK();
        if (&local_58 != ppDVar5) {
          FUN_1801e71b0(&local_40);
          LOCK();
          UNLOCK();
          goto LAB_1801e4676;
        }
      }
      else {
LAB_1801e4676:
        LOCK();
        pvVar6 = *(HANDLE *)(local_50 + 0x10);
        bVar7 = pvVar6 == (HANDLE)0x0;
        if (bVar7) {
          *(longlong *)(local_50 + 0x10) = -1;
          pvVar6 = (HANDLE)0x0;
        }
        UNLOCK();
        if (!bVar7) {
          SetEvent(pvVar6);
        }
      }
      plVar2 = *(longlong **)(param_1 + 6);
    }
  }
  TlsFree(*param_1);
  if (*(longlong *)(param_1 + 2) != 0) {
    local_58 = param_1 + 4;
    local_40 = 0;
    local_48 = (HANDLE)0x0;
    local_50 = 0;
    LOCK();
    lVar1 = *(longlong *)local_58;
    *(DWORD ***)local_58 = &local_58;
    UNLOCK();
    if (lVar1 != 0) {
      *(DWORD ***)(lVar1 + 8) = &local_58;
      LOCK();
      pvVar6 = *(HANDLE *)(lVar1 + 0x18);
      bVar7 = pvVar6 == (HANDLE)0x0;
      if (bVar7) {
        *(longlong *)(lVar1 + 0x18) = -1;
        pvVar6 = (HANDLE)0x0;
      }
      UNLOCK();
      if (!bVar7) {
        SetEvent(pvVar6);
      }
      LOCK();
      UNLOCK();
      if (local_48 == (HANDLE)0x0) {
        pvVar3 = CreateEventA((LPSECURITY_ATTRIBUTES)0x0,0,0,(LPCSTR)0x0);
        LOCK();
        bVar7 = local_48 == (HANDLE)0x0;
        pvVar6 = pvVar3;
        if (!bVar7) {
          pvVar6 = local_48;
        }
        local_48 = pvVar6;
        UNLOCK();
        if (bVar7) {
          WaitForSingleObject(pvVar3,0xffffffff);
        }
        CloseHandle(pvVar3);
      }
    }
    LOCK();
    UNLOCK();
    if (local_50 == 0) {
      LOCK();
      ppDVar5 = *(DWORD ***)local_58;
      if (&local_58 == ppDVar5) {
        local_58[0] = 0;
        local_58[1] = 0;
        ppDVar5 = &local_58;
      }
      UNLOCK();
      if (&local_58 == ppDVar5) goto LAB_1801e4774;
      FUN_1801e71b0(&local_40);
      LOCK();
      UNLOCK();
    }
    LOCK();
    pvVar6 = *(HANDLE *)(local_50 + 0x10);
    bVar7 = pvVar6 == (HANDLE)0x0;
    if (bVar7) {
      *(longlong *)(local_50 + 0x10) = -1;
      pvVar6 = (HANDLE)0x0;
    }
    UNLOCK();
    if (!bVar7) {
      SetEvent(pvVar6);
    }
  }
LAB_1801e4774:
  free(param_1);
  return 0;
}

