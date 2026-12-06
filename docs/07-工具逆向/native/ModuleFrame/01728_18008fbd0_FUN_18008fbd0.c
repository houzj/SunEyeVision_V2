
undefined * FUN_18008fbd0(void)

{
  int iVar1;
  
  if ((DAT_1802b4570 & 1) == 0) {
    DAT_1802b4570 = DAT_1802b4570 | 1;
    iVar1 = _Mtx_init(&DAT_1802b4578,2);
    if (iVar1 != 0) {
      std::_Throw_C_error(iVar1);
    }
    atexit((_func_5014 *)&LAB_1802035f0);
    return &DAT_1802b4578;
  }
  return &DAT_1802b4578;
}

