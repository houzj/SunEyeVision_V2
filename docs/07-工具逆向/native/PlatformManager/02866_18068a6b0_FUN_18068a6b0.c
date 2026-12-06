
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_18068a6b0(undefined8 param_1,undefined8 *param_2,undefined8 param_3)

{
  char cVar1;
  longlong *plVar2;
  int *piVar3;
  ulonglong *puVar4;
  undefined8 uVar5;
  ulonglong uVar6;
  longlong lVar7;
  char *pcVar8;
  ulonglong uVar9;
  longlong *plVar10;
  undefined1 auStack_158 [32];
  undefined4 uStack_138;
  undefined8 *puStack_130;
  ulonglong *puStack_128;
  undefined8 *puStack_120;
  undefined8 *puStack_118;
  undefined8 uStack_108;
  undefined8 uStack_100;
  undefined8 uStack_f8;
  undefined8 uStack_f0;
  undefined8 uStack_e8;
  undefined8 uStack_e0;
  undefined4 uStack_d8;
  undefined8 uStack_d0;
  undefined4 uStack_c8;
  undefined8 uStack_b8;
  undefined1 auStack_b0 [24];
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
  
  uStack_b8 = 0xfffffffffffffffe;
  uStack_38 = _DAT_1808559e0 ^ (ulonglong)auStack_158;
  uStack_98 = 0;
  plVar10 = (longlong *)0x0;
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
  plStack_88 = plVar10;
  if (plVar2 != (longlong *)0x0) {
    *plVar2 = 0;
    plVar2[1] = 0x10000;
    plVar2[2] = 0;
    plVar2[3] = 0;
    plVar2[4] = 0;
    plStack_88 = plVar2;
  }
  puStack_120 = param_2;
  if (0xf < (ulonglong)param_2[3]) {
    puStack_120 = (undefined8 *)*param_2;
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
  puStack_118 = puStack_120;
  plStack_80 = plStack_88;
  piVar3 = (int *)FUN_180600f10(&uStack_108,auStack_b0,&puStack_120,&uStack_98);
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
    uVar9 = uStack_98 & 0xffffffff;
    uVar6 = uStack_90 & 0xffffffffffff;
    plVar2 = (longlong *)FUN_1805fb710(&uStack_98,&puStack_128);
    if (*plVar2 == uVar9 * 0x20 + uVar6) {
      cVar1 = FUN_18057a5b0(4);
      if (cVar1 != '\0') {
        uVar5 = FUN_18057a310();
        uStack_138 = 0xc60;
        FUN_18057a4b0(uVar5,4,&UNK_1807e7550,&UNK_1807e8f50);
      }
    }
    else {
      uVar5 = FUN_1805fb9b0(&uStack_98,&UNK_1807dd648);
      lVar7 = FUN_1805fb9b0(uVar5,&UNK_1807e8d28);
      if ((*(ushort *)(lVar7 + 0xe) >> 10 & 1) == 0) {
        cVar1 = FUN_18057a5b0(4);
        if (cVar1 != '\0') {
          if (0xf < (ulonglong)param_2[3]) {
            param_2 = (undefined8 *)*param_2;
          }
          uVar5 = FUN_18057a310();
          uStack_138 = 0xc67;
          puStack_130 = param_2;
          FUN_18057a4b0(uVar5,4,&UNK_1807e7138,&UNK_1807e8f50);
        }
      }
      else {
        pcVar8 = (char *)FUN_1805fb9b0(uVar5,&UNK_1807e8d28);
        if ((*(ushort *)(pcVar8 + 0xe) & 0x1000) == 0) {
          pcVar8 = (char *)(*(ulonglong *)(pcVar8 + 8) & 0xffffffffffff);
        }
        if (*pcVar8 != '\0') {
          plVar10 = (longlong *)0xffffffffffffffff;
          do {
            plVar10 = (longlong *)((longlong)plVar10 + 1);
          } while (pcVar8[(longlong)plVar10] != '\0');
        }
        FUN_180577de0(param_3,pcVar8,plVar10);
      }
    }
  }
  else {
    cVar1 = FUN_18057a5b0(4);
    if (cVar1 != '\0') {
      uVar5 = FUN_18057a310();
      uStack_138 = 0xc5a;
      FUN_18057a4b0(uVar5,4,&UNK_1807e7828,&UNK_1807e8f50);
    }
  }
  plVar2 = plStack_80;
  if (plStack_80 != (longlong *)0x0) {
    if (*plStack_80 == 0) {
code_r0x00018068a9c0:
      lVar7 = *plVar2;
      if ((lVar7 != 0) && (lVar7 == plVar2[2])) {
        *(undefined8 *)(lVar7 + 8) = 0;
      }
    }
    else {
      do {
        if (*plVar2 == plVar2[2]) goto code_r0x00018068a9c0;
        lVar7 = *(longlong *)(*plVar2 + 0x10);
        free(*plVar2);
        *plVar2 = lVar7;
      } while (lVar7 != 0);
    }
    __3_YAXPEAX_Z(plVar2[4]);
    __3_YAXPEAX_Z(plVar2);
  }
  free(uStack_68);
  __3_YAXPEAX_Z(uStack_70);
  FUN_180745b60(uStack_38 ^ (ulonglong)auStack_158);
  return;
}

