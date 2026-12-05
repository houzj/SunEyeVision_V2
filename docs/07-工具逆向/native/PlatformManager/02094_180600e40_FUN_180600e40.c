
undefined4 * FUN_180600e40(undefined4 *param_1,undefined8 param_2)

{
  longlong lVar1;
  undefined4 uVar2;
  undefined4 uVar3;
  undefined4 uVar4;
  undefined4 *puVar5;
  undefined1 auStack_70 [24];
  undefined8 uStack_58;
  undefined8 uStack_50;
  undefined8 uStack_48;
  undefined8 uStack_40;
  undefined8 uStack_38;
  undefined8 uStack_30;
  undefined4 uStack_28;
  undefined8 uStack_20;
  undefined4 uStack_18;
  
  uStack_58 = *(undefined8 *)(param_1 + 8);
  uStack_50 = 0;
  uStack_48 = 0;
  uStack_40 = 0;
  uStack_38 = 0;
  uStack_30 = 0x100;
  uStack_28 = 0;
  uStack_20 = 0;
  uStack_18 = 2;
  puVar5 = (undefined4 *)FUN_180600f10(&uStack_58,auStack_70,param_2,param_1,0xfffffffffffffffe);
  uVar2 = puVar5[1];
  uVar3 = puVar5[2];
  uVar4 = puVar5[3];
  param_1[0x14] = *puVar5;
  param_1[0x15] = uVar2;
  param_1[0x16] = uVar3;
  param_1[0x17] = uVar4;
  if (param_1[0x14] == 0) {
    lVar1 = *(longlong *)(param_1 + 0xe);
    puVar5 = (undefined4 *)(lVar1 + -0x10);
    *(undefined4 **)(param_1 + 0xe) = puVar5;
    if (param_1 != puVar5) {
      func_0x000180571040(param_1);
      uVar2 = *(undefined4 *)(lVar1 + -0xc);
      uVar3 = *(undefined4 *)(lVar1 + -8);
      uVar4 = *(undefined4 *)(lVar1 + -4);
      *param_1 = *puVar5;
      param_1[1] = uVar2;
      param_1[2] = uVar3;
      param_1[3] = uVar4;
      *(undefined2 *)(lVar1 + -2) = 0;
    }
  }
  FUN_1805fbf70(param_1);
  free(uStack_48);
  __3_YAXPEAX_Z(uStack_50);
  return param_1;
}

