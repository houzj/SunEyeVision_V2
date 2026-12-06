
longlong FUN_180085374(longlong param_1,undefined8 param_2,undefined4 *param_3)

{
  int iVar1;
  
  iVar1 = func_0x000180085108();
  if (iVar1 == -1) {
    if (param_3 != (undefined4 *)0x0) {
      *param_3 = 0;
    }
    param_1 = 0;
  }
  else {
    if (param_3 != (undefined4 *)0x0) {
      *param_3 = *(undefined4 *)(param_1 + 8 + (longlong)iVar1 * 0xc);
    }
    param_1 = (ulonglong)*(uint *)(param_1 + 4 + (longlong)iVar1 * 0xc) + param_1;
  }
  return param_1;
}

