
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_18068ce50(undefined8 param_1,undefined8 param_2,undefined4 *param_3,undefined8 *param_4)

{
  char cVar1;
  longlong *plVar2;
  int *piVar3;
  ulonglong *puVar4;
  undefined8 uVar5;
  ulonglong uVar6;
  longlong *plVar7;
  longlong lVar8;
  undefined4 *puVar9;
  undefined8 *puVar10;
  ulonglong uVar11;
  undefined *puVar12;
  undefined1 auStack_148 [32];
  undefined4 uStack_128;
  ulonglong *puStack_118;
  undefined8 uStack_110;
  undefined8 uStack_108;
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
  ulonglong uStack_88;
  ulonglong uStack_80;
  longlong *plStack_78;
  longlong *plStack_70;
  undefined8 uStack_68;
  undefined8 uStack_60;
  undefined8 uStack_58;
  ulonglong *puStack_50;
  undefined8 uStack_48;
  undefined8 uStack_40;
  int iStack_38;
  int iStack_34;
  undefined8 uStack_30;
  ulonglong uStack_28;
  
  uStack_a8 = 0xfffffffffffffffe;
  uStack_28 = _DAT_1808559e0 ^ (ulonglong)auStack_148;
  uStack_88 = 0;
  plVar7 = (longlong *)0x0;
  uStack_80 = 0;
  plStack_78 = (longlong *)0x0;
  plStack_70 = (longlong *)0x0;
  uStack_68 = 0;
  uStack_60 = 0;
  uStack_58 = 0;
  puStack_50 = (ulonglong *)0x0;
  uStack_48 = 0;
  uStack_40 = 0x400;
  iStack_38 = 0;
  uStack_30 = 0;
  plVar2 = (longlong *)__2_YAPEAX_K_Z(0x28);
  if (plVar2 != (longlong *)0x0) {
    *plVar2 = 0;
    plVar2[1] = 0x10000;
    plVar2[2] = 0;
    plVar2[3] = 0;
    plVar2[4] = 0;
    plVar7 = plVar2;
  }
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
  uStack_110 = param_2;
  uStack_108 = param_2;
  plStack_78 = plVar7;
  plStack_70 = plVar7;
  piVar3 = (int *)FUN_180600f10(&uStack_f8,auStack_a0,&uStack_110,&uStack_88);
  iStack_38 = *piVar3;
  iStack_34 = piVar3[1];
  uStack_30 = *(undefined8 *)(piVar3 + 2);
  puVar4 = puStack_50;
  if ((iStack_38 == 0) && (puVar4 = puStack_50 + -2, &uStack_88 != puVar4)) {
    uStack_88 = *puVar4;
    uStack_80 = puStack_50[-1];
    *(undefined2 *)((longlong)puStack_50 + -2) = 0;
  }
  puStack_50 = puVar4;
  FUN_1805fbf70(&uStack_88);
  free(uStack_e8);
  __3_YAXPEAX_Z(uStack_f0);
  if (iStack_38 == 0) {
    uVar11 = uStack_88 & 0xffffffff;
    uVar6 = uStack_80 & 0xffffffffffff;
    plVar7 = (longlong *)FUN_1805fb710(&uStack_88,&puStack_118,&UNK_1807dd648);
    if (*plVar7 == uVar11 * 0x20 + uVar6) {
      cVar1 = FUN_18057a5b0(4);
      if (cVar1 == '\0') goto code_r0x00018068d104;
      uVar5 = FUN_18057a310();
      uStack_128 = 0xd49;
      puVar12 = &UNK_1807e7550;
    }
    else {
      uVar5 = FUN_1805fb9b0(&uStack_88,&UNK_1807dd648);
      lVar8 = FUN_1805fb9b0(uVar5,&UNK_1807d7728);
      if ((*(byte *)(lVar8 + 0xe) >> 5 & 1) == 0) {
        cVar1 = FUN_18057a5b0(4);
        if (cVar1 == '\0') goto code_r0x00018068d104;
        uVar5 = FUN_18057a310();
        uStack_128 = 0xd50;
        puVar12 = &UNK_1807e7fb0;
      }
      else {
        puVar9 = (undefined4 *)FUN_1805fb9b0(uVar5,&UNK_1807d7728);
        *param_3 = *puVar9;
        lVar8 = FUN_1805fb9b0(uVar5,&UNK_1807e80f8);
        if ((*(byte *)(lVar8 + 0xf) & 1) != 0) {
          puVar10 = (undefined8 *)FUN_1805fb9b0(uVar5,&UNK_1807e80f8);
          *param_4 = *puVar10;
          goto code_r0x00018068d104;
        }
        cVar1 = FUN_18057a5b0(4);
        if (cVar1 == '\0') goto code_r0x00018068d104;
        uVar5 = FUN_18057a310();
        uStack_128 = 0xd57;
        puVar12 = &UNK_1807e8108;
      }
    }
  }
  else {
    cVar1 = FUN_18057a5b0(4);
    if (cVar1 == '\0') goto code_r0x00018068d104;
    uVar5 = FUN_18057a310();
    uStack_128 = 0xd43;
    puVar12 = &UNK_1807e8d70;
  }
  FUN_18057a4b0(uVar5,4,puVar12,&UNK_1807e9180);
code_r0x00018068d104:
  plVar7 = plStack_70;
  if (plStack_70 != (longlong *)0x0) {
    if (*plStack_70 == 0) {
code_r0x00018068d133:
      lVar8 = *plVar7;
      if ((lVar8 != 0) && (lVar8 == plVar7[2])) {
        *(undefined8 *)(lVar8 + 8) = 0;
      }
    }
    else {
      do {
        if (*plVar7 == plVar7[2]) goto code_r0x00018068d133;
        lVar8 = *(longlong *)(*plVar7 + 0x10);
        free(*plVar7);
        *plVar7 = lVar8;
      } while (lVar8 != 0);
    }
    __3_YAXPEAX_Z(plVar7[4]);
    __3_YAXPEAX_Z(plVar7);
  }
  free(uStack_58);
  __3_YAXPEAX_Z(uStack_60);
  FUN_180745b60(uStack_28 ^ (ulonglong)auStack_148);
  return;
}

