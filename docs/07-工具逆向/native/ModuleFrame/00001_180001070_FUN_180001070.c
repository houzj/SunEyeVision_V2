
void FUN_180001070(void)

{
  int iVar1;
  
  iVar1 = _Mtx_init(&DAT_1802b21b0,2);
  if (iVar1 != 0) {
    std::_Throw_C_error(iVar1);
  }
  atexit((_func_5014 *)&LAB_180202d70);
  return;
}

