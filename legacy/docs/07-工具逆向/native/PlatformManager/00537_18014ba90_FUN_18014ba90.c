
void FUN_18014ba90(undefined8 param_1,longlong param_2,undefined4 *param_3)

{
  undefined4 uStack_18;
  undefined4 uStack_14;
  undefined4 uStack_10;
  undefined4 uStack_c;
  
  FUN_18014b8d8(param_2);
  *(uint *)(param_2 + 0x38) = *(uint *)(param_2 + 0x38) & 0xffff7fff;
  func_0x00018014d458(param_2);
  FUN_180148670(param_1,1);
  uStack_18 = *param_3;
  uStack_14 = param_3[1];
  uStack_10 = param_3[2];
  uStack_c = param_3[3];
  if (*(code **)(param_2 + 0x58) == (code *)0x0) {
    (**(code **)(param_2 + 0x50))(param_2,0xffffffffffffffff,&uStack_18);
  }
  else {
    (**(code **)(param_2 + 0x58))(param_2,0xffffffffffffffff,&uStack_18,0);
  }
  return;
}

