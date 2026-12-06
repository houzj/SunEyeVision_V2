
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180696840(undefined8 param_1,undefined *param_2,undefined8 param_3,undefined8 param_4)

{
  int iVar1;
  ulonglong uVar2;
  char cVar3;
  undefined8 uVar4;
  int *piVar5;
  uint *puVar6;
  longlong *plVar7;
  longlong lVar8;
  char *pcVar9;
  ulonglong uVar10;
  undefined *puVar11;
  longlong lVar12;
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
    cVar3 = FUN_18057a5b0(4);
    if (cVar3 != '\0') {
      uVar4 = FUN_18057a310();
      puStack_140 = &UNK_1807e7e18;
      uStack_148 = 0x1028;
      FUN_18057a4b0(uVar4,4,&UNK_1807cc748,&UNK_1807e98c8);
    }
    goto code_r0x000180696cf2;
  }
  FUN_1805fb460(&uStack_a8);
  uStack_118 = uStack_88;
  lVar12 = 0;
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
  piVar5 = (int *)FUN_180600f10(&uStack_118,auStack_c0,&puStack_130,&uStack_a8);
  iStack_58 = *piVar5;
  iStack_54 = piVar5[1];
  iStack_50 = piVar5[2];
  iStack_4c = piVar5[3];
  puVar6 = puStack_70;
  if ((iStack_58 == 0) && (puVar6 = puStack_70 + -4, &uStack_a8 != puVar6)) {
    uStack_a8 = *puVar6;
    uStack_a4 = puStack_70[-3];
    uStack_a0 = puStack_70[-2];
    uStack_9c = puStack_70[-1];
    *(undefined2 *)((longlong)puStack_70 + -2) = 0;
  }
  puStack_70 = puVar6;
  FUN_1805fbf70(&uStack_a8);
  free(uStack_108);
  __3_YAXPEAX_Z(uStack_110);
  if (iStack_58 == 0) {
    uVar10 = (ulonglong)uStack_a8;
    uVar2 = CONCAT44(uStack_9c,uStack_a0);
    plVar7 = (longlong *)FUN_1805fb710(&uStack_a8,&puStack_138,&UNK_1807d7690);
    if (*plVar7 == uVar10 * 0x20 + (uVar2 & 0xffffffffffff)) {
      cVar3 = FUN_18057a5b0(4);
      if (cVar3 != '\0') {
        uVar4 = FUN_18057a310();
        uStack_148 = 0x1033;
        puVar11 = &UNK_1807e9750;
        goto code_r0x000180696a69;
      }
    }
    else {
      uVar4 = FUN_1805fb9b0(&uStack_a8,&UNK_1807d7690);
      lVar8 = FUN_1805fb9b0(uVar4,&UNK_1807d7728);
      if ((*(byte *)(lVar8 + 0xe) >> 5 & 1) == 0) {
        cVar3 = FUN_18057a5b0(4);
        if (cVar3 != '\0') {
          uVar4 = FUN_18057a310();
          uStack_148 = 0x103a;
          puVar11 = &UNK_1807e7fb0;
          goto code_r0x000180696a69;
        }
      }
      else {
        piVar5 = (int *)FUN_1805fb9b0(uVar4,&UNK_1807d7728);
        iVar1 = *piVar5;
        if (iVar1 == 0) {
          uVar10 = (ulonglong)uStack_a8;
          uVar2 = CONCAT44(uStack_9c,uStack_a0);
          plVar7 = (longlong *)FUN_1805fb710(&uStack_a8,&puStack_138);
          if (*plVar7 == uVar10 * 0x20 + (uVar2 & 0xffffffffffff)) {
            cVar3 = FUN_18057a5b0(4);
            if (cVar3 != '\0') {
              uVar4 = FUN_18057a310();
              uStack_148 = 0x1046;
              FUN_18057a4b0(uVar4,4,&UNK_1807e7550,&UNK_1807e98c8);
            }
          }
          else {
            uVar4 = FUN_1805fb9b0(&uStack_a8,&UNK_1807dd648);
            lVar8 = FUN_1805fb9b0(uVar4,&UNK_1807e76c8);
            if ((*(byte *)(lVar8 + 0xe) >> 3 & 1) == 0) {
              cVar3 = FUN_18057a5b0(4);
              if (cVar3 != '\0') {
                uVar4 = FUN_18057a310();
                uStack_148 = 0x104d;
                puStack_140 = param_2;
                FUN_18057a4b0(uVar4,4,&UNK_1807e97e0,&UNK_1807e98c8);
              }
            }
            else {
              lVar8 = FUN_1805fb9b0(uVar4,&UNK_1807e76c8);
              *(bool *)param_3 = *(short *)(lVar8 + 0xe) == 10;
              lVar8 = FUN_1805fb9b0(uVar4,&UNK_1807e9718);
              if ((*(ushort *)(lVar8 + 0xe) >> 10 & 1) == 0) {
                cVar3 = FUN_18057a5b0(4);
                if (cVar3 != '\0') {
                  uVar4 = FUN_18057a310();
                  uStack_148 = 0x1054;
                  puStack_140 = param_2;
                  FUN_18057a4b0(uVar4,4,&UNK_1807e9810,&UNK_1807e98c8);
                }
              }
              else {
                pcVar9 = (char *)FUN_1805fb9b0(uVar4,&UNK_1807e9718);
                if ((*(ushort *)(pcVar9 + 0xe) & 0x1000) == 0) {
                  pcVar9 = (char *)(*(ulonglong *)(pcVar9 + 8) & 0xffffffffffff);
                }
                if (*pcVar9 != '\0') {
                  lVar12 = -1;
                  do {
                    lVar12 = lVar12 + 1;
                  } while (pcVar9[lVar12] != '\0');
                }
                FUN_180577de0(param_4,pcVar9,lVar12);
              }
            }
          }
        }
        else {
          cVar3 = FUN_18057a5b0(4);
          if (cVar3 != '\0') {
            uVar4 = FUN_18057a310();
            puStack_140 = (undefined *)CONCAT44(puStack_140._4_4_,iVar1);
            uStack_148 = 0x1040;
            FUN_18057a4b0(uVar4,4,&UNK_1807e97c0,&UNK_1807e98c8);
          }
        }
      }
    }
  }
  else {
    cVar3 = FUN_18057a5b0(4);
    if (cVar3 != '\0') {
      uVar4 = FUN_18057a310();
      uStack_148 = 0x102d;
      puVar11 = &UNK_1807e7538;
code_r0x000180696a69:
      FUN_18057a4b0(uVar4,4,puVar11,&UNK_1807e98c8);
    }
  }
  if (plStack_90 != (longlong *)0x0) {
    if (*plStack_90 == 0) {
code_r0x000180696cb7:
      lVar12 = *plStack_90;
      if ((lVar12 != 0) && (lVar12 == plStack_90[2])) {
        *(undefined8 *)(lVar12 + 8) = 0;
      }
    }
    else {
      do {
        if (*plStack_90 == plStack_90[2]) goto code_r0x000180696cb7;
        lVar12 = *(longlong *)(*plStack_90 + 0x10);
        free(*plStack_90);
        *plStack_90 = lVar12;
      } while (lVar12 != 0);
    }
    __3_YAXPEAX_Z(plStack_90[4]);
    __3_YAXPEAX_Z(plStack_90);
  }
  free(uStack_78);
  __3_YAXPEAX_Z(uStack_80);
code_r0x000180696cf2:
  FUN_180745b60(uStack_48 ^ (ulonglong)auStack_168);
  return;
}

