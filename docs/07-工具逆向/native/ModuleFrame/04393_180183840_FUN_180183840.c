
longlong FUN_180183840(longlong param_1,undefined4 param_2)

{
  longlong lVar1;
  
  lVar1 = FUN_180183870(*(undefined8 *)(*(longlong *)(param_1 + 0x10) + 0x98),param_1,param_2);
  if ((lVar1 == 0) || (*(char *)(lVar1 + 0x44) != '\0')) {
    lVar1 = 0;
  }
  return lVar1;
}

