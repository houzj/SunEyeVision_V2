
void FUN_18071eb30(longlong param_1,longlong param_2,longlong param_3,undefined1 param_4)

{
  longlong lVar1;
  longlong lStack_18;
  longlong lStack_10;
  
  lVar1 = param_2 - param_1;
  do {
    lVar1 = lVar1 >> 3;
    if (lVar1 < 0x21) {
code_r0x00018071ec08:
      if (1 < lVar1) {
        FUN_18071db90(param_1,param_2,param_4,0);
      }
      return;
    }
    if (param_3 < 1) {
      if (0x20 < lVar1) {
        if (8 < (longlong)(param_2 - param_1 & 0xfffffffffffffff8U)) {
          FUN_18071e150(param_1,param_2,param_4,0,0);
        }
        FUN_18071ec80(param_1,param_2,param_4);
        return;
      }
      goto code_r0x00018071ec08;
    }
    FUN_18071ee30(&lStack_18,param_1,param_2,param_4);
    lVar1 = lStack_10;
    param_3 = param_3 / 2 + (param_3 / 2) / 2;
    if ((longlong)(lStack_18 - param_1 & 0xfffffffffffffff8U) <
        (longlong)(param_2 - lStack_10 & 0xfffffffffffffff8U)) {
      FUN_18071eb30(param_1,lStack_18,param_3,param_4);
      param_1 = lVar1;
    }
    else {
      FUN_18071eb30(lStack_10,param_2,param_3,param_4);
      param_2 = lStack_18;
    }
    lVar1 = param_2 - param_1;
  } while( true );
}

