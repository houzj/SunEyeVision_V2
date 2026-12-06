
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1806755b0(undefined8 param_1,undefined *param_2,undefined4 *param_3,undefined4 *param_4,
                  undefined8 param_5,float *param_6,undefined8 *param_7)

{
  double dVar1;
  char cVar2;
  undefined8 uVar3;
  int *piVar4;
  longlong lVar5;
  ulonglong uVar6;
  undefined4 *puVar7;
  undefined8 *puVar8;
  char *pcVar9;
  undefined1 *puVar10;
  longlong lVar11;
  undefined1 auStack_178 [32];
  undefined4 uStack_158;
  undefined *puStack_150;
  undefined *puStack_148;
  undefined *puStack_140;
  undefined8 uStack_138;
  undefined8 uStack_130;
  undefined8 uStack_128;
  undefined8 uStack_120;
  undefined8 uStack_118;
  undefined8 uStack_110;
  undefined4 uStack_108;
  undefined8 uStack_100;
  undefined4 uStack_f8;
  undefined4 *puStack_e8;
  undefined8 uStack_e0;
  undefined1 auStack_d8 [16];
  undefined1 uStack_c8;
  undefined7 uStack_c7;
  undefined8 uStack_b8;
  ulonglong uStack_b0;
  undefined4 uStack_a8;
  undefined4 uStack_a4;
  undefined4 uStack_a0;
  undefined4 uStack_9c;
  longlong *plStack_90;
  undefined8 uStack_88;
  undefined8 uStack_80;
  undefined8 uStack_78;
  undefined4 *puStack_70;
  int iStack_58;
  int iStack_54;
  int iStack_50;
  int iStack_4c;
  ulonglong uStack_48;
  
  uStack_e0 = 0xfffffffffffffffe;
  uStack_48 = _DAT_1808559e0 ^ (ulonglong)auStack_178;
  if (param_2 == (undefined *)0x0) {
    cVar2 = FUN_18057a5b0(4);
    if (cVar2 != '\0') {
      uVar3 = FUN_18057a310();
      puStack_150 = &UNK_1807e7e18;
      uStack_158 = 0x563;
      FUN_18057a4b0(uVar3,4,&UNK_1807cc748,&UNK_1807e7e28);
    }
    goto code_r0x000180675a1f;
  }
  FUN_1805fb460(&uStack_a8);
  uStack_138 = uStack_88;
  uStack_130 = 0;
  uStack_128 = 0;
  uStack_120 = 0;
  uStack_118 = 0;
  uStack_110 = 0x100;
  uStack_108 = 0;
  uStack_100 = 0;
  uStack_f8 = 2;
  puStack_e8 = &uStack_a8;
  puStack_148 = param_2;
  puStack_140 = param_2;
  piVar4 = (int *)FUN_180600f10(&uStack_138,auStack_d8,&puStack_148,&uStack_a8);
  iStack_58 = *piVar4;
  iStack_54 = piVar4[1];
  iStack_50 = piVar4[2];
  iStack_4c = piVar4[3];
  puVar7 = puStack_70;
  if ((iStack_58 == 0) && (puVar7 = puStack_70 + -4, &uStack_a8 != puVar7)) {
    uStack_a8 = *puVar7;
    uStack_a4 = puStack_70[-3];
    uStack_a0 = puStack_70[-2];
    uStack_9c = puStack_70[-1];
    *(undefined2 *)((longlong)puStack_70 + -2) = 0;
  }
  puStack_70 = puVar7;
  FUN_1805fbf70(&uStack_a8);
  free(uStack_128);
  __3_YAXPEAX_Z(uStack_130);
  if (iStack_58 == 0) {
    uVar3 = FUN_1805fb9b0(&uStack_a8,&UNK_1807dd648);
    lVar5 = FUN_1805fb9b0(uVar3,&UNK_1807e70e8);
    if (((((*(byte *)(lVar5 + 0xe) >> 5 & 1) != 0) &&
         (lVar5 = FUN_1805fb9b0(uVar3,&UNK_1807e7d80), (*(byte *)(lVar5 + 0xe) >> 5 & 1) != 0)) &&
        (lVar5 = FUN_1805fb9b0(uVar3,&UNK_1807e7ca0), (*(byte *)(lVar5 + 0xf) & 1) != 0)) &&
       (lVar5 = FUN_1805fb9b0(uVar3,&UNK_1807d7728), (*(byte *)(lVar5 + 0xe) >> 5 & 1) != 0)) {
      uVar6 = FUN_1805fb9b0(uVar3,&UNK_1807e7d8c);
      if ((*(ushort *)(uVar6 + 0xe) & 0x1000) == 0) {
        uVar6 = *(ulonglong *)(uVar6 + 8) & 0xffffffffffff;
      }
      if (uVar6 != 0) {
        uVar6 = FUN_1805fb9b0(uVar3,&UNK_1807e7d98);
        if ((*(ushort *)(uVar6 + 0xe) & 0x1000) == 0) {
          uVar6 = *(ulonglong *)(uVar6 + 8) & 0xffffffffffff;
        }
        if (uVar6 != 0) {
          puVar7 = (undefined4 *)FUN_1805fb9b0(uVar3,&UNK_1807e70e8);
          *param_3 = *puVar7;
          puVar7 = (undefined4 *)FUN_1805fb9b0(uVar3,&UNK_1807e7d80);
          *param_4 = *puVar7;
          puVar8 = (undefined8 *)FUN_1805fb9b0(uVar3,&UNK_1807e7ca0);
          *param_7 = *puVar8;
          pcVar9 = (char *)FUN_1805fb9b0(uVar3,&UNK_1807e7d8c);
          if ((*(ushort *)(pcVar9 + 0xe) & 0x1000) == 0) {
            pcVar9 = (char *)(*(ulonglong *)(pcVar9 + 8) & 0xffffffffffff);
          }
          lVar5 = -1;
          if (*pcVar9 == '\0') {
            lVar11 = 0;
          }
          else {
            lVar11 = -1;
            do {
              lVar11 = lVar11 + 1;
            } while (pcVar9[lVar11] != '\0');
          }
          FUN_180577de0(param_5,pcVar9,lVar11);
          pcVar9 = (char *)FUN_1805fb9b0(uVar3,&UNK_1807e7d98);
          if ((*(ushort *)(pcVar9 + 0xe) & 0x1000) == 0) {
            pcVar9 = (char *)(*(ulonglong *)(pcVar9 + 8) & 0xffffffffffff);
          }
          uStack_b0 = 0xf;
          uStack_b8 = 0;
          uStack_c8 = 0;
          if (*pcVar9 == '\0') {
            lVar5 = 0;
          }
          else {
            do {
              lVar5 = lVar5 + 1;
            } while (pcVar9[lVar5] != '\0');
          }
          FUN_180577de0(&uStack_c8,pcVar9,lVar5);
          puVar10 = &uStack_c8;
          if (0xf < uStack_b0) {
            puVar10 = (undefined1 *)CONCAT71(uStack_c7,uStack_c8);
          }
          dVar1 = (double)atof(puVar10);
          *param_6 = (float)dVar1;
          if (0xf < uStack_b0) {
            __3_YAXPEAX_Z(CONCAT71(uStack_c7,uStack_c8));
          }
          uStack_b0 = 0xf;
          uStack_b8 = 0;
          uStack_c8 = 0;
          goto code_r0x0001806759ae;
        }
      }
    }
    cVar2 = FUN_18057a5b0(4);
    if (cVar2 != '\0') {
      uVar3 = FUN_18057a310();
      uStack_158 = 0x572;
      puStack_150 = param_2;
      FUN_18057a4b0(uVar3,4,&UNK_1807e7da8,&UNK_1807e7e28);
    }
  }
  else {
    cVar2 = FUN_18057a5b0(4);
    if (cVar2 != '\0') {
      uVar3 = FUN_18057a310();
      uStack_158 = 0x567;
      FUN_18057a4b0(uVar3,4,&UNK_1807e7538,&UNK_1807e7e28);
    }
  }
code_r0x0001806759ae:
  if (plStack_90 != (longlong *)0x0) {
    if (*plStack_90 == 0) {
code_r0x0001806759e0:
      lVar5 = *plStack_90;
      if ((lVar5 != 0) && (lVar5 == plStack_90[2])) {
        *(undefined8 *)(lVar5 + 8) = 0;
      }
    }
    else {
      do {
        if (*plStack_90 == plStack_90[2]) goto code_r0x0001806759e0;
        lVar5 = *(longlong *)(*plStack_90 + 0x10);
        free(*plStack_90);
        *plStack_90 = lVar5;
      } while (lVar5 != 0);
    }
    __3_YAXPEAX_Z(plStack_90[4]);
    __3_YAXPEAX_Z(plStack_90);
  }
  free(uStack_78);
  __3_YAXPEAX_Z(uStack_80);
code_r0x000180675a1f:
  FUN_180745b60(uStack_48 ^ (ulonglong)auStack_178);
  return;
}

