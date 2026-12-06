
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1800134a0(undefined8 param_1,undefined4 param_2,uint param_3,int param_4,uint param_5,
                  byte *param_6,uint *param_7)

{
  uint *puVar1;
  int iVar2;
  int iVar3;
  byte *pbVar4;
  longlong lVar5;
  longlong lVar6;
  longlong lVar7;
  byte *pbVar8;
  uint uVar9;
  longlong lVar10;
  uint uVar11;
  ulonglong uVar12;
  undefined1 auStack_188 [32];
  uint uStack_168;
  int iStack_158;
  byte *pbStack_150;
  int iStack_148;
  undefined4 uStack_144;
  undefined8 uStack_140;
  uint *puStack_138;
  undefined1 auStack_128 [208];
  ulonglong uStack_58;
  
  uStack_58 = _DAT_1808559e0 ^ (ulonglong)auStack_188;
  pbStack_150 = param_6;
  puStack_138 = param_7;
  iStack_148 = param_4;
  uStack_144 = param_2;
  uStack_140 = param_1;
  iVar2 = func_0x000180009a80(param_4);
  if (iVar2 == 0) {
    lVar10 = (longlong)param_4 * 0x80;
    iStack_158 = *(int *)(lVar10 + 0x18085256c);
    uVar11 = (uint)((param_5 & 7) != 0) + (param_5 >> 3);
    if ((param_3 <= uVar11) && (param_3 + 2 + iStack_158 <= uVar11)) {
      pbVar4 = (byte *)func_0x000180746094(uVar11);
      lVar5 = func_0x000180746094(uVar11);
      lVar6 = func_0x000180746094(uVar11);
      lVar7 = func_0x000180746094(uVar11);
      if (pbVar4 != (byte *)0x0) {
        if (((lVar5 != 0) && (lVar6 != 0)) && (lVar7 != 0)) {
          if (param_3 != 0) {
            FUN_180016420(lVar6,param_3);
          }
          iVar2 = (**(code **)(lVar10 + 0x1808525b8))(auStack_128);
          if (iVar2 == 0) {
            FUN_1800172d0(pbVar4,8);
            iVar2 = (**(code **)(lVar10 + 0x1808525c0))(auStack_128,pbVar4,8);
            if (((iVar2 == 0) &&
                (iVar2 = (**(code **)(lVar10 + 0x1808525c0))(auStack_128,uStack_140,uStack_144),
                iVar2 == 0)) &&
               ((iVar2 = (**(code **)(lVar10 + 0x1808525c0))(auStack_128,lVar6,param_3), iVar2 == 0
                && (iVar3 = (**(code **)(lVar10 + 0x1808525c8))(auStack_128,lVar7),
                   iVar2 = iStack_158, iVar3 == 0)))) {
              FUN_1800178b0(pbVar4,0,((uVar11 - param_3) - iStack_158) + -2);
              iVar3 = (uVar11 - param_3) - iVar2;
              pbVar4[iVar3 - 2] = 1;
              FUN_1800182c0(pbVar4 + (iVar3 - 1),lVar6,param_3);
              uVar9 = (uVar11 - iVar2) - 1;
              uStack_168 = uVar9;
              iVar2 = FUN_180012ff0(iStack_148,lVar7,iVar2,lVar5);
              puVar1 = puStack_138;
              if (iVar2 == 0) {
                if (uVar9 != 0) {
                  uVar12 = (ulonglong)uVar9;
                  pbVar8 = pbVar4;
                  do {
                    *pbVar8 = *pbVar8 ^ pbVar8[lVar5 - (longlong)pbVar4];
                    pbVar8 = pbVar8 + 1;
                    uVar12 = uVar12 - 1;
                  } while (uVar12 != 0);
                }
                if (uVar11 <= *puStack_138) {
                  FUN_1800182c0(pbStack_150,pbVar4,uVar9);
                  iVar2 = iStack_158;
                  uVar9 = (uVar11 - iStack_158) - 1;
                  FUN_1800182c0(pbStack_150 + uVar9,lVar7,iStack_158);
                  pbStack_150[uVar9 + iVar2] = 0xbc;
                  *pbStack_150 = *pbStack_150 &
                                 (byte)(0xff >> (((char)uVar11 * '\b' - (char)param_5) + 1U & 0x1f))
                  ;
                }
                *puVar1 = uVar11;
              }
            }
          }
          func_0x00018074608e(lVar7);
          func_0x00018074608e(lVar6);
          func_0x00018074608e(lVar5);
          func_0x00018074608e(pbVar4);
          goto code_r0x000180013797;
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
code_r0x000180013797:
  FUN_180745b60(uStack_58 ^ (ulonglong)auStack_188);
  return;
}

