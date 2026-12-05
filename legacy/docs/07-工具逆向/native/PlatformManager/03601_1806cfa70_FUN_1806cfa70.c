
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1806cfa70(longlong *param_1,longlong param_2,longlong param_3)

{
  undefined4 uVar1;
  undefined1 uVar2;
  char cVar3;
  int iVar4;
  uint uVar5;
  undefined8 uVar6;
  longlong *plVar7;
  undefined8 *puVar9;
  longlong lVar10;
  ulonglong uVar11;
  longlong lVar12;
  undefined1 auStack_2b8 [32];
  longlong **pplStack_298;
  longlong *plStack_290;
  undefined8 *puStack_288;
  undefined8 *puStack_280;
  undefined8 *puStack_278;
  longlong *plStack_270;
  longlong **pplStack_268;
  longlong **pplStack_260;
  undefined8 uStack_258;
  ulonglong uStack_250;
  undefined4 uStack_248;
  undefined1 auStack_244 [4];
  undefined8 uStack_240;
  ulonglong uStack_238;
  longlong *plStack_220;
  undefined4 uStack_218;
  undefined4 uStack_214;
  undefined8 uStack_210;
  ulonglong uStack_208;
  longlong *plStack_1f0;
  undefined4 uStack_1e8;
  undefined4 uStack_1e4;
  longlong lStack_1e0;
  ulonglong uStack_1d8;
  ulonglong uStack_1c0;
  undefined4 uStack_1b8;
  undefined1 auStack_1b4 [12];
  ulonglong uStack_1a8;
  longlong lStack_190;
  undefined4 uStack_188;
  undefined8 uStack_160;
  undefined4 uStack_158;
  longlong lStack_130;
  undefined4 uStack_128;
  undefined8 uStack_100;
  undefined4 uStack_f8;
  longlong *plStack_d0;
  undefined4 uStack_c8;
  undefined8 uStack_a0;
  undefined4 uStack_98;
  longlong *plStack_70;
  undefined4 uStack_68;
  ulonglong uStack_40;
  ulonglong uVar8;
  
  uStack_258 = 0xfffffffffffffffe;
  uStack_40 = _DAT_1808559e0 ^ (ulonglong)auStack_2b8;
  if (*(longlong *)(param_2 + 0x78) == 0) {
    uVar6 = FUN_180718a40();
    *(undefined8 *)(param_2 + 0x78) = uVar6;
  }
  uVar8 = 0;
  if ((*(uint *)(param_3 + 0x10) >> 5 & 1) == 0) {
code_r0x0001806cfd65:
    if ((*(longlong *)(param_2 + 0x58) != 0) && (*(int *)(param_2 + 0x40) != 1)) {
      pplStack_298 = (longlong **)&UNK_1807664d8;
      FUN_1806c8860(param_1,*(undefined8 *)(param_2 + 8),param_3,0);
    }
    if ((*(uint *)(param_3 + 0x10) >> 4 & 1) == 0) {
      if ((*(int *)(&UNK_180762cf0 + (longlong)*(int *)(param_2 + 0x3c) * 4) == 10) ||
         (*(int *)(&UNK_180762cf0 + (longlong)*(int *)(param_2 + 0x3c) * 4) == 8)) {
        pplStack_298 = (longlong **)&UNK_1807665d8;
code_r0x0001806d0223:
        uVar6 = 2;
code_r0x0001806d022c:
        FUN_1806c8860(param_1,*(undefined8 *)(param_2 + 8),param_3,uVar6);
      }
code_r0x0001806d023d:
      uStack_218 = *(undefined4 *)(param_2 + 0x38);
      plStack_220 = *(longlong **)(param_2 + 0x50);
      uStack_1e4 = uStack_214;
      plStack_1f0 = plStack_220;
      uStack_1e8 = uStack_218;
      lStack_1e0 = param_2;
      FUN_1806c34d0(param_1[0xc] + 0xc0,&plStack_220,&plStack_1f0,uRam000000018085cdcc);
      if ((char)uStack_218 == '\0') {
        uVar1 = *(undefined4 *)(param_2 + 0x38);
        lVar12 = *(longlong *)(param_2 + 0x50);
        puVar9 = (undefined8 *)func_0x0001806d5b30(param_1[0xc],lVar12,uVar1);
        if (*(char *)(param_2 + 0x44) == '\0') {
          plVar7 = (longlong *)*puVar9;
          plStack_1f0 = plVar7;
          if (0xf < (ulonglong)plVar7[3]) {
            plStack_1f0 = (longlong *)*plVar7;
          }
          uStack_1e8 = (undefined4)plVar7[2];
          plVar7 = *(longlong **)(lVar12 + 8);
          plStack_220 = plVar7;
          if (0xf < (ulonglong)plVar7[3]) {
            plStack_220 = (longlong *)*plVar7;
          }
          uStack_218 = (undefined4)plVar7[2];
          uStack_250 = func_0x000180700ef0(uVar1,auStack_244);
          lVar12 = -1;
          do {
            lVar12 = lVar12 + 1;
          } while (*(char *)(uStack_250 + lVar12) != '\0');
          uStack_248 = (undefined4)lVar12;
          plStack_70 = (longlong *)0x0;
          uStack_68 = 0xffffffff;
          plStack_d0 = (longlong *)0x0;
          uStack_c8 = 0xffffffff;
          lStack_130 = 0;
          uStack_128 = 0xffffffff;
          uStack_160 = 0;
          uStack_158 = 0xffffffff;
          uStack_100 = 0;
          uStack_f8 = 0xffffffff;
          uStack_a0 = 0;
          uStack_98 = 0xffffffff;
          lStack_190 = 0;
          uStack_188 = 0xffffffff;
          pplStack_260 = &plStack_70;
          pplStack_268 = &plStack_d0;
          plStack_270 = &lStack_130;
          puStack_278 = &uStack_160;
          puStack_280 = &uStack_100;
          puStack_288 = &uStack_a0;
          plStack_290 = &lStack_190;
          pplStack_298 = &plStack_1f0;
          pplStack_298 = (longlong **)
                         FUN_18072b750(&uStack_1c0,&UNK_180766658,&uStack_250,&plStack_220);
          FUN_1806c8710(param_1,*(undefined8 *)(param_2 + 8),param_3,1);
          uVar8 = uStack_1c0;
        }
        else {
          plVar7 = (longlong *)puVar9[1];
          plStack_1f0 = plVar7;
          if (0xf < (ulonglong)plVar7[3]) {
            plStack_1f0 = (longlong *)*plVar7;
          }
          uStack_1e8 = (undefined4)plVar7[2];
          plVar7 = *(longlong **)(lVar12 + 8);
          plStack_220 = plVar7;
          if (0xf < (ulonglong)plVar7[3]) {
            plStack_220 = (longlong *)*plVar7;
          }
          uStack_218 = (undefined4)plVar7[2];
          uStack_250 = func_0x000180700ef0(uVar1,auStack_244);
          lVar12 = -1;
          do {
            lVar12 = lVar12 + 1;
          } while (*(char *)(uStack_250 + lVar12) != '\0');
          uStack_248 = (undefined4)lVar12;
          plStack_70 = (longlong *)0x0;
          uStack_68 = 0xffffffff;
          plStack_d0 = (longlong *)0x0;
          uStack_c8 = 0xffffffff;
          lStack_130 = 0;
          uStack_128 = 0xffffffff;
          uStack_160 = 0;
          uStack_158 = 0xffffffff;
          uStack_100 = 0;
          uStack_f8 = 0xffffffff;
          uStack_a0 = 0;
          uStack_98 = 0xffffffff;
          lStack_190 = 0;
          uStack_188 = 0xffffffff;
          pplStack_260 = &plStack_70;
          pplStack_268 = &plStack_d0;
          plStack_270 = &lStack_130;
          puStack_278 = &uStack_160;
          puStack_280 = &uStack_100;
          puStack_288 = &uStack_a0;
          plStack_290 = &lStack_190;
          pplStack_298 = &plStack_1f0;
          pplStack_298 = (longlong **)
                         FUN_18072b750(&uStack_1c0,&UNK_180766610,&uStack_250,&plStack_220);
          FUN_1806c8710(param_1,*(undefined8 *)(param_2 + 8),param_3,1);
          uVar8 = uStack_1c0;
        }
joined_r0x0001806d0714:
        if (0xf < uStack_1a8) {
          func_0x000180745cac(uVar8);
        }
      }
      else if ((*(char *)(param_2 + 0x44) != '\0') &&
              (cVar3 = FUN_1806c8910(param_1[1],param_2), cVar3 == '\0')) {
        uVar1 = *(undefined4 *)(param_2 + 0x38);
        lVar12 = *(longlong *)(param_2 + 0x50);
        lVar10 = func_0x0001806d57b0(param_1[1],lVar12,uVar1);
        plVar7 = (longlong *)**(undefined8 **)(lVar10 + 0x30);
        lStack_190 = (longlong)plVar7;
        if (0xf < (ulonglong)plVar7[3]) {
          lStack_190 = *plVar7;
        }
        uStack_188 = (undefined4)plVar7[2];
        plVar7 = *(longlong **)(lVar10 + 8);
        plStack_1f0 = plVar7;
        if (0xf < (ulonglong)plVar7[3]) {
          plStack_1f0 = (longlong *)*plVar7;
        }
        uStack_1e8 = (undefined4)plVar7[2];
        plVar7 = *(longlong **)(lVar12 + 8);
        plStack_220 = plVar7;
        if (0xf < (ulonglong)plVar7[3]) {
          plStack_220 = (longlong *)*plVar7;
        }
        uStack_218 = (undefined4)plVar7[2];
        uStack_1c0 = func_0x000180700ef0(uVar1,auStack_1b4);
        lVar12 = -1;
        do {
          lVar12 = lVar12 + 1;
        } while (*(char *)(uStack_1c0 + lVar12) != '\0');
        uStack_1b8 = (undefined4)lVar12;
        plStack_70 = (longlong *)0x0;
        uStack_68 = 0xffffffff;
        plStack_d0 = (longlong *)0x0;
        uStack_c8 = 0xffffffff;
        lStack_130 = 0;
        uStack_128 = 0xffffffff;
        uStack_160 = 0;
        uStack_158 = 0xffffffff;
        uStack_100 = 0;
        uStack_f8 = 0xffffffff;
        uStack_a0 = 0;
        uStack_98 = 0xffffffff;
        pplStack_260 = &plStack_70;
        pplStack_268 = &plStack_d0;
        plStack_270 = &lStack_130;
        puStack_278 = &uStack_160;
        puStack_280 = &uStack_100;
        puStack_288 = &uStack_a0;
        plStack_290 = &lStack_190;
        pplStack_298 = &plStack_1f0;
        FUN_18072b750(&uStack_250,&UNK_1807666a0,&uStack_1c0,&plStack_220);
        pplStack_298 = (longlong **)&uStack_250;
        FUN_1806c9d60(param_1,*(undefined8 *)(param_2 + 8),param_3,1);
        uVar8 = uStack_250;
        uStack_1a8 = uStack_238;
        goto joined_r0x0001806d0714;
      }
      FUN_1806c8a10(param_1[0xc],param_2);
      goto code_r0x0001806d072c;
    }
    if ((*(int *)(param_3 + 0x38) == 0xe) || ((*(uint *)(param_3 + 0x10) >> 6 & 1) != 0)) {
      uVar2 = 1;
    }
    else {
      uVar2 = 0;
    }
    uVar6 = *(undefined8 *)(param_3 + 0x28);
    pplStack_298 = (longlong **)CONCAT44(pplStack_298._4_4_,1);
    FUN_1806d9440(param_1,&plStack_220,uVar6,*(undefined8 *)(param_2 + 8));
    iVar4 = (int)plStack_220;
    if ((int)plStack_220 == 0) {
      if (*(char *)(*param_1 + 0x29) != '\0') {
        plVar7 = (longlong *)FUN_1806d9a10(param_1,&plStack_220,uVar6,uVar2);
        plStack_220 = (longlong *)*plVar7;
        uStack_218 = (undefined4)plVar7[1];
        uStack_214 = *(undefined4 *)((longlong)plVar7 + 0xc);
        iVar4 = (int)*plVar7;
        if ((int)*plVar7 != 0) goto code_r0x0001806cfec2;
      }
      if (*(char *)(*param_1 + 0x2a) == '\0') {
        lVar12 = *(longlong *)(param_3 + 0x50);
        if (lVar12 == 0) {
          lVar12 = *(longlong *)(lRam000000018085d120 + 0x50);
        }
        if (*(char *)(lVar12 + 0x53) != '\0') {
          uStack_238 = 0xf;
          uStack_240 = 0;
          uStack_250 = uStack_250 & 0xffffffffffffff00;
          FUN_180577de0(&uStack_250,&UNK_180762e58,-(UNK_180762e58 != '\0') & 0x15);
          plVar7 = (longlong *)FUN_1806d5e00(param_1,&plStack_1f0,&uStack_250);
          plStack_220 = (longlong *)*plVar7;
          uStack_218 = (undefined4)plVar7[1];
          uStack_214 = *(undefined4 *)((longlong)plVar7 + 0xc);
          if (0xf < uStack_238) {
            func_0x000180745cac(uStack_250);
          }
          iVar4 = (int)plStack_220;
          if ((int)plStack_220 != 0) goto code_r0x0001806cfec2;
        }
      }
      pplStack_298 = *(longlong ***)(param_3 + 0x28);
      FUN_1806c8dd0(param_1,*(undefined8 *)(param_2 + 8),param_3,2);
      goto code_r0x0001806d072c;
    }
code_r0x0001806cfec2:
    if ((*(uint *)(param_3 + 0x10) >> 3 & 1) == 0) {
      if (iVar4 == 1) {
        *(undefined4 *)(param_2 + 0x3c) = 0xb;
      }
      else {
        if (iVar4 != 4) {
          uVar6 = FUN_1805fb7b0(&plStack_1f0,&UNK_1807ec9e8,*(undefined8 *)(param_3 + 0x28));
          pplStack_298 = (longlong **)FUN_180583260(&uStack_250,uVar6,&UNK_180766518);
          FUN_1806c8710(param_1,*(undefined8 *)(param_2 + 8),param_3,2);
          if (0xf < uStack_238) {
            func_0x000180745cac(uStack_250);
          }
          uStack_250 = uStack_250 & 0xffffffffffffff00;
          goto code_r0x0001806cfbb1;
        }
        *(undefined4 *)(param_2 + 0x3c) = 0xe;
      }
    }
    if (*(int *)(&UNK_180762cf0 + (longlong)*(int *)(param_2 + 0x3c) * 4) == 10) {
      if (iVar4 == 1) {
        *(ulonglong *)(param_2 + 0x68) = CONCAT44(uStack_214,uStack_218);
        if (*(char *)(param_2 + 0x80) == '\0') goto code_r0x0001806d023d;
        pplStack_298 = (longlong **)&UNK_180766008;
        uVar6 = 4;
        goto code_r0x0001806d022c;
      }
      uVar6 = FUN_1805fb7b0(&plStack_1f0,&UNK_1807ec9e8,*(undefined8 *)(param_3 + 0x28));
      pplStack_298 = (longlong **)FUN_180583260(&uStack_250,uVar6,&UNK_180766480);
      FUN_1806c8710(param_1,*(undefined8 *)(param_2 + 8),param_3,2);
      if (0xf < uStack_238) {
        func_0x000180745cac(uStack_250);
      }
      uStack_250 = uStack_250 & 0xffffffffffffff00;
    }
    else {
      if (*(int *)(&UNK_180762cf0 + (longlong)*(int *)(param_2 + 0x3c) * 4) != 8) {
        pplStack_298 = (longlong **)&UNK_1807665a8;
        goto code_r0x0001806d0223;
      }
      if (iVar4 == 4) {
        lVar12 = CONCAT44(uStack_214,uStack_218);
        *(longlong *)(param_2 + 0x70) = lVar12;
        if (*(char *)(lVar12 + 0x28) != '\0') {
          *(undefined1 *)(param_2 + 0x80) = 0;
        }
        if (*(char *)(param_2 + 0x80) == '\0') {
          if (0 < *(int *)(lVar12 + 0x2c)) {
            *(undefined8 *)(param_2 + 0x88) = *(undefined8 *)(lVar12 + 0x30);
          }
        }
        else {
          cVar3 = FUN_180729b90(*(undefined8 *)(param_3 + 0x40));
          if (cVar3 == '\0') {
            pplStack_298 = (longlong **)&UNK_180766548;
            uVar6 = 4;
            goto code_r0x0001806d022c;
          }
          pplStack_298 = (longlong **)((ulonglong)pplStack_298 & 0xffffffff00000000);
          FUN_1806d9440(param_1,&plStack_220,*(undefined8 *)(param_3 + 0x40),
                        *(undefined8 *)(*(longlong *)(param_2 + 0x70) + 8));
          if (((int)plStack_220 == 5) &&
             (*(longlong *)(CONCAT44(uStack_214,uStack_218) + 0x18) == *(longlong *)(param_2 + 0x70)
             )) {
            *(longlong *)(param_2 + 0x88) = CONCAT44(uStack_214,uStack_218);
          }
          else {
            uVar6 = FUN_1805fb7b0(&uStack_1c0,&UNK_180766598,
                                  *(undefined8 *)(*(longlong *)(param_2 + 0x70) + 8));
            uVar6 = FUN_180583260(&plStack_220,uVar6,&UNK_180766580);
            uVar6 = FUN_1806c0350(&plStack_1f0,uVar6,*(undefined8 *)(param_3 + 0x40));
            pplStack_298 = (longlong **)FUN_180583260(&uStack_250,uVar6,&UNK_180765bd0);
            FUN_1806c8710(param_1,*(undefined8 *)(param_2 + 8),param_3,4);
            if (0xf < uStack_238) {
              func_0x000180745cac(uStack_250);
            }
            uStack_238 = 0xf;
            uStack_240 = 0;
            uStack_250 = uStack_250 & 0xffffffffffffff00;
            if (0xf < uStack_1d8) {
              func_0x000180745cac(plStack_1f0);
            }
            uStack_1d8 = 0xf;
            lStack_1e0 = 0;
            plStack_1f0 = (longlong *)((ulonglong)plStack_1f0 & 0xffffffffffffff00);
            if (0xf < uStack_208) {
              func_0x000180745cac(plStack_220);
            }
            uStack_208 = 0xf;
            uStack_210 = 0;
            plStack_220 = (longlong *)((ulonglong)plStack_220 & 0xffffffffffffff00);
            if (0xf < uStack_1a8) {
              func_0x000180745cac(uStack_1c0);
            }
          }
        }
        goto code_r0x0001806d023d;
      }
      uVar6 = FUN_1805fb7b0(&plStack_1f0,&UNK_1807ec9e8,*(undefined8 *)(param_3 + 0x28));
      pplStack_298 = (longlong **)FUN_180583260(&uStack_250,uVar6,&UNK_180766530);
      FUN_1806c8710(param_1,*(undefined8 *)(param_2 + 8),param_3,2);
      if (0xf < uStack_238) {
        func_0x000180745cac(uStack_250);
      }
      uStack_250 = uStack_250 & 0xffffffffffffff00;
    }
  }
  else {
    uVar6 = *(undefined8 *)(param_3 + 0x30);
    pplStack_298 = (longlong **)((ulonglong)pplStack_298 & 0xffffffff00000000);
    FUN_1806d9440(param_1,&plStack_220,uVar6,*(undefined8 *)(param_2 + 8));
    iVar4 = (int)plStack_220;
    if ((int)plStack_220 == 0) {
      if (*(char *)(*param_1 + 0x29) != '\0') {
        plVar7 = (longlong *)FUN_1806d9a10(param_1,&plStack_220,uVar6,2);
        iVar4 = (int)*plVar7;
        plStack_220 = (longlong *)*plVar7;
        uStack_218 = (undefined4)plVar7[1];
        uStack_214 = *(undefined4 *)((longlong)plVar7 + 0xc);
        if (iVar4 != 0) goto code_r0x0001806cfb40;
      }
      pplStack_298 = *(longlong ***)(param_3 + 0x30);
      FUN_1806c8dd0(param_1,*(undefined8 *)(param_2 + 8),param_3,3);
      goto code_r0x0001806d072c;
    }
code_r0x0001806cfb40:
    if (iVar4 == 1) {
      lVar12 = CONCAT44(uStack_214,uStack_218);
      *(longlong *)(param_2 + 0x50) = lVar12;
      iVar4 = *(int *)(param_2 + 0x38);
      if (0 < *(int *)(lVar12 + 0x68)) {
        lVar10 = *(longlong *)(lVar12 + 0x70);
        uVar11 = uVar8;
        do {
          if ((*(int *)(lVar10 + uVar11) <= iVar4) && (iVar4 < *(int *)(lVar10 + 4 + uVar11))) {
            if (lVar10 + (longlong)(int)uVar8 * 8 != 0) goto code_r0x0001806cfd65;
            break;
          }
          uVar5 = (int)uVar8 + 1;
          uVar8 = (ulonglong)uVar5;
          uVar11 = uVar11 + 8;
        } while ((int)uVar5 < *(int *)(lVar12 + 0x68));
      }
      uStack_1c0 = func_0x000180700ef0(iVar4,auStack_1b4);
      lVar12 = -1;
      do {
        lVar12 = lVar12 + 1;
      } while (*(char *)(uStack_1c0 + lVar12) != '\0');
      uStack_1b8 = (undefined4)lVar12;
      plVar7 = *(longlong **)(*(longlong *)(param_2 + 0x50) + 8);
      plStack_70 = plVar7;
      if (0xf < (ulonglong)plVar7[3]) {
        plStack_70 = (longlong *)*plVar7;
      }
      uStack_68 = (undefined4)plVar7[2];
      plStack_1f0 = (longlong *)0x0;
      uStack_1e8 = 0xffffffff;
      plStack_220 = (longlong *)0x0;
      uStack_218 = 0xffffffff;
      lStack_190 = 0;
      uStack_188 = 0xffffffff;
      uStack_a0 = 0;
      uStack_98 = 0xffffffff;
      uStack_100 = 0;
      uStack_f8 = 0xffffffff;
      uStack_160 = 0;
      uStack_158 = 0xffffffff;
      lStack_130 = 0;
      uStack_128 = 0xffffffff;
      plStack_d0 = (longlong *)0x0;
      uStack_c8 = 0xffffffff;
      pplStack_260 = &plStack_1f0;
      pplStack_268 = &plStack_220;
      plStack_270 = &lStack_190;
      puStack_278 = &uStack_a0;
      puStack_280 = &uStack_100;
      puStack_288 = &uStack_160;
      plStack_290 = &lStack_130;
      pplStack_298 = &plStack_d0;
      pplStack_298 = (longlong **)FUN_18072b750(&uStack_250,&UNK_1807664a0,&plStack_70,&uStack_1c0);
      FUN_1806c8710(param_1,*(undefined8 *)(param_2 + 8),param_3,1);
      if (0xf < uStack_238) {
        func_0x000180745cac(uStack_250);
      }
      goto code_r0x0001806cfd65;
    }
    uVar6 = FUN_1805fb7b0(&plStack_1f0,&UNK_1807ec9e8,*(undefined8 *)(param_3 + 0x30));
    pplStack_298 = (longlong **)FUN_180583260(&uStack_250,uVar6,&UNK_180766480);
    FUN_1806c8710(param_1,*(undefined8 *)(param_2 + 8),param_3,3);
    if (0xf < uStack_238) {
      func_0x000180745cac(uStack_250);
    }
    uStack_250 = uStack_250 & 0xffffffffffffff00;
  }
code_r0x0001806cfbb1:
  uStack_238 = 0xf;
  uStack_240 = 0;
  if (0xf < uStack_1d8) {
    func_0x000180745cac(plStack_1f0);
  }
code_r0x0001806d072c:
  FUN_180745b60(uStack_40 ^ (ulonglong)auStack_2b8);
  return;
}

