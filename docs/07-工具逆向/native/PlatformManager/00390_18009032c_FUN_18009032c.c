
undefined8 FUN_18009032c(undefined1 *param_1,longlong param_2,uint param_3)

{
  ulonglong uVar1;
  
  if (0 < (int)param_3) {
    uVar1 = (ulonglong)param_3;
    do {
      func_0x000180746616(param_2,&UNK_1807784bc,*param_1);
      param_2 = param_2 + 2;
      param_1 = param_1 + 1;
      uVar1 = uVar1 - 1;
    } while (uVar1 != 0);
  }
  return 0;
}

