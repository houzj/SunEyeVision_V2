
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180674530(undefined8 param_1,longlong param_2,undefined4 *param_3,undefined8 param_4)

{
  char cVar1;
  int *piVar2;
  uint *puVar3;
  undefined8 uVar4;
  longlong *plVar5;
  longlong lVar6;
  ulonglong uVar7;
  undefined4 *puVar8;
  char *pcVar9;
  ulonglong uVar10;
  longlong lVar11;
  undefined1 auStack_168 [32];
  undefined4 uStack_148;
  longlong lStack_140;
  uint *puStack_138;
  longlong lStack_130;
  longlong lStack_128;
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
  undefined1 auStack_c0 [24];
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
  
  uStack_c8 = 0xfffffffffffffffe;
  uStack_48 = _DAT_1808559e0 ^ (ulonglong)auStack_168;
  if (param_2 == 0) goto code_r0x00018067485b;
  FUN_1805fb460(&uStack_a8);
  uStack_118 = uStack_88;
  lVar11 = 0;
  uStack_110 = 0;
  uStack_108 = 0;
  uStack_100 = 0;
  uStack_f8 = 0;
  uStack_f0 = 0x100;
  uStack_e8 = 0;
  uStack_e0 = 0;
  uStack_d8 = 2;
  puStack_138 = &uStack_a8;
  lStack_130 = param_2;
  lStack_128 = param_2;
  piVar2 = (int *)FUN_180600f10(&uStack_118,auStack_c0,&lStack_130,&uStack_a8);
  iStack_58 = *piVar2;
  iStack_54 = piVar2[1];
  iStack_50 = piVar2[2];
  iStack_4c = piVar2[3];
  puVar3 = puStack_70;
  if ((iStack_58 == 0) && (puVar3 = puStack_70 + -4, &uStack_a8 != puVar3)) {
    uStack_a8 = *puVar3;
    uStack_a4 = puStack_70[-3];
    uStack_a0 = puStack_70[-2];
    uStack_9c = puStack_70[-1];
    *(undefined2 *)((longlong)puStack_70 + -2) = 0;
  }
  puStack_70 = puVar3;
  FUN_1805fbf70(&uStack_a8);
  free(uStack_108);
  __3_YAXPEAX_Z(uStack_110);
  if (iStack_58 == 0) {
    uVar10 = (ulonglong)uStack_a8;
    uVar7 = CONCAT44(uStack_9c,uStack_a0);
    plVar5 = (longlong *)FUN_1805fb710(&uStack_a8,&puStack_138);
    if (*plVar5 == uVar10 * 0x20 + (uVar7 & 0xffffffffffff)) {
      cVar1 = FUN_18057a5b0(4);
      if (cVar1 != '\0') {
        uVar4 = FUN_18057a310();
        uStack_148 = 0x52c;
        FUN_18057a4b0(uVar4,4,&UNK_1807e7550,&UNK_1807e7d40);
      }
    }
    else {
      uVar4 = FUN_1805fb9b0(&uStack_a8,&UNK_1807dd648);
      lVar6 = FUN_1805fb9b0(uVar4,&UNK_1807e71c4);
      if ((*(byte *)(lVar6 + 0xe) >> 5 & 1) != 0) {
        uVar7 = FUN_1805fb9b0(uVar4,&UNK_1807e7118);
        if ((*(ushort *)(uVar7 + 0xe) & 0x1000) == 0) {
          uVar7 = *(ulonglong *)(uVar7 + 8) & 0xffffffffffff;
        }
        if (uVar7 != 0) {
          puVar8 = (undefined4 *)FUN_1805fb9b0(uVar4,&UNK_1807e71c4);
          *param_3 = *puVar8;
          pcVar9 = (char *)FUN_1805fb9b0(uVar4,&UNK_1807e7118);
          if ((*(ushort *)(pcVar9 + 0xe) & 0x1000) == 0) {
            pcVar9 = (char *)(*(ulonglong *)(pcVar9 + 8) & 0xffffffffffff);
          }
          if (*pcVar9 != '\0') {
            lVar11 = -1;
            do {
              lVar11 = lVar11 + 1;
            } while (pcVar9[lVar11] != '\0');
          }
          FUN_180577de0(param_4,pcVar9,lVar11);
          goto code_r0x0001806747ea;
        }
      }
      cVar1 = FUN_18057a5b0(4);
      if (cVar1 != '\0') {
        uVar4 = FUN_18057a310();
        uStack_148 = 0x535;
        lStack_140 = param_2;
        FUN_18057a4b0(uVar4,4,&UNK_1807e7138,&UNK_1807e7d40);
      }
    }
  }
  else {
    cVar1 = FUN_18057a5b0(4);
    if (cVar1 != '\0') {
      uVar4 = FUN_18057a310();
      uStack_148 = 0x526;
      FUN_18057a4b0(uVar4,4,&UNK_1807e7538,&UNK_1807e7d40);
    }
  }
code_r0x0001806747ea:
  if (plStack_90 != (longlong *)0x0) {
    if (*plStack_90 == 0) {
code_r0x000180674820:
      lVar11 = *plStack_90;
      if ((lVar11 != 0) && (lVar11 == plStack_90[2])) {
        *(undefined8 *)(lVar11 + 8) = 0;
      }
    }
    else {
      do {
        if (*plStack_90 == plStack_90[2]) goto code_r0x000180674820;
        lVar11 = *(longlong *)(*plStack_90 + 0x10);
        free(*plStack_90);
        *plStack_90 = lVar11;
      } while (lVar11 != 0);
    }
    __3_YAXPEAX_Z(plStack_90[4]);
    __3_YAXPEAX_Z(plStack_90);
  }
  free(uStack_78);
  __3_YAXPEAX_Z(uStack_80);
code_r0x00018067485b:
  FUN_180745b60(uStack_48 ^ (ulonglong)auStack_168);
  return;
}

