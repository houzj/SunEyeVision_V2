
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_18066c910(undefined8 param_1,undefined8 param_2,undefined8 param_3)

{
  char cVar1;
  longlong *plVar2;
  int *piVar3;
  ulonglong *puVar4;
  undefined8 uVar5;
  ulonglong uVar6;
  uint *puVar7;
  longlong *plVar8;
  longlong lVar9;
  char *pcVar10;
  ulonglong uVar11;
  uint uVar12;
  uint *puVar13;
  undefined *puVar14;
  longlong *plVar15;
  undefined1 auStack_158 [32];
  undefined4 uStack_138;
  ulonglong *puStack_128;
  undefined8 uStack_120;
  undefined8 uStack_118;
  undefined8 uStack_108;
  undefined8 uStack_100;
  undefined8 uStack_f8;
  undefined8 uStack_f0;
  undefined8 uStack_e8;
  undefined8 uStack_e0;
  undefined4 uStack_d8;
  undefined8 uStack_d0;
  undefined4 uStack_c8;
  undefined1 auStack_b8 [16];
  undefined8 uStack_a8;
  ulonglong uStack_98;
  ulonglong uStack_90;
  longlong *plStack_88;
  longlong *plStack_80;
  undefined8 uStack_78;
  undefined8 uStack_70;
  undefined8 uStack_68;
  ulonglong *puStack_60;
  undefined8 uStack_58;
  undefined8 uStack_50;
  int iStack_48;
  int iStack_44;
  undefined8 uStack_40;
  ulonglong uStack_38;
  
  uStack_a8 = 0xfffffffffffffffe;
  uStack_38 = _DAT_1808559e0 ^ (ulonglong)auStack_158;
  uStack_98 = 0;
  plVar15 = (longlong *)0x0;
  uStack_90 = 0;
  plStack_88 = (longlong *)0x0;
  plStack_80 = (longlong *)0x0;
  uStack_78 = 0;
  uStack_70 = 0;
  uStack_68 = 0;
  puStack_60 = (ulonglong *)0x0;
  uStack_58 = 0;
  uStack_50 = 0x400;
  iStack_48 = 0;
  uStack_40 = 0;
  plVar2 = (longlong *)__2_YAPEAX_K_Z(0x28);
  plStack_88 = plVar15;
  if (plVar2 != (longlong *)0x0) {
    *plVar2 = 0;
    plVar2[1] = 0x10000;
    plVar2[2] = 0;
    plVar2[3] = 0;
    plVar2[4] = 0;
    plStack_88 = plVar2;
  }
  uStack_108 = uStack_78;
  uStack_100 = 0;
  uStack_f8 = 0;
  uStack_f0 = 0;
  uStack_e8 = 0;
  uStack_e0 = 0x100;
  uStack_d8 = 0;
  uStack_d0 = 0;
  uStack_c8 = 2;
  puStack_128 = &uStack_98;
  uStack_120 = param_2;
  uStack_118 = param_2;
  plStack_80 = plStack_88;
  piVar3 = (int *)FUN_180600f10(&uStack_108,auStack_b8,&uStack_120,&uStack_98);
  iStack_48 = *piVar3;
  iStack_44 = piVar3[1];
  uStack_40 = *(undefined8 *)(piVar3 + 2);
  puVar4 = puStack_60;
  if ((iStack_48 == 0) && (puVar4 = puStack_60 + -2, &uStack_98 != puVar4)) {
    uStack_98 = *puVar4;
    uStack_90 = puStack_60[-1];
    *(undefined2 *)((longlong)puStack_60 + -2) = 0;
  }
  puStack_60 = puVar4;
  FUN_1805fbf70(&uStack_98);
  free(uStack_f8);
  __3_YAXPEAX_Z(uStack_100);
  if (iStack_48 == 0) {
    uVar11 = uStack_98 & 0xffffffff;
    uVar6 = uStack_90 & 0xffffffffffff;
    plVar2 = (longlong *)FUN_1805fb710(&uStack_98,&puStack_128,&UNK_1807dd648);
    if (*plVar2 != uVar11 * 0x20 + uVar6) {
      uVar5 = FUN_1805fb9b0(&uStack_98,&UNK_1807dd648);
      puVar7 = (uint *)FUN_1805fb9b0(uVar5,&UNK_1807e7860);
      if ((*(short *)((longlong)puVar7 + 0xe) == 4) && (plVar2 = plVar15, *puVar7 != 0)) {
        do {
          puVar13 = (uint *)((longlong)plVar2 * 0x10 + (*(ulonglong *)(puVar7 + 2) & 0xffffffffffff)
                            );
          uVar12 = *puVar13;
          uVar6 = *(ulonglong *)(puVar13 + 2);
          plVar8 = (longlong *)FUN_1805fb710(puVar13,&puStack_128,&UNK_1807e7734);
          if (*plVar8 != (ulonglong)uVar12 * 0x20 + (uVar6 & 0xffffffffffff)) {
            FUN_1805fb9b0(puVar13,&UNK_1807e7734);
          }
          uVar12 = *puVar13;
          uVar6 = *(ulonglong *)(puVar13 + 2);
          plVar8 = (longlong *)FUN_1805fb710(puVar13,auStack_b8,&UNK_1807e773c);
          if (*plVar8 != (ulonglong)uVar12 * 0x20 + (uVar6 & 0xffffffffffff)) {
            FUN_1805fb9b0(puVar13,&UNK_1807e773c);
          }
          uVar12 = *puVar13;
          uVar6 = *(ulonglong *)(puVar13 + 2);
          plVar8 = (longlong *)FUN_1805fb710(puVar13,&uStack_120);
          if ((*plVar8 != (ulonglong)uVar12 * 0x20 + (uVar6 & 0xffffffffffff)) &&
             (lVar9 = FUN_1805fb9b0(puVar13,&UNK_1807e7858),
             (*(ushort *)(lVar9 + 0xe) >> 10 & 1) != 0)) {
            pcVar10 = (char *)FUN_1805fb9b0(puVar13,&UNK_1807e7858);
            if ((*(ushort *)(pcVar10 + 0xe) & 0x1000) == 0) {
              pcVar10 = (char *)(*(ulonglong *)(pcVar10 + 8) & 0xffffffffffff);
            }
            plVar8 = plVar15;
            if (*pcVar10 != '\0') {
              plVar8 = (longlong *)0xffffffffffffffff;
              do {
                plVar8 = (longlong *)((longlong)plVar8 + 1);
              } while (pcVar10[(longlong)plVar8] != '\0');
            }
            FUN_180581e20(param_3,pcVar10,plVar8);
          }
          uVar12 = (int)plVar2 + 1;
          plVar2 = (longlong *)(ulonglong)uVar12;
        } while (uVar12 < *puVar7);
      }
      goto code_r0x00018066cc77;
    }
    cVar1 = FUN_18057a5b0(4);
    if (cVar1 == '\0') goto code_r0x00018066cc77;
    uVar5 = FUN_18057a310();
    uStack_138 = 0x2fb;
    puVar14 = &UNK_1807e7550;
  }
  else {
    cVar1 = FUN_18057a5b0(4);
    if (cVar1 == '\0') goto code_r0x00018066cc77;
    uVar5 = FUN_18057a310();
    uStack_138 = 0x2f5;
    puVar14 = &UNK_1807e7828;
  }
  FUN_18057a4b0(uVar5,4,puVar14,&UNK_1807e7800);
code_r0x00018066cc77:
  plVar2 = plStack_80;
  if (plStack_80 != (longlong *)0x0) {
    if (*plStack_80 == 0) {
code_r0x00018066cca6:
      lVar9 = *plVar2;
      if ((lVar9 != 0) && (lVar9 == plVar2[2])) {
        *(undefined8 *)(lVar9 + 8) = 0;
      }
    }
    else {
      do {
        if (*plVar2 == plVar2[2]) goto code_r0x00018066cca6;
        lVar9 = *(longlong *)(*plVar2 + 0x10);
        free(*plVar2);
        *plVar2 = lVar9;
      } while (lVar9 != 0);
    }
    __3_YAXPEAX_Z(plVar2[4]);
    __3_YAXPEAX_Z(plVar2);
  }
  free(uStack_68);
  __3_YAXPEAX_Z(uStack_70);
  FUN_180745b60(uStack_38 ^ (ulonglong)auStack_158);
  return;
}

