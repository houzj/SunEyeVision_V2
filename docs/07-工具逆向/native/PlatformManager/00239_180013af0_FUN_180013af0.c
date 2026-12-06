
ulonglong FUN_180013af0(undefined8 param_1,undefined4 param_2,longlong param_3,uint *param_4,
                       int param_5,int *param_6)

{
  uint uVar1;
  int iVar2;
  uint uVar3;
  uint uVar4;
  ulonglong uVar5;
  undefined8 uStack_38;
  undefined8 uStack_30;
  undefined8 auStack_28 [2];
  
  if (param_5 == 1) {
    if (*param_6 != 1) {
      return 0xf;
    }
  }
  else if (param_5 != 0) {
    return 0x12;
  }
  uVar5 = FUN_180012f40(&uStack_38,auStack_28,&uStack_30,0);
  if ((int)uVar5 != 0) {
    return uVar5;
  }
  uVar1 = (*pcRam0000000180853630)(uStack_38,param_1,param_2);
  uVar5 = (ulonglong)uVar1;
  if (uVar1 == 0) {
    iVar2 = (*pcRam00000001808535e8)(*(undefined8 *)(param_6 + 6),uStack_38);
    if (iVar2 == -1) {
      uVar5 = 0x16;
    }
    else {
      if (param_5 == 1) {
        uVar1 = (*pcRam00000001808536d0)
                          (uStack_38,*(undefined8 *)(param_6 + 0xe),*(undefined8 *)(param_6 + 8),
                           auStack_28[0]);
        uVar5 = (ulonglong)uVar1;
        if (uVar1 != 0) goto code_r0x000180013cc4;
        uVar1 = (*pcRam00000001808536d0)
                          (uStack_38,*(undefined8 *)(param_6 + 0x10),*(undefined8 *)(param_6 + 10),
                           uStack_30);
        uVar5 = (ulonglong)uVar1;
        if (uVar1 != 0) goto code_r0x000180013cc4;
        uVar1 = (*pcRam0000000180853648)(auStack_28[0],uStack_30,uStack_38);
        uVar5 = (ulonglong)uVar1;
        if (uVar1 != 0) goto code_r0x000180013cc4;
        uVar1 = (*pcRam0000000180853698)
                          (uStack_38,*(undefined8 *)(param_6 + 0xc),*(undefined8 *)(param_6 + 8),
                           uStack_38);
        uVar5 = (ulonglong)uVar1;
        if (uVar1 != 0) goto code_r0x000180013cc4;
        uVar1 = (*pcRam0000000180853658)(uStack_38,*(undefined8 *)(param_6 + 10),uStack_38);
        uVar5 = (ulonglong)uVar1;
        if (uVar1 != 0) goto code_r0x000180013cc4;
        uVar1 = (*pcRam0000000180853638)(uStack_38,uStack_30,uStack_38);
      }
      else {
        uVar1 = (*pcRam00000001808536d0)
                          (uStack_38,*(undefined8 *)(param_6 + 2),*(undefined8 *)(param_6 + 6),
                           uStack_38);
      }
      uVar5 = (ulonglong)uVar1;
      if (uVar1 == 0) {
        uVar1 = (*pcRam0000000180853620)(*(undefined8 *)(param_6 + 6));
        if (*param_4 < uVar1) {
          *param_4 = uVar1;
          uVar5 = 6;
        }
        else {
          uVar3 = (*pcRam0000000180853620)(uStack_38);
          uVar4 = (*pcRam0000000180853620)(*(undefined8 *)(param_6 + 6));
          if (uVar4 < uVar3) {
            uVar5 = 1;
          }
          else {
            *param_4 = uVar1;
            FUN_1800172d0(param_3,uVar1);
            iVar2 = (*pcRam0000000180853620)(uStack_38);
            uVar1 = (*pcRam0000000180853628)(uStack_38,(ulonglong)(uVar1 - iVar2) + param_3);
            uVar5 = (ulonglong)uVar1;
          }
        }
      }
    }
  }
code_r0x000180013cc4:
  FUN_180012fb4(uStack_38,auStack_28[0],uStack_30,0);
  return uVar5;
}

