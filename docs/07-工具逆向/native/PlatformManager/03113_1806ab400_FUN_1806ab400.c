
undefined1 * FUN_1806ab400(undefined1 *param_1,char *param_2,undefined8 param_3,undefined8 param_4)

{
  longlong lVar1;
  
  *(undefined8 *)(param_1 + 0x18) = 0xf;
  *(undefined8 *)(param_1 + 0x10) = 0;
  *param_1 = 0;
  if (param_2 == (char *)0x0) {
    FUN_180577de0(param_1,&UNK_1807c90ad,0,param_4,0);
    return param_1;
  }
  if (*param_2 != '\0') {
    lVar1 = -1;
    do {
      lVar1 = lVar1 + 1;
    } while (param_2[lVar1] != '\0');
  }
  FUN_180577de0();
  return param_1;
}

