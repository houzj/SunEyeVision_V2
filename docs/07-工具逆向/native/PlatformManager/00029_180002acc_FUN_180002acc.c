
longlong FUN_180002acc(longlong *param_1,longlong param_2,undefined8 param_3,undefined8 param_4,
                      undefined4 param_5,longlong param_6)

{
  longlong lVar1;
  longlong lVar2;
  
  lVar2 = 0;
  if ((param_1 == (longlong *)0x0) || (param_2 == 0)) {
    lVar2 = 0xcb020001;
  }
  else {
    lVar1 = lVar2;
    if (param_6 != 0) {
      lVar1 = param_6;
    }
    lVar1 = func_0x0001807460a0(param_4,0,param_2,param_3,param_5,lVar1);
    *param_1 = lVar1;
    if (lVar1 == 0) {
      lVar2 = 0xcb021000;
    }
  }
  return lVar2;
}

