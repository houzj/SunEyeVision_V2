
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180014320(undefined8 param_1,int param_2,undefined8 param_3,int param_4,int param_5,
                  int param_6,undefined4 param_7,undefined4 *param_8,int *param_9)

{
  int iVar1;
  uint uVar2;
  int iVar3;
  longlong lVar4;
  ulonglong uVar5;
  longlong lVar6;
  undefined1 auStack_1e8 [32];
  ulonglong uStack_1c8;
  int *piStack_1c0;
  undefined8 *puStack_1b8;
  undefined4 *puStack_1b0;
  int iStack_1a8;
  int iStack_1a4;
  int aiStack_1a0 [2];
  undefined8 uStack_198;
  undefined4 *puStack_190;
  undefined8 auStack_188 [2];
  undefined4 auStack_178 [2];
  undefined4 *puStack_170;
  undefined8 uStack_168;
  undefined4 uStack_140;
  longlong lStack_138;
  int iStack_130;
  undefined4 uStack_12c;
  undefined4 auStack_108 [2];
  undefined1 *puStack_100;
  undefined8 uStack_f8;
  undefined4 uStack_d0;
  undefined8 uStack_c8;
  undefined8 uStack_c0;
  undefined1 auStack_98 [64];
  ulonglong uStack_58;
  
  uStack_58 = _DAT_1808559e0 ^ (ulonglong)auStack_1e8;
  *param_8 = 0;
  puStack_190 = param_8;
  uStack_198 = param_3;
  auStack_188[0] = param_1;
  if ((param_5 == 1) || ((param_5 == 3 && (iVar1 = func_0x000180009a80(param_6), iVar1 == 0)))) {
    uVar2 = (*pcRam00000001808535f8)(*(undefined8 *)(param_9 + 6));
    iVar1 = (*pcRam0000000180853620)(*(undefined8 *)(param_9 + 6));
    if ((iVar1 == param_2) && (lVar4 = func_0x000180746094(param_2), lVar4 != 0)) {
      piStack_1c0 = param_9;
      uStack_1c8 = uStack_1c8 & 0xffffffff00000000;
      iStack_1a4 = param_2;
      iVar3 = FUN_180013af0(auStack_188[0],param_2,lVar4,&iStack_1a4);
      iVar1 = iStack_1a4;
      if ((iVar3 == 0) && (iStack_1a4 == param_2)) {
        if (param_5 == 3) {
          puStack_1b0 = puStack_190;
          puStack_1b8 = (undefined8 *)CONCAT44(puStack_1b8._4_4_,uVar2);
          piStack_1c0 = (int *)CONCAT44(piStack_1c0._4_4_,param_6);
          uStack_1c8 = CONCAT44(uStack_1c8._4_4_,param_7);
          FUN_180013170(uStack_198,param_4,lVar4,iStack_1a4);
        }
        else {
          lVar6 = (longlong)param_6 * 0x80;
          if (*(int *)(lVar6 + 0x1808525b4) != 0) {
            iStack_1a8 = (((uVar2 & 7) != 0) - 3) + (uVar2 >> 3);
            uVar5 = func_0x000180746094();
            if (uVar5 != 0) {
              puStack_1b8 = auStack_188;
              piStack_1c0 = &iStack_1a8;
              uStack_1c8 = uVar5;
              iVar1 = FUN_1800137bc(lVar4,iVar1,1,uVar2);
              if (iVar1 == 0) {
                puStack_100 = auStack_98;
                puStack_170 = auStack_108;
                auStack_108[0] = 7;
                uStack_f8 = 0x10;
                uStack_d0 = 6;
                uStack_c8 = 0;
                uStack_c0 = 0;
                auStack_178[0] = 0xd;
                uStack_168 = 2;
                uStack_140 = 5;
                uStack_12c = 0;
                uStack_1c8 = CONCAT44(uStack_1c8._4_4_,1);
                lStack_138 = lVar4;
                iStack_130 = param_2;
                iVar1 = FUN_1800043f0(uVar5,iStack_1a8,auStack_178,2);
                if (((iVar1 == 0) && (iVar1 = FUN_180006a50(auStack_178,2,aiStack_1a0), iVar1 == 0))
                   && (aiStack_1a0[0] == iStack_1a8)) {
                  if ((((uint)uStack_f8 == *(uint *)(lVar6 + 0x1808525b4)) &&
                      (iVar1 = FUN_180019990(puStack_100,lVar6 + 0x180852574,
                                             (ulonglong)*(uint *)(lVar6 + 0x1808525b4) << 2),
                      iVar1 == 0)) &&
                     ((iStack_130 == param_4 &&
                      (iVar1 = FUN_180019990(lStack_138,uStack_198,param_4), iVar1 == 0)))) {
                    *puStack_190 = 1;
                  }
                }
              }
              func_0x00018074608e(uVar5);
            }
          }
        }
      }
      func_0x00018074608e(lVar4);
    }
  }
  FUN_180745b60(uStack_58 ^ (ulonglong)auStack_1e8);
  return;
}

