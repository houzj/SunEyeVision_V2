
undefined8 FUN_180002fe0(longlong param_1)

{
  undefined8 uVar1;
  
  if (param_1 == 0) {
    return 0xcb020001;
  }
  uVar1 = FUN_180002e58(param_1,0);
  if ((int)uVar1 == 0) {
    uVar1 = FUN_180002b38(param_1);
  }
  return uVar1;
}

