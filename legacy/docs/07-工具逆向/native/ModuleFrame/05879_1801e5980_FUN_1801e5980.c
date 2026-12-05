
undefined8 * FUN_1801e5980(undefined8 *param_1)

{
  longlong lVar1;
  DWORD *pDVar2;
  DWORD DVar3;
  BOOL BVar4;
  int iVar5;
  LPVOID pvVar6;
  undefined1 (*pauVar7) [16];
  HANDLE hTargetProcessHandle;
  HANDLE hSourceHandle;
  HANDLE hSourceProcessHandle;
  undefined4 uVar8;
  undefined4 uVar9;
  undefined4 uVar10;
  undefined4 uVar11;
  uint uStack_3c;
  undefined1 local_38 [2] [16];
  
  pDVar2 = DAT_1802b19a0;
  if (DAT_1802b19a0 != (DWORD *)0x0) {
    DVar3 = GetLastError();
    pvVar6 = TlsGetValue(*pDVar2);
    SetLastError(DVar3);
    if (pvVar6 != (LPVOID)0x0) {
      uVar8 = *(undefined4 *)((longlong)pvVar6 + 0x10);
      uVar9 = *(undefined4 *)((longlong)pvVar6 + 0x14);
      uVar10 = *(undefined4 *)((longlong)pvVar6 + 0x18);
      uVar11 = *(undefined4 *)((longlong)pvVar6 + 0x1c);
      goto LAB_1801e5a94;
    }
  }
  pauVar7 = (undefined1 (*) [16])FUN_1801e7460(local_38);
  local_38[0] = *pauVar7;
  uVar8 = local_38[0]._0_4_;
  uVar9 = local_38[0]._4_4_;
  uVar10 = local_38[0]._8_4_;
  uVar11 = local_38[0]._12_4_;
  lVar1 = local_38[0]._0_8_;
  if (lVar1 != 0) {
    *(uint *)(lVar1 + 0x194) = *(uint *)(lVar1 + 0x194) | 1;
    *(undefined4 *)(lVar1 + 0x184) = 1;
    DVar3 = GetCurrentThreadId();
    *(DWORD *)(lVar1 + 0x198) = DVar3;
    hTargetProcessHandle = GetCurrentProcess();
    hSourceHandle = GetCurrentThread();
    hSourceProcessHandle = GetCurrentProcess();
    BVar4 = DuplicateHandle(hSourceProcessHandle,hSourceHandle,hTargetProcessHandle,
                            (LPHANDLE)(lVar1 + 8),0,0,2);
    if (BVar4 == 0) {
      FUN_1801e7fa0(local_38);
      *param_1 = 0;
      param_1[1] = (ulonglong)uStack_3c << 0x20;
      return param_1;
    }
    iVar5 = GetThreadPriority(*(HANDLE *)(lVar1 + 8));
    *(int *)(lVar1 + 0x188) = iVar5;
    FUN_1801e5ce0(DAT_1802b19a0,lVar1);
  }
LAB_1801e5a94:
  *(undefined4 *)param_1 = uVar8;
  *(undefined4 *)((longlong)param_1 + 4) = uVar9;
  *(undefined4 *)(param_1 + 1) = uVar10;
  *(undefined4 *)((longlong)param_1 + 0xc) = uVar11;
  return param_1;
}

