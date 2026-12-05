
void FUN_180195c90(longlong param_1,longlong param_2,longlong param_3,undefined1 param_4)

{
  longlong lVar1;
  longlong local_18;
  longlong local_10;
  
  lVar1 = param_2 - param_1;
  do {
    lVar1 = lVar1 >> 3;
    if (lVar1 < 0x21) {
LAB_180195d68:
      if (1 < lVar1) {
        FUN_180195880(param_1,param_2,param_4,0);
      }
      return;
    }
    if (param_3 < 1) {
      if (0x20 < lVar1) {
        if (8 < (longlong)(param_2 - param_1 & 0xfffffffffffffff8U)) {
          FUN_180195950(param_1,param_2,param_4,0,0);
        }
        FUN_180195de0(param_1,param_2,param_4);
        return;
      }
      goto LAB_180195d68;
    }
    FUN_180195e60(&local_18,param_1,param_2,param_4);
    lVar1 = local_10;
    param_3 = param_3 / 2 + (param_3 / 2) / 2;
    if ((longlong)(local_18 - param_1 & 0xfffffffffffffff8U) <
        (longlong)(param_2 - local_10 & 0xfffffffffffffff8U)) {
      FUN_180195c90(param_1,local_18,param_3,param_4);
      param_1 = lVar1;
    }
    else {
      FUN_180195c90(local_10,param_2,param_3,param_4);
      param_2 = local_18;
    }
    lVar1 = param_2 - param_1;
  } while( true );
}

