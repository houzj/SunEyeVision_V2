
void FUN_18071cb30(longlong param_1,undefined8 param_2,ulonglong param_3,longlong param_4,
                  undefined8 param_5)

{
  longlong lVar1;
  longlong lVar2;
  ulonglong uVar3;
  undefined8 uStack_48;
  undefined8 uStack_40;
  undefined8 uStack_38;
  undefined8 uStack_30;
  undefined8 uStack_28;
  
  lVar2 = param_1;
  if (0x1f < (longlong)param_3) {
    uVar3 = param_3 >> 5;
    lVar1 = param_1;
    do {
      lVar2 = lVar1 + 0x100;
      FUN_18071dd20(lVar1,lVar2,param_5,0);
      uVar3 = uVar3 - 1;
      lVar1 = lVar2;
    } while (uVar3 != 0);
  }
  FUN_18071dd20(lVar2,param_2,param_5,0);
  lVar2 = 0x20;
  if (0x20 < (longlong)param_3) {
    do {
      (*(undefined8 **)(param_4 + 0x20))[1] = **(undefined8 **)(param_4 + 0x20);
      uStack_28 = *(undefined8 *)(param_4 + 0x20);
      uStack_48 = 0;
      uStack_40 = 0;
      uStack_38 = 0;
      uStack_30 = 0;
      FUN_18071cf90(param_1,param_2,&uStack_48,lVar2,param_3,param_5);
      FUN_18071cec0(**(undefined8 **)(param_4 + 0x20),(*(undefined8 **)(param_4 + 0x20))[1],param_1,
                    lVar2 * 2,param_3,param_5);
      lVar2 = lVar2 * 4;
    } while (lVar2 < (longlong)param_3);
  }
  return;
}

