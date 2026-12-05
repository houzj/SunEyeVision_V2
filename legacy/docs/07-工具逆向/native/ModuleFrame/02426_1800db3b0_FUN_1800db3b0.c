
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1800db3b0(void)

{
  BOOL BVar1;
  
  FUN_1800db670();
  if (DAT_1802b3e60 != (HANDLE)0x0) {
    BVar1 = CloseHandle(DAT_1802b3e60);
    if (BVar1 == 0) {
      GetLastError();
    }
  }
  FUN_1800dbe20(&DAT_1802b3ea0);
  FUN_1800dbd90(&DAT_1802b3e88);
  if (7 < DAT_1802b3e80) {
    operator_delete((void *)CONCAT62(DAT_1802b3e68._2_6_,(undefined2)DAT_1802b3e68));
  }
  DAT_1802b3e80 = 7;
  _DAT_1802b3e78 = 0;
  DAT_1802b3e68._0_2_ = 0;
  return;
}

