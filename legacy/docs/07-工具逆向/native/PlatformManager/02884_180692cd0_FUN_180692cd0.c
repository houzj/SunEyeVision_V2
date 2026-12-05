
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180692cd0(undefined8 param_1,undefined *param_2,undefined8 param_3,undefined8 param_4)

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
      uStack_148 = 0xf1d;
      FUN_18057a4b0(uVar3,4,&UNK_1807cc748,&UNK_1807e9438);
    }
  }
  else {
    FUN_1805fb460(&uStack_a8);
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
      uVar9 = (ulonglong)uStack_a8;
      uVar1 = CONCAT44(uStack_9c,uStack_a0);
      plVar6 = (longlong *)FUN_1805fb710(&uStack_a8,&puStack_138,&UNK_1807dd648);
      if (*plVar6 == uVar9 * 0x20 + (uVar1 & 0xffffffffffff)) {
        cVar2 = FUN_18057a5b0(4);
        if (cVar2 != '\0') {
          uVar3 = FUN_18057a310();
          uStack_148 = 0xf27;
          FUN_18057a4b0(uVar3,4,&UNK_1807e7550,&UNK_1807e9438);
        }
      }
      else {
        uVar3 = FUN_1805fb9b0(&uStack_a8,&UNK_1807dd648);
        lVar7 = FUN_1805fb9b0(uVar3,&UNK_1807e9460);
        if (((*(ushort *)(lVar7 + 0xe) >> 10 & 1) == 0) ||
           (lVar7 = FUN_1805fb9b0(uVar3,&UNK_1807e9558), (*(ushort *)(lVar7 + 0xe) >> 10 & 1) == 0))
        {
          cVar2 = FUN_18057a5b0(4);
          if (cVar2 != '\0') {
            uVar3 = FUN_18057a310();
            uStack_148 = 0xf2f;
            puStack_140 = param_2;
            FUN_18057a4b0(uVar3,4,&UNK_1807e7138,&UNK_1807e9438);
          }
        }
        else {
          pcVar8 = (char *)FUN_1805fb9b0(uVar3,&UNK_1807e9460);
          if ((*(ushort *)(pcVar8 + 0xe) & 0x1000) == 0) {
            pcVar8 = (char *)(*(ulonglong *)(pcVar8 + 8) & 0xffffffffffff);
          }
          lVar7 = -1;
          lVar10 = 0;
          if (*pcVar8 != '\0') {
            lVar10 = -1;
            do {
              lVar10 = lVar10 + 1;
            } while (pcVar8[lVar10] != '\0');
          }
          FUN_180577de0(param_3,pcVar8,lVar10);
          pcVar8 = (char *)FUN_1805fb9b0(uVar3,&UNK_1807e9558);
          if ((*(ushort *)(pcVar8 + 0xe) & 0x1000) == 0) {
            pcVar8 = (char *)(*(ulonglong *)(pcVar8 + 8) & 0xffffffffffff);
          }
          cVar2 = *pcVar8;
          lVar10 = 0;
          while (cVar2 != '\0') {
            lVar7 = lVar7 + 1;
            lVar10 = lVar7;
            cVar2 = pcVar8[lVar7];
          }
          FUN_180577de0(param_4,pcVar8,lVar10);
        }
      }
    }
    else {
      cVar2 = FUN_18057a5b0(4);
      if (cVar2 != '\0') {
        uVar3 = FUN_18057a310();
        uStack_148 = 0xf21;
        FUN_18057a4b0(uVar3,4,&UNK_1807e7538,&UNK_1807e9438);
      }
    }
    if (plStack_90 != (longlong *)0x0) {
      if (*plStack_90 == 0) {
code_r0x000180693020:
        lVar7 = *plStack_90;
        if ((lVar7 != 0) && (lVar7 == plStack_90[2])) {
          *(undefined8 *)(lVar7 + 8) = 0;
        }
      }
      else {
        do {
          if (*plStack_90 == plStack_90[2]) goto code_r0x000180693020;
          lVar7 = *(longlong *)(*plStack_90 + 0x10);
          free(*plStack_90);
          *plStack_90 = lVar7;
        } while (lVar7 != 0);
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

