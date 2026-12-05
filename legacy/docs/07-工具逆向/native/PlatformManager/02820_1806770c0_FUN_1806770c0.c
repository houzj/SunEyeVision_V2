
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1806770c0(undefined8 param_1,undefined *param_2,undefined4 *param_3,undefined4 *param_4,
                  undefined8 param_5)

{
  ulonglong uVar1;
  char cVar2;
  undefined8 uVar3;
  int *piVar4;
  uint *puVar5;
  longlong *plVar6;
  longlong lVar7;
  undefined4 *puVar8;
  char *pcVar9;
  ulonglong uVar10;
  longlong lVar11;
  undefined1 auStack_168 [32];
  undefined4 uStack_148;
  undefined *puStack_140;
  uint *puStack_138;
  undefined *puStack_130;
  undefined *puStack_128;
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
  if (param_2 == (undefined *)0x0) {
    cVar2 = FUN_18057a5b0(4);
    if (cVar2 != '\0') {
      uVar3 = FUN_18057a310();
      puStack_140 = &UNK_1807e8008;
      uStack_148 = 0x628;
      FUN_18057a4b0(uVar3,4,&UNK_1807cc748,&UNK_1807e8018);
    }
  }
  else {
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
    puStack_130 = param_2;
    puStack_128 = param_2;
    piVar4 = (int *)FUN_180600f10(&uStack_118,auStack_c0,&puStack_130,&uStack_a8);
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
    free(uStack_108);
    __3_YAXPEAX_Z(uStack_110);
    if (iStack_58 == 0) {
      uVar10 = (ulonglong)uStack_a8;
      uVar1 = CONCAT44(uStack_9c,uStack_a0);
      plVar6 = (longlong *)FUN_1805fb710(&uStack_a8,&puStack_138);
      if (*plVar6 == uVar10 * 0x20 + (uVar1 & 0xffffffffffff)) {
        cVar2 = FUN_18057a5b0(4);
        if (cVar2 != '\0') {
          uVar3 = FUN_18057a310();
          uStack_148 = 0x632;
          FUN_18057a4b0(uVar3,4,&UNK_1807e7550,&UNK_1807e8018);
        }
      }
      else {
        uVar3 = FUN_1805fb9b0(&uStack_a8,&UNK_1807dd648);
        lVar7 = FUN_1805fb9b0(uVar3,&UNK_1807e70f8);
        if ((((*(byte *)(lVar7 + 0xe) >> 5 & 1) == 0) ||
            (lVar7 = FUN_1805fb9b0(uVar3,&UNK_1807d7728), (*(byte *)(lVar7 + 0xe) >> 5 & 1) == 0))
           || (lVar7 = FUN_1805fb9b0(uVar3,&UNK_1807e7108),
              (*(ushort *)(lVar7 + 0xe) >> 10 & 1) == 0)) {
          cVar2 = FUN_18057a5b0(4);
          if (cVar2 != '\0') {
            uVar3 = FUN_18057a310();
            uStack_148 = 0x63b;
            puStack_140 = param_2;
            FUN_18057a4b0(uVar3,4,&UNK_1807e7138,&UNK_1807e8018);
          }
        }
        else {
          puVar8 = (undefined4 *)FUN_1805fb9b0(uVar3,&UNK_1807e70f8);
          *param_3 = *puVar8;
          puVar8 = (undefined4 *)FUN_1805fb9b0(uVar3,&UNK_1807d7728);
          *param_4 = *puVar8;
          pcVar9 = (char *)FUN_1805fb9b0(uVar3,&UNK_1807e7108);
          if ((*(ushort *)(pcVar9 + 0xe) & 0x1000) == 0) {
            pcVar9 = (char *)(*(ulonglong *)(pcVar9 + 8) & 0xffffffffffff);
          }
          if (*pcVar9 != '\0') {
            lVar11 = -1;
            do {
              lVar11 = lVar11 + 1;
            } while (pcVar9[lVar11] != '\0');
          }
          FUN_180577de0(param_5,pcVar9,lVar11);
        }
      }
    }
    else {
      cVar2 = FUN_18057a5b0(4);
      if (cVar2 != '\0') {
        uVar3 = FUN_18057a310();
        uStack_148 = 0x62c;
        FUN_18057a4b0(uVar3,4,&UNK_1807e7538,&UNK_1807e8018);
      }
    }
    if (plStack_90 != (longlong *)0x0) {
      if (*plStack_90 == 0) {
code_r0x000180677420:
        lVar11 = *plStack_90;
        if ((lVar11 != 0) && (lVar11 == plStack_90[2])) {
          *(undefined8 *)(lVar11 + 8) = 0;
        }
      }
      else {
        do {
          if (*plStack_90 == plStack_90[2]) goto code_r0x000180677420;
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
  }
  FUN_180745b60(uStack_48 ^ (ulonglong)auStack_168);
  return;
}

