
undefined8 FUN_180105ae0(undefined8 param_1,longlong *param_2)

{
  longlong lVar1;
  longlong lVar2;
  undefined8 uVar3;
  
  lVar1 = param_2[0xd];
  lVar2 = (**(code **)(*param_2 + 0x30))(param_2);
  if (lVar2 == 0) {
    uVar3 = FUN_1801022b0(param_2 + 3);
  }
  else {
    uVar3 = 0;
  }
  FUN_180105470(param_1,uVar3,(char)lVar1);
  return 1;
}

