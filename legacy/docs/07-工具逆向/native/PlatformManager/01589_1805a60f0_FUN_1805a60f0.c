
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1805a60f0(longlong param_1,longlong *param_2,longlong *param_3,undefined8 param_4)

{
  longlong lVar1;
  undefined4 uVar2;
  char cVar3;
  int iVar4;
  undefined8 uVar5;
  undefined4 *puVar6;
  longlong lVar7;
  longlong *plVar8;
  longlong *plVar9;
  undefined1 auStack_1a8 [32];
  undefined4 uStack_188;
  longlong *plStack_180;
  undefined4 auStack_178 [2];
  undefined8 uStack_170;
  undefined8 uStack_168;
  undefined4 auStack_158 [2];
  undefined1 uStack_150;
  undefined7 uStack_14f;
  undefined8 uStack_140;
  ulonglong uStack_138;
  undefined1 uStack_130;
  undefined7 uStack_12f;
  undefined8 uStack_120;
  ulonglong uStack_118;
  undefined1 auStack_108 [20];
  undefined4 uStack_f4;
  undefined1 uStack_f0;
  undefined8 uStack_e0;
  undefined8 uStack_d8;
  undefined1 uStack_d0;
  undefined8 uStack_c0;
  undefined8 uStack_b8;
  undefined1 uStack_b0;
  undefined8 uStack_a0;
  undefined8 uStack_98;
  undefined1 uStack_90;
  undefined8 uStack_80;
  undefined8 uStack_78;
  undefined1 uStack_70;
  undefined8 uStack_60;
  undefined8 uStack_58;
  ulonglong uStack_48;
  
  uStack_168 = 0xfffffffffffffffe;
  uStack_48 = _DAT_1808559e0 ^ (ulonglong)auStack_1a8;
  uStack_170 = param_4;
  if (param_2[1] != 0) {
    if (*(int *)(param_1 + 0xe8) == 1) {
      cVar3 = FUN_18057a5b0(4);
      if (cVar3 != '\0') {
        uVar5 = FUN_18057a310();
        uStack_188 = 0x65;
        FUN_18057a4b0(uVar5,4,&UNK_1807cd9c8,&UNK_1807cda00);
      }
    }
    else {
      auStack_178[0] = 0xffffffff;
      uStack_138 = 0xf;
      uStack_140 = 0;
      uStack_150 = 0;
      uStack_118 = 0xf;
      uStack_120 = 0;
      uStack_130 = 0;
      auStack_158[0] = 0xffffffff;
      FUN_180577de0(&uStack_150,&UNK_1807c90ad,0);
      FUN_180577de0(&uStack_130,&UNK_1807c90ad,0);
      plVar8 = *(longlong **)*param_2;
      if (plVar8 != (longlong *)*param_2) {
        do {
          iVar4 = FUN_1806976e0(param_1 + 0x160,(int)plVar8[2],auStack_178);
          uVar2 = auStack_178[0];
          if (iVar4 != 0) {
code_r0x0001805a63f7:
            cVar3 = FUN_18057a5b0(4);
            if (cVar3 != '\0') {
              plVar9 = plVar8 + 5;
              if (0xf < (ulonglong)plVar8[8]) {
                plVar9 = (longlong *)*plVar9;
              }
              uVar5 = FUN_18057a310();
              uStack_188 = 0x72;
              plStack_180 = plVar9;
              FUN_18057a4b0(uVar5,4,&UNK_1807cd970,&UNK_1807cda00);
            }
            break;
          }
          auStack_158[0] = auStack_178[0];
          if ((longlong *)&uStack_150 != plVar8 + 0x15) {
            FUN_180577f30(&uStack_150,plVar8 + 0x15,0,0xffffffffffffffff);
          }
          if ((longlong *)&uStack_130 != plVar8 + 9) {
            FUN_180577f30(&uStack_130,plVar8 + 9,0,0xffffffffffffffff);
          }
          puVar6 = (undefined4 *)FUN_1805a65c0(uStack_170,(longlong)plVar8 + 0x24);
          if (auStack_158 != puVar6) {
            *puVar6 = auStack_158[0];
            if (puVar6 + 2 != (undefined4 *)&uStack_150) {
              FUN_180577f30(puVar6 + 2,&uStack_150,0,0xffffffffffffffff);
            }
            if (puVar6 + 10 != (undefined4 *)&uStack_130) {
              FUN_180577f30(puVar6 + 10,&uStack_130,0,0xffffffffffffffff);
            }
          }
          uStack_d8 = 0xf;
          uStack_e0 = 0;
          uStack_f0 = 0;
          uStack_b8 = 0xf;
          uStack_c0 = 0;
          uStack_d0 = 0;
          uStack_98 = 0xf;
          uStack_a0 = 0;
          uStack_b0 = 0;
          uStack_78 = 0xf;
          uStack_80 = 0;
          uStack_90 = 0;
          uStack_58 = 0xf;
          uStack_60 = 0;
          uStack_70 = 0;
          FUN_180597260(auStack_108,plVar8 + 2);
          uStack_f4 = uVar2;
          lVar1 = *param_3;
          lVar7 = FUN_1805a3050();
          if (param_3[1] == 0x147ae147ae147ad) {
            __Xlength_error_std__YAXPEBD_Z(&UNK_1807cd518);
            goto code_r0x0001805a63f7;
          }
          param_3[1] = param_3[1] + 1;
          *(longlong *)(lVar1 + 8) = lVar7;
          **(longlong **)(lVar7 + 8) = lVar7;
          iVar4 = FUN_180697dc0(param_1 + 0x160,auStack_108);
          if (iVar4 != 0) {
            cVar3 = FUN_18057a5b0(4);
            if (cVar3 != '\0') {
              uVar5 = FUN_18057a310();
              plStack_180 = (longlong *)CONCAT44(plStack_180._4_4_,uVar2);
              uStack_188 = 0x83;
              FUN_18057a4b0(uVar5,4,&UNK_1807cd9a0,&UNK_1807cda00);
            }
            FUN_18059dba0(auStack_108);
            break;
          }
          FUN_18059dba0(auStack_108);
          plVar8 = (longlong *)*plVar8;
        } while (plVar8 != (longlong *)*param_2);
      }
      if (0xf < uStack_118) {
        __3_YAXPEAX_Z(CONCAT71(uStack_12f,uStack_130));
      }
      uStack_118 = 0xf;
      uStack_120 = 0;
      uStack_130 = 0;
      if (0xf < uStack_138) {
        __3_YAXPEAX_Z(CONCAT71(uStack_14f,uStack_150));
      }
    }
  }
  FUN_180745b60(uStack_48 ^ (ulonglong)auStack_1a8);
  return;
}

