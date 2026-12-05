
undefined8 FUN_1800054fc(undefined1 *param_1,uint param_2,undefined1 *param_3,uint *param_4)

{
  undefined1 uVar1;
  undefined8 uVar2;
  uint uVar3;
  undefined1 uVar4;
  ulonglong uVar5;
  uint auStack_18 [4];
  
  uVar5 = (ulonglong)param_2;
  uVar2 = func_0x000180006928(uVar5,auStack_18);
  if ((int)uVar2 == 0) {
    if (*param_4 < auStack_18[0]) {
      *param_4 = auStack_18[0];
      uVar2 = 6;
    }
    else {
      uVar3 = 4;
      *param_3 = 4;
      uVar4 = (undefined1)param_2;
      if (param_2 < 0x80) {
        param_3[1] = uVar4;
        uVar3 = 2;
      }
      else if (param_2 < 0x100) {
        param_3[1] = 0x81;
        uVar3 = 3;
        param_3[2] = uVar4;
      }
      else {
        uVar1 = (undefined1)(param_2 >> 8);
        if (param_2 < 0x10000) {
          param_3[1] = 0x82;
          param_3[2] = uVar1;
          param_3[3] = uVar4;
        }
        else {
          if (0xffffff < param_2) {
            return 0x10;
          }
          param_3[1] = 0x83;
          uVar3 = 5;
          param_3[2] = (char)(param_2 >> 0x10);
          param_3[3] = uVar1;
          param_3[4] = uVar4;
        }
      }
      if (param_2 != 0) {
        param_3 = param_3 + (int)uVar3;
        uVar3 = uVar3 + param_2;
        do {
          uVar4 = *param_1;
          param_1 = param_1 + 1;
          *param_3 = uVar4;
          param_3 = param_3 + 1;
          uVar5 = uVar5 - 1;
        } while (uVar5 != 0);
      }
      *param_4 = uVar3;
      uVar2 = 0;
    }
  }
  return uVar2;
}

