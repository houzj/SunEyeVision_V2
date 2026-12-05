
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1805fa2c0(undefined8 param_1,int param_2,longlong *param_3,undefined8 *param_4,
                  longlong *param_5)

{
  undefined8 *puVar1;
  undefined8 *puVar2;
  undefined8 *puVar3;
  char cVar4;
  int iVar5;
  undefined8 *puVar6;
  undefined8 *puVar7;
  undefined8 **ppuVar8;
  int *piVar9;
  longlong lVar10;
  undefined8 uVar11;
  undefined8 *puVar12;
  int *piVar13;
  undefined1 auStack_188 [32];
  undefined4 uStack_168;
  int iStack_160;
  int iStack_158;
  undefined4 uStack_148;
  int iStack_144;
  longlong *plStack_140;
  undefined8 *puStack_138;
  undefined8 uStack_130;
  undefined8 *puStack_128;
  undefined8 *puStack_120;
  undefined8 uStack_118;
  int aiStack_108 [2];
  undefined8 auStack_100 [2];
  undefined8 uStack_f0;
  ulonglong uStack_e8;
  undefined8 auStack_e0 [2];
  undefined8 uStack_d0;
  ulonglong uStack_c8;
  int iStack_b8;
  undefined4 uStack_b4;
  undefined4 uStack_b0;
  undefined4 uStack_ac;
  undefined1 uStack_a8;
  undefined7 uStack_a7;
  undefined8 uStack_98;
  ulonglong uStack_90;
  undefined1 uStack_88;
  undefined7 uStack_87;
  undefined8 uStack_78;
  ulonglong uStack_70;
  undefined1 uStack_68;
  undefined7 uStack_67;
  undefined8 uStack_58;
  ulonglong uStack_50;
  ulonglong uStack_48;
  
  uStack_118 = 0xfffffffffffffffe;
  uStack_48 = _DAT_1808559e0 ^ (ulonglong)auStack_188;
  plStack_140 = param_5;
  iStack_144 = param_2;
  uStack_130 = param_1;
  puStack_128 = param_4;
  if (param_3[1] != 0) {
    uStack_e8 = 0xf;
    uStack_f0 = 0;
    auStack_100[0]._0_1_ = 0;
    uStack_c8 = 0xf;
    uStack_d0 = 0;
    auStack_e0[0]._0_1_ = 0;
    aiStack_108[0] = -1;
    FUN_180577de0(auStack_100,&UNK_1807c90ad,0);
    FUN_180577de0(auStack_e0,&UNK_1807c90ad,0);
    puVar1 = (undefined8 *)*param_3;
    for (puVar2 = (undefined8 *)*puVar1; puVar2 != puVar1; puVar2 = (undefined8 *)*puVar2) {
      piVar13 = (int *)(puVar2 + 2);
      if (param_2 != 1) {
        puVar3 = (undefined8 *)*param_5;
        puVar12 = puVar3;
        if (*(char *)((longlong)puVar3[1] + 0x19) == '\0') {
          puVar6 = (undefined8 *)puVar3[1];
          do {
            if (*(int *)(puVar6 + 4) < *(int *)(puVar2 + 3)) {
              puVar7 = (undefined8 *)puVar6[2];
            }
            else {
              puVar7 = (undefined8 *)*puVar6;
              puVar12 = puVar6;
            }
            puVar6 = puVar7;
          } while (*(char *)((longlong)puVar7 + 0x19) == '\0');
        }
        if ((puVar12 == puVar3) || (*(int *)(puVar2 + 3) < *(int *)(puVar12 + 4))) {
          puStack_138 = puVar3;
          ppuVar8 = &puStack_138;
        }
        else {
          puStack_120 = puVar12;
          ppuVar8 = &puStack_120;
        }
        if (*ppuVar8 == puVar3) {
          cVar4 = FUN_18057a5b0(4);
          if (cVar4 != '\0') {
            uVar11 = FUN_18057a310();
            iStack_160 = *(int *)(puVar2 + 3);
            uStack_168 = 0x27fd;
            FUN_18057a4b0(uVar11,4,&UNK_1807dc780,&UNK_1807dc5e0);
          }
        }
        else {
          uStack_148 = *(undefined4 *)(*ppuVar8 + 5);
          iVar5 = FUN_18058fb60(*(undefined4 *)((longlong)puVar2 + 0x14),
                                *(undefined4 *)((longlong)puVar2 + 0x1c),uStack_148);
          if (-1 < iVar5) goto code_r0x0001805fa42a;
code_r0x0001805fa63c:
          cVar4 = FUN_18057a5b0(4);
          if (cVar4 != '\0') {
            uVar11 = FUN_18057a310();
            iStack_158 = *piVar13;
            iStack_160 = piVar13[1];
            uStack_168 = 0x2804;
            FUN_18057a4b0(uVar11,4,&UNK_1807dc730,&UNK_1807dc5e0);
          }
        }
        goto code_r0x0001805fa71a;
      }
      iVar5 = *piVar13;
      uStack_148 = *(undefined4 *)(puVar2 + 3);
code_r0x0001805fa42a:
      puVar3 = puVar2 + 0xc;
      aiStack_108[0] = iVar5;
      if (auStack_100 != puVar3) {
        FUN_180577f30(auStack_100,puVar3,0,0xffffffffffffffff);
      }
      puVar12 = puVar2 + 8;
      if (auStack_e0 != puVar12) {
        FUN_180577f30(auStack_e0,puVar12,0,0xffffffffffffffff);
      }
      piVar9 = (int *)FUN_1805a65c0(plStack_140,piVar13);
      if (aiStack_108 != piVar9) {
        *piVar9 = aiStack_108[0];
        if (piVar9 + 2 != (int *)auStack_100) {
          FUN_180577f30(piVar9 + 2,auStack_100,0,0xffffffffffffffff);
        }
        if (piVar9 + 10 != (int *)auStack_e0) {
          FUN_180577f30(piVar9 + 10,auStack_e0,0,0xffffffffffffffff);
        }
      }
      uStack_90 = 0xf;
      uStack_98 = 0;
      uStack_a8 = 0;
      uStack_70 = 0xf;
      uStack_78 = 0;
      uStack_88 = 0;
      uStack_50 = 0xf;
      uStack_58 = 0;
      uStack_68 = 0;
      if (piVar13 != &iStack_b8) {
        iStack_b8 = *piVar13;
        uStack_b4 = *(undefined4 *)((longlong)puVar2 + 0x14);
        uStack_b0 = *(undefined4 *)(puVar2 + 3);
        uStack_ac = *(undefined4 *)((longlong)puVar2 + 0x1c);
        if ((undefined8 *)&uStack_a8 != puVar2 + 4) {
          FUN_180577f30(&uStack_a8,puVar2 + 4,0,0xffffffffffffffff);
        }
        if ((undefined8 *)&uStack_88 != puVar12) {
          FUN_180577f30(&uStack_88,puVar12,0,0xffffffffffffffff);
        }
        if ((undefined8 *)&uStack_68 != puVar3) {
          FUN_180577f30(&uStack_68,puVar3,0,0xffffffffffffffff);
        }
      }
      param_4 = puStack_128;
      uStack_b0 = uStack_148;
      piVar13 = (int *)*puStack_128;
      iStack_b8 = iVar5;
      lVar10 = FUN_1805a3940();
      if (param_4[1] == 0x1fffffffffffffe) {
        __Xlength_error_std__YAXPEBD_Z(&UNK_1807cd518);
        goto code_r0x0001805fa63c;
      }
      param_4[1] = param_4[1] + 1;
      *(longlong *)(piVar13 + 2) = lVar10;
      **(longlong **)(lVar10 + 8) = lVar10;
      if (0xf < uStack_50) {
        __3_YAXPEAX_Z(CONCAT71(uStack_67,uStack_68));
      }
      uStack_50 = 0xf;
      uStack_58 = 0;
      uStack_68 = 0;
      if (0xf < uStack_70) {
        __3_YAXPEAX_Z(CONCAT71(uStack_87,uStack_88));
      }
      uStack_70 = 0xf;
      uStack_78 = 0;
      uStack_88 = 0;
      if (0xf < uStack_90) {
        __3_YAXPEAX_Z(CONCAT71(uStack_a7,uStack_a8));
      }
      param_2 = iStack_144;
      param_5 = plStack_140;
    }
    iVar5 = FUN_1805f9d60(uStack_130,param_4);
    if ((iVar5 != 0) && (cVar4 = FUN_18057a5b0(4), cVar4 != '\0')) {
      uVar11 = FUN_18057a310();
      uStack_168 = 0x2819;
      FUN_18057a4b0(uVar11,4,&UNK_1807dc6f8,&UNK_1807dc5e0);
    }
code_r0x0001805fa71a:
    if (0xf < uStack_c8) {
      __3_YAXPEAX_Z(CONCAT71(auStack_e0[0]._1_7_,(undefined1)auStack_e0[0]));
    }
    uStack_c8 = 0xf;
    uStack_d0 = 0;
    auStack_e0[0]._0_1_ = 0;
    if (0xf < uStack_e8) {
      __3_YAXPEAX_Z(CONCAT71(auStack_100[0]._1_7_,(undefined1)auStack_100[0]));
    }
  }
  FUN_180745b60(uStack_48 ^ (ulonglong)auStack_188);
  return;
}

