
undefined8 FUN_18000e470(int *param_1,longlong param_2,undefined4 *param_3)

{
  undefined8 uVar1;
  ulonglong uVar2;
  ulonglong uVar3;
  ulonglong uVar4;
  longlong lVar5;
  int aiStack_28 [2];
  int iStack_20;
  longlong lStack_18;
  
  uVar1 = FUN_18000f260(aiStack_28,*param_1);
  if ((int)uVar1 == 0) {
    aiStack_28[0] = *param_1;
    iStack_20 = param_1[2];
    uVar2 = 0;
    lVar5 = (longlong)(aiStack_28[0] + -1);
    if (-1 < aiStack_28[0] + -1) {
      do {
        uVar2 = (ulonglong)*(uint *)(*(longlong *)(param_1 + 4) + lVar5 * 4) | uVar2 << 0x1c;
        if (uVar2 < 3) {
          uVar3 = 0;
        }
        else {
          uVar3 = uVar2 * 0x5555555 >> 0x1c;
          uVar2 = uVar2 + uVar3 * -3;
          if (2 < uVar2) {
            uVar4 = uVar2 / 3;
            uVar2 = uVar2 % 3;
            uVar3 = uVar3 + uVar4;
          }
        }
        *(int *)(lStack_18 + lVar5 * 4) = (int)uVar3;
        lVar5 = lVar5 + -1;
      } while (-1 < lVar5);
    }
    if (param_3 != (undefined4 *)0x0) {
      *param_3 = (int)uVar2;
    }
    if (param_2 != 0) {
      func_0x00018000db28(aiStack_28);
      func_0x00018000e82c(aiStack_28,param_2);
    }
    FUN_18000db54(aiStack_28);
    uVar1 = 0;
  }
  return uVar1;
}

