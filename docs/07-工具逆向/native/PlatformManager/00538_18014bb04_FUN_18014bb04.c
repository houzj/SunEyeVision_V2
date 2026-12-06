
void FUN_18014bb04(undefined8 param_1,longlong param_2,undefined4 param_3,undefined4 *param_4)

{
  undefined4 uStack_18;
  undefined4 uStack_14;
  undefined4 uStack_10;
  undefined4 uStack_c;
  
  FUN_18014b8d8(param_2);
  func_0x00018014d458(param_2);
  FUN_180148494(param_1,param_3);
  uStack_18 = *param_4;
  uStack_14 = param_4[1];
  uStack_10 = param_4[2];
  uStack_c = param_4[3];
  if (*(code **)(param_2 + 0x58) == (code *)0x0) {
    (**(code **)(param_2 + 0x50))(param_2,0xffffffffffffffff,&uStack_18);
  }
  else {
    (**(code **)(param_2 + 0x58))(param_2,0xffffffffffffffff,&uStack_18,0);
  }
  return;
}

