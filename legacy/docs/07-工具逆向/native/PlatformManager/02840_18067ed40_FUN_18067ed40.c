
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_18067ed40(undefined8 param_1,undefined4 *param_2,longlong *param_3)

{
  int iVar1;
  char cVar2;
  longlong *plVar3;
  int *piVar4;
  ulonglong *puVar5;
  undefined8 uVar6;
  ulonglong uVar7;
  longlong lVar8;
  undefined4 *puVar9;
  uint *puVar10;
  longlong *plVar11;
  char *pcVar12;
  longlong lVar13;
  ulonglong uVar14;
  uint uVar15;
  uint *puVar16;
  undefined *puVar17;
  longlong *plVar18;
  undefined1 auStack_158 [32];
  undefined4 uStack_138;
  ulonglong *puStack_128;
  undefined8 uStack_120;
  undefined8 uStack_118;
  undefined1 auStack_110 [16];
  undefined8 uStack_100;
  undefined8 uStack_f8;
  ulonglong uStack_f0;
  undefined8 uStack_e8;
  undefined8 uStack_e0;
  ulonglong uStack_d8;
  undefined8 uStack_d0;
  undefined4 uStack_c8;
  undefined8 uStack_c0;
  undefined4 uStack_b8;
  ulonglong uStack_a8;
  ulonglong uStack_a0;
  longlong *plStack_98;
  longlong *plStack_90;
  undefined8 uStack_88;
  undefined8 uStack_80;
  undefined8 uStack_78;
  ulonglong *puStack_70;
  undefined8 uStack_68;
  undefined8 uStack_60;
  int iStack_58;
  int iStack_54;
  undefined8 uStack_50;
  ulonglong uStack_48;
  
  uStack_100 = 0xfffffffffffffffe;
  uStack_48 = _DAT_1808559e0 ^ (ulonglong)auStack_158;
  uStack_a8 = 0;
  plVar18 = (longlong *)0x0;
  uStack_a0 = 0;
  plStack_98 = (longlong *)0x0;
  plStack_90 = (longlong *)0x0;
  uStack_88 = 0;
  uStack_80 = 0;
  uStack_78 = 0;
  puStack_70 = (ulonglong *)0x0;
  uStack_68 = 0;
  uStack_60 = 0x400;
  iStack_58 = 0;
  uStack_50 = 0;
  plVar3 = (longlong *)__2_YAPEAX_K_Z(0x28);
  plStack_98 = plVar18;
  if (plVar3 != (longlong *)0x0) {
    *plVar3 = 0;
    plVar3[1] = 0x10000;
    plVar3[2] = 0;
    plVar3[3] = 0;
    plVar3[4] = 0;
    plStack_98 = plVar3;
  }
  uStack_f8 = uStack_88;
  uStack_f0 = 0;
  uStack_e8 = 0;
  uStack_e0 = 0;
  uStack_d8 = 0;
  uStack_d0 = 0x100;
  uStack_c8 = 0;
  uStack_c0 = 0;
  uStack_b8 = 2;
  puStack_128 = &uStack_a8;
  uStack_120 = param_1;
  uStack_118 = param_1;
  plStack_90 = plStack_98;
  piVar4 = (int *)FUN_180600f10(&uStack_f8,auStack_110,&uStack_120,&uStack_a8);
  iStack_58 = *piVar4;
  iStack_54 = piVar4[1];
  uStack_50 = *(undefined8 *)(piVar4 + 2);
  puVar5 = puStack_70;
  if ((iStack_58 == 0) && (puVar5 = puStack_70 + -2, &uStack_a8 != puVar5)) {
    uStack_a8 = *puVar5;
    uStack_a0 = puStack_70[-1];
    *(undefined2 *)((longlong)puStack_70 + -2) = 0;
  }
  puStack_70 = puVar5;
  FUN_1805fbf70(&uStack_a8);
  free(uStack_e8);
  __3_YAXPEAX_Z(uStack_f0);
  if (iStack_58 == 0) {
    uVar14 = uStack_a8 & 0xffffffff;
    uVar7 = uStack_a0 & 0xffffffffffff;
    plVar3 = (longlong *)FUN_1805fb710(&uStack_a8,&puStack_128,&UNK_1807dd648);
    if (*plVar3 == uVar14 * 0x20 + uVar7) {
      cVar2 = FUN_18057a5b0(4);
      if (cVar2 == '\0') goto code_r0x00018067f1f7;
      uVar6 = FUN_18057a310();
      uStack_138 = 0x94b;
      puVar17 = &UNK_1807e7550;
    }
    else {
      uVar6 = FUN_1805fb9b0(&uStack_a8,&UNK_1807dd648);
      lVar8 = FUN_1805fb9b0(uVar6,&UNK_1807e8740);
      if ((*(byte *)(lVar8 + 0xe) >> 5 & 1) != 0) {
        puVar9 = (undefined4 *)FUN_1805fb9b0(uVar6,&UNK_1807e8740);
        *param_2 = *puVar9;
        puVar10 = (uint *)FUN_1805fb9b0(uVar6,&UNK_1807e8750);
        if (*(short *)((longlong)puVar10 + 0xe) == 4) {
          uStack_d8 = 0xf;
          uStack_e0 = 0;
          uStack_f0 = uStack_f0 & 0xffffffffffffff00;
          uStack_f8 = 0xffffffff;
          FUN_180577de0(&uStack_f0,&UNK_1807c90ad,0);
          plVar3 = plVar18;
          if (*puVar10 != 0) {
            do {
              uStack_f8 = 0xffffffff;
              FUN_180577de0(&uStack_f0,&UNK_1807c90ad,0);
              puVar16 = (uint *)((longlong)plVar3 * 0x10 +
                                (*(ulonglong *)(puVar10 + 2) & 0xffffffffffff));
              uVar15 = *puVar16;
              uVar7 = *(ulonglong *)(puVar16 + 2);
              plVar11 = (longlong *)FUN_1805fb710(puVar16,&puStack_128,&UNK_1807e70f8);
              if ((*plVar11 != (ulonglong)uVar15 * 0x20 + (uVar7 & 0xffffffffffff)) &&
                 (lVar8 = FUN_1805fb9b0(puVar16,&UNK_1807e70f8),
                 (*(byte *)(lVar8 + 0xe) >> 5 & 1) != 0)) {
                puVar9 = (undefined4 *)FUN_1805fb9b0(puVar16,&UNK_1807e70f8);
                uStack_f8 = CONCAT44(uStack_f8._4_4_,*puVar9);
              }
              uVar15 = *puVar16;
              uVar7 = *(ulonglong *)(puVar16 + 2);
              plVar11 = (longlong *)FUN_1805fb710(puVar16,auStack_110);
              if ((*plVar11 != (ulonglong)uVar15 * 0x20 + (uVar7 & 0xffffffffffff)) &&
                 (lVar8 = FUN_1805fb9b0(puVar16,&UNK_1807e7108),
                 (*(ushort *)(lVar8 + 0xe) >> 10 & 1) != 0)) {
                pcVar12 = (char *)FUN_1805fb9b0(puVar16,&UNK_1807e7108);
                if ((*(ushort *)(pcVar12 + 0xe) & 0x1000) == 0) {
                  pcVar12 = (char *)(*(ulonglong *)(pcVar12 + 8) & 0xffffffffffff);
                }
                plVar11 = plVar18;
                if (*pcVar12 != '\0') {
                  plVar11 = (longlong *)0xffffffffffffffff;
                  do {
                    plVar11 = (longlong *)((longlong)plVar11 + 1);
                  } while (pcVar12[(longlong)plVar11] != '\0');
                }
                FUN_180577de0(&uStack_f0,pcVar12,plVar11);
              }
              uVar15 = *puVar16;
              uVar7 = *(ulonglong *)(puVar16 + 2);
              plVar11 = (longlong *)FUN_1805fb710(puVar16,&uStack_120);
              if ((*plVar11 == (ulonglong)uVar15 * 0x20 + (uVar7 & 0xffffffffffff)) ||
                 (lVar8 = FUN_1805fb9b0(puVar16,&UNK_1807e8760),
                 (*(byte *)(lVar8 + 0xe) >> 5 & 1) == 0)) {
                iVar1 = uStack_f8._4_4_;
              }
              else {
                piVar4 = (int *)FUN_1805fb9b0(puVar16,&UNK_1807e8760);
                uStack_f8 = CONCAT44(*piVar4,(undefined4)uStack_f8);
                iVar1 = *piVar4;
              }
              if (iVar1 != 0) {
                lVar8 = *param_3;
                lVar13 = FUN_1805a9d20(iVar1,lVar8,*(undefined8 *)(lVar8 + 8),&uStack_f8);
                if (param_3[1] == 0x492492492492491) {
                  __Xlength_error_std__YAXPEBD_Z(&UNK_1807cd518);
                  break;
                }
                param_3[1] = param_3[1] + 1;
                *(longlong *)(lVar8 + 8) = lVar13;
                **(longlong **)(lVar13 + 8) = lVar13;
              }
              uVar15 = (int)plVar3 + 1;
              plVar3 = (longlong *)(ulonglong)uVar15;
            } while (uVar15 < *puVar10);
          }
          if (0xf < uStack_d8) {
            __3_YAXPEAX_Z(uStack_f0);
          }
        }
        goto code_r0x00018067f1f7;
      }
      cVar2 = FUN_18057a5b0(4);
      if (cVar2 == '\0') goto code_r0x00018067f1f7;
      uVar6 = FUN_18057a310();
      uStack_138 = 0x952;
      puVar17 = &UNK_1807e7fb0;
    }
  }
  else {
    cVar2 = FUN_18057a5b0(4);
    if (cVar2 == '\0') goto code_r0x00018067f1f7;
    uVar6 = FUN_18057a310();
    uStack_138 = 0x945;
    puVar17 = &UNK_1807e7538;
  }
  FUN_18057a4b0(uVar6,4,puVar17,&UNK_1807e8718);
code_r0x00018067f1f7:
  plVar3 = plStack_90;
  if (plStack_90 != (longlong *)0x0) {
    if (*plStack_90 == 0) {
code_r0x00018067f226:
      lVar8 = *plVar3;
      if ((lVar8 != 0) && (lVar8 == plVar3[2])) {
        *(undefined8 *)(lVar8 + 8) = 0;
      }
    }
    else {
      do {
        if (*plVar3 == plVar3[2]) goto code_r0x00018067f226;
        lVar8 = *(longlong *)(*plVar3 + 0x10);
        free(*plVar3);
        *plVar3 = lVar8;
      } while (lVar8 != 0);
    }
    __3_YAXPEAX_Z(plVar3[4]);
    __3_YAXPEAX_Z(plVar3);
  }
  free(uStack_78);
  __3_YAXPEAX_Z(uStack_80);
  FUN_180745b60(uStack_48 ^ (ulonglong)auStack_158);
  return;
}

