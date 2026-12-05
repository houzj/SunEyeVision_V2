
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180722050(longlong param_1,undefined8 param_2,longlong *param_3,undefined8 *param_4)

{
  bool bVar1;
  undefined4 uVar2;
  ulonglong uVar3;
  char cVar4;
  uint uVar5;
  uint uVar6;
  undefined8 uVar7;
  longlong lVar8;
  undefined1 *puVar9;
  undefined8 uVar10;
  undefined1 *puVar11;
  ulonglong uVar12;
  ulonglong uVar13;
  undefined1 auStack_2c8 [32];
  undefined4 uStack_2a8;
  undefined4 uStack_2a4;
  undefined1 auStack_2a0 [8];
  undefined8 uStack_298;
  undefined8 uStack_290;
  undefined1 uStack_288;
  undefined7 uStack_287;
  ulonglong uStack_278;
  ulonglong uStack_270;
  undefined1 uStack_268;
  undefined7 uStack_267;
  ulonglong uStack_258;
  ulonglong uStack_250;
  undefined1 uStack_248;
  undefined7 uStack_247;
  undefined8 uStack_238;
  ulonglong uStack_230;
  undefined1 uStack_228;
  undefined7 uStack_227;
  undefined8 uStack_218;
  ulonglong uStack_210;
  undefined1 uStack_208;
  undefined7 uStack_207;
  undefined8 uStack_1f8;
  ulonglong uStack_1f0;
  undefined1 uStack_1e8;
  undefined7 uStack_1e7;
  undefined8 uStack_1d8;
  ulonglong uStack_1d0;
  undefined1 uStack_1c8;
  undefined7 uStack_1c7;
  undefined8 uStack_1b8;
  ulonglong uStack_1b0;
  undefined1 uStack_1a8;
  undefined7 uStack_1a7;
  undefined8 uStack_198;
  ulonglong uStack_190;
  undefined1 uStack_188;
  undefined7 uStack_187;
  undefined8 uStack_178;
  ulonglong uStack_170;
  undefined1 uStack_168;
  undefined7 uStack_167;
  undefined8 uStack_158;
  ulonglong uStack_150;
  undefined1 uStack_148;
  undefined7 uStack_147;
  undefined8 uStack_138;
  ulonglong uStack_130;
  undefined1 uStack_128;
  undefined7 uStack_127;
  undefined8 uStack_118;
  ulonglong uStack_110;
  undefined1 uStack_108;
  undefined7 uStack_107;
  undefined8 uStack_f8;
  ulonglong uStack_f0;
  undefined1 uStack_e8;
  undefined7 uStack_e7;
  undefined8 uStack_d8;
  ulonglong uStack_d0;
  undefined1 uStack_c8;
  undefined7 uStack_c7;
  undefined8 uStack_b8;
  ulonglong uStack_b0;
  undefined1 uStack_a8;
  undefined7 uStack_a7;
  undefined8 uStack_98;
  ulonglong uStack_90;
  undefined1 auStack_88 [56];
  ulonglong uStack_50;
  
  uStack_290 = 0xfffffffffffffffe;
  uStack_50 = _DAT_1808559e0 ^ (ulonglong)auStack_2c8;
  uVar6 = 0;
  uStack_2a8 = 0;
  switch(*(undefined4 *)(&UNK_180762cf0 + (longlong)*(int *)((longlong)param_4 + 0x3c) * 4)) {
  case 1:
    cVar4 = FUN_1807232f0(param_1,&uStack_2a8,0x7fffffff);
    if (cVar4 != '\0') {
      if (*(int *)(param_4 + 8) == 3) {
        (**(code **)(*param_3 + 0x200))();
      }
      else {
        (**(code **)(*param_3 + 0xe0))(param_3,param_2,param_4,uStack_2a8);
      }
    }
    break;
  case 2:
    cVar4 = FUN_1807232f0(param_1,&uStack_2a8,0x7fffffffffffffff);
    if (cVar4 != '\0') {
      if (*(int *)(param_4 + 8) == 3) {
        (**(code **)(*param_3 + 0x208))();
      }
      else {
        (**(code **)(*param_3 + 0xe8))(param_3,param_2,param_4,CONCAT44(uStack_2a4,uStack_2a8));
      }
    }
    break;
  case 3:
    cVar4 = FUN_180723730(param_1,&uStack_2a8,0xffffffff);
    if (cVar4 != '\0') {
      if (*(int *)(param_4 + 8) == 3) {
        (**(code **)(*param_3 + 0x210))();
      }
      else {
        (**(code **)(*param_3 + 0xf0))(param_3,param_2,param_4,uStack_2a8);
      }
    }
    break;
  case 4:
    cVar4 = FUN_180723730(param_1,&uStack_2a8,0xffffffffffffffff);
    if (cVar4 != '\0') {
      if (*(int *)(param_4 + 8) == 3) {
        (**(code **)(*param_3 + 0x218))();
      }
      else {
        (**(code **)(*param_3 + 0xf8))(param_3,param_2,param_4,CONCAT44(uStack_2a4,uStack_2a8));
      }
    }
    break;
  case 5:
    cVar4 = FUN_180720a30(param_1,&uStack_2a8);
    if (cVar4 != '\0') {
      if (*(int *)(param_4 + 8) == 3) {
        (**(code **)(*param_3 + 0x228))();
      }
      else {
        (**(code **)(*param_3 + 0x108))(param_3,param_2,param_4,CONCAT44(uStack_2a4,uStack_2a8));
      }
    }
    break;
  case 6:
    cVar4 = FUN_180720a30(param_1,&uStack_2a8);
    if (cVar4 != '\0') {
      lVar8 = *param_3;
      if (*(int *)(param_4 + 8) == 3) {
        uVar10 = func_0x000180728510(CONCAT44(uStack_2a4,uStack_2a8));
        (**(code **)(lVar8 + 0x220))(param_3,param_2,param_4,uVar10);
      }
      else {
        uVar10 = func_0x000180728510(CONCAT44(uStack_2a4,uStack_2a8));
        (**(code **)(lVar8 + 0x100))(param_3,param_2,param_4,uVar10);
      }
    }
    break;
  case 7:
    if (*(int *)(param_1 + 0x28) == 3) {
      cVar4 = FUN_180723730(param_1,&uStack_2a8,1);
      if (cVar4 != '\0') {
        if (*(int *)(param_4 + 8) == 3) {
          (**(code **)(*param_3 + 0x230))();
        }
        else {
          (**(code **)(*param_3 + 0x110))
                    (param_3,param_2,param_4,CONCAT44(uStack_2a4,uStack_2a8) != 0);
        }
      }
      break;
    }
    uStack_270 = 0xf;
    uStack_278 = 0;
    uStack_288 = 0;
    cVar4 = FUN_180722e40(param_1,&uStack_288);
    uVar3 = uStack_278;
    if (cVar4 == '\0') goto code_r0x0001807222eb;
    puVar9 = (undefined1 *)CONCAT71(uStack_287,uStack_288);
    puVar11 = &uStack_288;
    if (0xf < uStack_270) {
      puVar11 = puVar9;
    }
    uVar12 = 4;
    if (uStack_278 < 4) {
      uVar12 = uStack_278;
    }
    if (uVar12 != 0) {
      uVar6 = func_0x00018074660a(puVar11,&UNK_1807c90a8);
      puVar9 = (undefined1 *)CONCAT71(uStack_287,uStack_288);
    }
    if (uVar6 == 0) {
      if (uVar3 < 4) {
        uVar6 = 0xffffffff;
      }
      else {
        uVar6 = (uint)(uVar3 != 4);
      }
    }
    if (uVar6 == 0) {
code_r0x0001807226e3:
      uVar10 = 1;
    }
    else {
      puVar11 = &uStack_288;
      if (0xf < uStack_270) {
        puVar11 = puVar9;
      }
      uVar12 = 4;
      if (uVar3 < 4) {
        uVar12 = uVar3;
      }
      uVar5 = 0;
      uVar6 = uVar5;
      if (uVar12 != 0) {
        uVar6 = func_0x00018074660a(puVar11,&UNK_180770660,uVar12);
        puVar9 = (undefined1 *)CONCAT71(uStack_287,uStack_288);
      }
      if (uVar6 == 0) {
        if (uVar3 < 4) {
          uVar6 = 0xffffffff;
        }
        else {
          uVar6 = (uint)(uVar3 != 4);
        }
      }
      if (uVar6 == 0) goto code_r0x0001807226e3;
      puVar11 = &uStack_288;
      if (0xf < uStack_270) {
        puVar11 = puVar9;
      }
      if (uVar3 != 0) {
        uVar5 = func_0x00018074660a(puVar11,&UNK_18076b620);
        puVar9 = (undefined1 *)CONCAT71(uStack_287,uStack_288);
      }
      if (uVar5 == 0) {
        if (uVar3 == 0) {
          uVar5 = 0xffffffff;
        }
        else {
          uVar5 = (uint)(uVar3 != 1);
        }
      }
      if (uVar5 == 0) goto code_r0x0001807226e3;
      puVar11 = &uStack_288;
      if (0xf < uStack_270) {
        puVar11 = puVar9;
      }
      uVar12 = 5;
      if (uVar3 < 5) {
        uVar12 = uVar3;
      }
      if (uVar12 == 0) {
        uVar6 = 0;
      }
      else {
        uVar6 = func_0x00018074660a(puVar11,&UNK_1807c90a0);
        puVar9 = (undefined1 *)CONCAT71(uStack_287,uStack_288);
      }
      if (uVar6 == 0) {
        if (uVar3 < 5) {
          uVar6 = 0xffffffff;
        }
        else {
          uVar6 = (uint)(uVar3 != 5);
        }
      }
      if (uVar6 != 0) {
        puVar11 = &uStack_288;
        if (0xf < uStack_270) {
          puVar11 = puVar9;
        }
        uVar12 = 5;
        if (uVar3 < 5) {
          uVar12 = uVar3;
        }
        if (uVar12 == 0) {
          uVar6 = 0;
        }
        else {
          uVar6 = func_0x00018074660a(puVar11,&UNK_180770668,uVar12);
          puVar9 = (undefined1 *)CONCAT71(uStack_287,uStack_288);
        }
        uVar10 = 0;
        uVar5 = 0;
        if (uVar6 == 0) {
          if (uVar3 < 5) {
            uVar6 = 0xffffffff;
          }
          else {
            uVar6 = (uint)(uVar3 != 5);
          }
        }
        if (uVar6 != 0) {
          puVar11 = &uStack_288;
          if (0xf < uStack_270) {
            puVar11 = puVar9;
          }
          if (uVar3 != 0) {
            uVar5 = func_0x00018074660a(puVar11,&UNK_18076b624,1);
          }
          if (uVar5 == 0) {
            if (uVar3 == 0) {
              uVar5 = 0xffffffff;
            }
            else {
              uVar5 = (uint)(uVar3 != 1);
            }
          }
          if (uVar5 != 0) {
            uVar7 = FUN_1805fb7b0(&uStack_128,&UNK_180770680,*param_4);
            uVar7 = FUN_180583260(&uStack_1e8,uVar7,&UNK_180770670);
            uVar7 = FUN_1806c0350(&uStack_e8,uVar7,&uStack_288);
            uVar7 = FUN_180583260(&uStack_1a8,uVar7,&UNK_180765bd0);
            FUN_180726130(param_1,*(undefined4 *)(param_1 + 0x50),*(undefined4 *)(param_1 + 0x54),
                          uVar7);
            if (0xf < uStack_190) {
              func_0x000180745cac(CONCAT71(uStack_1a7,uStack_1a8));
            }
            uStack_190 = 0xf;
            uStack_1a8 = 0;
            uStack_198 = uVar10;
            if (0xf < uStack_d0) {
              func_0x000180745cac(CONCAT71(uStack_e7,uStack_e8));
            }
            uStack_d0 = 0xf;
            uStack_e8 = 0;
            uStack_d8 = uVar10;
            if (0xf < uStack_1d0) {
              func_0x000180745cac(CONCAT71(uStack_1e7,uStack_1e8));
            }
            uStack_1d0 = 0xf;
            uStack_1e8 = 0;
            uStack_1d8 = uVar10;
            if (0xf < uStack_110) {
              func_0x000180745cac(CONCAT71(uStack_127,uStack_128));
            }
            uStack_110 = 0xf;
            uStack_128 = 0;
            uStack_118 = uVar10;
            goto code_r0x0001807222eb;
          }
        }
      }
      uVar10 = 0;
    }
    if (*(int *)(param_4 + 8) == 3) {
      (**(code **)(*param_3 + 0x230))();
    }
    else {
      (**(code **)(*param_3 + 0x110))(param_3,param_2,param_4,uVar10);
    }
    goto code_r0x0001807222d0;
  case 8:
    uStack_270 = 0xf;
    uStack_278 = 0;
    uStack_288 = 0;
    uVar10 = param_4[0xe];
    uStack_298 = uVar10;
    if (*(int *)(param_1 + 0x28) == 2) {
      cVar4 = FUN_180722e40(param_1,&uStack_288);
      if (cVar4 != '\0') {
        lVar8 = FUN_1806d6170(uVar10,&uStack_288);
code_r0x0001807228cb:
        if (lVar8 != 0) {
          if (*(int *)(param_4 + 8) == 3) {
            (**(code **)(*param_3 + 0x240))();
          }
          else {
            (**(code **)(*param_3 + 0x120))(param_3,param_2,param_4,lVar8);
          }
          goto code_r0x0001807222d0;
        }
        if (*(char *)(param_1 + 0xf6) == '\0') {
          uVar10 = FUN_1805fb7b0(&uStack_208,&UNK_1807706e0,&uStack_288);
          uVar10 = FUN_180583260(&uStack_228,uVar10,&UNK_1807706d0);
          uVar10 = FUN_1806c0350(&uStack_168,uVar10,*param_4);
          uVar10 = FUN_180583260(&uStack_a8,uVar10,&UNK_180765bd0);
          FUN_180726130(param_1,*(undefined4 *)(param_1 + 0x50),*(undefined4 *)(param_1 + 0x54),
                        uVar10);
          if (0xf < uStack_90) {
            func_0x000180745cac(CONCAT71(uStack_a7,uStack_a8));
          }
          uStack_90 = 0xf;
          uStack_98 = 0;
          uStack_a8 = 0;
          if (0xf < uStack_150) {
            func_0x000180745cac(CONCAT71(uStack_167,uStack_168));
          }
          uStack_150 = 0xf;
          uStack_158 = 0;
          uStack_168 = 0;
          if (0xf < uStack_210) {
            func_0x000180745cac(CONCAT71(uStack_227,uStack_228));
          }
          uStack_210 = 0xf;
          uStack_218 = 0;
          uStack_228 = 0;
          if (0xf < uStack_1f0) {
            func_0x000180745cac(CONCAT71(uStack_207,uStack_208));
          }
          uStack_1f0 = 0xf;
          uStack_1f8 = 0;
          uStack_208 = 0;
        }
        else {
          uVar10 = FUN_1805fb7b0(&uStack_108,&UNK_1807706e0,&uStack_288);
          uVar10 = FUN_180583260(&uStack_148,uVar10,&UNK_1807706d0);
          uVar10 = FUN_1806c0350(&uStack_188,uVar10,*param_4);
          uVar10 = FUN_180583260(&uStack_1c8,uVar10,&UNK_180765bd0);
          FUN_1807262c0(param_1,*(undefined4 *)(param_1 + 0x50),*(undefined4 *)(param_1 + 0x54),
                        uVar10);
          if (0xf < uStack_1b0) {
            func_0x000180745cac(CONCAT71(uStack_1c7,uStack_1c8));
          }
          uStack_1b0 = 0xf;
          uStack_1b8 = 0;
          uStack_1c8 = 0;
          if (0xf < uStack_170) {
            func_0x000180745cac(CONCAT71(uStack_187,uStack_188));
          }
          uStack_170 = 0xf;
          uStack_178 = 0;
          uStack_188 = 0;
          if (0xf < uStack_130) {
            func_0x000180745cac(CONCAT71(uStack_147,uStack_148));
          }
          uStack_130 = 0xf;
          uStack_138 = 0;
          uStack_148 = 0;
          if (0xf < uStack_f0) {
            func_0x000180745cac(CONCAT71(uStack_107,uStack_108));
          }
          uStack_f0 = 0xf;
          uStack_f8 = 0;
          uStack_108 = 0;
        }
      }
    }
    else {
      uStack_250 = 0xf;
      uStack_258 = 0;
      uStack_268 = 0;
      FUN_180577de0(&uStack_268,&UNK_1807ddeb4,1);
      uVar3 = uStack_258;
      puVar9 = (undefined1 *)CONCAT71(uStack_267,uStack_268);
      puVar11 = &uStack_268;
      if (0xf < uStack_250) {
        puVar11 = puVar9;
      }
      uVar12 = *(ulonglong *)(param_1 + 0x40);
      if (*(ulonglong *)(param_1 + 0x48) < 0x10) {
        lVar8 = param_1 + 0x30;
      }
      else {
        lVar8 = *(longlong *)(param_1 + 0x30);
      }
      uVar13 = uStack_258;
      if (uVar12 < uStack_258) {
        uVar13 = uVar12;
      }
      if (uVar13 == 0) {
        uVar6 = 0;
      }
      else {
        uVar6 = func_0x00018074660a(lVar8,puVar11);
        puVar9 = (undefined1 *)CONCAT71(uStack_267,uStack_268);
      }
      if (uVar6 == 0) {
        if (uVar12 < uVar3) {
          uVar6 = 0xffffffff;
        }
        else {
          uVar6 = (uint)(uVar12 != uVar3);
        }
      }
      if ((uVar6 == 0) || (*(int *)(param_1 + 0x28) == 3)) {
        bVar1 = true;
      }
      else {
        bVar1 = false;
      }
      if (0xf < uStack_250) {
        func_0x000180745cac(puVar9);
      }
      uStack_250 = 0xf;
      uStack_258 = 0;
      uStack_268 = 0;
      if (bVar1) {
        cVar4 = FUN_1807232f0(param_1,&uStack_2a8,0x7fffffff);
        uVar2 = uStack_2a8;
        if (cVar4 != '\0') {
          puVar9 = (undefined1 *)FUN_180701720(&uStack_248,CONCAT44(uStack_2a4,uStack_2a8));
          if (&uStack_288 != puVar9) {
            if (0xf < uStack_270) {
              func_0x000180745cac(CONCAT71(uStack_287,uStack_288));
            }
            uStack_270 = 0xf;
            uStack_278 = 0;
            uStack_288 = 0;
            FUN_180581c90(&uStack_288,puVar9);
          }
          if (0xf < uStack_230) {
            func_0x000180745cac(CONCAT71(uStack_247,uStack_248));
          }
          uStack_230 = 0xf;
          uStack_238 = 0;
          uStack_248 = 0;
          lVar8 = func_0x0001806d6200(uStack_298,uVar2);
          goto code_r0x0001807228cb;
        }
      }
      else {
        uVar10 = FUN_1805fb7b0(&uStack_c8,&UNK_1807706a8,param_1 + 0x30);
        FUN_180726130(param_1,*(undefined4 *)(param_1 + 0x50),*(undefined4 *)(param_1 + 0x54),uVar10
                     );
        if (0xf < uStack_b0) {
          func_0x000180745cac(CONCAT71(uStack_c7,uStack_c8));
        }
        uStack_b0 = 0xf;
        uStack_b8 = 0;
        uStack_c8 = 0;
      }
    }
    if (0xf < uStack_270) {
      func_0x000180745cac(CONCAT71(uStack_287,uStack_288));
    }
    break;
  case 9:
    uStack_270 = 0xf;
    uStack_278 = 0;
    uStack_288 = 0;
    cVar4 = FUN_180723460(param_1,&uStack_288);
    if (cVar4 == '\0') {
code_r0x0001807222eb:
      if (0xf < uStack_270) {
        func_0x000180745cac(CONCAT71(uStack_287,uStack_288));
      }
      break;
    }
    if (*(int *)(param_4 + 8) == 3) {
      (**(code **)(*param_3 + 0x238))();
    }
    else {
      (**(code **)(*param_3 + 0x118))(param_3,param_2,param_4,&uStack_288);
    }
code_r0x0001807222d0:
    if (0xf < uStack_270) {
      func_0x000180745cac(CONCAT71(uStack_287,uStack_288));
    }
    break;
  case 10:
    auStack_2a0[0] = 0;
    uVar10 = func_0x0001806e5510(auStack_88,3,&UNK_180770460,0x2eb);
    uVar10 = FUN_1806e5700(uVar10,&UNK_180770700);
    func_0x0001806e5630(auStack_2a0,uVar10);
    FUN_1806e55d0(auStack_88);
  }
  FUN_180745b60(uStack_50 ^ (ulonglong)auStack_2c8);
  return;
}

