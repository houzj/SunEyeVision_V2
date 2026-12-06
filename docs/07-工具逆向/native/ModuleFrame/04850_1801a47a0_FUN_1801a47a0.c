
undefined8 FUN_1801a47a0(longlong *param_1,longlong param_2)

{
  undefined8 uVar1;
  
  uVar1 = (**(code **)(*param_1 + 0x18))();
  if (param_2 != 0) {
    FUN_1801a3ef0(param_2,uVar1);
  }
  return uVar1;
}

