
undefined8 FUN_1801e8a50(longlong *param_1)

{
  DWORD *pDVar1;
  DWORD dwErrCode;
  int *piVar2;
  LPVOID pvVar3;
  int iVar4;
  code *local_28;
  int *local_20;
  LPVOID local_18;
  
  piVar2 = (int *)*param_1;
  FUN_1801e5ea0();
  if (piVar2 == (int *)0x0) {
    iVar4 = 0x16;
  }
  else {
    iVar4 = FUN_1801e4bd0(piVar2 + 2);
    if (iVar4 == 0) {
      if (*param_1 == 0) {
        FUN_1801e51b0(piVar2 + 2);
        piVar2 = _errno();
        iVar4 = 0x16;
        goto LAB_1801e8a7e;
      }
      *piVar2 = *piVar2 + -1;
      iVar4 = *piVar2;
      FUN_1801e51b0(piVar2 + 2);
      pDVar1 = DAT_1802b19a8;
      if (-1 < iVar4) {
        return 0;
      }
      local_28 = FUN_1801e7af0;
      local_20 = piVar2;
      if (DAT_1802b19a8 == (DWORD *)0x0) {
        pvVar3 = (LPVOID)0x0;
      }
      else {
        dwErrCode = GetLastError();
        pvVar3 = TlsGetValue(*pDVar1);
        SetLastError(dwErrCode);
      }
      local_18 = pvVar3;
      FUN_1801e5ce0(DAT_1802b19a8,&local_28);
      iVar4 = FUN_1801e6b10(*(undefined8 *)(piVar2 + 4),0xffffffff);
      FUN_1801e7550(iVar4);
      if (iVar4 == 0) {
        return 0;
      }
    }
  }
  piVar2 = _errno();
LAB_1801e8a7e:
  *piVar2 = iVar4;
  return 0xffffffff;
}

