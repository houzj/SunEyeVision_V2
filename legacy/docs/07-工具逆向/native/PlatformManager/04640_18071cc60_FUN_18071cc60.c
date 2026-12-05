
longlong FUN_18071cc60(longlong param_1,longlong param_2,longlong param_3,longlong param_4,
                      longlong param_5,longlong param_6)

{
  longlong lVar1;
  undefined8 uStack_68;
  undefined8 uStack_60;
  undefined8 uStack_58;
  undefined8 uStack_50;
  undefined8 uStack_48;
  longlong alStack_40 [5];
  
  if ((param_4 == 0) || (param_5 == 0)) {
    param_3 = param_1 + param_5 * 8;
  }
  else if ((param_5 < param_4) || (lVar1 = FUN_1807276a0(param_6), lVar1 < param_4)) {
    lVar1 = FUN_1807276a0(param_6);
    if (lVar1 < param_5) {
      param_3 = FUN_18071f8c0(param_1,param_2,param_3);
    }
    else {
      uStack_68 = 0;
      uStack_60 = 0;
      uStack_58 = 0;
      uStack_50 = 0;
      (*(undefined8 **)(param_6 + 0x20))[1] = **(undefined8 **)(param_6 + 0x20);
      uStack_48 = *(undefined8 *)(param_6 + 0x20);
      FUN_18071e810(alStack_40,param_2,param_3,&uStack_68);
      if (alStack_40[0] != 0) {
        func_0x000180745cac();
      }
      memmove(param_3 + (param_2 - param_1 >> 3) * -8,param_1);
      lVar1 = **(longlong **)(param_6 + 0x20);
      param_3 = ((*(longlong **)(param_6 + 0x20))[1] - lVar1 >> 3) * 8;
      memmove(param_1,lVar1,param_3);
      param_3 = param_3 + param_1;
    }
  }
  else {
    uStack_68 = 0;
    uStack_60 = 0;
    uStack_58 = 0;
    uStack_50 = 0;
    (*(undefined8 **)(param_6 + 0x20))[1] = **(undefined8 **)(param_6 + 0x20);
    uStack_48 = *(undefined8 *)(param_6 + 0x20);
    FUN_18071e810(alStack_40,param_1,param_2,&uStack_68);
    if (alStack_40[0] != 0) {
      func_0x000180745cac();
    }
    FUN_18071e7d0(param_2,param_3,param_1);
    param_3 = param_3 + ((*(longlong **)(param_6 + 0x20))[1] - **(longlong **)(param_6 + 0x20) >> 3)
                        * -8;
    memmove(param_3);
  }
  return param_3;
}

