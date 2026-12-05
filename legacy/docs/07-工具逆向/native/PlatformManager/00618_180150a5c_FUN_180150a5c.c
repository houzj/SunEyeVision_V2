
undefined8 FUN_180150a5c(longlong param_1,undefined8 param_2,undefined8 param_3,int *param_4)

{
  int iVar1;
  undefined1 auStackX_20 [8];
  
  if (*param_4 == 0) {
    iVar1 = WriteConsoleW(*(undefined8 *)(param_1 + 0xd8),param_2,param_3,auStackX_20,0);
    if (iVar1 != 0) {
      return 0;
    }
    iVar1 = GetLastError();
    *param_4 = iVar1;
  }
  return 0xffffffff;
}

