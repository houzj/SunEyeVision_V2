
longlong FUN_1801a9530(undefined8 param_1,longlong param_2,longlong param_3)

{
  undefined8 uVar1;
  
  if (param_3 == param_2) {
    return *(longlong *)(param_3 + 0x18);
  }
  uVar1 = FUN_1801a9530(param_1,param_2,*(undefined8 *)(param_3 + 0x18));
  *(undefined8 *)(param_3 + 0x18) = uVar1;
  return param_3;
}

