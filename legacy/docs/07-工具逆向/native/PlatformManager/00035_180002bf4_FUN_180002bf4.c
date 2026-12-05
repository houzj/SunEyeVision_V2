
undefined4 FUN_180002bf4(longlong *param_1,undefined8 param_2,undefined8 param_3)

{
  undefined4 uVar1;
  longlong lVar2;
  
  if (param_1 == (longlong *)0x0) {
    uVar1 = 0xcb020001;
  }
  else {
    lVar2 = CreateSemaphoreA(0,param_2,param_3,0);
    *param_1 = lVar2;
    uVar1 = 0;
    if (lVar2 == 0) {
      uVar1 = 0xcb021000;
    }
  }
  return uVar1;
}

