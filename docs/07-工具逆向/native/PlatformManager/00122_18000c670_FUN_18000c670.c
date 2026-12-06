
undefined8 FUN_18000c670(longlong *param_1,longlong param_2,uint param_3)

{
  undefined8 uVar1;
  uint uVar2;
  
  if (*(uint *)(param_1 + 5) < 0x41) {
    while (param_3 != 0) {
      if (((int)param_1[5] == 0) && (0x3f < param_3)) {
        uVar1 = FUN_18000ac4c(param_1,param_2);
        if ((int)uVar1 != 0) {
          return uVar1;
        }
        *param_1 = *param_1 + 0x200;
        param_2 = param_2 + 0x40;
        param_3 = param_3 - 0x40;
      }
      else {
        uVar2 = 0x40 - (int)param_1[5];
        if (param_3 < uVar2) {
          uVar2 = param_3;
        }
        FUN_1800182c0((ulonglong)*(uint *)(param_1 + 5) + 0x2c + (longlong)param_1,param_2,uVar2);
        *(uint *)(param_1 + 5) = (int)param_1[5] + uVar2;
        param_2 = param_2 + (ulonglong)uVar2;
        param_3 = param_3 - uVar2;
        if ((int)param_1[5] == 0x40) {
          uVar1 = FUN_18000ac4c(param_1,(longlong)param_1 + 0x2c);
          if ((int)uVar1 != 0) {
            return uVar1;
          }
          *param_1 = *param_1 + 0x200;
          *(undefined4 *)(param_1 + 5) = 0;
        }
      }
    }
    uVar1 = 0;
  }
  else {
    uVar1 = 0x10;
  }
  return uVar1;
}

