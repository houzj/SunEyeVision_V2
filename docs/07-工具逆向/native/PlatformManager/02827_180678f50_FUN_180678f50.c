
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180678f50(undefined8 param_1,undefined8 param_2)

{
  longlong lVar1;
  char cVar2;
  longlong *plVar3;
  int *piVar4;
  ulonglong *puVar5;
  undefined8 uVar6;
  ulonglong uVar7;
  char *pcVar8;
  ulonglong uVar9;
  longlong *plVar10;
  undefined1 auStack_158 [32];
  undefined4 uStack_138;
  undefined8 uStack_130;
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
  plVar3 = (longlong *)__2_YAPEAX_K_Z(0x28);
  plStack_88 = plVar10;
  if (plVar3 != (longlong *)0x0) {
    *plVar3 = 0;
    plVar3[1] = 0x10000;
    plVar3[2] = 0;
    plVar3[3] = 0;
    plVar3[4] = 0;
    plStack_88 = plVar3;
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
  uStack_120 = param_1;
  uStack_118 = param_1;
  plStack_80 = plStack_88;
  piVar4 = (int *)FUN_180600f10(&uStack_108,auStack_b0,&uStack_120,&uStack_98);
  iStack_48 = *piVar4;
  iStack_44 = piVar4[1];
  uStack_40 = *(undefined8 *)(piVar4 + 2);
  puVar5 = puStack_60;
  if ((iStack_48 == 0) && (puVar5 = puStack_60 + -2, &uStack_98 != puVar5)) {
    uStack_98 = *puVar5;
    uStack_90 = puStack_60[-1];
    *(undefined2 *)((longlong)puStack_60 + -2) = 0;
  }
  puStack_60 = puVar5;
  FUN_1805fbf70(&uStack_98);
  free(uStack_f8);
  __3_YAXPEAX_Z(uStack_100);
  if (iStack_48 == 0) {
    uVar9 = uStack_98 & 0xffffffff;
    uVar7 = uStack_90 & 0xffffffffffff;
    plVar3 = (longlong *)FUN_1805fb710(&uStack_98,&puStack_128);
    if (*plVar3 == uVar9 * 0x20 + uVar7) {
      cVar2 = FUN_18057a5b0(4);
      if (cVar2 != '\0') {
        uVar6 = FUN_18057a310();
        uStack_138 = 0x6f8;
        FUN_18057a4b0(uVar6,4,&UNK_1807e7550,&UNK_1807e8200);
      }
    }
    else {
      uVar6 = FUN_1805fb9b0(&uStack_98,&UNK_1807dd648);
      uVar7 = FUN_1805fb9b0(uVar6,&UNK_1807e8228);
      if ((*(ushort *)(uVar7 + 0xe) & 0x1000) == 0) {
        uVar7 = *(ulonglong *)(uVar7 + 8) & 0xffffffffffff;
      }
      if (uVar7 == 0) {
        cVar2 = FUN_18057a5b0(4);
        if (cVar2 != '\0') {
          uVar6 = FUN_18057a310();
          uStack_138 = 0x6ff;
          uStack_130 = param_1;
          FUN_18057a4b0(uVar6,4,&UNK_1807e8230,&UNK_1807e8200);
        }
      }
      else {
        pcVar8 = (char *)FUN_1805fb9b0(uVar6,&UNK_1807e8228);
        if ((*(ushort *)(pcVar8 + 0xe) & 0x1000) == 0) {
          pcVar8 = (char *)(*(ulonglong *)(pcVar8 + 8) & 0xffffffffffff);
        }
        if (*pcVar8 != '\0') {
          plVar10 = (longlong *)0xffffffffffffffff;
          do {
            plVar10 = (longlong *)((longlong)plVar10 + 1);
          } while (pcVar8[(longlong)plVar10] != '\0');
        }
        FUN_180577de0(param_2,pcVar8,plVar10);
      }
    }
  }
  else {
    cVar2 = FUN_18057a5b0(4);
    if (cVar2 != '\0') {
      uVar6 = FUN_18057a310();
      uStack_138 = 0x6f2;
      FUN_18057a4b0(uVar6,4,&UNK_1807e7538,&UNK_1807e8200);
    }
  }
  plVar3 = plStack_80;
  if (plStack_80 != (longlong *)0x0) {
    if (*plStack_80 == 0) {
code_r0x000180679250:
      lVar1 = *plVar3;
      if ((lVar1 != 0) && (lVar1 == plVar3[2])) {
        *(undefined8 *)(lVar1 + 8) = 0;
      }
    }
    else {
      do {
        if (*plVar3 == plVar3[2]) goto code_r0x000180679250;
        lVar1 = *(longlong *)(*plVar3 + 0x10);
        free(*plVar3);
        *plVar3 = lVar1;
      } while (lVar1 != 0);
    }
    __3_YAXPEAX_Z(plVar3[4]);
    __3_YAXPEAX_Z(plVar3);
  }
  free(uStack_68);
  __3_YAXPEAX_Z(uStack_70);
  FUN_180745b60(uStack_38 ^ (ulonglong)auStack_158);
  return;
}

