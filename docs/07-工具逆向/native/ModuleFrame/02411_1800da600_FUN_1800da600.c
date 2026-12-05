
DWORD FUN_1800da600(HANDLE param_1)

{
  BOOL BVar1;
  DWORD DVar2;
  
  BVar1 = SetEvent(param_1);
  if (BVar1 != 0) {
    return 0;
  }
                    /* WARNING: Could not recover jumptable at 0x0001800da619. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  DVar2 = GetLastError();
  return DVar2;
}

