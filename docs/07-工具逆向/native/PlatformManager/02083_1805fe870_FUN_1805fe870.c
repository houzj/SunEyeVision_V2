
/* WARNING: Removing unreachable block (ram,0x0001805fef34) */
/* WARNING: Removing unreachable block (ram,0x0001805fed06) */
/* WARNING: Removing unreachable block (ram,0x0001805fed44) */
/* WARNING: Removing unreachable block (ram,0x0001805fef72) */
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1805fe870(longlong param_1,longlong param_2,longlong param_3,undefined8 param_4)

{
  char cVar1;
  undefined8 uVar2;
  longlong *plVar3;
  int *piVar4;
  ulonglong uVar5;
  longlong *plVar6;
  undefined8 *puVar7;
  ulonglong *puVar8;
  longlong lVar9;
  int iVar10;
  int *piVar11;
  ulonglong uVar12;
  undefined *puVar13;
  uint uVar14;
  ushort uVar15;
  int *piVar16;
  undefined1 auStack_2f8 [32];
  undefined4 uStack_2d8;
  undefined *puStack_2d0;
  uint uStack_2b8;
  undefined8 uStack_2b0;
  undefined8 uStack_2a8;
  char *pcStack_2a0;
  undefined1 *puStack_298;
  longlong lStack_290;
  undefined8 uStack_288;
  longlong lStack_280;
  undefined8 uStack_278;
  longlong lStack_270;
  undefined8 *puStack_268;
  undefined8 uStack_260;
  undefined8 uStack_258;
  undefined8 uStack_250;
  undefined8 uStack_248;
  undefined8 uStack_240;
  undefined8 uStack_238;
  undefined4 uStack_230;
  undefined1 uStack_22c;
  undefined *puStack_228;
  undefined *puStack_220;
  undefined1 *puStack_218;
  undefined1 *puStack_210;
  undefined8 uStack_208;
  undefined8 uStack_200;
  undefined8 uStack_1f8;
  undefined8 uStack_1f0;
  undefined8 uStack_1e8;
  undefined8 uStack_1e0;
  undefined4 uStack_1d8;
  undefined8 uStack_1d0;
  undefined4 uStack_1c8;
  undefined1 auStack_1b8 [8];
  ulonglong *puStack_1b0;
  undefined1 auStack_1a8 [8];
  undefined8 uStack_1a0;
  undefined1 auStack_198 [16];
  undefined1 uStack_188;
  undefined7 uStack_187;
  undefined8 uStack_178;
  ulonglong uStack_170;
  undefined1 uStack_168;
  undefined7 uStack_167;
  undefined8 uStack_158;
  ulonglong uStack_150;
  ulonglong uStack_148;
  ulonglong uStack_140;
  longlong *plStack_138;
  longlong *plStack_130;
  undefined8 uStack_128;
  undefined8 uStack_120;
  undefined8 uStack_118;
  longlong lStack_110;
  undefined8 uStack_108;
  undefined8 uStack_100;
  int iStack_f8;
  int iStack_f4;
  undefined8 uStack_f0;
  undefined8 uStack_e8;
  undefined8 uStack_e0;
  undefined8 uStack_d8;
  undefined8 uStack_d0;
  undefined8 uStack_c8;
  undefined8 uStack_c0;
  undefined8 uStack_b8;
  undefined8 uStack_b0;
  uint auStack_a8 [2];
  ulonglong uStack_a0;
  undefined8 uStack_80;
  undefined8 uStack_78;
  ulonglong uStack_48;
  
  uStack_1a0 = 0xfffffffffffffffe;
  uStack_48 = _DAT_1808559e0 ^ (ulonglong)auStack_2f8;
  lStack_280 = param_2;
  uStack_278 = param_4;
  lStack_270 = param_3;
  if ((param_2 == 0) || (param_3 == 0)) {
    cVar1 = FUN_18057a5b0(4);
    if (cVar1 != '\0') {
      uVar2 = FUN_18057a310();
      uStack_2d8 = 0x3b7;
      FUN_18057a4b0(uVar2,4,&UNK_1807dd578,&UNK_1807dd618);
    }
    goto code_r0x0001805ff45d;
  }
  cVar1 = FUN_18057a5b0(2);
  if (cVar1 != '\0') {
    uVar2 = FUN_18057a310();
    uStack_2d8 = 0x3bb;
    FUN_18057a4b0(uVar2,2,&UNK_1807dd6b8,&UNK_1807dd618);
  }
  if ((*(int *)(param_1 + 0x28) == -1) && (cVar1 = FUN_18057a5b0(2), cVar1 != '\0')) {
    uVar2 = FUN_18057a310();
    uStack_2d8 = 0x5e;
    FUN_18057a4b0(uVar2,2,&UNK_1807dd2e0,&UNK_1807dd308);
  }
  LOCK();
  *(int *)(param_1 + 0x7f954) = *(int *)(param_1 + 0x7f954) + 1;
  UNLOCK();
  uVar14 = *(uint *)(param_1 + 0x7f954);
  uStack_148 = 0;
  plVar6 = (longlong *)0x0;
  uStack_140 = 0;
  plStack_138 = (longlong *)0x0;
  plStack_130 = (longlong *)0x0;
  uStack_128 = 0;
  uStack_120 = 0;
  uStack_118 = 0;
  lStack_110 = 0;
  uStack_108 = 0;
  uStack_100 = 0x400;
  iStack_f8 = 0;
  uStack_f0 = 0;
  uStack_2b8 = uVar14;
  plVar3 = (longlong *)__2_YAPEAX_K_Z(0x28);
  if (plVar3 != (longlong *)0x0) {
    *plVar3 = 0;
    plVar3[1] = 0x10000;
    plVar3[2] = 0;
    plVar3[3] = 0;
    plVar3[4] = 0;
    plVar6 = plVar3;
  }
  puStack_228 = &UNK_1807dd0b0;
  puStack_220 = &UNK_1807dd0b0;
  uStack_208 = uStack_128;
  uStack_200 = 0;
  uStack_1f8 = 0;
  uStack_1f0 = 0;
  uStack_1e8 = 0;
  uStack_1e0 = 0x100;
  uStack_1d8 = 0;
  uStack_1d0 = 0;
  uStack_1c8 = 2;
  puStack_1b0 = &uStack_148;
  plStack_138 = plVar6;
  plStack_130 = plVar6;
  piVar4 = (int *)FUN_180600f10(&uStack_208,auStack_198,&puStack_228,&uStack_148);
  iStack_f8 = *piVar4;
  iStack_f4 = piVar4[1];
  uStack_f0 = *(undefined8 *)(piVar4 + 2);
  if ((iStack_f8 == 0) && (&uStack_148 != (ulonglong *)(lStack_110 + -0x10))) {
    uStack_148 = *(ulonglong *)(lStack_110 + -0x10);
    uStack_140 = *(ulonglong *)(lStack_110 + -8);
    *(undefined2 *)(lStack_110 + -2) = 0;
  }
  lStack_110 = uStack_118;
  free();
  uStack_118 = 0;
  lStack_110 = 0;
  uStack_108 = 0;
  free(uStack_1f8);
  __3_YAXPEAX_Z(uStack_200);
  if (iStack_f8 == 0) {
    uVar12 = uStack_148 & 0xffffffff;
    uVar5 = uStack_140 & 0xffffffffffff;
    plVar6 = (longlong *)FUN_1805fb710(&uStack_148,auStack_1a8,&UNK_1807d7690);
    if (*plVar6 == uVar12 * 0x20 + uVar5) {
      cVar1 = FUN_18057a5b0(4);
      if (cVar1 != '\0') {
        uVar2 = FUN_18057a310();
        uStack_2d8 = 0x3d5;
        FUN_18057a4b0(uVar2,4,&UNK_1807dd5b8,&UNK_1807dd618);
      }
      plVar6 = plStack_130;
      if (plStack_130 != (longlong *)0x0) {
        if (*plStack_130 == 0) goto code_r0x0001805feb50;
        do {
          if (*plVar6 == plVar6[2]) goto code_r0x0001805feb50;
          lVar9 = *(longlong *)(*plVar6 + 0x10);
          free(*plVar6);
          *plVar6 = lVar9;
        } while (lVar9 != 0);
        goto code_r0x0001805feb62;
      }
    }
    else {
      uStack_d0 = 0x4050001807d7690;
      uStack_d8 = 4;
      piVar4 = (int *)(uStack_140 & 0xffffffffffff);
      uVar5 = uStack_148 & 0xffffffff;
      if (piVar4 != piVar4 + uVar5 * 8) {
        do {
          uStack_c8 = 0;
          uStack_c0 = 0x1f6000000000000;
          cVar1 = FUN_1805fc0f0(piVar4,&uStack_c8);
          if (cVar1 == '\0') {
            uVar15 = *(ushort *)((longlong)piVar4 + 0xe) & 0x1000;
            if (uVar15 == 0) {
              iVar10 = *piVar4;
            }
            else {
              iVar10 = 0xd - *(char *)((longlong)piVar4 + 0xd);
            }
            if (iVar10 == 4) {
              piVar16 = piVar4;
              if (uVar15 == 0) {
                piVar16 = (int *)(*(ulonglong *)(piVar4 + 2) & 0xffffffffffff);
              }
              if ((piVar16 == (int *)&UNK_1807d7690) ||
                 (iVar10 = func_0x00018074660a(), iVar10 == 0)) {
                uVar5 = uStack_148 & 0xffffffff;
                uVar14 = uStack_2b8;
                break;
              }
            }
          }
          piVar4 = piVar4 + 8;
          uVar5 = uStack_148 & 0xffffffff;
          uVar14 = uStack_2b8;
        } while (piVar4 != (int *)(uVar5 * 0x20 + (uStack_140 & 0xffffffffffff)));
      }
      piVar16 = (int *)0x1808793b8;
      if (piVar4 == (int *)(uVar5 * 0x20 + (uStack_140 & 0xffffffffffff))) {
        uRam00000001808793b8 = 0;
        uRam00000001808793c0 = 0;
        piVar4 = (int *)0x1808793b8;
      }
      else {
        piVar4 = piVar4 + 4;
      }
      puVar7 = (undefined8 *)FUN_1805fb9b0(piVar4,&UNK_1807d7650);
      if (puVar7 != (undefined8 *)0x0) {
        puVar7[1] = 0;
        *puVar7 = 0xfa9;
        *(undefined2 *)((longlong)puVar7 + 0xe) = 0x1f6;
      }
      puVar8 = (ulonglong *)FUN_1805fb9b0(piVar4,&UNK_1807dd5ac);
      if (puVar8 != (ulonglong *)0x0) {
        puVar8[1] = 0;
        *puVar8 = (ulonglong)uVar14;
        *(ushort *)((longlong)puVar8 + 0xe) = ~(ushort)(uVar14 >> 0x1a) & 0x20 | 0x1d6;
      }
      uStack_e0 = 0x4050001807dd648;
      uStack_e8 = 4;
      piVar4 = (int *)(uStack_140 & 0xffffffffffff);
      uVar5 = uStack_148 & 0xffffffff;
      if (piVar4 != piVar4 + uVar5 * 8) {
        do {
          uStack_b8 = 0;
          uStack_b0 = 0x1f6000000000000;
          cVar1 = FUN_1805fc0f0(piVar4,&uStack_b8);
          if (cVar1 == '\0') {
            uVar15 = *(ushort *)((longlong)piVar4 + 0xe) & 0x1000;
            if (uVar15 == 0) {
              iVar10 = *piVar4;
            }
            else {
              iVar10 = 0xd - *(char *)((longlong)piVar4 + 0xd);
            }
            if (iVar10 == 4) {
              piVar11 = piVar4;
              if (uVar15 == 0) {
                piVar11 = (int *)(*(ulonglong *)(piVar4 + 2) & 0xffffffffffff);
              }
              if ((piVar11 == (int *)&UNK_1807dd648) ||
                 (iVar10 = func_0x00018074660a(), iVar10 == 0)) {
                uVar5 = uStack_148 & 0xffffffff;
                break;
              }
            }
          }
          piVar4 = piVar4 + 8;
          uVar5 = uStack_148 & 0xffffffff;
        } while (piVar4 != (int *)(uVar5 * 0x20 + (uStack_140 & 0xffffffffffff)));
      }
      if (piVar4 == (int *)(uVar5 * 0x20 + (uStack_140 & 0xffffffffffff))) {
        uRam00000001808793b8 = 0;
        uRam00000001808793c0 = 0;
      }
      else {
        piVar16 = piVar4 + 4;
      }
      lVar9 = 0;
      uVar2 = FUN_1805fb9b0(piVar16,&UNK_1807dd638);
      FUN_180600de0(uVar2,lStack_280);
      uStack_2b0 = 0;
      uStack_2a8 = 0;
      pcStack_2a0 = (char *)0x0;
      puStack_298 = (undefined1 *)0x0;
      lStack_290 = 0;
      uStack_288 = 0x100;
      puStack_268 = &uStack_2b0;
      uStack_260 = 0;
      uStack_258 = 0;
      uStack_250 = 0;
      uStack_248 = 0;
      uStack_240 = 0;
      uStack_238 = 0x200;
      uStack_230 = 0x144;
      uStack_22c = 0;
      FUN_18063b3c0(&uStack_148,&puStack_268);
      free(uStack_250);
      __3_YAXPEAX_Z(uStack_258);
      if (lStack_290 - (longlong)puStack_298 < 1) {
        FUN_1805fbdb0(&uStack_2b0,1);
      }
      *puStack_298 = 0;
      uStack_150 = 0xf;
      uStack_158 = 0;
      uStack_168 = 0;
      if (*pcStack_2a0 != '\0') {
        lVar9 = -1;
        do {
          lVar9 = lVar9 + 1;
        } while (pcStack_2a0[lVar9] != '\0');
      }
      FUN_180577de0(&uStack_168,pcStack_2a0,lVar9);
      uStack_170 = 0xf;
      uStack_178 = 0;
      uStack_188 = 0;
      FUN_180577de0(&uStack_188,&UNK_1807c90ad,0);
      puStack_2d0 = &uStack_188;
      uStack_2d8 = 15000;
      iVar10 = FUN_180600170(param_1,&uStack_168,uStack_2b8,0xfa9);
      if (iVar10 == 0) {
        FUN_1805fb460(auStack_a8);
        puStack_218 = &uStack_188;
        if (0xf < uStack_170) {
          puStack_218 = (undefined1 *)CONCAT71(uStack_187,uStack_188);
        }
        puStack_210 = puStack_218;
        lVar9 = FUN_180600e40(auStack_a8,&puStack_218);
        if (*(int *)(lVar9 + 0x50) == 0) {
          plVar6 = (longlong *)FUN_1805fb710(auStack_a8,auStack_1b8,&UNK_1807dd648);
          if (*plVar6 == (ulonglong)auStack_a8[0] * 0x20 + (uStack_a0 & 0xffffffffffff)) {
            cVar1 = FUN_18057a5b0(4);
            if (cVar1 != '\0') {
              uVar2 = FUN_18057a310();
              uStack_2d8 = 0x3f7;
              FUN_18057a4b0(uVar2,4,&UNK_1807dd668,&UNK_1807dd618);
            }
          }
          else {
            uVar2 = FUN_1805fb9b0(auStack_a8,&UNK_1807dd648);
            uVar5 = FUN_1805fb9b0(uVar2,&UNK_1807dd638);
            if ((*(ushort *)(uVar5 + 0xe) & 0x1000) == 0) {
              uVar5 = *(ulonglong *)(uVar5 + 8) & 0xffffffffffff;
            }
            if (uVar5 != 0) {
              piVar4 = (int *)FUN_1805fb9b0(uVar2,&UNK_1807dd638);
              if ((*(ushort *)((longlong)piVar4 + 0xe) & 0x1000) == 0) {
                iVar10 = *piVar4;
              }
              else {
                iVar10 = 0xd - *(char *)((longlong)piVar4 + 0xd);
              }
              uVar5 = FUN_1805fb9b0(uVar2,&UNK_1807dd638);
              if ((*(ushort *)(uVar5 + 0xe) & 0x1000) == 0) {
                uVar5 = *(ulonglong *)(uVar5 + 8) & 0xffffffffffff;
              }
              FUN_180577de0(uStack_278,uVar5,iVar10);
            }
          }
        }
        else {
          cVar1 = FUN_18057a5b0(4);
          if (cVar1 != '\0') {
            puVar13 = &uStack_188;
            if (0xf < uStack_170) {
              puVar13 = (undefined *)CONCAT71(uStack_187,uStack_188);
            }
            uVar2 = FUN_18057a310();
            uStack_2d8 = 0x3f1;
            puStack_2d0 = puVar13;
            FUN_18057a4b0(uVar2,4,&UNK_1807dd690,&UNK_1807dd618);
          }
        }
        FUN_1805fb620(auStack_a8);
        free(uStack_78);
        __3_YAXPEAX_Z(uStack_80);
      }
      if (0xf < uStack_170) {
        __3_YAXPEAX_Z(CONCAT71(uStack_187,uStack_188));
      }
      uStack_170 = 0xf;
      uStack_178 = 0;
      uStack_188 = 0;
      if (0xf < uStack_150) {
        __3_YAXPEAX_Z(CONCAT71(uStack_167,uStack_168));
      }
      uStack_150 = 0xf;
      uStack_158 = 0;
      uStack_168 = 0;
      free(pcStack_2a0);
      __3_YAXPEAX_Z(uStack_2a8);
      FUN_1805fb620(&uStack_148);
    }
  }
  else {
    cVar1 = FUN_18057a5b0(4);
    if (cVar1 != '\0') {
      uVar2 = FUN_18057a310();
      puStack_2d0 = &UNK_1807dd0b0;
      uStack_2d8 = 0x3cf;
      FUN_18057a4b0(uVar2,4,&UNK_1807dd5f0,&UNK_1807dd618);
    }
    plVar6 = plStack_130;
    if (plStack_130 != (longlong *)0x0) {
      if (*plStack_130 == 0) {
code_r0x0001805feb50:
        lVar9 = *plVar6;
        if ((lVar9 != 0) && (lVar9 == plVar6[2])) {
          *(undefined8 *)(lVar9 + 8) = 0;
        }
      }
      else {
        do {
          if (*plVar6 == plVar6[2]) goto code_r0x0001805feb50;
          lVar9 = *(longlong *)(*plVar6 + 0x10);
          free(*plVar6);
          *plVar6 = lVar9;
        } while (lVar9 != 0);
      }
code_r0x0001805feb62:
      __3_YAXPEAX_Z(plVar6[4]);
      __3_YAXPEAX_Z(plVar6);
    }
  }
  free(uStack_118);
  __3_YAXPEAX_Z(uStack_120);
  cVar1 = FUN_18057a5b0(2);
  if (cVar1 != '\0') {
    uVar2 = FUN_18057a310();
    uStack_2d8 = 0x406;
    FUN_18057a4b0(uVar2,2,&UNK_1807dd650,&UNK_1807dd618);
  }
code_r0x0001805ff45d:
  FUN_180745b60(uStack_48 ^ (ulonglong)auStack_2f8);
  return;
}

