
undefined4 FUN_1800900d0(uint param_1,uint param_2,uint param_3)

{
  undefined4 uStack_4;
  
  if ((param_2 == 0) && (param_3 != 0)) {
    uStack_4 = 0;
  }
  else if (param_1 < param_2) {
    uStack_4 = 2;
  }
  else if (param_1 - param_2 < param_3) {
    if ((param_1 - param_2) + 0x93a80 < param_3) {
      uStack_4 = 0;
    }
    else {
      uStack_4 = 1;
    }
  }
  else {
    uStack_4 = 2;
  }
  return uStack_4;
}

