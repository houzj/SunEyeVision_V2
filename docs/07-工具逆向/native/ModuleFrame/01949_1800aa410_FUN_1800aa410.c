
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1800aa410(undefined8 param_1)

{
  BOOL BVar1;
  undefined8 local_res8 [4];
  
  local_res8[0] = param_1;
  if (DAT_1802b3d10 != (HANDLE)0x0) {
    BVar1 = CloseHandle(DAT_1802b3d10);
    if (BVar1 == 0) {
      GetLastError();
    }
  }
  if (7 < DAT_1802b3d50) {
    operator_delete((void *)CONCAT62(DAT_1802b3d38._2_6_,(undefined2)DAT_1802b3d38));
  }
  DAT_1802b3d50 = 7;
  _DAT_1802b3d48 = 0;
  DAT_1802b3d38._0_2_ = 0;
  FUN_1800aafc0(&DAT_1802b3d28,local_res8,*DAT_1802b3d28,DAT_1802b3d28);
                    /* WARNING: Could not recover jumptable at 0x0001800aa490. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  operator_delete(DAT_1802b3d28);
  return;
}

