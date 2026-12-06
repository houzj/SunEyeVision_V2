
ulonglong FUN_1800140fc(undefined8 param_1,undefined4 param_2,undefined8 param_3,uint *param_4,
                       uint param_5,int param_6,undefined4 param_7,longlong param_8)

{
  int iVar1;
  longlong lVar2;
  undefined4 uVar3;
  uint uVar4;
  uint uVar5;
  ulonglong uVar6;
  longlong lVar7;
  undefined8 in_stack_fffffffffffffec8;
  undefined8 uVar8;
  undefined4 uVar9;
  undefined4 auStack_118 [4];
  undefined4 auStack_108 [2];
  longlong lStack_100;
  int iStack_f8;
  undefined4 uStack_f4;
  undefined4 uStack_d0;
  undefined8 uStack_c8;
  undefined8 uStack_c0;
  undefined4 auStack_98 [2];
  undefined4 *puStack_90;
  undefined8 uStack_88;
  undefined4 uStack_60;
  undefined8 uStack_58;
  undefined4 uStack_50;
  undefined4 uStack_4c;
  
  iVar1 = param_6;
  uVar5 = param_5;
  uVar9 = (undefined4)((ulonglong)in_stack_fffffffffffffec8 >> 0x20);
  lVar7 = (longlong)param_6;
  if (param_5 != 1) {
    if (param_5 != 3) {
      return 0x18;
    }
    uVar6 = func_0x000180009a80(param_6);
    if ((int)uVar6 != 0) {
      return uVar6;
    }
  }
  lVar2 = param_8;
  uVar3 = (*pcRam00000001808535f8)(*(undefined8 *)(param_8 + 0x18));
  uVar4 = (*pcRam0000000180853620)(*(undefined8 *)(lVar2 + 0x18));
  if (*param_4 < uVar4) {
    *param_4 = uVar4;
    return 6;
  }
  if (uVar5 == 3) {
    uVar8 = CONCAT44(uVar9,uVar3);
    param_5 = *param_4;
    uVar6 = FUN_1800134a0(param_1,param_2,param_7,iVar1,uVar8,param_3,&param_5);
    uVar9 = (undefined4)((ulonglong)uVar8 >> 0x20);
    if ((int)uVar6 != 0) {
      return uVar6;
    }
code_r0x0001800142dc:
    uVar6 = FUN_180013af0(param_3,param_5,param_3,param_4,CONCAT44(uVar9,1),lVar2);
  }
  else {
    iStack_f8 = *(int *)(lVar7 * 0x80 + 0x1808525b4);
    if (iStack_f8 == 0) {
      return 0x10;
    }
    lStack_100 = lVar7 * 0x80 + 0x180852574;
    puStack_90 = auStack_108;
    auStack_108[0] = 7;
    uStack_f4 = 0;
    uStack_d0 = 6;
    uStack_c8 = 0;
    uStack_c0 = 0;
    auStack_98[0] = 0xd;
    uStack_88 = 2;
    uStack_60 = 5;
    uStack_4c = 0;
    uStack_58 = param_1;
    uStack_50 = param_2;
    auStack_118[0] = (*pcRam0000000180853620)(*(undefined8 *)(lVar2 + 0x18));
    lVar7 = func_0x000180746094(auStack_118[0]);
    if (lVar7 == 0) {
      return 0xd;
    }
    uVar5 = FUN_1800056f4(auStack_98,2,lVar7,auStack_118,CONCAT44(uVar9,0xd));
    if (uVar5 == 0) {
      param_5 = *param_4;
      uVar8 = param_3;
      uVar5 = FUN_1800138c0(lVar7,auStack_118[0],1,uVar3,param_3,&param_5);
      uVar9 = (undefined4)((ulonglong)uVar8 >> 0x20);
      if (uVar5 == 0) {
        func_0x00018074608e(lVar7);
        goto code_r0x0001800142dc;
      }
    }
    uVar6 = (ulonglong)uVar5;
    func_0x00018074608e(lVar7);
  }
  return uVar6;
}

