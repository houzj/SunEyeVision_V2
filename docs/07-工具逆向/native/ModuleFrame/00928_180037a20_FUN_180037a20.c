
void FUN_180037a20(longlong param_1,longlong param_2,longlong param_3,undefined1 param_4)

{
  longlong lVar1;
  longlong local_18;
  longlong local_10;
  
  lVar1 = param_2 - param_1;
  do {
    lVar1 = lVar1 >> 3;
    if (lVar1 < 0x21) {
LAB_180037aeb:
      if (1 < lVar1) {
        FUN_18003a920(param_1,param_2,param_4);
      }
      return;
    }
    if (param_3 < 1) {
      if (0x20 < lVar1) {
        lVar1 = param_2 - param_1 >> 3;
        if (lVar1 < 2) {
          return;
        }
        FUN_18003a830(param_1,param_2,param_4);
        if (lVar1 < 2) {
          return;
        }
        do {
          FUN_18003b330(param_1,param_2,param_4);
          param_2 = param_2 + -8;
        } while (8 < (longlong)(param_2 - param_1 & 0xfffffffffffffff8U));
        return;
      }
      goto LAB_180037aeb;
    }
    FUN_180039940(&local_18,param_1,param_2);
    lVar1 = local_10;
    param_3 = param_3 / 2 + (param_3 / 2) / 2;
    if ((longlong)(local_18 - param_1 & 0xfffffffffffffff8U) <
        (longlong)(param_2 - local_10 & 0xfffffffffffffff8U)) {
      FUN_180037a20(param_1,local_18,param_3,param_4);
      param_1 = lVar1;
    }
    else {
      FUN_180037a20(local_10,param_2,param_3,param_4);
      param_2 = local_18;
    }
    lVar1 = param_2 - param_1;
  } while( true );
}

