
longlong * FUN_1806ffeb0(longlong *param_1,longlong *param_2,longlong param_3,undefined8 param_4)

{
  char cVar1;
  longlong lVar2;
  undefined8 uVar3;
  longlong lStack_60;
  longlong lStack_58;
  longlong lStack_50;
  longlong lStack_48;
  longlong lStack_40;
  longlong lStack_38;
  longlong lStack_30;
  longlong lStack_28;
  undefined8 uStack_20;
  
  FUN_1806faf00(param_1,&lStack_40,param_3,param_4,0xfffffffffffffffe);
  if (lStack_40 == 0) {
    cVar1 = FUN_1806fcf40(param_1,*param_1 + 1);
    uVar3 = uStack_20;
    if (cVar1 != '\0') {
      lVar2 = FUN_1806faf00(param_1,&lStack_40,param_3);
      uVar3 = *(undefined8 *)(lVar2 + 0x20);
    }
    if (param_1[5] == 0) {
      lVar2 = malloc(0x20);
    }
    else {
      lVar2 = FUN_1806f8e70(param_1[5],0x20);
    }
    if (lVar2 != 0) {
      *(undefined4 *)(lVar2 + 8) = 0;
      FUN_1806fa900(lVar2,param_3);
      *(undefined8 *)(lVar2 + 0x10) = *(undefined8 *)(param_3 + 0x10);
    }
    FUN_1806fca60(param_1,&lStack_60,uVar3,lVar2);
    *param_1 = *param_1 + 1;
    *(undefined1 *)(param_2 + 4) = 1;
  }
  else {
    lStack_60 = lStack_40;
    lStack_58 = lStack_38;
    lStack_50 = lStack_30;
    lStack_48 = lStack_28;
    *(undefined1 *)(param_2 + 4) = 0;
  }
  *param_2 = lStack_60;
  param_2[1] = lStack_58;
  param_2[2] = lStack_50;
  param_2[3] = lStack_48;
  return param_2;
}

