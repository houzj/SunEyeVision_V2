
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_18067a070(undefined8 param_1,undefined *param_2,undefined1 *param_3,undefined1 *param_4)

{
  char cVar1;
  uint uVar2;
  undefined8 uVar3;
  int *piVar4;
  uint *puVar5;
  longlong *plVar6;
  ulonglong uVar7;
  char *pcVar8;
  undefined1 *puVar9;
  undefined1 *puVar10;
  ulonglong uVar11;
  ulonglong uVar12;
  longlong lVar13;
  longlong lVar14;
  undefined1 auStack_188 [32];
  undefined4 uStack_168;
  undefined *puStack_160;
  uint *puStack_158;
  undefined *puStack_150;
  undefined *puStack_148;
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
  undefined1 uStack_d0;
  undefined7 uStack_cf;
  ulonglong uStack_c0;
  ulonglong uStack_b8;
  uint uStack_a8;
  uint uStack_a4;
  uint uStack_a0;
  uint uStack_9c;
  longlong *plStack_90;
  undefined8 uStack_88;
  undefined8 uStack_80;
  undefined8 uStack_78;
  uint *puStack_70;
  int iStack_58;
  int iStack_54;
  int iStack_50;
  int iStack_4c;
  ulonglong uStack_48;
  
  uStack_e8 = 0xfffffffffffffffe;
  uStack_48 = _DAT_1808559e0 ^ (ulonglong)auStack_188;
  if (param_2 == (undefined *)0x0) {
    cVar1 = FUN_18057a5b0(4);
    if (cVar1 != '\0') {
      uVar3 = FUN_18057a310();
      puStack_160 = &UNK_1807e82d0;
      uStack_168 = 0x73c;
      FUN_18057a4b0(uVar3,4,&UNK_1807cc748,&UNK_1807e82e0);
    }
    goto code_r0x00018067a4fb;
  }
  FUN_1805fb460(&uStack_a8);
  uStack_138 = uStack_88;
  uStack_130 = 0;
  uStack_128 = 0;
  uStack_120 = 0;
  uStack_118 = 0;
  uStack_110 = 0x100;
  uVar2 = 0;
  uStack_108 = 0;
  uStack_100 = 0;
  uStack_f8 = 2;
  puStack_158 = &uStack_a8;
  puStack_150 = param_2;
  puStack_148 = param_2;
  piVar4 = (int *)FUN_180600f10(&uStack_138,auStack_e0,&puStack_150,&uStack_a8);
  iStack_58 = *piVar4;
  iStack_54 = piVar4[1];
  iStack_50 = piVar4[2];
  iStack_4c = piVar4[3];
  puVar5 = puStack_70;
  if ((iStack_58 == 0) && (puVar5 = puStack_70 + -4, &uStack_a8 != puVar5)) {
    uStack_a8 = *puVar5;
    uStack_a4 = puStack_70[-3];
    uStack_a0 = puStack_70[-2];
    uStack_9c = puStack_70[-1];
    *(undefined2 *)((longlong)puStack_70 + -2) = 0;
  }
  puStack_70 = puVar5;
  FUN_1805fbf70(&uStack_a8);
  free(uStack_128);
  __3_YAXPEAX_Z(uStack_130);
  if (iStack_58 == 0) {
    uVar11 = (ulonglong)uStack_a8;
    uVar7 = CONCAT44(uStack_9c,uStack_a0);
    plVar6 = (longlong *)FUN_1805fb710(&uStack_a8,&puStack_158,&UNK_1807dd648);
    if (*plVar6 == uVar11 * 0x20 + (uVar7 & 0xffffffffffff)) {
      cVar1 = FUN_18057a5b0(4);
      if (cVar1 != '\0') {
        uVar3 = FUN_18057a310();
        uStack_168 = 0x746;
        FUN_18057a4b0(uVar3,4,&UNK_1807e7550,&UNK_1807e82e0);
      }
    }
    else {
      uVar3 = FUN_1805fb9b0(&uStack_a8,&UNK_1807dd648);
      uVar7 = FUN_1805fb9b0(uVar3,&UNK_1807e76c8);
      if ((*(ushort *)(uVar7 + 0xe) & 0x1000) == 0) {
        uVar7 = *(ulonglong *)(uVar7 + 8) & 0xffffffffffff;
      }
      if (uVar7 != 0) {
        uVar7 = FUN_1805fb9b0(uVar3,&UNK_1807e76d0);
        if ((*(ushort *)(uVar7 + 0xe) & 0x1000) == 0) {
          uVar7 = *(ulonglong *)(uVar7 + 8) & 0xffffffffffff;
        }
        if (uVar7 != 0) {
          pcVar8 = (char *)FUN_1805fb9b0(uVar3,&UNK_1807e76c8);
          if ((*(ushort *)(pcVar8 + 0xe) & 0x1000) == 0) {
            pcVar8 = (char *)(*(ulonglong *)(pcVar8 + 8) & 0xffffffffffff);
          }
          uStack_b8 = 0xf;
          uStack_c0 = 0;
          uStack_d0 = 0;
          lVar13 = -1;
          lVar14 = 0;
          if (*pcVar8 != '\0') {
            lVar14 = -1;
            do {
              lVar14 = lVar14 + 1;
            } while (pcVar8[lVar14] != '\0');
          }
          FUN_180577de0(&uStack_d0,pcVar8,lVar14);
          uVar7 = uStack_c0;
          puVar9 = &uStack_d0;
          if (0xf < uStack_b8) {
            puVar9 = (undefined1 *)CONCAT71(uStack_cf,uStack_d0);
          }
          uVar11 = 4;
          if (uStack_c0 < 4) {
            uVar11 = uStack_c0;
          }
          if (uVar11 != 0) {
            uVar2 = func_0x00018074660a(puVar9,&UNK_1807c90a8);
          }
          if (uVar2 == 0) {
            if (3 < uVar7) {
              uVar2 = (uint)(uVar7 != 4);
              goto code_r0x00018067a370;
            }
code_r0x00018067a37a:
            *param_3 = 0;
          }
          else {
code_r0x00018067a370:
            if (uVar2 != 0) goto code_r0x00018067a37a;
            *param_3 = 1;
          }
          pcVar8 = (char *)FUN_1805fb9b0(uVar3,&UNK_1807e76d0);
          if ((*(ushort *)(pcVar8 + 0xe) & 0x1000) == 0) {
            pcVar8 = (char *)(*(ulonglong *)(pcVar8 + 8) & 0xffffffffffff);
          }
          cVar1 = *pcVar8;
          lVar14 = 0;
          while (cVar1 != '\0') {
            lVar13 = lVar13 + 1;
            lVar14 = lVar13;
            cVar1 = pcVar8[lVar13];
          }
          FUN_180577de0(&uStack_d0,pcVar8,lVar14);
          uVar11 = uStack_b8;
          uVar7 = uStack_c0;
          puVar9 = (undefined1 *)CONCAT71(uStack_cf,uStack_d0);
          puVar10 = &uStack_d0;
          if (0xf < uStack_b8) {
            puVar10 = puVar9;
          }
          uVar12 = 4;
          if (uStack_c0 < 4) {
            uVar12 = uStack_c0;
          }
          if (uVar12 == 0) {
            uVar2 = 0;
          }
          else {
            uVar2 = func_0x00018074660a(puVar10,&UNK_1807c90a8,uVar12);
          }
          if (uVar2 == 0) {
            if (3 < uVar7) {
              uVar2 = (uint)(uVar7 != 4);
              goto code_r0x00018067a416;
            }
code_r0x00018067a421:
            *param_4 = 0;
          }
          else {
code_r0x00018067a416:
            if (uVar2 != 0) goto code_r0x00018067a421;
            *param_4 = 1;
          }
          if (0xf < uVar11) {
            __3_YAXPEAX_Z(puVar9);
          }
          uStack_b8 = 0xf;
          uStack_c0 = 0;
          uStack_d0 = 0;
          goto code_r0x00018067a489;
        }
      }
      cVar1 = FUN_18057a5b0(4);
      if (cVar1 != '\0') {
        uVar3 = FUN_18057a310();
        uStack_168 = 0x74f;
        puStack_160 = param_2;
        FUN_18057a4b0(uVar3,4,&UNK_1807e7138,&UNK_1807e82e0);
      }
    }
  }
  else {
    cVar1 = FUN_18057a5b0(4);
    if (cVar1 != '\0') {
      uVar3 = FUN_18057a310();
      uStack_168 = 0x740;
      FUN_18057a4b0(uVar3,4,&UNK_1807e7538,&UNK_1807e82e0);
    }
  }
code_r0x00018067a489:
  if (plStack_90 != (longlong *)0x0) {
    if (*plStack_90 == 0) {
code_r0x00018067a4c0:
      lVar13 = *plStack_90;
      if ((lVar13 != 0) && (lVar13 == plStack_90[2])) {
        *(undefined8 *)(lVar13 + 8) = 0;
      }
    }
    else {
      do {
        if (*plStack_90 == plStack_90[2]) goto code_r0x00018067a4c0;
        lVar13 = *(longlong *)(*plStack_90 + 0x10);
        free(*plStack_90);
        *plStack_90 = lVar13;
      } while (lVar13 != 0);
    }
    __3_YAXPEAX_Z(plStack_90[4]);
    __3_YAXPEAX_Z(plStack_90);
  }
  free(uStack_78);
  __3_YAXPEAX_Z(uStack_80);
code_r0x00018067a4fb:
  FUN_180745b60(uStack_48 ^ (ulonglong)auStack_188);
  return;
}

