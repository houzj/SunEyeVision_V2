
void FUN_180645620(undefined8 *param_1)

{
  int iVar1;
  
  if (*(char *)(param_1 + 1) != '\0') {
    iVar1 = _Mtx_unlock(*param_1);
    if (iVar1 != 0) {
                    /* WARNING: Could not recover jumptable at 0x00018064563d. Too many branches */
                    /* WARNING: Treating indirect jump as call */
      __Throw_C_error_std__YAXH_Z(iVar1);
      return;
    }
  }
  return;
}

