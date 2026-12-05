
undefined4 FUN_1801e7bd0(longlong *param_1,uint param_2,int param_3)

{
  longlong lVar1;
  longlong lVar2;
  int iVar3;
  BOOL BVar4;
  int *piVar5;
  HANDLE hHandle;
  longlong **pplVar6;
  HANDLE pvVar7;
  undefined4 uVar8;
  bool bVar9;
  longlong *local_38;
  longlong local_30;
  HANDLE local_28;
  undefined8 local_20;
  
  lVar2 = *param_1;
  uVar8 = 0;
  iVar3 = -1;
  if (param_2 < 3) {
    iVar3 = -0xf;
  }
  else {
    piVar5 = _errno();
    *piVar5 = 0x16;
  }
  if (iVar3 <= param_3) {
    if (param_2 < 3) {
      iVar3 = 0xf;
    }
    else {
      piVar5 = _errno();
      *piVar5 = 0x16;
      iVar3 = -1;
    }
    if (param_3 <= iVar3) {
      if (param_3 + 0xeU < 0xc) {
        iVar3 = -2;
      }
      else {
        iVar3 = param_3;
        if (param_3 - 3U < 0xc) {
          iVar3 = 2;
        }
      }
      local_38 = (longlong *)(lVar2 + 0x30);
      local_20 = 0;
      local_28 = (HANDLE)0x0;
      local_30 = 0;
      LOCK();
      lVar1 = *local_38;
      *local_38 = (longlong)&local_38;
      UNLOCK();
      if (lVar1 != 0) {
        *(longlong ***)(lVar1 + 8) = &local_38;
        LOCK();
        pvVar7 = *(HANDLE *)(lVar1 + 0x18);
        bVar9 = pvVar7 == (HANDLE)0x0;
        if (bVar9) {
          *(longlong *)(lVar1 + 0x18) = -1;
          pvVar7 = (HANDLE)0x0;
        }
        UNLOCK();
        if (!bVar9) {
          SetEvent(pvVar7);
        }
        LOCK();
        UNLOCK();
        if (local_28 == (HANDLE)0x0) {
          hHandle = CreateEventA((LPSECURITY_ATTRIBUTES)0x0,0,0,(LPCSTR)0x0);
          LOCK();
          bVar9 = local_28 == (HANDLE)0x0;
          pvVar7 = hHandle;
          if (!bVar9) {
            pvVar7 = local_28;
          }
          local_28 = pvVar7;
          UNLOCK();
          if (bVar9) {
            WaitForSingleObject(hHandle,0xffffffff);
          }
          CloseHandle(hHandle);
        }
      }
      BVar4 = SetThreadPriority(*(HANDLE *)(lVar2 + 8),iVar3);
      if (BVar4 == 0) {
        uVar8 = 0x16;
      }
      else {
        *(int *)(lVar2 + 0x188) = param_3;
      }
      LOCK();
      UNLOCK();
      if (local_30 == 0) {
        LOCK();
        pplVar6 = (longlong **)*local_38;
        if (&local_38 == pplVar6) {
          *local_38 = 0;
          pplVar6 = &local_38;
        }
        UNLOCK();
        if (&local_38 == pplVar6) {
          return uVar8;
        }
        FUN_1801e71b0(&local_20);
        LOCK();
        UNLOCK();
      }
      LOCK();
      pvVar7 = *(HANDLE *)(local_30 + 0x10);
      bVar9 = pvVar7 == (HANDLE)0x0;
      if (bVar9) {
        *(longlong *)(local_30 + 0x10) = -1;
        pvVar7 = (HANDLE)0x0;
      }
      UNLOCK();
      if (bVar9) {
        return uVar8;
      }
      SetEvent(pvVar7);
      return uVar8;
    }
  }
  return 0x16;
}

