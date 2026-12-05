
int FUN_1801e5ce0(DWORD *param_1,undefined4 *param_2)

{
  longlong lVar1;
  DWORD *pDVar2;
  DWORD dwErrCode;
  int iVar3;
  BOOL BVar4;
  longlong *plVar5;
  LPVOID pvVar6;
  longlong **pplVar7;
  HANDLE pvVar8;
  longlong lVar9;
  bool bVar10;
  undefined4 local_68;
  undefined4 uStack_64;
  undefined4 uStack_60;
  undefined4 uStack_5c;
  longlong *local_58;
  longlong local_50;
  undefined1 local_40 [8];
  longlong *local_38;
  longlong local_30;
  undefined1 local_20 [8];
  
  pDVar2 = DAT_1802b19a0;
  if (param_1 == DAT_1802b19a0) {
    if (DAT_1802b19a0 == (DWORD *)0x0) {
LAB_1801e5d4d:
      if (param_2 == (undefined4 *)0x0) {
        return 2;
      }
      local_68 = *param_2;
      uStack_64 = param_2[1];
      uStack_60 = param_2[2];
      uStack_5c = param_2[3];
    }
    else {
      dwErrCode = GetLastError();
      pvVar6 = TlsGetValue(*pDVar2);
      SetLastError(dwErrCode);
      if (pvVar6 == (LPVOID)0x0) goto LAB_1801e5d4d;
      local_68 = *(undefined4 *)((longlong)pvVar6 + 0x10);
      uStack_64 = *(undefined4 *)((longlong)pvVar6 + 0x14);
      uStack_60 = *(undefined4 *)((longlong)pvVar6 + 0x18);
      uStack_5c = *(undefined4 *)((longlong)pvVar6 + 0x1c);
    }
    lVar9 = CONCAT44(uStack_64,local_68);
  }
  else {
    plVar5 = (longlong *)FUN_1801e5980(&local_68);
    lVar9 = *plVar5;
    if (lVar9 == 0) {
      return 2;
    }
  }
  iVar3 = 0;
  if (param_1 == (DWORD *)0x0) {
    return 0;
  }
  if (((lVar9 == 0) || (*(longlong *)(param_1 + 2) == 0)) || (param_2 == (undefined4 *)0x0))
  goto LAB_1801e5e6a;
  FUN_1801e7210(param_1 + 4,&local_38);
  FUN_1801e7210(lVar9 + 0x30,&local_58);
  for (lVar1 = *(longlong *)(lVar9 + 0x58); lVar1 != 0; lVar1 = *(longlong *)(lVar1 + 0x10)) {
    if (*(DWORD **)(lVar1 + 8) == param_1) goto LAB_1801e5dd0;
  }
  iVar3 = FUN_1801e83c0(lVar9,param_1);
LAB_1801e5dd0:
  LOCK();
  UNLOCK();
  if (local_50 == 0) {
    LOCK();
    pplVar7 = (longlong **)*local_58;
    if (&local_58 == pplVar7) {
      *local_58 = 0;
      pplVar7 = &local_58;
    }
    UNLOCK();
    if (&local_58 != pplVar7) {
      FUN_1801e71b0(local_40);
      LOCK();
      UNLOCK();
      goto LAB_1801e5e0a;
    }
  }
  else {
LAB_1801e5e0a:
    LOCK();
    pvVar8 = *(HANDLE *)(local_50 + 0x10);
    bVar10 = pvVar8 == (HANDLE)0x0;
    if (bVar10) {
      *(longlong *)(local_50 + 0x10) = -1;
      pvVar8 = (HANDLE)0x0;
    }
    UNLOCK();
    if (!bVar10) {
      SetEvent(pvVar8);
    }
  }
  LOCK();
  UNLOCK();
  if (local_30 == 0) {
    LOCK();
    pplVar7 = (longlong **)*local_38;
    if (&local_38 == pplVar7) {
      *local_38 = 0;
      pplVar7 = &local_38;
    }
    UNLOCK();
    if (&local_38 != pplVar7) {
      FUN_1801e71b0(local_20);
      LOCK();
      UNLOCK();
      goto LAB_1801e5e53;
    }
  }
  else {
LAB_1801e5e53:
    LOCK();
    pvVar8 = *(HANDLE *)(local_30 + 0x10);
    bVar10 = pvVar8 == (HANDLE)0x0;
    if (bVar10) {
      *(longlong *)(local_30 + 0x10) = -1;
      pvVar8 = (HANDLE)0x0;
    }
    UNLOCK();
    if (!bVar10) {
      SetEvent(pvVar8);
    }
  }
  if (iVar3 != 0) {
    return iVar3;
  }
LAB_1801e5e6a:
  iVar3 = 0;
  BVar4 = TlsSetValue(*param_1,param_2);
  if (BVar4 == 0) {
    iVar3 = 0xb;
  }
  return iVar3;
}

