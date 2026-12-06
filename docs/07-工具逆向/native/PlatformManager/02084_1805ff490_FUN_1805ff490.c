
/* WARNING: Removing unreachable block (ram,0x0001805ffb18) */
/* WARNING: Removing unreachable block (ram,0x0001805ff906) */
/* WARNING: Removing unreachable block (ram,0x0001805ff949) */
/* WARNING: Removing unreachable block (ram,0x0001805ffb5b) */
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1805ff490(longlong param_1,ulonglong param_2)

{
  char cVar1;
  undefined8 uVar2;
  longlong *plVar3;
  int *piVar4;
  ulonglong uVar5;
  longlong *plVar6;
  undefined8 *puVar7;
  ulonglong *puVar8;
  undefined4 *puVar9;
  int iVar10;
  undefined4 uVar11;
  int *piVar12;
  ulonglong uVar13;
  longlong lVar14;
  uint uVar15;
  longlong lVar16;
  undefined *puVar17;
  ushort uVar18;
  int *piVar19;
  undefined1 auStack_268 [32];
  undefined4 uStack_248;
  undefined *puStack_240;
  uint uStack_228;
  undefined8 uStack_220;
  undefined8 uStack_218;
  char *pcStack_210;
  undefined1 *puStack_208;
  longlong lStack_200;
  undefined8 uStack_1f8;
  undefined *puStack_1f0;
  undefined *puStack_1e8;
  undefined8 *puStack_1d8;
  undefined8 uStack_1d0;
  undefined8 uStack_1c8;
  undefined8 uStack_1c0;
  undefined8 uStack_1b8;
  undefined8 uStack_1b0;
  undefined8 uStack_1a8;
  undefined4 uStack_1a0;
  undefined1 uStack_19c;
  undefined8 uStack_198;
  undefined8 uStack_190;
  undefined8 uStack_188;
  undefined8 uStack_180;
  undefined8 uStack_178;
  undefined8 uStack_170;
  undefined4 uStack_168;
  undefined8 uStack_160;
  undefined4 uStack_158;
  undefined1 auStack_148 [8];
  ulonglong *puStack_140;
  undefined8 uStack_138;
  undefined1 auStack_130 [16];
  undefined8 uStack_120;
  undefined8 uStack_118;
  undefined8 uStack_110;
  undefined8 uStack_108;
  ulonglong uStack_f8;
  ulonglong uStack_f0;
  longlong *plStack_e8;
  longlong *plStack_e0;
  undefined8 uStack_d8;
  undefined8 uStack_d0;
  undefined8 uStack_c8;
  longlong lStack_c0;
  undefined8 uStack_b8;
  undefined8 uStack_b0;
  int iStack_a8;
  int iStack_a4;
  undefined8 uStack_a0;
  undefined1 uStack_98;
  undefined7 uStack_97;
  undefined8 uStack_88;
  ulonglong uStack_80;
  undefined1 uStack_78;
  undefined7 uStack_77;
  undefined8 uStack_68;
  ulonglong uStack_60;
  undefined8 uStack_58;
  undefined8 uStack_50;
  undefined8 uStack_48;
  undefined8 uStack_40;
  ulonglong uStack_38;
  
  uStack_138 = 0xfffffffffffffffe;
  uStack_38 = _DAT_1808559e0 ^ (ulonglong)auStack_268;
  if (param_2 == 0) {
    cVar1 = FUN_18057a5b0(4);
    if (cVar1 == '\0') goto code_r0x0001805ffe58;
    uVar2 = FUN_18057a310();
    uStack_248 = 0x413;
    puVar17 = &UNK_1807dd578;
    uVar11 = 4;
  }
  else {
    cVar1 = FUN_18057a5b0(2);
    if (cVar1 != '\0') {
      uVar2 = FUN_18057a310();
      uStack_248 = 0x417;
      FUN_18057a4b0(uVar2,2,&UNK_1807dd708,&UNK_1807dd738);
    }
    if (*(int *)(param_1 + 0x28) == -1) {
      cVar1 = FUN_18057a5b0(3);
      if (cVar1 != '\0') {
        uVar2 = FUN_18057a310();
        uStack_248 = 0x41e;
        FUN_18057a4b0(uVar2,3,&UNK_1807dd6e0,&UNK_1807dd738);
      }
    }
    else {
      LOCK();
      *(int *)(param_1 + 0x7f954) = *(int *)(param_1 + 0x7f954) + 1;
      UNLOCK();
      uVar15 = *(uint *)(param_1 + 0x7f954);
      uStack_f8 = 0;
      plVar6 = (longlong *)0x0;
      uStack_f0 = 0;
      plStack_e8 = (longlong *)0x0;
      plStack_e0 = (longlong *)0x0;
      uStack_d8 = 0;
      uStack_d0 = 0;
      uStack_c8 = 0;
      lStack_c0 = 0;
      uStack_b8 = 0;
      uStack_b0 = 0x400;
      iStack_a8 = 0;
      uStack_a0 = 0;
      uStack_228 = uVar15;
      plVar3 = (longlong *)__2_YAPEAX_K_Z(0x28);
      if (plVar3 != (longlong *)0x0) {
        *plVar3 = 0;
        plVar3[1] = 0x10000;
        plVar3[2] = 0;
        plVar3[3] = 0;
        plVar3[4] = 0;
        plVar6 = plVar3;
      }
      puStack_1f0 = &UNK_1807dce50;
      puStack_1e8 = &UNK_1807dce50;
      uStack_198 = uStack_d8;
      uStack_190 = 0;
      uStack_188 = 0;
      uStack_180 = 0;
      uStack_178 = 0;
      uStack_170 = 0x100;
      uStack_168 = 0;
      uStack_160 = 0;
      uStack_158 = 2;
      puStack_140 = &uStack_f8;
      plStack_e8 = plVar6;
      plStack_e0 = plVar6;
      piVar4 = (int *)FUN_180600f10(&uStack_198,auStack_130,&puStack_1f0,&uStack_f8);
      iStack_a8 = *piVar4;
      iStack_a4 = piVar4[1];
      uStack_a0 = *(undefined8 *)(piVar4 + 2);
      if ((iStack_a8 == 0) && (&uStack_f8 != (ulonglong *)(lStack_c0 + -0x10))) {
        uStack_f8 = *(ulonglong *)(lStack_c0 + -0x10);
        uStack_f0 = *(ulonglong *)(lStack_c0 + -8);
        *(undefined2 *)(lStack_c0 + -2) = 0;
      }
      lStack_c0 = uStack_c8;
      free();
      uStack_c8 = 0;
      lStack_c0 = 0;
      uStack_b8 = 0;
      free(uStack_188);
      __3_YAXPEAX_Z(uStack_190);
      if (iStack_a8 == 0) {
        uVar13 = uStack_f8 & 0xffffffff;
        uVar5 = uStack_f0 & 0xffffffffffff;
        plVar6 = (longlong *)FUN_1805fb710(&uStack_f8,auStack_148,&UNK_1807d7690);
        if (*plVar6 == uVar13 * 0x20 + uVar5) {
          cVar1 = FUN_18057a5b0(4);
          if (cVar1 != '\0') {
            uVar2 = FUN_18057a310();
            uStack_248 = 0x42c;
            FUN_18057a4b0(uVar2,4,&UNK_1807dd5b8,&UNK_1807dd738);
          }
          plVar6 = plStack_e0;
          if (plStack_e0 != (longlong *)0x0) {
            if (*plStack_e0 == 0) goto code_r0x0001805ff771;
            do {
              if (*plVar6 == plVar6[2]) goto code_r0x0001805ff771;
              lVar14 = *(longlong *)(*plVar6 + 0x10);
              free(*plVar6);
              *plVar6 = lVar14;
            } while (lVar14 != 0);
            goto code_r0x0001805ff783;
          }
        }
        else {
          uStack_108 = 0x4050001807d7690;
          uStack_110 = 4;
          piVar4 = (int *)(uStack_f0 & 0xffffffffffff);
          uVar5 = uStack_f8 & 0xffffffff;
          if (piVar4 != piVar4 + uVar5 * 8) {
            do {
              uStack_48 = 0;
              uStack_40 = 0x1f6000000000000;
              cVar1 = FUN_1805fc0f0(piVar4,&uStack_48);
              if (cVar1 == '\0') {
                uVar18 = *(ushort *)((longlong)piVar4 + 0xe) & 0x1000;
                if (uVar18 == 0) {
                  iVar10 = *piVar4;
                }
                else {
                  iVar10 = 0xd - *(char *)((longlong)piVar4 + 0xd);
                }
                if (iVar10 == 4) {
                  piVar19 = piVar4;
                  if (uVar18 == 0) {
                    piVar19 = (int *)(*(ulonglong *)(piVar4 + 2) & 0xffffffffffff);
                  }
                  if ((piVar19 == (int *)&UNK_1807d7690) ||
                     (iVar10 = func_0x00018074660a(), iVar10 == 0)) {
                    uVar5 = uStack_f8 & 0xffffffff;
                    uVar15 = uStack_228;
                    break;
                  }
                }
              }
              piVar4 = piVar4 + 8;
              uVar5 = uStack_f8 & 0xffffffff;
              uVar15 = uStack_228;
            } while (piVar4 != (int *)(uVar5 * 0x20 + (uStack_f0 & 0xffffffffffff)));
          }
          piVar19 = (int *)0x1808793b8;
          if (piVar4 == (int *)(uVar5 * 0x20 + (uStack_f0 & 0xffffffffffff))) {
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
            *puVar7 = 0xfab;
            *(undefined2 *)((longlong)puVar7 + 0xe) = 0x1f6;
          }
          puVar8 = (ulonglong *)FUN_1805fb9b0(piVar4,&UNK_1807dd5ac);
          if (puVar8 != (ulonglong *)0x0) {
            puVar8[1] = 0;
            *puVar8 = (ulonglong)uVar15;
            *(ushort *)((longlong)puVar8 + 0xe) = ~(ushort)(uVar15 >> 0x1a) & 0x20 | 0x1d6;
          }
          uStack_118 = 0x4050001807dd648;
          uStack_120 = 4;
          piVar4 = (int *)(uStack_f0 & 0xffffffffffff);
          uVar5 = uStack_f8 & 0xffffffff;
          if (piVar4 != piVar4 + uVar5 * 8) {
            do {
              uStack_58 = 0;
              uStack_50 = 0x1f6000000000000;
              cVar1 = FUN_1805fc0f0(piVar4,&uStack_58);
              if (cVar1 == '\0') {
                uVar18 = *(ushort *)((longlong)piVar4 + 0xe) & 0x1000;
                if (uVar18 == 0) {
                  iVar10 = *piVar4;
                }
                else {
                  iVar10 = 0xd - *(char *)((longlong)piVar4 + 0xd);
                }
                if (iVar10 == 4) {
                  piVar12 = piVar4;
                  if (uVar18 == 0) {
                    piVar12 = (int *)(*(ulonglong *)(piVar4 + 2) & 0xffffffffffff);
                  }
                  if ((piVar12 == (int *)&UNK_1807dd648) ||
                     (iVar10 = func_0x00018074660a(), iVar10 == 0)) {
                    uVar5 = uStack_f8 & 0xffffffff;
                    break;
                  }
                }
              }
              piVar4 = piVar4 + 8;
              uVar5 = uStack_f8 & 0xffffffff;
            } while (piVar4 != (int *)(uVar5 * 0x20 + (uStack_f0 & 0xffffffffffff)));
          }
          if (piVar4 == (int *)(uVar5 * 0x20 + (uStack_f0 & 0xffffffffffff))) {
            uRam00000001808793b8 = 0;
            uRam00000001808793c0 = 0;
          }
          else {
            piVar19 = piVar4 + 4;
          }
          lVar14 = -1;
          lVar16 = -1;
          do {
            lVar16 = lVar16 + 1;
          } while (*(char *)(param_2 + lVar16) != '\0');
          puVar9 = (undefined4 *)FUN_1805fb9b0(piVar19,&UNK_1807dd6d0);
          *(undefined2 *)((longlong)puVar9 + 0xe) = 0x405;
          *(ulonglong *)(puVar9 + 2) = *(ulonglong *)(puVar9 + 2) & 0xffff000000000000;
          *(ulonglong *)(puVar9 + 2) = *(ulonglong *)(puVar9 + 2) | param_2;
          *puVar9 = (int)lVar16;
          uStack_220 = 0;
          uStack_218 = 0;
          pcStack_210 = (char *)0x0;
          puStack_208 = (undefined1 *)0x0;
          lStack_200 = 0;
          uStack_1f8 = 0x100;
          puStack_1d8 = &uStack_220;
          uStack_1d0 = 0;
          uStack_1c8 = 0;
          uStack_1c0 = 0;
          uStack_1b8 = 0;
          uStack_1b0 = 0;
          uStack_1a8 = 0x200;
          uStack_1a0 = 0x144;
          uStack_19c = 0;
          FUN_18063b3c0(&uStack_f8,&puStack_1d8);
          free(uStack_1c0);
          __3_YAXPEAX_Z(uStack_1c8);
          if (lStack_200 - (longlong)puStack_208 < 1) {
            FUN_1805fbdb0(&uStack_220,1);
          }
          *puStack_208 = 0;
          uStack_80 = 0xf;
          uStack_88 = 0;
          uStack_98 = 0;
          cVar1 = *pcStack_210;
          lVar16 = 0;
          while (cVar1 != '\0') {
            lVar14 = lVar14 + 1;
            lVar16 = lVar14;
            cVar1 = pcStack_210[lVar14];
          }
          FUN_180577de0(&uStack_98,pcStack_210,lVar16);
          uStack_60 = 0xf;
          uStack_68 = 0;
          uStack_78 = 0;
          FUN_180577de0(&uStack_78,&UNK_1807c90ad,0);
          puStack_240 = &uStack_78;
          uStack_248 = 3000;
          FUN_180600170(param_1,&uStack_98,uStack_228,0xfab);
          if (0xf < uStack_60) {
            __3_YAXPEAX_Z(CONCAT71(uStack_77,uStack_78));
          }
          uStack_78 = 0;
          uStack_68 = 0;
          uStack_60 = 0xf;
          if (0xf < uStack_80) {
            __3_YAXPEAX_Z(CONCAT71(uStack_97,uStack_98));
          }
          uStack_98 = 0;
          uStack_88 = 0;
          uStack_80 = 0xf;
          free(pcStack_210);
          __3_YAXPEAX_Z(uStack_218);
          FUN_1805fb620(&uStack_f8);
        }
      }
      else {
        cVar1 = FUN_18057a5b0(4);
        if (cVar1 != '\0') {
          uVar2 = FUN_18057a310();
          puStack_240 = &UNK_1807dce50;
          uStack_248 = 0x427;
          FUN_18057a4b0(uVar2,4,&UNK_1807dd5f0,&UNK_1807dd738);
        }
        plVar6 = plStack_e0;
        if (plStack_e0 != (longlong *)0x0) {
          if (*plStack_e0 == 0) {
code_r0x0001805ff771:
            lVar14 = *plVar6;
            if ((lVar14 != 0) && (lVar14 == plVar6[2])) {
              *(undefined8 *)(lVar14 + 8) = 0;
            }
          }
          else {
            do {
              if (*plVar6 == plVar6[2]) goto code_r0x0001805ff771;
              lVar14 = *(longlong *)(*plVar6 + 0x10);
              free(*plVar6);
              *plVar6 = lVar14;
            } while (lVar14 != 0);
          }
code_r0x0001805ff783:
          __3_YAXPEAX_Z(plVar6[4]);
          __3_YAXPEAX_Z(plVar6);
        }
      }
      free(uStack_c8);
      __3_YAXPEAX_Z(uStack_d0);
    }
    cVar1 = FUN_18057a5b0(2);
    if (cVar1 == '\0') goto code_r0x0001805ffe58;
    uVar2 = FUN_18057a310();
    uStack_248 = 0x444;
    puVar17 = &UNK_1807dd7a0;
    uVar11 = 2;
  }
  FUN_18057a4b0(uVar2,uVar11,puVar17,&UNK_1807dd738);
code_r0x0001805ffe58:
  FUN_180745b60(uStack_38 ^ (ulonglong)auStack_268);
  return;
}

