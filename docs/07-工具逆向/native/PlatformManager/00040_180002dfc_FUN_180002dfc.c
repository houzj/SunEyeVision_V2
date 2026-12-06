
undefined8 FUN_180002dfc(undefined8 param_1,undefined4 param_2,uint *param_3)

{
  uint uVar1;
  undefined8 uVar2;
  longlong lVar3;
  
  uVar1 = func_0x000180002d1c(0,0);
  if (uVar1 < 0x80) {
    lVar3 = (longlong)(int)uVar1;
    *(undefined8 *)(lVar3 * 0x10 + 0x18085d230) = param_1;
    *(undefined4 *)(lVar3 * 0x10 + 0x18085d238) = param_2;
    *(undefined4 *)(lVar3 * 0x10 + 0x18085d23c) = 0;
    if (param_3 != (uint *)0x0) {
      *param_3 = uVar1;
    }
    uVar2 = 0;
  }
  else {
    uVar2 = 0xcb021008;
  }
  return uVar2;
}

