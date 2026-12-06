
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180720340(longlong param_1,undefined8 param_2,undefined8 *param_3)

{
  char *pcVar1;
  char cVar2;
  uint uVar3;
  uint uVar4;
  undefined8 uVar5;
  undefined8 *puVar6;
  ulonglong uVar7;
  ulonglong uVar8;
  ulonglong uVar10;
  undefined1 auStack_158 [32];
  undefined8 uStack_138;
  undefined1 uStack_130;
  undefined7 uStack_12f;
  undefined8 uStack_120;
  ulonglong uStack_118;
  undefined1 uStack_110;
  undefined7 uStack_10f;
  undefined8 uStack_100;
  ulonglong uStack_f8;
  undefined1 uStack_f0;
  undefined7 uStack_ef;
  undefined8 uStack_e0;
  ulonglong uStack_d8;
  undefined1 uStack_d0;
  undefined7 uStack_cf;
  undefined8 uStack_c0;
  ulonglong uStack_b8;
  undefined1 uStack_b0;
  undefined7 uStack_af;
  undefined8 uStack_a0;
  ulonglong uStack_98;
  undefined1 uStack_90;
  undefined7 uStack_8f;
  undefined8 uStack_80;
  ulonglong uStack_78;
  undefined1 uStack_70;
  undefined7 uStack_6f;
  undefined8 uStack_60;
  ulonglong uStack_58;
  undefined8 auStack_50 [3];
  ulonglong uStack_38;
  ulonglong uStack_30;
  ulonglong uVar9;
  
  uStack_138 = 0xfffffffffffffffe;
  uStack_30 = _DAT_1808559e0 ^ (ulonglong)auStack_158;
  uStack_98 = 0xf;
  uVar8 = 0;
  uStack_a0 = 0;
  uStack_b0 = 0;
  uStack_d8 = 0xf;
  uStack_e0 = 0;
  uStack_f0 = 0;
  uStack_b8 = 0xf;
  uStack_c0 = 0;
  uStack_d0 = 0;
  cVar2 = FUN_180722e40(param_1,&uStack_b0);
  if (cVar2 != '\0') {
    uStack_118 = 0xf;
    uStack_120 = 0;
    uStack_130 = 0;
    FUN_180577de0(&uStack_130,&UNK_1807cfcb0,1);
    cVar2 = FUN_1807201d0(param_1,&uStack_130);
    if (0xf < uStack_118) {
      func_0x000180745cac(CONCAT71(uStack_12f,uStack_130));
    }
    if ((cVar2 != '\0') && (cVar2 = FUN_180722e40(param_1,&uStack_f0), cVar2 != '\0')) {
      uStack_118 = 0xf;
      uStack_120 = 0;
      uStack_130 = 0;
      FUN_180577de0(&uStack_130,&UNK_1807cfcb0,1);
      cVar2 = FUN_1807201d0(param_1,&uStack_130);
      if (0xf < uStack_118) {
        func_0x000180745cac(CONCAT71(uStack_12f,uStack_130));
      }
      if ((cVar2 != '\0') && (cVar2 = FUN_180722e40(param_1,&uStack_d0), cVar2 != '\0')) {
        uStack_118 = 0xf;
        uStack_120 = 0;
        uStack_130 = 0;
        FUN_180577de0(&uStack_130,&UNK_1807cfb78,1);
        cVar2 = FUN_1807201d0(param_1,&uStack_130);
        if (0xf < uStack_118) {
          func_0x000180745cac(CONCAT71(uStack_12f,uStack_130));
        }
        if ((cVar2 != '\0') && (cVar2 = FUN_180722c20(param_1,param_2), cVar2 != '\0')) {
          uVar5 = FUN_180583670(auStack_50,&uStack_b0,&UNK_1807cfcb0);
          uVar5 = FUN_1806c0350(&uStack_110,uVar5,&uStack_f0);
          uVar5 = FUN_180583260(&uStack_70,uVar5,&UNK_1807cfcb0);
          uVar5 = FUN_1806c0350(&uStack_90,uVar5,&uStack_d0);
          uVar5 = FUN_180583260(&uStack_130,uVar5,&UNK_1807cfb78);
          FUN_1805814e0(param_3,uVar5);
          if (0xf < uStack_118) {
            func_0x000180745cac(CONCAT71(uStack_12f,uStack_130));
          }
          uStack_118 = 0xf;
          uStack_120 = 0;
          uStack_130 = 0;
          if (0xf < uStack_78) {
            func_0x000180745cac(CONCAT71(uStack_8f,uStack_90));
          }
          uStack_78 = 0xf;
          uStack_80 = 0;
          uStack_90 = 0;
          if (0xf < uStack_58) {
            func_0x000180745cac(CONCAT71(uStack_6f,uStack_70));
          }
          uStack_58 = 0xf;
          uStack_60 = 0;
          uStack_70 = 0;
          if (0xf < uStack_f8) {
            func_0x000180745cac(CONCAT71(uStack_10f,uStack_110));
          }
          uStack_f8 = 0xf;
          uStack_100 = 0;
          uStack_110 = 0;
          if (0xf < uStack_38) {
            func_0x000180745cac(auStack_50[0]);
          }
          uVar9 = uVar8;
          if (UNK_180772c18 != '\0') {
            uVar7 = 0xffffffffffffffff;
            do {
              pcVar1 = &UNK_180772c19 + uVar7;
              uVar9 = uVar7 + 1;
              uVar7 = uVar7 + 1;
            } while (*pcVar1 != '\0');
          }
          uVar7 = param_3[2];
          puVar6 = param_3;
          if (0xf < (ulonglong)param_3[3]) {
            puVar6 = (undefined8 *)*param_3;
          }
          uVar10 = uVar9;
          if (uVar7 < uVar9) {
            uVar10 = uVar7;
          }
          uVar4 = 0;
          uVar3 = uVar4;
          if (uVar10 != 0) {
            uVar3 = func_0x00018074660a(puVar6);
          }
          if (uVar3 == 0) {
            if (uVar7 < uVar9) {
              uVar3 = 0xffffffff;
            }
            else {
              uVar3 = (uint)(uVar7 != uVar9);
            }
          }
          if (uVar3 != 0) {
            if (UNK_180772c30 != '\0') {
              uVar9 = 0xffffffffffffffff;
              do {
                uVar8 = uVar9 + 1;
                pcVar1 = &UNK_180772c31 + uVar9;
                uVar9 = uVar8;
              } while (*pcVar1 != '\0');
            }
            puVar6 = param_3;
            if (0xf < (ulonglong)param_3[3]) {
              puVar6 = (undefined8 *)*param_3;
            }
            uVar9 = uVar8;
            if (uVar7 < uVar8) {
              uVar9 = uVar7;
            }
            if (uVar9 != 0) {
              uVar4 = func_0x00018074660a(puVar6);
            }
            if (uVar4 == 0) {
              if (uVar7 < uVar8) {
                uVar4 = 0xffffffff;
              }
              else {
                uVar4 = (uint)(uVar7 != uVar8);
              }
            }
            if (uVar4 != 0) {
              uVar5 = FUN_1805fb7b0(auStack_50,&UNK_180770800,param_3);
              uVar5 = FUN_180583260(&uStack_110,uVar5,&UNK_1807ec9e8);
              FUN_180726130(param_1,*(undefined4 *)(param_1 + 0x50),*(undefined4 *)(param_1 + 0x54),
                            uVar5);
              if (0xf < uStack_f8) {
                func_0x000180745cac(CONCAT71(uStack_10f,uStack_110));
              }
              uStack_f8 = 0xf;
              uStack_100 = 0;
              uStack_110 = 0;
              if (0xf < uStack_38) {
                func_0x000180745cac(auStack_50[0]);
              }
            }
          }
        }
      }
    }
  }
  if (0xf < uStack_b8) {
    func_0x000180745cac(CONCAT71(uStack_cf,uStack_d0));
  }
  uStack_b8 = 0xf;
  uStack_c0 = 0;
  uStack_d0 = 0;
  if (0xf < uStack_d8) {
    func_0x000180745cac(CONCAT71(uStack_ef,uStack_f0));
  }
  uStack_d8 = 0xf;
  uStack_e0 = 0;
  uStack_f0 = 0;
  if (0xf < uStack_98) {
    func_0x000180745cac(CONCAT71(uStack_af,uStack_b0));
  }
  FUN_180745b60(uStack_30 ^ (ulonglong)auStack_158);
  return;
}

