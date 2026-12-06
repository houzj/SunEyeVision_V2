
undefined8 FUN_180198180(longlong param_1,longlong param_2,longlong param_3)

{
  undefined8 uVar1;
  
  if (*(int *)(*(int *)(param_1 + 0x2c) + param_2 +
              (longlong)
              (int)((param_3 - *(longlong *)(*(longlong *)(param_3 + 0x10) + 0x40)) / 0x30) * 4) ==
      0) {
    return 0;
  }
  uVar1 = FUN_180183840(*(undefined8 *)(param_1 + 8));
  return uVar1;
}

