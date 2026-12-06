
undefined8 FUN_18000d964(longlong param_1,longlong param_2)

{
  undefined8 uVar1;
  
  if ((param_1 != param_2) && (uVar1 = FUN_18000dce4(), (int)uVar1 != 0)) {
    return uVar1;
  }
  *(undefined4 *)(param_2 + 8) = 0;
  return 0;
}

