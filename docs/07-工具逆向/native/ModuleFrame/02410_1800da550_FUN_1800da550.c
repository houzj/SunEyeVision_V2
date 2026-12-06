
DWORD FUN_1800da550(HANDLE param_1,ulonglong param_2)

{
  ulonglong uVar1;
  DWORD DVar2;
  
  if ((param_2 == 0xffffffff) || ((param_2 & 0xffffffff00000000) == 0)) {
    DVar2 = WaitForSingleObject(param_1,(DWORD)param_2);
  }
  else {
    DVar2 = WaitForSingleObject(param_1,(DWORD)(param_2 % 0xfffffffe));
    uVar1 = param_2 / 0xfffffffe;
    while ((DVar2 == 0x102 && (uVar1 != 0))) {
      DVar2 = WaitForSingleObject(param_1,0xfffffffe);
      uVar1 = uVar1 - 1;
    }
  }
  if ((DVar2 & 0xffffff7f) != 0) {
    if (DVar2 == 0x102) {
      return 0x102;
    }
                    /* WARNING: Could not recover jumptable at 0x0001800da5ee. Too many branches */
                    /* WARNING: Treating indirect jump as call */
    DVar2 = GetLastError();
    return DVar2;
  }
  return 0;
}

