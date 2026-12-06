
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_18068bf10(undefined8 param_1,longlong param_2,undefined4 *param_3)

{
  ulonglong uVar1;
  char cVar2;
  int *piVar3;
  uint *puVar4;
  undefined8 uVar5;
  longlong *plVar6;
  longlong lVar7;
  undefined4 *puVar8;
  ulonglong uVar9;
  undefined1 auStack_148 [32];
  undefined4 uStack_128;
  longlong lStack_120;
  uint *puStack_118;
  longlong lStack_110;
  longlong lStack_108;
  undefined8 uStack_f8;
  undefined8 uStack_f0;
  undefined8 uStack_e8;
  undefined8 uStack_e0;
  undefined8 uStack_d8;
  undefined8 uStack_d0;
  undefined4 uStack_c8;
  undefined8 uStack_c0;
  undefined4 uStack_b8;
  undefined8 uStack_a8;
  undefined1 auStack_a0 [24];
  uint uStack_88;
  uint uStack_84;
  uint uStack_80;
  uint uStack_7c;
  longlong *plStack_70;
  undefined8 uStack_68;
  undefined8 uStack_60;
  undefined8 uStack_58;
  uint *puStack_50;
  int iStack_38;
  int iStack_34;
  int iStack_30;
  int iStack_2c;
  ulonglong uStack_28;
  
  uStack_a8 = 0xfffffffffffffffe;
  uStack_28 = _DAT_1808559e0 ^ (ulonglong)auStack_148;
  if ((param_2 != 0) && (param_3 != (undefined4 *)0x0)) {
    FUN_1805fb460(&uStack_88);
    uStack_f8 = uStack_68;
    uStack_f0 = 0;
    uStack_e8 = 0;
    uStack_e0 = 0;
    uStack_d8 = 0;
    uStack_d0 = 0x100;
    uStack_c8 = 0;
    uStack_c0 = 0;
    uStack_b8 = 2;
    puStack_118 = &uStack_88;
    lStack_110 = param_2;
    lStack_108 = param_2;
    piVar3 = (int *)FUN_180600f10(&uStack_f8,auStack_a0,&lStack_110,&uStack_88);
    iStack_38 = *piVar3;
    iStack_34 = piVar3[1];
    iStack_30 = piVar3[2];
    iStack_2c = piVar3[3];
    puVar4 = puStack_50;
    if ((iStack_38 == 0) && (puVar4 = puStack_50 + -4, &uStack_88 != puVar4)) {
      uStack_88 = *puVar4;
      uStack_84 = puStack_50[-3];
      uStack_80 = puStack_50[-2];
      uStack_7c = puStack_50[-1];
      *(undefined2 *)((longlong)puStack_50 + -2) = 0;
    }
    puStack_50 = puVar4;
    FUN_1805fbf70(&uStack_88);
    free(uStack_e8);
    __3_YAXPEAX_Z(uStack_f0);
    if (iStack_38 == 0) {
      uVar9 = (ulonglong)uStack_88;
      uVar1 = CONCAT44(uStack_7c,uStack_80);
      plVar6 = (longlong *)FUN_1805fb710(&uStack_88,&puStack_118,&UNK_1807dd648);
      if (*plVar6 == uVar9 * 0x20 + (uVar1 & 0xffffffffffff)) {
        cVar2 = FUN_18057a5b0(4);
        if (cVar2 != '\0') {
          uVar5 = FUN_18057a310();
          uStack_128 = 0xcba;
          FUN_18057a4b0(uVar5,4,&UNK_1807e90c0,&UNK_1807e9060);
        }
      }
      else {
        uVar5 = FUN_1805fb9b0(&uStack_88,&UNK_1807dd648);
        lVar7 = FUN_1805fb9b0(uVar5,&UNK_1807e90f8);
        if ((*(byte *)(lVar7 + 0xe) >> 5 & 1) == 0) {
          cVar2 = FUN_18057a5b0(4);
          if (cVar2 != '\0') {
            uVar5 = FUN_18057a310();
            uStack_128 = 0xcc1;
            lStack_120 = param_2;
            FUN_18057a4b0(uVar5,4,&UNK_1807e7138,&UNK_1807e9060);
          }
        }
        else {
          puVar8 = (undefined4 *)FUN_1805fb9b0(uVar5,&UNK_1807e90f8);
          *param_3 = *puVar8;
        }
      }
    }
    else {
      cVar2 = FUN_18057a5b0(4);
      if (cVar2 != '\0') {
        uVar5 = FUN_18057a310();
        uStack_128 = 0xcb4;
        lStack_120 = param_2;
        FUN_18057a4b0(uVar5,4,&UNK_1807e9090,&UNK_1807e9060);
      }
    }
    if (plStack_70 != (longlong *)0x0) {
      if (*plStack_70 == 0) {
code_r0x00018068c184:
        lVar7 = *plStack_70;
        if ((lVar7 != 0) && (lVar7 == plStack_70[2])) {
          *(undefined8 *)(lVar7 + 8) = 0;
        }
      }
      else {
        do {
          if (*plStack_70 == plStack_70[2]) goto code_r0x00018068c184;
          lVar7 = *(longlong *)(*plStack_70 + 0x10);
          free(*plStack_70);
          *plStack_70 = lVar7;
        } while (lVar7 != 0);
      }
      __3_YAXPEAX_Z(plStack_70[4]);
      __3_YAXPEAX_Z(plStack_70);
    }
    free(uStack_58);
    __3_YAXPEAX_Z(uStack_60);
  }
  FUN_180745b60(uStack_28 ^ (ulonglong)auStack_148);
  return;
}

