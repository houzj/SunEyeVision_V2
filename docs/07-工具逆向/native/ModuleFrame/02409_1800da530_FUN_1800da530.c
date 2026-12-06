
DWORD FUN_1800da530(HANDLE param_1)

{
  BOOL BVar1;
  DWORD DVar2;
  
  BVar1 = CloseHandle(param_1);
  if (BVar1 != 0) {
    return 0;
  }
                    /* WARNING: Could not recover jumptable at 0x0001800da549. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  DVar2 = GetLastError();
  return DVar2;
}

