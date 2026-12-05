
ulonglong FUN_18000f30c(undefined8 param_1,int *param_2,undefined8 param_3)

{
  uint uVar1;
  int iVar2;
  ulonglong uVar3;
  int *piVar4;
  int *piVar5;
  int *piVar6;
  bool bVar7;
  int aiStack_d8 [4];
  byte *pbStack_c8;
  int aiStack_c0 [4];
  byte *pbStack_b0;
  int aiStack_a8 [4];
  byte *pbStack_98;
  int aiStack_90 [4];
  byte *pbStack_80;
  int aiStack_78 [4];
  byte *pbStack_68;
  int aiStack_60 [4];
  byte *pbStack_50;
  int aiStack_48 [4];
  byte *pbStack_38;
  int aiStack_30 [4];
  byte *pbStack_20;
  
  if ((param_2[2] == 1) || (*param_2 == 0)) {
    return 0xfffffffd;
  }
  uVar3 = FUN_18000f1e8(aiStack_30,aiStack_48,aiStack_a8,aiStack_c0,aiStack_78,aiStack_60,aiStack_d8
                        ,aiStack_90,0);
  if ((int)uVar3 != 0) {
    return uVar3;
  }
  uVar1 = FUN_18000fd60(param_1,param_2,aiStack_30);
  uVar3 = (ulonglong)uVar1;
  if (uVar1 == 0) {
    uVar1 = FUN_18000dce4(param_2,aiStack_48);
    uVar3 = (ulonglong)uVar1;
    if (uVar1 == 0) {
      if ((((aiStack_30[0] < 1) || ((*pbStack_20 & 1) != 0)) || (aiStack_48[0] < 1)) ||
         ((*pbStack_38 & 1) != 0)) {
        uVar1 = FUN_18000dce4(aiStack_30,aiStack_a8);
        uVar3 = (ulonglong)uVar1;
        if (uVar1 == 0) {
          uVar1 = FUN_18000dce4(aiStack_48,aiStack_c0);
          uVar3 = (ulonglong)uVar1;
          if (uVar1 == 0) {
            FUN_180010e6c(aiStack_78,1);
            FUN_180010e6c(aiStack_90,1);
            do {
              bVar7 = aiStack_a8[0] == 0;
              while ((bVar7 || aiStack_a8[0] < 0 || ((*pbStack_98 & 1) != 0))) {
                while ((0 < aiStack_c0[0] && ((*pbStack_b0 & 1) == 0))) {
                  uVar1 = FUN_18000e264(aiStack_c0,aiStack_c0);
                  uVar3 = (ulonglong)uVar1;
                  if (uVar1 != 0) goto code_r0x00018000f6d8;
                  if (((0 < aiStack_d8[0]) && ((*pbStack_c8 & 1) != 0)) ||
                     ((0 < aiStack_90[0] && ((*pbStack_80 & 1) != 0)))) {
                    uVar1 = FUN_18000d988(aiStack_d8,aiStack_48,aiStack_d8);
                    uVar3 = (ulonglong)uVar1;
                    if (uVar1 != 0) goto code_r0x00018000f6d8;
                    uVar1 = FUN_180010fc4(aiStack_90,aiStack_30,aiStack_90);
                    uVar3 = (ulonglong)uVar1;
                    if (uVar1 != 0) goto code_r0x00018000f6d8;
                  }
                  uVar1 = FUN_18000e264(aiStack_d8,aiStack_d8);
                  uVar3 = (ulonglong)uVar1;
                  if (uVar1 != 0) goto code_r0x00018000f6d8;
                  uVar1 = FUN_18000e264(aiStack_90,aiStack_90);
                  uVar3 = (ulonglong)uVar1;
                  if (uVar1 != 0) goto code_r0x00018000f6d8;
                }
                iVar2 = func_0x00018000dbdc(aiStack_a8,aiStack_c0);
                if (iVar2 == -1) {
                  uVar1 = FUN_180010fc4(aiStack_c0,aiStack_a8,aiStack_c0);
                  uVar3 = (ulonglong)uVar1;
                  if (uVar1 != 0) goto code_r0x00018000f6d8;
                  uVar1 = FUN_180010fc4(aiStack_d8,aiStack_78,aiStack_d8);
                  uVar3 = (ulonglong)uVar1;
                  if (uVar1 != 0) goto code_r0x00018000f6d8;
                  piVar6 = aiStack_90;
                  piVar5 = aiStack_60;
                  piVar4 = aiStack_90;
                }
                else {
                  uVar1 = FUN_180010fc4(aiStack_a8,aiStack_c0,aiStack_a8);
                  uVar3 = (ulonglong)uVar1;
                  if (uVar1 != 0) goto code_r0x00018000f6d8;
                  uVar1 = FUN_180010fc4(aiStack_78,aiStack_d8,aiStack_78);
                  uVar3 = (ulonglong)uVar1;
                  if (uVar1 != 0) goto code_r0x00018000f6d8;
                  piVar6 = aiStack_60;
                  piVar5 = aiStack_90;
                  piVar4 = aiStack_60;
                }
                uVar1 = FUN_180010fc4(piVar4,piVar5,piVar6);
                uVar3 = (ulonglong)uVar1;
                if (uVar1 != 0) goto code_r0x00018000f6d8;
                bVar7 = false;
                if (aiStack_a8[0] == 0) {
                  iVar2 = func_0x00018000dc08(aiStack_c0,1);
                  if (iVar2 == 0) goto code_r0x00018000f688;
                  goto code_r0x00018000f3e5;
                }
              }
              uVar1 = FUN_18000e264(aiStack_a8,aiStack_a8);
              uVar3 = (ulonglong)uVar1;
              if (uVar1 != 0) break;
              if (((0 < aiStack_78[0]) && ((*pbStack_68 & 1) != 0)) ||
                 ((0 < aiStack_60[0] && ((*pbStack_50 & 1) != 0)))) {
                uVar1 = FUN_18000d988(aiStack_78,aiStack_48,aiStack_78);
                uVar3 = (ulonglong)uVar1;
                if (uVar1 != 0) break;
                uVar1 = FUN_180010fc4(aiStack_60,aiStack_30,aiStack_60);
                uVar3 = (ulonglong)uVar1;
                if (uVar1 != 0) break;
              }
              uVar1 = FUN_18000e264(aiStack_78,aiStack_78);
              uVar3 = (ulonglong)uVar1;
              if (uVar1 != 0) break;
              uVar1 = FUN_18000e264(aiStack_60,aiStack_60);
              uVar3 = (ulonglong)uVar1;
            } while (uVar1 == 0);
          }
        }
      }
      else {
code_r0x00018000f3e5:
        uVar3 = 0xfffffffd;
      }
    }
  }
  goto code_r0x00018000f6d8;
  while( true ) {
    uVar1 = FUN_18000d988(aiStack_d8,param_2,aiStack_d8);
    uVar3 = (ulonglong)uVar1;
    if (uVar1 != 0) break;
code_r0x00018000f688:
    iVar2 = func_0x00018000dc08(aiStack_d8,0);
    if (iVar2 != -1) goto code_r0x00018000f6be;
  }
  goto code_r0x00018000f6d8;
  while( true ) {
    uVar1 = FUN_180010fc4(aiStack_d8,param_2,aiStack_d8);
    uVar3 = (ulonglong)uVar1;
    if (uVar1 != 0) break;
code_r0x00018000f6be:
    iVar2 = func_0x00018000dc30(aiStack_d8,param_2);
    if (iVar2 == -1) {
      func_0x00018000e82c(aiStack_d8,param_3);
      uVar3 = 0;
      break;
    }
  }
code_r0x00018000f6d8:
  FUN_18000dba0(aiStack_30,aiStack_48,aiStack_a8,aiStack_c0,aiStack_78,aiStack_60,aiStack_d8,
                aiStack_90,0);
  return uVar3;
}

