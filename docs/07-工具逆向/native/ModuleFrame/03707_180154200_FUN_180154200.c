
void FUN_180154200(undefined8 *param_1)

{
  int iVar1;
  
  if (*(char *)(param_1 + 1) != '\0') {
    iVar1 = _Mtx_unlock(*param_1);
    if (iVar1 != 0) {
                    /* WARNING: Could not recover jumptable at 0x00018015421d. Too many branches */
                    /* WARNING: Treating indirect jump as call */
      std::_Throw_C_error(iVar1);
      return;
    }
  }
  return;
}

