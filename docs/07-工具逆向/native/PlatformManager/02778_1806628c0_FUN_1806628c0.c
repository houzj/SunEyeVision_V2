
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1806628c0(undefined8 param_1,undefined8 param_2,undefined4 *param_3,undefined4 *param_4,
                  undefined4 *param_5,undefined4 *param_6,undefined8 param_7,undefined8 param_8,
                  undefined8 param_9,undefined8 param_10,undefined8 param_11)

{
  char cVar1;
  longlong *plVar2;
  longlong *plVar3;
  int *piVar4;
  undefined8 *puVar5;
  undefined8 uVar6;
  longlong lVar7;
  ulonglong uVar8;
  undefined4 *puVar9;
  char *pcVar10;
  longlong lVar11;
  undefined1 auStack_178 [32];
  undefined4 uStack_158;
  undefined8 uStack_150;
  undefined4 *puStack_148;
  undefined8 uStack_140;
  undefined8 uStack_138;
  undefined8 uStack_130;
  undefined8 uStack_128;
  undefined8 uStack_120;
  undefined8 uStack_118;
  undefined8 uStack_110;
  undefined8 uStack_108;
  undefined8 uStack_100;
  undefined8 uStack_f8;
  undefined8 uStack_f0;
  undefined4 uStack_e8;
  undefined8 uStack_e0;
  undefined4 uStack_d8;
  undefined8 uStack_c8;
  undefined8 *puStack_c0;
  undefined1 auStack_b8 [16];
  undefined8 uStack_a8;
  undefined8 uStack_a0;
  longlong *plStack_98;
  longlong *plStack_90;
  undefined8 uStack_88;
  undefined8 uStack_80;
  undefined8 uStack_78;
  undefined8 *puStack_70;
  undefined8 uStack_68;
  undefined8 uStack_60;
  int iStack_58;
  int iStack_54;
  undefined8 uStack_50;
  ulonglong uStack_48;
  
  uStack_c8 = 0xfffffffffffffffe;
  uStack_48 = _DAT_1808559e0 ^ (ulonglong)auStack_178;
  puStack_148 = param_6;
  uStack_130 = param_9;
  uStack_138 = param_10;
  uStack_140 = param_11;
  uStack_a8 = 0;
  plVar3 = (longlong *)0x0;
  uStack_a0 = 0;
  plStack_98 = (longlong *)0x0;
  plStack_90 = (longlong *)0x0;
  uStack_88 = 0;
  uStack_80 = 0;
  uStack_78 = 0;
  puStack_70 = (undefined8 *)0x0;
  uStack_68 = 0;
  uStack_60 = 0x400;
  iStack_58 = 0;
  uStack_50 = 0;
  plVar2 = (longlong *)__2_YAPEAX_K_Z(0x28);
  if (plVar2 != (longlong *)0x0) {
    *plVar2 = 0;
    plVar2[1] = 0x10000;
    plVar2[2] = 0;
    plVar2[3] = 0;
    plVar2[4] = 0;
    plVar3 = plVar2;
  }
  uStack_118 = uStack_88;
  uStack_110 = 0;
  uStack_108 = 0;
  uStack_100 = 0;
  uStack_f8 = 0;
  uStack_f0 = 0x100;
  uStack_e8 = 0;
  uStack_e0 = 0;
  uStack_d8 = 2;
  puStack_c0 = &uStack_a8;
  uStack_128 = param_2;
  uStack_120 = param_2;
  plStack_98 = plVar3;
  plStack_90 = plVar3;
  piVar4 = (int *)FUN_180600f10(&uStack_118,auStack_b8,&uStack_128,&uStack_a8);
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
  free(uStack_108);
  __3_YAXPEAX_Z(uStack_110);
  if (iStack_58 == 0) {
    uVar6 = FUN_1805fb9b0(&uStack_a8,&UNK_1807dd648);
    lVar7 = FUN_1805fb9b0(uVar6,&UNK_1807e70e8);
    if (((*(byte *)(lVar7 + 0xe) >> 5 & 1) != 0) &&
       (lVar7 = FUN_1805fb9b0(uVar6,&UNK_1807e70f8), (*(byte *)(lVar7 + 0xe) >> 5 & 1) != 0)) {
      uVar8 = FUN_1805fb9b0(uVar6,&UNK_1807e7108);
      if ((*(ushort *)(uVar8 + 0xe) & 0x1000) == 0) {
        uVar8 = *(ulonglong *)(uVar8 + 8) & 0xffffffffffff;
      }
      if (uVar8 != 0) {
        uVar8 = FUN_1805fb9b0(uVar6,&UNK_1807e7118);
        if ((*(ushort *)(uVar8 + 0xe) & 0x1000) == 0) {
          uVar8 = *(ulonglong *)(uVar8 + 8) & 0xffffffffffff;
        }
        if ((uVar8 != 0) &&
           (lVar7 = FUN_1805fb9b0(uVar6,&UNK_1807e71c4), (*(byte *)(lVar7 + 0xe) >> 5 & 1) != 0)) {
          uVar8 = FUN_1805fb9b0(uVar6,&UNK_1807e71d0);
          if ((*(ushort *)(uVar8 + 0xe) & 0x1000) == 0) {
            uVar8 = *(ulonglong *)(uVar8 + 8) & 0xffffffffffff;
          }
          if (uVar8 != 0) {
            uVar8 = FUN_1805fb9b0(uVar6,&UNK_1807e71e0);
            if ((*(ushort *)(uVar8 + 0xe) & 0x1000) == 0) {
              uVar8 = *(ulonglong *)(uVar8 + 8) & 0xffffffffffff;
            }
            if ((uVar8 != 0) &&
               (lVar7 = FUN_1805fb9b0(uVar6,&UNK_1807d7728), (*(byte *)(lVar7 + 0xe) >> 5 & 1) != 0)
               ) {
              puVar9 = (undefined4 *)FUN_1805fb9b0(uVar6,&UNK_1807e70e8);
              *param_3 = *puVar9;
              puVar9 = (undefined4 *)FUN_1805fb9b0(uVar6,&UNK_1807e70f8);
              *param_4 = *puVar9;
              pcVar10 = (char *)FUN_1805fb9b0(uVar6,&UNK_1807e7108);
              if ((*(ushort *)(pcVar10 + 0xe) & 0x1000) == 0) {
                pcVar10 = (char *)(*(ulonglong *)(pcVar10 + 8) & 0xffffffffffff);
              }
              lVar7 = -1;
              if (*pcVar10 == '\0') {
                lVar11 = 0;
              }
              else {
                lVar11 = -1;
                do {
                  lVar11 = lVar11 + 1;
                } while (pcVar10[lVar11] != '\0');
              }
              FUN_180577de0(param_7,pcVar10,lVar11);
              pcVar10 = (char *)FUN_1805fb9b0(uVar6,&UNK_1807e7118);
              if ((*(ushort *)(pcVar10 + 0xe) & 0x1000) == 0) {
                pcVar10 = (char *)(*(ulonglong *)(pcVar10 + 8) & 0xffffffffffff);
              }
              if (*pcVar10 == '\0') {
                lVar11 = 0;
              }
              else {
                lVar11 = -1;
                do {
                  lVar11 = lVar11 + 1;
                } while (pcVar10[lVar11] != '\0');
              }
              FUN_180577de0(param_8,pcVar10,lVar11);
              puVar9 = (undefined4 *)FUN_1805fb9b0(uVar6,&UNK_1807e71c4);
              *param_5 = *puVar9;
              pcVar10 = (char *)FUN_1805fb9b0(uVar6,&UNK_1807e71d0);
              if ((*(ushort *)(pcVar10 + 0xe) & 0x1000) == 0) {
                pcVar10 = (char *)(*(ulonglong *)(pcVar10 + 8) & 0xffffffffffff);
              }
              if (*pcVar10 == '\0') {
                lVar11 = 0;
              }
              else {
                lVar11 = -1;
                do {
                  lVar11 = lVar11 + 1;
                } while (pcVar10[lVar11] != '\0');
              }
              FUN_180577de0(uStack_130,pcVar10,lVar11);
              pcVar10 = (char *)FUN_1805fb9b0(uVar6,&UNK_1807e71e0);
              if ((*(ushort *)(pcVar10 + 0xe) & 0x1000) == 0) {
                pcVar10 = (char *)(*(ulonglong *)(pcVar10 + 8) & 0xffffffffffff);
              }
              if (*pcVar10 == '\0') {
                lVar11 = 0;
              }
              else {
                lVar11 = -1;
                do {
                  lVar11 = lVar11 + 1;
                } while (pcVar10[lVar11] != '\0');
              }
              FUN_180577de0(uStack_138,pcVar10,lVar11);
              puVar9 = (undefined4 *)FUN_1805fb9b0(uVar6,&UNK_1807d7728);
              *puStack_148 = *puVar9;
              uVar8 = FUN_1805fb9b0(uVar6,&UNK_1807e71f8);
              if ((*(ushort *)(uVar8 + 0xe) & 0x1000) == 0) {
                uVar8 = *(ulonglong *)(uVar8 + 8) & 0xffffffffffff;
              }
              if (uVar8 == 0) {
                cVar1 = FUN_18057a5b0(4);
                if (cVar1 != '\0') {
                  uVar6 = FUN_18057a310();
                  uStack_158 = 0x6e;
                  FUN_18057a4b0(uVar6,4,&UNK_1807e71a0,&UNK_1807e7178);
                }
              }
              else {
                pcVar10 = (char *)FUN_1805fb9b0(uVar6,&UNK_1807e71f8);
                if ((*(ushort *)(pcVar10 + 0xe) & 0x1000) == 0) {
                  pcVar10 = (char *)(*(ulonglong *)(pcVar10 + 8) & 0xffffffffffff);
                }
                if (*pcVar10 == '\0') {
                  lVar7 = 0;
                }
                else {
                  do {
                    lVar7 = lVar7 + 1;
                  } while (pcVar10[lVar7] != '\0');
                }
                FUN_180577de0(uStack_140,pcVar10,lVar7);
              }
              goto code_r0x000180662e45;
            }
          }
        }
      }
    }
    cVar1 = FUN_18057a5b0(4);
    if (cVar1 != '\0') {
      uVar6 = FUN_18057a310();
      uStack_158 = 0x5c;
      uStack_150 = param_2;
      FUN_18057a4b0(uVar6,4,&UNK_1807e7138,&UNK_1807e7178);
    }
  }
  else {
    cVar1 = FUN_18057a5b0(4);
    if (cVar1 != '\0') {
      uVar6 = FUN_18057a310();
      uStack_158 = 0x4e;
      FUN_18057a4b0(uVar6,4,&UNK_1807e70c0,&UNK_1807e7178);
    }
  }
code_r0x000180662e45:
  plVar3 = plStack_90;
  if (plStack_90 != (longlong *)0x0) {
    if (*plStack_90 == 0) {
code_r0x000180662e74:
      lVar7 = *plVar3;
      if ((lVar7 != 0) && (lVar7 == plVar3[2])) {
        *(undefined8 *)(lVar7 + 8) = 0;
      }
    }
    else {
      do {
        if (*plVar3 == plVar3[2]) goto code_r0x000180662e74;
        lVar7 = *(longlong *)(*plVar3 + 0x10);
        free(*plVar3);
        *plVar3 = lVar7;
      } while (lVar7 != 0);
    }
    __3_YAXPEAX_Z(plVar3[4]);
    __3_YAXPEAX_Z(plVar3);
  }
  free(uStack_78);
  __3_YAXPEAX_Z(uStack_80);
  FUN_180745b60(uStack_48 ^ (ulonglong)auStack_178);
  return;
}

