
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1800dc610(char *param_1)

{
  int iVar1;
  
  if (*param_1 != '\0') {
    if ((DAT_1802b3980 & 1) == 0) {
      DAT_1802b3980 = DAT_1802b3980 | 1;
      FUN_18015adb0();
      atexit(FUN_180202e30);
    }
    iVar1 = _Mtx_lock(&DAT_1802b3ac0);
    if (iVar1 != 0) {
      std::_Throw_C_error(iVar1);
    }
    _DAT_1802b3ab4 = _DAT_1802b3ab4 + -1;
    iVar1 = _Mtx_unlock(&DAT_1802b3ac0);
    if (iVar1 != 0) {
                    /* WARNING: Could not recover jumptable at 0x0001800dc67d. Too many branches */
                    /* WARNING: Treating indirect jump as call */
      std::_Throw_C_error(iVar1);
      return;
    }
  }
  return;
}

