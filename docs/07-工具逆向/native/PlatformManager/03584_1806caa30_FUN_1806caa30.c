
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1806caa30(longlong param_1,longlong param_2,undefined8 *param_3,undefined8 *param_4,
                  char param_5)

{
  int iVar1;
  ulonglong uVar2;
  ulonglong *puVar3;
  uint uVar4;
  longlong lVar5;
  undefined8 uVar6;
  char *pcVar7;
  char *pcVar8;
  longlong *plVar9;
  longlong *plVar10;
  char *pcVar11;
  ulonglong uVar12;
  ulonglong uVar13;
  undefined4 uVar14;
  undefined1 auStack_2e8 [32];
  undefined8 *puStack_2c8;
  char **ppcStack_2c0;
  undefined8 *puStack_2b8;
  undefined8 *puStack_2b0;
  undefined8 *puStack_2a8;
  undefined8 *puStack_2a0;
  undefined8 *puStack_298;
  longlong *plStack_290;
  char *pcStack_288;
  undefined8 *puStack_280;
  undefined8 uStack_278;
  char cStack_270;
  undefined7 uStack_26f;
  ulonglong uStack_260;
  ulonglong uStack_258;
  ulonglong uStack_250;
  undefined4 uStack_248;
  undefined1 auStack_244 [4];
  undefined8 uStack_240;
  ulonglong uStack_238;
  undefined8 auStack_220 [3];
  ulonglong uStack_208;
  longlong lStack_200;
  undefined4 uStack_1f8;
  undefined1 auStack_1f4 [36];
  undefined8 uStack_1d0;
  undefined4 uStack_1c8;
  undefined8 uStack_1a0;
  undefined4 uStack_198;
  undefined8 uStack_170;
  undefined4 uStack_168;
  undefined8 uStack_140;
  undefined4 uStack_138;
  undefined8 uStack_110;
  undefined4 uStack_108;
  undefined8 uStack_e0;
  undefined4 uStack_d8;
  undefined8 uStack_b0;
  undefined4 uStack_a8;
  longlong lStack_80;
  undefined4 uStack_78;
  ulonglong uStack_50;
  
  uStack_278 = 0xfffffffffffffffe;
  uStack_50 = _DAT_1808559e0 ^ (ulonglong)auStack_2e8;
  if (param_3 == (undefined8 *)0x0) {
    uVar6 = *(undefined8 *)(*(longlong *)(param_1 + 0x58) + 8);
  }
  else {
    uVar6 = param_3[1];
  }
  lVar5 = FUN_1806ca240(*(undefined8 *)(param_1 + 8),uVar6);
  if (*(longlong *)(lVar5 + 0x10) != 0) {
    FUN_180581f70(lVar5,1,0x2e);
  }
  FUN_180581d00(lVar5,*(undefined8 *)(param_2 + 0x18),0,0xffffffffffffffff);
  FUN_1806de590(param_1,*(undefined8 *)(param_2 + 0x18),lVar5,param_2);
  uVar6 = FUN_1806ca240(*(undefined8 *)(param_1 + 8),*(undefined8 *)(param_2 + 0x18));
  *param_4 = uVar6;
  param_4[1] = lVar5;
  param_4[6] = *(undefined8 *)(param_1 + 0x58);
  *(undefined4 *)(param_4 + 7) = *(undefined4 *)(param_2 + 0x20);
  *(char *)((longlong)param_4 + 0x44) = param_5;
  uStack_258 = 0xf;
  uStack_260 = 0;
  cStack_270 = '\0';
  FUN_180577f30(&cStack_270,*(undefined8 *)(param_2 + 0x18),0,0xffffffffffffffff);
  pcVar11 = (char *)CONCAT71(uStack_26f,cStack_270);
  pcVar8 = &cStack_270;
  if (0xf < uStack_258) {
    pcVar8 = pcVar11;
  }
  pcVar8 = pcVar8 + uStack_260;
  pcVar7 = &cStack_270;
  if (0xf < uStack_258) {
    pcVar7 = pcVar11;
  }
  if (pcVar7 != pcVar8) {
    do {
      if ((byte)(*pcVar7 + 0xbfU) < 0x1a) {
        *pcVar7 = *pcVar7 + ' ';
      }
      pcVar7 = pcVar7 + 1;
    } while (pcVar7 != pcVar8);
    pcVar11 = (char *)CONCAT71(uStack_26f,cStack_270);
  }
  uVar13 = uStack_260;
  plVar9 = *(longlong **)(param_2 + 0x18);
  uVar2 = plVar9[2];
  if (0xf < (ulonglong)plVar9[3]) {
    plVar9 = (longlong *)*plVar9;
  }
  pcVar8 = &cStack_270;
  if (0xf < uStack_258) {
    pcVar8 = pcVar11;
  }
  uVar12 = uVar2;
  if (uStack_260 < uVar2) {
    uVar12 = uStack_260;
  }
  if (uVar12 == 0) {
    uVar4 = 0;
  }
  else {
    uVar4 = func_0x00018074660a(pcVar8,plVar9);
  }
  if (uVar4 == 0) {
    if (uVar13 < uVar2) {
      uVar4 = 0xffffffff;
    }
    else {
      uVar4 = (uint)(uVar13 != uVar2);
    }
  }
  if (uVar4 == 0) {
    uVar6 = *param_4;
  }
  else {
    uVar6 = FUN_1806ca240(*(undefined8 *)(param_1 + 8),&cStack_270);
  }
  param_4[2] = uVar6;
  uVar6 = FUN_1806dc1f0(&uStack_250,*(undefined8 *)(param_2 + 0x18),1);
  uVar6 = FUN_1806ca240(*(undefined8 *)(param_1 + 8),uVar6);
  param_4[3] = uVar6;
  if (0xf < uStack_238) {
    func_0x000180745cac(uStack_250);
  }
  if ((*(uint *)(param_2 + 0x10) >> 8 & 1) == 0) {
    *(undefined1 *)(param_4 + 4) = 0;
    uVar6 = param_4[3];
  }
  else {
    *(undefined1 *)(param_4 + 4) = 1;
    uVar6 = FUN_1806ca240(*(undefined8 *)(param_1 + 8),*(undefined8 *)(param_2 + 0x48));
  }
  param_4[5] = uVar6;
  *(undefined4 *)((longlong)param_4 + 0x3c) = *(undefined4 *)(param_2 + 0x38);
  iVar1 = *(int *)(param_2 + 0x24);
  *(int *)(param_4 + 8) = iVar1;
  if ((*(char *)((longlong)param_4 + 0x44) != '\0') && (iVar1 == 2)) {
    puStack_2c8 = (undefined8 *)&UNK_180765f78;
    FUN_1806c8860(param_1,param_4[1],param_2);
  }
  param_4[10] = 0;
  param_4[0xc] = 0;
  param_4[0xd] = 0;
  param_4[0xe] = 0;
  *(byte *)(param_4 + 0x10) = (byte)(*(uint *)(param_2 + 0x10) >> 6) & 1;
  if (((*(uint *)(param_2 + 0x10) >> 6 & 1) != 0) && (*(int *)(param_4 + 8) == 3)) {
    puStack_2c8 = (undefined8 *)&UNK_180765fa8;
    FUN_1806c8860(param_1,param_4[1],param_2);
  }
  if ((*(uint *)(param_2 + 0x10) >> 3 & 1) == 0) goto code_r0x0001806cb2ea;
  uVar4 = 0;
  if ((*(uint *)(param_2 + 0x10) >> 6 & 1) == 0) {
    switch(*(undefined4 *)(&UNK_180762cf0 + (longlong)*(int *)((longlong)param_4 + 0x3c) * 4)) {
    case 1:
    case 3:
    case 6:
      *(undefined4 *)(param_4 + 0x11) = 0;
      break;
    case 2:
    case 4:
    case 5:
    case 8:
      goto code_r0x0001806cb19e;
    case 7:
code_r0x0001806cb16f:
      *(undefined1 *)(param_4 + 0x11) = 0;
      break;
    case 9:
      uVar6 = FUN_180571340();
      param_4[0x11] = uVar6;
    }
    goto code_r0x0001806cb2ea;
  }
  pcStack_288 = (char *)0x0;
  switch(*(undefined4 *)(&UNK_180762cf0 + (longlong)*(int *)((longlong)param_4 + 0x3c) * 4)) {
  case 1:
    plVar9 = *(longlong **)(param_2 + 0x40);
    if (0xf < (ulonglong)plVar9[3]) {
      plVar9 = (longlong *)*plVar9;
    }
    uVar14 = strtol(plVar9,&pcStack_288,0);
    *(undefined4 *)(param_4 + 0x11) = uVar14;
    break;
  case 2:
    plVar9 = *(longlong **)(param_2 + 0x40);
    if (0xf < (ulonglong)plVar9[3]) {
      plVar9 = (longlong *)*plVar9;
    }
    uVar6 = _strtoi64(plVar9,&pcStack_288,0);
    param_4[0x11] = uVar6;
    break;
  case 3:
    plVar9 = *(longlong **)(param_2 + 0x40);
    if (0xf < (ulonglong)plVar9[3]) {
      plVar9 = (longlong *)*plVar9;
    }
    uVar14 = strtoul(plVar9,&pcStack_288,0);
    *(undefined4 *)(param_4 + 0x11) = uVar14;
    break;
  case 4:
    plVar9 = *(longlong **)(param_2 + 0x40);
    if (0xf < (ulonglong)plVar9[3]) {
      plVar9 = (longlong *)*plVar9;
    }
    uVar6 = _strtoui64(plVar9,&pcStack_288,0);
    param_4[0x11] = uVar6;
    break;
  case 5:
    plVar9 = *(longlong **)(param_2 + 0x40);
    uVar2 = plVar9[2];
    plVar10 = plVar9;
    if (0xf < (ulonglong)plVar9[3]) {
      plVar10 = (longlong *)*plVar9;
    }
    uVar13 = 3;
    if (uVar2 < 3) {
      uVar13 = uVar2;
    }
    if (uVar13 != 0) {
      uVar4 = func_0x00018074660a(plVar10,&UNK_1807ca238);
    }
    if (uVar4 == 0) {
      if (uVar2 < 3) {
        uVar4 = 0xffffffff;
      }
      else {
        uVar4 = (uint)(uVar2 != 3);
      }
    }
    if (uVar4 == 0) {
      param_4[0x11] = *(undefined8 *)_Inf_exref;
    }
    else {
      plVar10 = plVar9;
      if (0xf < (ulonglong)plVar9[3]) {
        plVar10 = (longlong *)*plVar9;
      }
      uVar13 = 4;
      if (uVar2 < 4) {
        uVar13 = uVar2;
      }
      if (uVar13 == 0) {
        uVar4 = 0;
      }
      else {
        uVar4 = func_0x00018074660a(plVar10,&UNK_180765fd4);
      }
      if (uVar4 == 0) {
        if (uVar2 < 4) {
          uVar4 = 0xffffffff;
        }
        else {
          uVar4 = (uint)(uVar2 != 4);
        }
      }
      if (uVar4 == 0) {
        param_4[0x11] =
             CONCAT44((uint)((ulonglong)*(undefined8 *)_Inf_exref >> 0x20) ^ _UNK_1807ee894,
                      (uint)*(undefined8 *)_Inf_exref ^ _UNK_1807ee890);
      }
      else {
        plVar10 = plVar9;
        if (0xf < (ulonglong)plVar9[3]) {
          plVar10 = (longlong *)*plVar9;
        }
        uVar13 = 3;
        if (uVar2 < 3) {
          uVar13 = uVar2;
        }
        if (uVar13 == 0) {
          uVar4 = 0;
        }
        else {
          uVar4 = func_0x00018074660a(plVar10,&UNK_1807ca230);
        }
        if (uVar4 == 0) {
          if (uVar2 < 3) {
            uVar4 = 0xffffffff;
          }
          else {
            uVar4 = (uint)(uVar2 != 3);
          }
        }
        if (uVar4 != 0) {
          if (0xf < (ulonglong)plVar9[3]) {
            plVar9 = (longlong *)*plVar9;
          }
          uVar6 = FUN_180728410(plVar9,&pcStack_288);
          param_4[0x11] = uVar6;
          break;
        }
        param_4[0x11] = *(undefined8 *)_Nan_exref;
      }
    }
    goto code_r0x0001806cb2ea;
  case 6:
    plVar9 = *(longlong **)(param_2 + 0x40);
    uVar2 = plVar9[2];
    plVar10 = plVar9;
    if (0xf < (ulonglong)plVar9[3]) {
      plVar10 = (longlong *)*plVar9;
    }
    uVar13 = 3;
    if (uVar2 < 3) {
      uVar13 = uVar2;
    }
    if (uVar13 != 0) {
      uVar4 = func_0x00018074660a(plVar10,&UNK_1807ca238);
    }
    if (uVar4 == 0) {
      if (uVar2 < 3) {
        uVar4 = 0xffffffff;
      }
      else {
        uVar4 = (uint)(uVar2 != 3);
      }
    }
    if (uVar4 == 0) {
      *(undefined4 *)(param_4 + 0x11) = *(undefined4 *)_FInf_exref;
    }
    else {
      plVar10 = plVar9;
      if (0xf < (ulonglong)plVar9[3]) {
        plVar10 = (longlong *)*plVar9;
      }
      uVar13 = 4;
      if (uVar2 < 4) {
        uVar13 = uVar2;
      }
      if (uVar13 == 0) {
        uVar4 = 0;
      }
      else {
        uVar4 = func_0x00018074660a(plVar10,&UNK_180765fd4);
      }
      if (uVar4 == 0) {
        if (uVar2 < 4) {
          uVar4 = 0xffffffff;
        }
        else {
          uVar4 = (uint)(uVar2 != 4);
        }
      }
      if (uVar4 == 0) {
        *(uint *)(param_4 + 0x11) = *(uint *)_FInf_exref ^ _UNK_180767a20;
      }
      else {
        plVar10 = plVar9;
        if (0xf < (ulonglong)plVar9[3]) {
          plVar10 = (longlong *)*plVar9;
        }
        uVar13 = 3;
        if (uVar2 < 3) {
          uVar13 = uVar2;
        }
        if (uVar13 == 0) {
          uVar4 = 0;
        }
        else {
          uVar4 = func_0x00018074660a(plVar10,&UNK_1807ca230);
        }
        if (uVar4 == 0) {
          if (uVar2 < 3) {
            uVar4 = 0xffffffff;
          }
          else {
            uVar4 = (uint)(uVar2 != 3);
          }
        }
        if (uVar4 != 0) {
          if (0xf < (ulonglong)plVar9[3]) {
            plVar9 = (longlong *)*plVar9;
          }
          FUN_180728410(plVar9,&pcStack_288);
          uVar14 = func_0x000180728510();
          *(undefined4 *)(param_4 + 0x11) = uVar14;
          break;
        }
        *(undefined4 *)(param_4 + 0x11) = *(undefined4 *)_FNan_exref;
      }
    }
    goto code_r0x0001806cb2ea;
  case 7:
    plVar9 = *(longlong **)(param_2 + 0x40);
    uVar2 = plVar9[2];
    plVar10 = plVar9;
    if (0xf < (ulonglong)plVar9[3]) {
      plVar10 = (longlong *)*plVar9;
    }
    uVar13 = 4;
    if (uVar2 < 4) {
      uVar13 = uVar2;
    }
    if (uVar13 != 0) {
      uVar4 = func_0x00018074660a(plVar10,&UNK_1807c90a8);
    }
    if (uVar4 == 0) {
      if (uVar2 < 4) {
        uVar4 = 0xffffffff;
      }
      else {
        uVar4 = (uint)(uVar2 != 4);
      }
    }
    if (uVar4 != 0) {
      if (0xf < (ulonglong)plVar9[3]) {
        plVar9 = (longlong *)*plVar9;
      }
      uVar13 = 5;
      if (uVar2 < 5) {
        uVar13 = uVar2;
      }
      if (uVar13 == 0) {
        uVar4 = 0;
      }
      else {
        uVar4 = func_0x00018074660a(plVar9,&UNK_1807c90a0);
      }
      if (uVar4 == 0) {
        if (uVar2 < 5) {
          uVar4 = 0xffffffff;
        }
        else {
          uVar4 = (uint)(uVar2 != 5);
        }
      }
      if (uVar4 == 0) goto code_r0x0001806cb16f;
      puStack_2c8 = (undefined8 *)&UNK_180765fe0;
      FUN_1806c8860(param_1,param_4[1],param_2,4);
      break;
    }
    *(undefined1 *)(param_4 + 0x11) = 1;
    goto code_r0x0001806cb2ea;
  case 8:
code_r0x0001806cb19e:
    param_4[0x11] = 0;
    goto code_r0x0001806cb2ea;
  case 9:
    if (*(int *)((longlong)param_4 + 0x3c) == 0xc) {
      uVar6 = FUN_180701e90(&uStack_250);
      uVar6 = FUN_1806ca240(*(undefined8 *)(param_1 + 8),uVar6);
      param_4[0x11] = uVar6;
      if (0xf < uStack_238) {
        func_0x000180745cac(uStack_250);
      }
    }
    else {
      uVar6 = FUN_1806ca240(*(undefined8 *)(param_1 + 8),*(undefined8 *)(param_2 + 0x40));
      param_4[0x11] = uVar6;
    }
    break;
  case 10:
    puStack_2c8 = (undefined8 *)&UNK_180766008;
    FUN_1806c8860(param_1,param_4[1],param_2,4);
    *(undefined1 *)(param_4 + 0x10) = 0;
    break;
  default:
    goto code_r0x0001806cb2ea;
  }
  if ((pcStack_288 != (char *)0x0) &&
     ((*(longlong *)(*(longlong *)(param_2 + 0x40) + 0x10) == 0 || (*pcStack_288 != '\0')))) {
    uVar6 = FUN_1805fb7b0(auStack_220,&UNK_180766030);
    puStack_2c8 = (undefined8 *)FUN_180583260(&uStack_250,uVar6,&UNK_180765bd0);
    FUN_1806c8710(param_1,param_4[1],param_2,4);
    if (0xf < uStack_238) {
      func_0x000180745cac(uStack_250);
    }
    uStack_238 = 0xf;
    uStack_240 = 0;
    uStack_250 = uStack_250 & 0xffffffffffffff00;
    if (0xf < uStack_208) {
      func_0x000180745cac(auStack_220[0]);
    }
  }
code_r0x0001806cb2ea:
  iVar1 = *(int *)(param_4 + 7);
  if (iVar1 < 1) {
    puStack_2c8 = (undefined8 *)&UNK_180766050;
    FUN_1806c8860(param_1,param_4[1],param_2,1);
code_r0x0001806cb5e3:
    if (param_5 == '\0') goto code_r0x0001806cb64b;
    if ((*(uint *)(param_2 + 0x10) >> 5 & 1) == 0) {
      puStack_2c8 = (undefined8 *)&UNK_180766110;
      FUN_1806c8860(param_1,param_4[1],param_2,3);
    }
    param_4[0xc] = param_3;
    if ((*(uint *)(param_2 + 0x10) >> 7 & 1) != 0) {
      puStack_2c8 = (undefined8 *)&UNK_180766150;
      FUN_1806c8860(param_1,param_4[1],param_2,9);
    }
  }
  else {
    if ((param_5 != '\0') || (iVar1 < 0x20000000)) {
      if ((18999 < iVar1) && (iVar1 < 20000)) {
        uStack_250 = func_0x000180700ef0(19999,auStack_244);
        lVar5 = -1;
        do {
          lVar5 = lVar5 + 1;
        } while (*(char *)(uStack_250 + lVar5) != '\0');
        uStack_248 = (undefined4)lVar5;
        lStack_200 = func_0x000180700ef0(19000,auStack_1f4);
        lVar5 = -1;
        do {
          lVar5 = lVar5 + 1;
        } while (*(char *)(lStack_200 + lVar5) != '\0');
        uStack_1f8 = (undefined4)lVar5;
        lStack_80 = 0;
        uStack_78 = 0xffffffff;
        uStack_e0 = 0;
        uStack_d8 = 0xffffffff;
        uStack_140 = 0;
        uStack_138 = 0xffffffff;
        uStack_1a0 = 0;
        uStack_198 = 0xffffffff;
        uStack_110 = 0;
        uStack_108 = 0xffffffff;
        uStack_b0 = 0;
        uStack_a8 = 0xffffffff;
        uStack_170 = 0;
        uStack_168 = 0xffffffff;
        uStack_1d0 = 0;
        uStack_1c8 = 0xffffffff;
        plStack_290 = &lStack_80;
        puStack_298 = &uStack_e0;
        puStack_2a0 = &uStack_140;
        puStack_2a8 = &uStack_1a0;
        puStack_2b0 = &uStack_110;
        puStack_2b8 = &uStack_b0;
        ppcStack_2c0 = (char **)&uStack_170;
        puStack_2c8 = &uStack_1d0;
        puStack_2c8 = (undefined8 *)
                      FUN_18072b750(auStack_220,&UNK_1807660b0,&lStack_200,&uStack_250);
        FUN_1806c8710(param_1,param_4[1],param_2,1);
        if (0xf < uStack_208) {
          func_0x000180745cac(auStack_220[0]);
        }
      }
      goto code_r0x0001806cb5e3;
    }
    uStack_250 = func_0x000180700ef0(0x1fffffff,auStack_244);
    lVar5 = -1;
    do {
      lVar5 = lVar5 + 1;
    } while (*(char *)(uStack_250 + lVar5) != '\0');
    uStack_248 = (undefined4)lVar5;
    lStack_200 = 0;
    uStack_1f8 = 0xffffffff;
    uStack_1d0 = 0;
    uStack_1c8 = 0xffffffff;
    uStack_170 = 0;
    uStack_168 = 0xffffffff;
    uStack_b0 = 0;
    uStack_a8 = 0xffffffff;
    uStack_110 = 0;
    uStack_108 = 0xffffffff;
    uStack_1a0 = 0;
    uStack_198 = 0xffffffff;
    uStack_140 = 0;
    uStack_138 = 0xffffffff;
    uStack_e0 = 0;
    uStack_d8 = 0xffffffff;
    lStack_80 = 0;
    uStack_78 = 0xffffffff;
    plStack_290 = &lStack_200;
    puStack_298 = &uStack_1d0;
    puStack_2a0 = &uStack_170;
    puStack_2a8 = &uStack_b0;
    puStack_2b0 = &uStack_110;
    puStack_2b8 = &uStack_1a0;
    ppcStack_2c0 = (char **)&uStack_140;
    puStack_2c8 = &uStack_e0;
    puStack_2c8 = (undefined8 *)FUN_18072b750(auStack_220,&UNK_180766080,&uStack_250,&lStack_80);
    FUN_1806c8710(param_1,param_4[1],param_2,1);
    if (0xf < uStack_208) {
      func_0x000180745cac(auStack_220[0]);
    }
code_r0x0001806cb64b:
    if ((*(uint *)(param_2 + 0x10) >> 5 & 1) != 0) {
      puStack_2c8 = (undefined8 *)&UNK_180766198;
      FUN_1806c8860(param_1,param_4[1],param_2,3);
    }
    param_4[10] = param_3;
    if ((*(uint *)(param_2 + 0x10) >> 7 & 1) != 0) {
      iVar1 = *(int *)(param_2 + 0x3c);
      if ((-1 < iVar1) && (iVar1 < *(int *)(param_3 + 7))) {
        param_4[0xb] = (longlong)iVar1 * 0x30 + param_3[8];
        goto code_r0x0001806cb804;
      }
      puVar3 = (ulonglong *)*param_3;
      uStack_250 = (ulonglong)puVar3;
      if (0xf < puVar3[3]) {
        uStack_250 = *puVar3;
      }
      uStack_248 = (undefined4)puVar3[2];
      lStack_200 = func_0x000180700ef0((longlong)iVar1,auStack_1f4);
      lVar5 = -1;
      do {
        lVar5 = lVar5 + 1;
      } while (*(char *)(lStack_200 + lVar5) != '\0');
      uStack_1f8 = (undefined4)lVar5;
      lStack_80 = 0;
      uStack_78 = 0xffffffff;
      uStack_e0 = 0;
      uStack_d8 = 0xffffffff;
      uStack_140 = 0;
      uStack_138 = 0xffffffff;
      uStack_1a0 = 0;
      uStack_198 = 0xffffffff;
      uStack_110 = 0;
      uStack_108 = 0xffffffff;
      uStack_b0 = 0;
      uStack_a8 = 0xffffffff;
      uStack_170 = 0;
      uStack_168 = 0xffffffff;
      uStack_1d0 = 0;
      uStack_1c8 = 0xffffffff;
      plStack_290 = &lStack_80;
      puStack_298 = &uStack_e0;
      puStack_2a0 = &uStack_140;
      puStack_2a8 = &uStack_1a0;
      puStack_2b0 = &uStack_110;
      puStack_2b8 = &uStack_b0;
      ppcStack_2c0 = (char **)&uStack_170;
      puStack_2c8 = &uStack_1d0;
      puStack_2c8 = (undefined8 *)FUN_18072b750(auStack_220,&UNK_1807661e0,&lStack_200,&uStack_250);
      FUN_1806c8710(param_1,param_4[1],param_2,9);
      if (0xf < uStack_208) {
        func_0x000180745cac(auStack_220[0]);
      }
    }
  }
  param_4[0xb] = 0;
code_r0x0001806cb804:
  if ((*(uint *)(param_2 + 0x10) >> 9 & 1) == 0) {
    param_4[0xf] = 0;
  }
  else {
    lVar5 = *(longlong *)(param_2 + 0x50);
    if (lVar5 == 0) {
      lVar5 = *(longlong *)(lRam000000018085d120 + 0x50);
    }
    puStack_2c8 = param_4;
    FUN_1806c1310(param_1,param_4[1],param_4[1],lVar5);
  }
  pcStack_288 = (char *)CONCAT44(pcStack_288._4_4_,2);
  ppcStack_2c0 = &pcStack_288;
  puStack_2c8 = (undefined8 *)param_2;
  puStack_280 = param_4;
  FUN_1806c96c0(param_1,param_4[1],param_3,*param_4);
  if (0xf < uStack_258) {
    func_0x000180745cac(CONCAT71(uStack_26f,cStack_270));
  }
  FUN_180745b60(uStack_50 ^ (ulonglong)auStack_2e8);
  return;
}

