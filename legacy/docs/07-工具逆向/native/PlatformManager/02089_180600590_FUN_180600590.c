
/* WARNING: Removing unreachable block (ram,0x000180600942) */
/* WARNING: Removing unreachable block (ram,0x000180600985) */
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180600590(char *param_1,longlong param_2,undefined4 *param_3,undefined4 *param_4)

{
  longlong lVar1;
  char cVar2;
  longlong *plVar3;
  int *piVar4;
  undefined8 uVar5;
  ulonglong uVar6;
  longlong *plVar7;
  undefined4 *puVar8;
  int iVar9;
  int *piVar10;
  ulonglong uVar11;
  ushort uVar12;
  undefined1 auStack_188 [32];
  undefined4 uStack_168;
  char *pcStack_160;
  char *pcStack_158;
  char *pcStack_150;
  char *pcStack_148;
  longlong lStack_140;
  undefined8 uStack_138;
  undefined8 uStack_130;
  undefined8 uStack_128;
  undefined8 uStack_120;
  undefined8 uStack_118;
  undefined8 uStack_110;
  undefined4 uStack_108;
  undefined8 uStack_100;
  undefined4 uStack_f8;
  undefined8 uStack_e8;
  undefined1 auStack_e0 [16];
  ulonglong *puStack_d0;
  undefined8 uStack_c8;
  ulonglong uStack_b8;
  ulonglong uStack_b0;
  longlong *plStack_a8;
  longlong *plStack_a0;
  undefined8 uStack_98;
  undefined8 uStack_90;
  undefined8 uStack_88;
  longlong lStack_80;
  undefined8 uStack_78;
  undefined8 uStack_70;
  int iStack_68;
  int iStack_64;
  undefined8 uStack_60;
  char **ppcStack_58;
  undefined8 uStack_50;
  ulonglong uStack_48;
  
  uStack_e8 = 0xfffffffffffffffe;
  uStack_48 = _DAT_1808559e0 ^ (ulonglong)auStack_188;
  if (param_2 == 0) goto code_r0x000180600b6b;
  uStack_b8 = 0;
  plVar7 = (longlong *)0x0;
  uStack_b0 = 0;
  plStack_a8 = (longlong *)0x0;
  plStack_a0 = (longlong *)0x0;
  uStack_98 = 0;
  uStack_90 = 0;
  uStack_88 = 0;
  lStack_80 = 0;
  uStack_78 = 0;
  uStack_70 = 0x400;
  iStack_68 = 0;
  uStack_60 = 0;
  plVar3 = (longlong *)__2_YAPEAX_K_Z(0x28);
  if (plVar3 != (longlong *)0x0) {
    *plVar3 = 0;
    plVar3[1] = 0x10000;
    plVar3[2] = 0;
    plVar3[3] = 0;
    plVar3[4] = 0;
    plVar7 = plVar3;
  }
  pcStack_148 = param_1 + param_2;
  ppcStack_58 = &pcStack_158;
  pcStack_158 = param_1;
  if (param_1 != pcStack_148) {
    if (*param_1 == -0x11) {
      pcStack_158 = param_1 + 1;
    }
    if (pcStack_158 != pcStack_148) {
      if (*pcStack_158 == -0x45) {
        pcStack_158 = pcStack_158 + 1;
      }
      if ((pcStack_158 != pcStack_148) && (*pcStack_158 == -0x41)) {
        pcStack_158 = pcStack_158 + 1;
      }
    }
  }
  uStack_138 = uStack_98;
  uStack_130 = 0;
  uStack_128 = 0;
  uStack_120 = 0;
  uStack_118 = 0;
  uStack_110 = 0x100;
  uStack_108 = 0;
  uStack_100 = 0;
  uStack_f8 = 2;
  puStack_d0 = &uStack_b8;
  pcStack_150 = param_1;
  lStack_140 = param_2;
  plStack_a8 = plVar7;
  plStack_a0 = plVar7;
  piVar4 = (int *)FUN_1805fbff0(&uStack_138,auStack_e0,&ppcStack_58,&uStack_b8);
  iStack_68 = *piVar4;
  iStack_64 = piVar4[1];
  uStack_60 = *(undefined8 *)(piVar4 + 2);
  if ((iStack_68 == 0) && (&uStack_b8 != (ulonglong *)(lStack_80 + -0x10))) {
    uStack_b8 = *(ulonglong *)(lStack_80 + -0x10);
    uStack_b0 = *(ulonglong *)(lStack_80 + -8);
    *(undefined2 *)(lStack_80 + -2) = 0;
  }
  lStack_80 = uStack_88;
  free();
  uStack_88 = 0;
  lStack_80 = 0;
  uStack_78 = 0;
  free(uStack_128);
  __3_YAXPEAX_Z(uStack_130);
  if (iStack_68 == 0) {
    uVar11 = uStack_b8 & 0xffffffff;
    uVar6 = uStack_b0 & 0xffffffffffff;
    plVar7 = (longlong *)FUN_1805fb710(&uStack_b8,&puStack_d0,&UNK_1807d7690);
    if (*plVar7 == uVar11 * 0x20 + uVar6) {
      cVar2 = FUN_18057a5b0(4);
      if (cVar2 != '\0') {
        uVar5 = FUN_18057a310();
        uStack_168 = 0x6fe;
        pcStack_160 = param_1;
        FUN_18057a4b0(uVar5,4,&UNK_1807dda88,&UNK_1807ddae0);
      }
      plVar7 = plStack_a0;
      if (plStack_a0 != (longlong *)0x0) {
        if (*plStack_a0 == 0) {
code_r0x000180600b30:
          lVar1 = *plVar7;
          if ((lVar1 != 0) && (lVar1 == plVar7[2])) {
            *(undefined8 *)(lVar1 + 8) = 0;
          }
        }
        else {
          do {
            if (*plVar7 == plVar7[2]) goto code_r0x000180600b30;
            lVar1 = *(longlong *)(*plVar7 + 0x10);
            free(*plVar7);
            *plVar7 = lVar1;
          } while (lVar1 != 0);
        }
code_r0x000180600b42:
        __3_YAXPEAX_Z(plVar7[4]);
        __3_YAXPEAX_Z(plVar7);
      }
    }
    else {
      uStack_c8 = 0x4050001807d7690;
      puStack_d0 = (ulonglong *)0x4;
      piVar4 = (int *)(uStack_b0 & 0xffffffffffff);
      uVar6 = uStack_b8 & 0xffffffff;
      if (piVar4 != piVar4 + uVar6 * 8) {
        do {
          ppcStack_58 = (char **)0x0;
          uStack_50 = 0x1f6000000000000;
          cVar2 = FUN_1805fc0f0(piVar4,&ppcStack_58);
          if (cVar2 == '\0') {
            uVar12 = *(ushort *)((longlong)piVar4 + 0xe) & 0x1000;
            if (uVar12 == 0) {
              iVar9 = *piVar4;
            }
            else {
              iVar9 = 0xd - *(char *)((longlong)piVar4 + 0xd);
            }
            if (iVar9 == 4) {
              piVar10 = piVar4;
              if (uVar12 == 0) {
                piVar10 = (int *)(*(ulonglong *)(piVar4 + 2) & 0xffffffffffff);
              }
              if ((piVar10 == (int *)&UNK_1807d7690) || (iVar9 = func_0x00018074660a(), iVar9 == 0))
              {
                uVar6 = uStack_b8 & 0xffffffff;
                break;
              }
            }
          }
          piVar4 = piVar4 + 8;
          uVar6 = uStack_b8 & 0xffffffff;
        } while (piVar4 != (int *)(uVar6 * 0x20 + (uStack_b0 & 0xffffffffffff)));
      }
      if (piVar4 == (int *)(uVar6 * 0x20 + (uStack_b0 & 0xffffffffffff))) {
        uRam00000001808793b8 = 0;
        uRam00000001808793c0 = 0;
        piVar4 = (int *)0x1808793b8;
      }
      else {
        piVar4 = piVar4 + 4;
      }
      puVar8 = (undefined4 *)FUN_1805fb9b0(piVar4,&UNK_1807d7650);
      *param_3 = *puVar8;
      puVar8 = (undefined4 *)FUN_1805fb9b0(piVar4,&UNK_1807dd5ac);
      *param_4 = *puVar8;
      piVar4 = (int *)FUN_1805fb9b0(piVar4,&UNK_1807d7728);
      iVar9 = *piVar4;
      if ((iVar9 != 0) && (cVar2 = FUN_18057a5b0(4), cVar2 != '\0')) {
        if ((uRam00000001808793b0 & 1) == 0) {
          uRam00000001808793b0 = uRam00000001808793b0 | 1;
          uRam0000000180879360 = 1;
          uRam0000000180879368 = 0;
          uRam0000000180879370 = 0;
          uRam0000000180879378 = 0;
          uRam0000000180879380 = 0;
          uRam0000000180879388 = 0;
          uRam0000000180879390 = 0;
          uRam0000000180879398 = 0;
          uRam00000001808793a0 = 0;
          FUN_180745c88(&UNK_18075e4e0);
        }
        pcStack_160 = (char *)CONCAT44(pcStack_160._4_4_,iVar9);
        uStack_168 = 0x709;
        FUN_18057a4b0(0x180879360,4,&UNK_1807ddb08,&UNK_1807ddae0);
      }
      plVar7 = plStack_a0;
      if (plStack_a0 != (longlong *)0x0) {
        if (*plStack_a0 == 0) goto code_r0x000180600b30;
        do {
          if (*plVar7 == plVar7[2]) goto code_r0x000180600b30;
          lVar1 = *(longlong *)(*plVar7 + 0x10);
          free(*plVar7);
          *plVar7 = lVar1;
        } while (lVar1 != 0);
        goto code_r0x000180600b42;
      }
    }
  }
  else {
    cVar2 = FUN_18057a5b0(4);
    if (cVar2 != '\0') {
      uVar5 = FUN_18057a310();
      uStack_168 = 0x6f8;
      pcStack_160 = param_1;
      FUN_18057a4b0(uVar5,4,&UNK_1807ddab8,&UNK_1807ddae0);
    }
    plVar7 = plStack_a0;
    if (plStack_a0 != (longlong *)0x0) {
      if (*plStack_a0 == 0) goto code_r0x000180600b30;
      do {
        if (*plVar7 == plVar7[2]) goto code_r0x000180600b30;
        lVar1 = *(longlong *)(*plVar7 + 0x10);
        free(*plVar7);
        *plVar7 = lVar1;
      } while (lVar1 != 0);
      goto code_r0x000180600b42;
    }
  }
  free(uStack_88);
  __3_YAXPEAX_Z(uStack_90);
code_r0x000180600b6b:
  FUN_180745b60(uStack_48 ^ (ulonglong)auStack_188);
  return;
}

