
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180677490(undefined8 param_1,undefined8 param_2,undefined4 *param_3,undefined4 *param_4,
                  undefined8 param_5)

{
  char cVar1;
  longlong *plVar2;
  int *piVar3;
  ulonglong *puVar4;
  undefined8 uVar5;
  ulonglong uVar6;
  longlong lVar7;
  undefined4 *puVar8;
  char *pcVar9;
  ulonglong uVar10;
  longlong *plVar11;
  undefined1 auStack_168 [32];
  undefined4 uStack_148;
  undefined8 uStack_140;
  ulonglong *puStack_138;
  undefined8 uStack_130;
  undefined8 uStack_128;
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
  
  uStack_c8 = 0xfffffffffffffffe;
  uStack_48 = _DAT_1808559e0 ^ (ulonglong)auStack_168;
  uStack_a8 = 0;
  plVar11 = (longlong *)0x0;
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
  plVar2 = (longlong *)__2_YAPEAX_K_Z(0x28);
  plStack_98 = plVar11;
  if (plVar2 != (longlong *)0x0) {
    *plVar2 = 0;
    plVar2[1] = 0x10000;
    plVar2[2] = 0;
    plVar2[3] = 0;
    plVar2[4] = 0;
    plStack_98 = plVar2;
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
  puStack_138 = &uStack_a8;
  uStack_130 = param_2;
  uStack_128 = param_2;
  plStack_90 = plStack_98;
  piVar3 = (int *)FUN_180600f10(&uStack_118,auStack_c0,&uStack_130,&uStack_a8);
  iStack_58 = *piVar3;
  iStack_54 = piVar3[1];
  uStack_50 = *(undefined8 *)(piVar3 + 2);
  puVar4 = puStack_70;
  if ((iStack_58 == 0) && (puVar4 = puStack_70 + -2, &uStack_a8 != puVar4)) {
    uStack_a8 = *puVar4;
    uStack_a0 = puStack_70[-1];
    *(undefined2 *)((longlong)puStack_70 + -2) = 0;
  }
  puStack_70 = puVar4;
  FUN_1805fbf70(&uStack_a8);
  free(uStack_108);
  __3_YAXPEAX_Z(uStack_110);
  if (iStack_58 == 0) {
    uVar10 = uStack_a8 & 0xffffffff;
    uVar6 = uStack_a0 & 0xffffffffffff;
    plVar2 = (longlong *)FUN_1805fb710(&uStack_a8,&puStack_138);
    if (*plVar2 == uVar10 * 0x20 + uVar6) {
      cVar1 = FUN_18057a5b0(4);
      if (cVar1 != '\0') {
        uVar5 = FUN_18057a310();
        uStack_148 = 0x651;
        FUN_18057a4b0(uVar5,4,&UNK_1807e7550,&UNK_1807e7f58);
      }
    }
    else {
      uVar5 = FUN_1805fb9b0(&uStack_a8,&UNK_1807dd648);
      lVar7 = FUN_1805fb9b0(uVar5,&UNK_1807e70f8);
      if ((((*(byte *)(lVar7 + 0xe) >> 5 & 1) == 0) ||
          (lVar7 = FUN_1805fb9b0(uVar5,&UNK_1807d7728), (*(byte *)(lVar7 + 0xe) >> 5 & 1) == 0)) ||
         (lVar7 = FUN_1805fb9b0(uVar5,&UNK_1807e7108), (*(ushort *)(lVar7 + 0xe) >> 10 & 1) == 0)) {
        cVar1 = FUN_18057a5b0(4);
        if (cVar1 != '\0') {
          uVar5 = FUN_18057a310();
          uStack_148 = 0x65a;
          uStack_140 = param_2;
          FUN_18057a4b0(uVar5,4,&UNK_1807e7138,&UNK_1807e7f58);
        }
      }
      else {
        puVar8 = (undefined4 *)FUN_1805fb9b0(uVar5,&UNK_1807e70f8);
        *param_3 = *puVar8;
        puVar8 = (undefined4 *)FUN_1805fb9b0(uVar5,&UNK_1807d7728);
        *param_4 = *puVar8;
        pcVar9 = (char *)FUN_1805fb9b0(uVar5,&UNK_1807e7108);
        if ((*(ushort *)(pcVar9 + 0xe) & 0x1000) == 0) {
          pcVar9 = (char *)(*(ulonglong *)(pcVar9 + 8) & 0xffffffffffff);
        }
        if (*pcVar9 != '\0') {
          plVar11 = (longlong *)0xffffffffffffffff;
          do {
            plVar11 = (longlong *)((longlong)plVar11 + 1);
          } while (pcVar9[(longlong)plVar11] != '\0');
        }
        FUN_180577de0(param_5,pcVar9,plVar11);
      }
    }
  }
  else {
    cVar1 = FUN_18057a5b0(4);
    if (cVar1 != '\0') {
      uVar5 = FUN_18057a310();
      uStack_148 = 0x64b;
      FUN_18057a4b0(uVar5,4,&UNK_1807e7538,&UNK_1807e7f58);
    }
  }
  plVar2 = plStack_90;
  if (plStack_90 != (longlong *)0x0) {
    if (*plStack_90 == 0) {
code_r0x000180677800:
      lVar7 = *plVar2;
      if ((lVar7 != 0) && (lVar7 == plVar2[2])) {
        *(undefined8 *)(lVar7 + 8) = 0;
      }
    }
    else {
      do {
        if (*plVar2 == plVar2[2]) goto code_r0x000180677800;
        lVar7 = *(longlong *)(*plVar2 + 0x10);
        free(*plVar2);
        *plVar2 = lVar7;
      } while (lVar7 != 0);
    }
    __3_YAXPEAX_Z(plVar2[4]);
    __3_YAXPEAX_Z(plVar2);
  }
  free(uStack_78);
  __3_YAXPEAX_Z(uStack_80);
  FUN_180745b60(uStack_48 ^ (ulonglong)auStack_168);
  return;
}

