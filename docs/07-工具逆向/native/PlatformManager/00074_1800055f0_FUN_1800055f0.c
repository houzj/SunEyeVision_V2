
undefined8 FUN_1800055f0(undefined1 *param_1,uint param_2,undefined1 *param_3,uint *param_4)

{
  undefined1 uVar1;
  undefined1 uVar2;
  undefined8 uVar3;
  ulonglong uVar4;
  uint uVar5;
  uint auStack_18 [4];
  
  uVar4 = (ulonglong)param_2;
  uVar3 = FUN_1800069cc(param_1,param_2,auStack_18);
  if ((int)uVar3 == 0) {
    if (*param_4 < auStack_18[0]) {
      *param_4 = auStack_18[0];
      uVar3 = 6;
    }
    else {
      *param_3 = 0x13;
      uVar2 = (undefined1)param_2;
      if (param_2 < 0x80) {
        param_3[1] = uVar2;
        uVar5 = 2;
      }
      else if (param_2 < 0x100) {
        param_3[1] = 0x81;
        uVar5 = 3;
        param_3[2] = uVar2;
      }
      else {
        uVar1 = (undefined1)(param_2 >> 8);
        if (param_2 < 0x10000) {
          param_3[1] = 0x82;
          uVar5 = 4;
          param_3[2] = uVar1;
          param_3[3] = uVar2;
        }
        else {
          if (0xffffff < param_2) {
            return 0x10;
          }
          param_3[1] = 0x83;
          uVar5 = 5;
          param_3[2] = (char)(param_2 >> 0x10);
          param_3[3] = uVar1;
          param_3[4] = uVar2;
        }
      }
      if (param_2 != 0) {
        param_3 = param_3 + (int)uVar5;
        uVar5 = uVar5 + param_2;
        do {
          uVar2 = func_0x000180006968(*param_1);
          param_1 = param_1 + 1;
          *param_3 = uVar2;
          param_3 = param_3 + 1;
          uVar4 = uVar4 - 1;
        } while (uVar4 != 0);
      }
      *param_4 = uVar5;
      uVar3 = 0;
    }
  }
  return uVar3;
}

