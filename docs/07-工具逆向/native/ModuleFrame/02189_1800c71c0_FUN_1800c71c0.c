
longlong FUN_1800c71c0(longlong param_1,longlong param_2,longlong param_3)

{
  longlong lVar1;
  longlong lVar2;
  
  if (param_1 != param_2) {
    param_1 = param_1 - param_3;
    lVar2 = param_3 + 0x20;
    do {
      lVar1 = param_1 + -0x20 + lVar2;
      if (param_3 != lVar1) {
        FUN_180006470(param_3,lVar1,0,0xffffffffffffffff);
      }
      if (lVar2 != param_1 + lVar2) {
        FUN_180006470(lVar2,param_1 + lVar2,0,0xffffffffffffffff);
      }
      lVar2 = lVar2 + 0x40;
      param_3 = param_3 + 0x40;
    } while (param_1 + -0x20 + lVar2 != param_2);
  }
  return param_3;
}

