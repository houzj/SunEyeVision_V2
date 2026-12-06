
undefined8 FUN_180105be0(undefined8 param_1,longlong *param_2)

{
  longlong lVar1;
  undefined8 uVar2;
  
  lVar1 = (**(code **)(*param_2 + 0x30))(param_2);
  if (lVar1 == 0) {
    uVar2 = FUN_1801022b0(param_2 + 3);
  }
  else {
    uVar2 = 0;
  }
  FUN_180105880(param_1,uVar2);
  return 1;
}

