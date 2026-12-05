
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180694d90(undefined8 param_1,undefined *param_2,undefined8 param_3)

{
  ulonglong uVar1;
  char cVar2;
  undefined8 uVar3;
  int *piVar4;
  uint *puVar5;
  longlong *plVar6;
  longlong lVar7;
  char *pcVar8;
  ulonglong uVar9;
  longlong lVar10;
  undefined1 auStack_158 [32];
  undefined4 uStack_138;
  undefined *puStack_130;
  uint *puStack_128;
  undefined *puStack_120;
  undefined *puStack_118;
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
  uint uStack_98;
  uint uStack_94;
  uint uStack_90;
  uint uStack_8c;
  longlong *plStack_80;
  undefined8 uStack_78;
  undefined8 uStack_70;
  undefined8 uStack_68;
  uint *puStack_60;
  int iStack_48;
  int iStack_44;
  int iStack_40;
  int iStack_3c;
  ulonglong uStack_38;
  
  uStack_b8 = 0xfffffffffffffffe;
  uStack_38 = _DAT_1808559e0 ^ (ulonglong)auStack_158;
  if (param_2 == (undefined *)0x0) {
    cVar2 = FUN_18057a5b0(4);
    if (cVar2 != '\0') {
      uVar3 = FUN_18057a310();
      puStack_130 = &UNK_1807e8008;
      uStack_138 = 0xfa7;
      FUN_18057a4b0(uVar3,4,&UNK_1807cc748,&UNK_1807e9600);
    }
  }
  else {
    FUN_1805fb460(&uStack_98);
    uStack_108 = uStack_78;
    lVar10 = 0;
    uStack_100 = 0;
    uStack_f8 = 0;
    uStack_f0 = 0;
    uStack_e8 = 0;
    uStack_e0 = 0x100;
    uStack_d8 = 0;
    uStack_d0 = 0;
    uStack_c8 = 2;
    puStack_128 = &uStack_98;
    puStack_120 = param_2;
    puStack_118 = param_2;
    piVar4 = (int *)FUN_180600f10(&uStack_108,auStack_b0,&puStack_120,&uStack_98);
    iStack_48 = *piVar4;
    iStack_44 = piVar4[1];
    iStack_40 = piVar4[2];
    iStack_3c = piVar4[3];
    puVar5 = puStack_60;
    if ((iStack_48 == 0) && (puVar5 = puStack_60 + -4, &uStack_98 != puVar5)) {
      uStack_98 = *puVar5;
      uStack_94 = puStack_60[-3];
      uStack_90 = puStack_60[-2];
      uStack_8c = puStack_60[-1];
      *(undefined2 *)((longlong)puStack_60 + -2) = 0;
    }
    puStack_60 = puVar5;
    FUN_1805fbf70(&uStack_98);
    free(uStack_f8);
    __3_YAXPEAX_Z(uStack_100);
    if (iStack_48 == 0) {
      uVar9 = (ulonglong)uStack_98;
      uVar1 = CONCAT44(uStack_8c,uStack_90);
      plVar6 = (longlong *)FUN_1805fb710(&uStack_98,&puStack_128);
      if (*plVar6 == uVar9 * 0x20 + (uVar1 & 0xffffffffffff)) {
        cVar2 = FUN_18057a5b0(4);
        if (cVar2 != '\0') {
          uVar3 = FUN_18057a310();
          uStack_138 = 0xfb1;
          FUN_18057a4b0(uVar3,4,&UNK_1807e7550,&UNK_1807e9600);
        }
      }
      else {
        uVar3 = FUN_1805fb9b0(&uStack_98,&UNK_1807dd648);
        lVar7 = FUN_1805fb9b0(uVar3,&UNK_1807e9620);
        if ((*(ushort *)(lVar7 + 0xe) >> 10 & 1) == 0) {
          cVar2 = FUN_18057a5b0(4);
          if (cVar2 != '\0') {
            uVar3 = FUN_18057a310();
            uStack_138 = 0xfb8;
            puStack_130 = param_2;
            FUN_18057a4b0(uVar3,4,&UNK_1807e94f0,&UNK_1807e9600);
          }
        }
        else {
          pcVar8 = (char *)FUN_1805fb9b0(uVar3,&UNK_1807e9620);
          if ((*(ushort *)(pcVar8 + 0xe) & 0x1000) == 0) {
            pcVar8 = (char *)(*(ulonglong *)(pcVar8 + 8) & 0xffffffffffff);
          }
          if (*pcVar8 != '\0') {
            lVar10 = -1;
            do {
              lVar10 = lVar10 + 1;
            } while (pcVar8[lVar10] != '\0');
          }
          FUN_180577de0(param_3,pcVar8,lVar10);
        }
      }
    }
    else {
      cVar2 = FUN_18057a5b0(4);
      if (cVar2 != '\0') {
        uVar3 = FUN_18057a310();
        uStack_138 = 0xfab;
        FUN_18057a4b0(uVar3,4,&UNK_1807e7538,&UNK_1807e9600);
      }
    }
    if (plStack_80 != (longlong *)0x0) {
      if (*plStack_80 == 0) {
code_r0x000180695070:
        lVar10 = *plStack_80;
        if ((lVar10 != 0) && (lVar10 == plStack_80[2])) {
          *(undefined8 *)(lVar10 + 8) = 0;
        }
      }
      else {
        do {
          if (*plStack_80 == plStack_80[2]) goto code_r0x000180695070;
          lVar10 = *(longlong *)(*plStack_80 + 0x10);
          free(*plStack_80);
          *plStack_80 = lVar10;
        } while (lVar10 != 0);
      }
      __3_YAXPEAX_Z(plStack_80[4]);
      __3_YAXPEAX_Z(plStack_80);
    }
    free(uStack_68);
    __3_YAXPEAX_Z(uStack_70);
  }
  FUN_180745b60(uStack_38 ^ (ulonglong)auStack_158);
  return;
}

