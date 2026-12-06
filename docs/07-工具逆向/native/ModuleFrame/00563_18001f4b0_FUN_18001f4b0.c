
undefined1 * FUN_18001f4b0(undefined1 *param_1,longlong param_2,longlong param_3)

{
  undefined8 uVar1;
  
  if ((*(longlong *)(param_2 + 0x18) - *(ulonglong *)(param_2 + 0x10) <
       *(ulonglong *)(param_3 + 0x10)) &&
     (*(ulonglong *)(param_2 + 0x10) <=
      *(longlong *)(param_3 + 0x18) - *(ulonglong *)(param_3 + 0x10))) {
    uVar1 = FUN_18001f330(param_3,0,param_2,0,0xffffffffffffffff);
  }
  else {
    uVar1 = FUN_18001f7a0(param_2,param_3,0,0xffffffffffffffff);
  }
  *(undefined8 *)(param_1 + 0x18) = 0xf;
  *(undefined8 *)(param_1 + 0x10) = 0;
  *param_1 = 0;
  FUN_18001f540(param_1,uVar1);
  return param_1;
}

