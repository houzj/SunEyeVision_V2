
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180013170(undefined8 param_1,undefined4 param_2,byte *param_3,uint param_4,uint param_5,
                  int param_6,uint param_7,undefined4 *param_8)

{
  uint uVar1;
  int iVar2;
  int iVar3;
  byte *pbVar4;
  longlong lVar5;
  longlong lVar6;
  longlong lVar7;
  byte *pbVar8;
  uint uVar9;
  ulonglong uVar10;
  longlong lVar11;
  undefined1 auStack_188 [32];
  int iStack_168;
  uint uStack_158;
  int iStack_154;
  undefined4 uStack_150;
  byte *pbStack_148;
  ulonglong uStack_140;
  ulonglong uStack_138;
  undefined4 *puStack_130;
  undefined8 uStack_128;
  undefined1 auStack_118 [208];
  ulonglong uStack_48;
  
  uStack_48 = _DAT_1808559e0 ^ (ulonglong)auStack_188;
  *param_8 = 0;
  iStack_154 = param_6;
  puStack_130 = param_8;
  uStack_150 = param_2;
  pbStack_148 = param_3;
  uStack_128 = param_1;
  iVar2 = func_0x000180009a80(param_6);
  if (iVar2 == 0) {
    lVar11 = (longlong)param_6 * 0x80;
    uStack_158 = *(uint *)(lVar11 + 0x18085256c);
    uVar9 = (uint)((param_7 & 7) != 0) + (param_7 >> 3);
    if (((param_5 <= uVar9) && (uStack_158 + 2 + param_5 <= uVar9)) && (param_4 == uVar9)) {
      pbVar4 = (byte *)func_0x000180746094(uVar9);
      lVar5 = func_0x000180746094(uVar9);
      lVar6 = func_0x000180746094(uVar9);
      lVar7 = func_0x000180746094(uVar9);
      uVar1 = uStack_158;
      if (pbVar4 != (byte *)0x0) {
        if (((lVar5 != 0) && (lVar6 != 0)) && (lVar7 != 0)) {
          if (pbStack_148[param_4 - 1] == 0xbc) {
            uVar10 = (ulonglong)uStack_158;
            iVar2 = uVar9 - uStack_158;
            uStack_140 = (ulonglong)(iVar2 - 1U);
            FUN_1800182c0(pbVar4,pbStack_148,iVar2 - 1U);
            uStack_138 = uVar10;
            FUN_1800182c0(lVar7,pbStack_148 + ((uVar9 - uVar1) - 1),uVar1);
            uStack_158 = 0xff >> (((char)uVar9 * '\b' - (char)param_7) + 1U & 0x1f);
            if ((*pbStack_148 & ~(byte)uStack_158) == 0) {
              iStack_168 = iVar2 + -1;
              iVar3 = FUN_180012ff0(iStack_154,lVar7,uVar1,lVar5);
              if (iVar3 == 0) {
                if (iVar2 + -1 != 0) {
                  pbVar8 = pbVar4;
                  uVar10 = uStack_140;
                  do {
                    *pbVar8 = *pbVar8 ^ pbVar8[lVar5 - (longlong)pbVar4];
                    pbVar8 = pbVar8 + 1;
                    uVar10 = uVar10 - 1;
                  } while (uVar10 != 0);
                }
                uVar10 = 0;
                *pbVar4 = *pbVar4 & (byte)uStack_158;
                pbVar8 = pbVar4;
                if (iVar2 - param_5 != 2) {
                  do {
                    if (*pbVar8 != 0) goto code_r0x000180013416;
                    uVar9 = (int)uVar10 + 1;
                    uVar10 = (ulonglong)uVar9;
                    pbVar8 = pbVar8 + 1;
                  } while (uVar9 < (iVar2 - param_5) - 2);
                }
                if ((pbVar4[uVar10] == 1) &&
                   (iVar2 = (**(code **)(lVar11 + 0x1808525b8))(auStack_118), iVar2 == 0)) {
                  FUN_1800172d0(lVar5,8);
                  iVar2 = (**(code **)(lVar11 + 0x1808525c0))(auStack_118,lVar5,8);
                  if (((iVar2 == 0) &&
                      (((iVar2 = (**(code **)(lVar11 + 0x1808525c0))
                                           (auStack_118,uStack_128,uStack_150), iVar2 == 0 &&
                        (iVar2 = (**(code **)(lVar11 + 0x1808525c0))
                                           (auStack_118,pbVar4 + ((int)uVar10 + 1),param_5),
                        iVar2 == 0)) &&
                       (iVar2 = (**(code **)(lVar11 + 0x1808525c8))(auStack_118,lVar5), iVar2 == 0))
                      )) && (iVar2 = FUN_180019990(lVar5,lVar7,uStack_138), iVar2 == 0)) {
                    *puStack_130 = 1;
                  }
                }
              }
            }
          }
code_r0x000180013416:
          func_0x00018074608e(lVar7);
          func_0x00018074608e(lVar6);
          func_0x00018074608e(lVar5);
          func_0x00018074608e(pbVar4);
          goto code_r0x000180013475;
        }
        func_0x00018074608e(pbVar4);
      }
      if (lVar5 != 0) {
        func_0x00018074608e(lVar5);
      }
      if (lVar6 != 0) {
        func_0x00018074608e(lVar6);
      }
      if (lVar7 != 0) {
        func_0x00018074608e(lVar7);
      }
    }
  }
code_r0x000180013475:
  FUN_180745b60(uStack_48 ^ (ulonglong)auStack_188);
  return;
}

