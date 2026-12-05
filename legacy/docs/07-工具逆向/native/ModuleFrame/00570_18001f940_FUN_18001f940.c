
void FUN_18001f940(undefined8 *param_1)

{
  int iVar1;
  
  iVar1 = _Mtx_unlock(*param_1);
  if (iVar1 != 0) {
                    /* WARNING: Could not recover jumptable at 0x00018001f957. Too many branches */
                    /* WARNING: Treating indirect jump as call */
    std::_Throw_C_error(iVar1);
    return;
  }
  return;
}

