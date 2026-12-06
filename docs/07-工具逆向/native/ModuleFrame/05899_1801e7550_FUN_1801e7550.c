
undefined8 * FUN_1801e7550(int param_1)

{
  DWORD *pDVar1;
  DWORD dwErrCode;
  undefined8 *puVar2;
  
  pDVar1 = DAT_1802b19a8;
  if (DAT_1802b19a8 == (DWORD *)0x0) {
    return (undefined8 *)0x0;
  }
  dwErrCode = GetLastError();
  puVar2 = TlsGetValue(*pDVar1);
  SetLastError(dwErrCode);
  if (puVar2 != (undefined8 *)0x0) {
    if ((param_1 != 0) && ((code *)*puVar2 != (code *)0x0)) {
      (*(code *)*puVar2)(puVar2[1]);
    }
    FUN_1801e5ce0(DAT_1802b19a8,puVar2[2]);
  }
  return puVar2;
}

