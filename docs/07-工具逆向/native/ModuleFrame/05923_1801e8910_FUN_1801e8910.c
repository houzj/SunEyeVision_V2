
undefined8 FUN_1801e8910(longlong *param_1,longlong param_2)

{
  int iVar1;
  DWORD *pDVar2;
  undefined4 uVar3;
  DWORD dwErrCode;
  int *piVar4;
  LPVOID pvVar5;
  int local_res8 [2];
  int *local_48;
  int *local_40;
  code *local_38;
  int **local_30;
  LPVOID local_28;
  
  piVar4 = (int *)*param_1;
  pvVar5 = (LPVOID)0x0;
  local_res8[0] = 0;
  FUN_1801e5ea0();
  if (param_2 == 0) {
    uVar3 = 0xffffffff;
  }
  else {
    uVar3 = FUN_1801e7820(param_2);
  }
  local_res8[0] = FUN_1801e4bd0(piVar4 + 2);
  if (local_res8[0] == 0) {
    if (*param_1 == 0) {
      FUN_1801e51b0(piVar4 + 2);
      piVar4 = _errno();
      *piVar4 = 0x16;
      return 0xffffffff;
    }
    *piVar4 = *piVar4 + -1;
    iVar1 = *piVar4;
    FUN_1801e51b0(piVar4 + 2);
    pDVar2 = DAT_1802b19a8;
    if (iVar1 < 0) {
      local_40 = local_res8;
      local_38 = FUN_1801e7a90;
      local_30 = &local_48;
      local_48 = piVar4;
      if (DAT_1802b19a8 != (DWORD *)0x0) {
        dwErrCode = GetLastError();
        pvVar5 = TlsGetValue(*pDVar2);
        SetLastError(dwErrCode);
      }
      local_28 = pvVar5;
      FUN_1801e5ce0(DAT_1802b19a8,&local_38);
      local_res8[0] = FUN_1801e6b10(*(undefined8 *)(piVar4 + 4),uVar3);
      FUN_1801e7550(local_res8[0]);
    }
    if (local_res8[0] == 0) {
      return 0;
    }
  }
  piVar4 = _errno();
  *piVar4 = local_res8[0];
  return 0xffffffff;
}

