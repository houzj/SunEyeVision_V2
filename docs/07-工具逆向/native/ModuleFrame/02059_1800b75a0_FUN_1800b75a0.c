
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined8 FUN_1800b75a0(undefined8 *param_1)

{
  int iVar1;
  undefined4 uVar2;
  int *piVar3;
  double dVar4;
  double dVar5;
  char cVar6;
  BOOL BVar7;
  undefined8 uVar8;
  undefined8 *puVar9;
  undefined1 auStack_d8 [32];
  undefined4 local_b8;
  undefined4 local_b0;
  undefined8 *local_a8;
  undefined8 *local_a0;
  LARGE_INTEGER local_98;
  LARGE_INTEGER local_90;
  LARGE_INTEGER local_88;
  LARGE_INTEGER local_80;
  undefined8 local_78;
  void *local_70 [3];
  ulonglong local_58;
  void *local_50 [3];
  ulonglong local_38;
  ulonglong local_30;
  
  local_78 = 0xfffffffffffffffe;
  local_30 = DAT_1802a6230 ^ (ulonglong)auStack_d8;
  uVar2 = *(undefined4 *)param_1[1];
  cVar6 = FUN_18001dbc0(2);
  if (cVar6 != '\0') {
    local_a8 = (undefined8 *)FUN_18008f870(local_70,param_1[1]);
    if (0xf < (ulonglong)local_a8[3]) {
      local_a8 = (undefined8 *)*local_a8;
    }
    uVar8 = FUN_18001db50();
    local_b8 = 0x1bb;
    local_b0 = uVar2;
    FUN_180015b40(uVar8,2,"[%s@%d] Unload module[%d] begin, handle=%s",
                  "CModuleLoader::AsyncUnloadAll::<lambda_d08ed25494178d07e66bab661f0cdd68>::operator ()"
                 );
    if (0xf < local_58) {
      operator_delete(local_70[0]);
    }
  }
  if (*(int *)(param_1[1] + 4) != -0x1ffffff0) {
    cVar6 = FUN_18001dbc0(2);
    if (cVar6 != '\0') {
      uVar8 = FUN_18001db50();
      local_b8 = 0x1bf;
      local_b0 = uVar2;
      FUN_180015b40(uVar8,2,"[%s@%d] Call user implemented destroymodule for module[%d] beign",
                    "CModuleLoader::AsyncUnloadAll::<lambda_d08ed25494178d07e66bab661f0cdd68>::operator ()"
                   );
    }
    BVar7 = QueryPerformanceFrequency(&local_80);
    dVar5 = 0.0;
    if (BVar7 != 0) {
      BVar7 = QueryPerformanceCounter(&local_90);
      dVar5 = 0.0;
      if (BVar7 != 0) {
        dVar5 = ((double)local_90.QuadPart / (double)local_80.QuadPart) * DAT_18023a738;
      }
    }
    (*(code *)param_1[2])(param_1[1],param_1[3]);
    BVar7 = QueryPerformanceFrequency(&local_98);
    dVar4 = 0.0;
    if (BVar7 != 0) {
      BVar7 = QueryPerformanceCounter(&local_88);
      dVar4 = 0.0;
      if (BVar7 != 0) {
        dVar4 = ((double)local_88.QuadPart / (double)local_98.QuadPart) * DAT_18023a738;
      }
    }
    cVar6 = FUN_18001dbc0(2);
    if (cVar6 != '\0') {
      uVar8 = FUN_18001db50();
      local_b8 = 0x1ca;
      local_b0 = uVar2;
      FUN_180015b40(uVar8,2,"[%s@%d] Call user implemented destroymodule for module[%d] finish",
                    "CModuleLoader::AsyncUnloadAll::<lambda_d08ed25494178d07e66bab661f0cdd68>::operator ()"
                   );
    }
    operator_delete((void *)param_1[1]);
    cVar6 = FUN_18001dbc0(1);
    if (cVar6 != '\0') {
      puVar9 = (undefined8 *)(param_1[4] + 0x20);
      if (7 < *(ulonglong *)(param_1[4] + 0x38)) {
        puVar9 = (undefined8 *)*puVar9;
      }
      local_a0 = (undefined8 *)FUN_1800dab80(local_50,puVar9);
      if (0xf < (ulonglong)local_a0[3]) {
        local_a0 = (undefined8 *)*local_a0;
      }
      uVar8 = FUN_18001db50();
      local_b8 = 0x1e7;
      local_b0 = uVar2;
      local_a8 = (undefined8 *)(dVar4 - dVar5);
      FUN_180015b40(uVar8,1,"[%s@%d] Destroy module[%d] finish, destroy: %.3fms, name[%s]",
                    "CModuleLoader::AsyncUnloadAll::<lambda_d08ed25494178d07e66bab661f0cdd68>::operator ()"
                   );
      if (0xf < local_38) {
        operator_delete(local_50[0]);
      }
    }
  }
  cVar6 = FUN_18001dbc0();
  if (cVar6 != '\0') {
    uVar8 = FUN_18001db50();
    local_b8 = 0x1eb;
    local_b0 = uVar2;
    FUN_180015b40(uVar8,2,"[%s@%d] Unload module[%d] finish",
                  "CModuleLoader::AsyncUnloadAll::<lambda_d08ed25494178d07e66bab661f0cdd68>::operator ()"
                 );
  }
  piVar3 = (int *)*param_1;
  LOCK();
  iVar1 = *piVar3;
  *piVar3 = *piVar3 + -1;
  UNLOCK();
  if (iVar1 == 1) {
    BVar7 = SetEvent((HANDLE)param_1[6]);
    if (BVar7 == 0) {
      GetLastError();
    }
  }
  return 0;
}

