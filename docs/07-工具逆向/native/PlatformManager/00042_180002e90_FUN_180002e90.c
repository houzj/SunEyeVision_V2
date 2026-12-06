
undefined8 FUN_180002e90(longlong param_1,int param_2,uint param_3)

{
  uint uVar1;
  
  if ((((param_1 != 0) || (param_2 != 0)) && (param_3 < 3)) &&
     (uVar1 = func_0x000180002d1c(), uVar1 < 0x80)) {
    if ((*(int *)((longlong)(int)uVar1 * 0x10 + 0x18085d23c) != 2) || (param_3 != 1)) {
      *(uint *)((longlong)(int)uVar1 * 0x10 + 0x18085d23c) = param_3;
    }
    return 0;
  }
  return 0xcb020001;
}

