
void FUN_1801e82d0(int param_1)

{
  DWORD *pDVar1;
  DWORD DVar2;
  LPVOID pvVar3;
  undefined8 *puVar4;
  uint _Retval;
  
  pDVar1 = DAT_1802b19a0;
  pvVar3 = (LPVOID)0x0;
  _Retval = 0;
  if (DAT_1802b19a0 != (DWORD *)0x0) {
    DVar2 = GetLastError();
    pvVar3 = TlsGetValue(*pDVar1);
    SetLastError(DVar2);
  }
  *(undefined4 *)((longlong)pvVar3 + 0x28) = 5;
  if (1 < param_1 - 1U) {
                    /* WARNING: Subroutine does not return */
    exit(1);
  }
  if ((*(byte *)((longlong)pvVar3 + 0x194) & 1) != 0) {
    if (param_1 == 1) {
      _Retval = *(uint *)((longlong)pvVar3 + 0x48);
    }
    else if (param_1 == 2) {
      _Retval = 0xffffffff;
    }
    FUN_1801e6240();
    _endthreadex(_Retval);
  }
  while (pDVar1 = DAT_1802b19a8, DAT_1802b19a8 != (DWORD *)0x0) {
    DVar2 = GetLastError();
    puVar4 = TlsGetValue(*pDVar1);
    SetLastError(DVar2);
    if (puVar4 == (undefined8 *)0x0) break;
    if ((code *)*puVar4 != (code *)0x0) {
      (*(code *)*puVar4)(puVar4[1]);
    }
    FUN_1801e5ce0(DAT_1802b19a8,puVar4[2]);
  }
                    /* WARNING: Subroutine does not return */
  longjmp((_JBTYPE *)((longlong)pvVar3 + 0x70),param_1);
}

