
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180693600(undefined8 param_1,undefined *param_2,int *param_3,longlong param_4)

{
  ulonglong uVar1;
  char cVar2;
  undefined8 uVar3;
  int *piVar4;
  longlong *plVar5;
  longlong lVar6;
  uint *puVar7;
  undefined8 uVar8;
  uint uVar9;
  ulonglong uVar10;
  undefined1 auStack_178 [32];
  undefined4 uStack_158;
  undefined *puStack_150;
  undefined8 uStack_148;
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
  undefined1 auStack_c8 [16];
  undefined8 uStack_b8;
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
  ulonglong uVar11;
  
  uStack_b8 = 0xfffffffffffffffe;
  uStack_48 = _DAT_1808559e0 ^ (ulonglong)auStack_178;
  if (param_2 == (undefined *)0x0) {
    cVar2 = FUN_18057a5b0(4);
    if (cVar2 != '\0') {
      uVar3 = FUN_18057a310();
      puStack_150 = &UNK_1807e8008;
      uStack_158 = 0xf47;
      FUN_18057a4b0(uVar3,4,&UNK_1807cc748,&UNK_1807e95a0);
    }
  }
  else {
    FUN_180596ba0(param_4);
    FUN_1805fb460(&uStack_a8);
    uStack_118 = uStack_88;
    uVar11 = 0;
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
    piVar4 = (int *)FUN_180600f10(&uStack_118,auStack_c8,&puStack_130,&uStack_a8);
    iStack_58 = *piVar4;
    iStack_54 = piVar4[1];
    iStack_50 = piVar4[2];
    iStack_4c = piVar4[3];
    puVar7 = puStack_70;
    if ((iStack_58 == 0) && (puVar7 = puStack_70 + -4, &uStack_a8 != puVar7)) {
      uStack_a8 = *puVar7;
      uStack_a4 = puStack_70[-3];
      uStack_a0 = puStack_70[-2];
      uStack_9c = puStack_70[-1];
      *(undefined2 *)((longlong)puStack_70 + -2) = 0;
    }
    puStack_70 = puVar7;
    FUN_1805fbf70(&uStack_a8);
    free(uStack_108);
    __3_YAXPEAX_Z(uStack_110);
    if (iStack_58 == 0) {
      uVar10 = (ulonglong)uStack_a8;
      uVar1 = CONCAT44(uStack_9c,uStack_a0);
      plVar5 = (longlong *)FUN_1805fb710(&uStack_a8,&puStack_138,&UNK_1807dd648);
      if (*plVar5 == uVar10 * 0x20 + (uVar1 & 0xffffffffffff)) {
        cVar2 = FUN_18057a5b0(4);
        if (cVar2 != '\0') {
          uVar3 = FUN_18057a310();
          uStack_158 = 0xf52;
          FUN_18057a4b0(uVar3,4,&UNK_1807e7550,&UNK_1807e95a0);
        }
      }
      else {
        uVar3 = FUN_1805fb9b0(&uStack_a8,&UNK_1807dd648);
        lVar6 = FUN_1805fb9b0(uVar3,&UNK_1807e94e0);
        if ((*(byte *)(lVar6 + 0xe) >> 5 & 1) == 0) {
          cVar2 = FUN_18057a5b0(4);
          if (cVar2 != '\0') {
            uVar3 = FUN_18057a310();
            uStack_158 = 0xf59;
            puStack_150 = param_2;
            FUN_18057a4b0(uVar3,4,&UNK_1807e94f0,&UNK_1807e95a0);
          }
        }
        else {
          piVar4 = (int *)FUN_1805fb9b0(uVar3,&UNK_1807e94e0);
          *param_3 = *piVar4;
          lVar6 = FUN_1805fb9b0(uVar3,&UNK_1807e9520);
          if ((*(short *)(lVar6 + 0xe) == 4) &&
             (puVar7 = (uint *)FUN_1805fb9b0(uVar3,&UNK_1807e9520), *puVar7 != 0)) {
            do {
              if ((*(byte *)((*(ulonglong *)(puVar7 + 2) & 0xffffffffffff) + 0xe + uVar11 * 0x10) >>
                   5 & 1) != 0) {
                puStack_138 = (uint *)CONCAT44(puStack_138._4_4_,
                                               *(undefined4 *)
                                                ((*(ulonglong *)(puVar7 + 2) & 0xffffffffffff) +
                                                uVar11 * 0x10));
                uStack_158 = CONCAT31(uStack_158._1_3_,uRam0000000180879350);
                FUN_1805b34b0(param_4,auStack_c8,0,&puStack_138);
              }
              uVar9 = (int)uVar11 + 1;
              uVar11 = (ulonglong)uVar9;
            } while (uVar9 < *puVar7);
          }
          if ((*param_3 != (int)*(undefined8 *)(param_4 + 8)) &&
             (cVar2 = FUN_18057a5b0(4), cVar2 != '\0')) {
            uVar3 = *(undefined8 *)(param_4 + 8);
            uVar8 = FUN_18057a310();
            puStack_150 = (undefined *)CONCAT44(puStack_150._4_4_,*param_3);
            uStack_158 = 0xf6d;
            uStack_148 = uVar3;
            FUN_18057a4b0(uVar8,4,&UNK_1807e9530,&UNK_1807e95a0);
          }
        }
      }
    }
    else {
      cVar2 = FUN_18057a5b0(4);
      if (cVar2 != '\0') {
        uVar3 = FUN_18057a310();
        uStack_158 = 0xf4c;
        FUN_18057a4b0(uVar3,4,&UNK_1807e7538,&UNK_1807e95a0);
      }
    }
    if (plStack_90 != (longlong *)0x0) {
      if (*plStack_90 == 0) {
code_r0x000180693980:
        lVar6 = *plStack_90;
        if ((lVar6 != 0) && (lVar6 == plStack_90[2])) {
          *(undefined8 *)(lVar6 + 8) = 0;
        }
      }
      else {
        do {
          if (*plStack_90 == plStack_90[2]) goto code_r0x000180693980;
          lVar6 = *(longlong *)(*plStack_90 + 0x10);
          free(*plStack_90);
          *plStack_90 = lVar6;
        } while (lVar6 != 0);
      }
      __3_YAXPEAX_Z(plStack_90[4]);
      __3_YAXPEAX_Z(plStack_90);
    }
    free(uStack_78);
    __3_YAXPEAX_Z(uStack_80);
  }
  FUN_180745b60(uStack_48 ^ (ulonglong)auStack_178);
  return;
}

