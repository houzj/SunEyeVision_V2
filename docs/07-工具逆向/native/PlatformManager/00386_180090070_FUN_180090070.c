
undefined4 FUN_180090070(uint param_1,uint param_2)

{
  undefined4 uStack_4;
  
  if (param_1 < param_2) {
    if (param_2 - param_1 < 0x93a81) {
      uStack_4 = 1;
    }
    else {
      uStack_4 = 0;
    }
  }
  else {
    uStack_4 = 2;
  }
  return uStack_4;
}

