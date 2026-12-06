
undefined8 FUN_1801e5c50(undefined4 *param_1,uint param_2,undefined4 *param_3)

{
  undefined8 uVar1;
  undefined4 local_18;
  undefined4 uStack_14;
  undefined4 uStack_10;
  undefined4 uStack_c;
  
  local_18 = *param_1;
  uStack_14 = param_1[1];
  uStack_10 = param_1[2];
  uStack_c = param_1[3];
  uVar1 = FUN_1801e47a0(&local_18,0);
  if ((int)uVar1 == 0) {
    if (param_2 < 3) {
      if (param_2 != 0) {
        return 0x81;
      }
      local_18 = *param_1;
      uStack_14 = param_1[1];
      uStack_10 = param_1[2];
      uStack_c = param_1[3];
      uVar1 = FUN_1801e7bd0(&local_18,0,*param_3);
      return uVar1;
    }
    uVar1 = 0x16;
  }
  return uVar1;
}

