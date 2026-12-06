
undefined2 * FUN_180583580(undefined2 *param_1,longlong param_2,longlong param_3)

{
  ulonglong uVar1;
  undefined8 uVar2;
  
  uVar1 = *(ulonglong *)(param_3 + 0x10);
  if ((*(longlong *)(param_2 + 0x18) - *(ulonglong *)(param_2 + 0x10) < uVar1) &&
     (*(ulonglong *)(param_2 + 0x10) <= *(longlong *)(param_3 + 0x18) - uVar1)) {
    uVar2 = FUN_180582d60(param_3,uVar1,param_2,0,0xffffffffffffffff);
  }
  else {
    uVar2 = FUN_180582ad0(param_2,param_3,0,0xffffffffffffffff);
  }
  *(undefined8 *)(param_1 + 0xc) = 7;
  *(undefined8 *)(param_1 + 8) = 0;
  *param_1 = 0;
  FUN_180582320(param_1,uVar2);
  return param_1;
}

