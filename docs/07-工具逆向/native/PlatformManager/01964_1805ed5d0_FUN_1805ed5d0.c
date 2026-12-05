
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1805ed5d0(longlong param_1,int param_2,int param_3,longlong *param_4,longlong *param_5,
                  undefined8 param_6)

{
  int *piVar1;
  longlong lVar2;
  undefined4 uVar3;
  char cVar4;
  int iVar5;
  undefined4 *puVar6;
  longlong lVar7;
  undefined8 uVar8;
  longlong *plVar9;
  longlong *plVar10;
  undefined1 auStack_1b8 [32];
  undefined4 uStack_198;
  longlong *plStack_190;
  undefined4 uStack_188;
  int iStack_184;
  int iStack_180;
  longlong *plStack_178;
  longlong *plStack_170;
  undefined8 uStack_168;
  undefined8 uStack_160;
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
  
  uStack_160 = 0xfffffffffffffffe;
  uStack_48 = _DAT_1808559e0 ^ (ulonglong)auStack_1b8;
  uStack_168 = param_6;
  iStack_184 = param_3;
  iStack_180 = param_2;
  plStack_178 = param_4;
  if (param_4[1] != 0) {
    uStack_188 = 0xffffffff;
    uStack_138 = 0xf;
    uStack_140 = 0;
    uStack_150 = 0;
    uStack_118 = 0xf;
    uStack_120 = 0;
    uStack_130 = 0;
    auStack_158[0] = 0xffffffff;
    FUN_180577de0(&uStack_150,&UNK_1807c90ad,0);
    FUN_180577de0(&uStack_130,&UNK_1807c90ad,0);
    plVar9 = *(longlong **)*param_4;
    if (plVar9 != (longlong *)*param_4) {
      do {
        if (param_3 != 1) {
          iVar5 = FUN_1806976e0(param_1 + 0x7d490,(int)plVar9[2],&uStack_188);
          if (iVar5 == 0) goto code_r0x0001805ed6e2;
code_r0x0001805ed8b3:
          cVar4 = FUN_18057a5b0(4);
          if (cVar4 != '\0') {
            plVar10 = plVar9 + 5;
            if (0xf < (ulonglong)plVar9[8]) {
              plVar10 = (longlong *)*plVar10;
            }
            uVar8 = FUN_18057a310();
            uStack_198 = 0x1d48;
            plStack_190 = plVar10;
            FUN_18057a4b0(uVar8,4,&UNK_1807cd970,&UNK_1807da888);
          }
          goto code_r0x0001805eda04;
        }
        uStack_188 = *(undefined4 *)((longlong)plVar9 + 0x24);
code_r0x0001805ed6e2:
        uVar3 = uStack_188;
        auStack_158[0] = uStack_188;
        if ((longlong *)&uStack_150 != plVar9 + 0x15) {
          FUN_180577f30(&uStack_150,plVar9 + 0x15,0,0xffffffffffffffff);
        }
        if ((longlong *)&uStack_130 != plVar9 + 9) {
          FUN_180577f30(&uStack_130,plVar9 + 9,0,0xffffffffffffffff);
        }
        puVar6 = (undefined4 *)FUN_1805a65c0(uStack_168,(longlong)plVar9 + 0x24);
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
        FUN_180597260(auStack_108,plVar9 + 2);
        lVar2 = *param_5;
        uStack_f4 = uVar3;
        lVar7 = FUN_1805a3050();
        if (param_5[1] == 0x147ae147ae147ad) {
          __Xlength_error_std__YAXPEBD_Z(&UNK_1807cd518);
          goto code_r0x0001805ed8b3;
        }
        param_5[1] = param_5[1] + 1;
        *(longlong *)(lVar2 + 8) = lVar7;
        **(longlong **)(lVar7 + 8) = lVar7;
        iVar5 = FUN_180697dc0(param_1 + 0x7d490,auStack_108);
        if (iVar5 != 0) {
          cVar4 = FUN_18057a5b0(4);
          if (cVar4 != '\0') {
            uVar8 = FUN_18057a310();
            plStack_190 = (longlong *)CONCAT44(plStack_190._4_4_,uVar3);
            uStack_198 = 0x1d5b;
            FUN_18057a4b0(uVar8,4,&UNK_1807cd9a0,&UNK_1807da888);
          }
          FUN_18059dba0(auStack_108);
          goto code_r0x0001805eda04;
        }
        FUN_18059dba0(auStack_108);
        plVar9 = (longlong *)*plVar9;
        param_3 = iStack_184;
        param_2 = iStack_180;
      } while (plVar9 != (longlong *)*plStack_178);
    }
    if (param_2 != 10999) {
      FUN_1805dd580(param_1,&plStack_178,param_2);
      plVar9 = plStack_178;
      if (plStack_178 == (longlong *)0x0) {
        cVar4 = FUN_18057a5b0(4);
        if (cVar4 != '\0') {
          uVar8 = FUN_18057a310();
          plStack_190 = (longlong *)CONCAT44(plStack_190._4_4_,param_2);
          uStack_198 = 0x1d69;
          FUN_18057a4b0(uVar8,4,&UNK_1807da860,&UNK_1807da888);
        }
      }
      else {
        plVar10 = *(longlong **)*param_5;
        if (plVar10 != (longlong *)*param_5) {
          do {
            iVar5 = FUN_1806a3820(plVar9,*(undefined4 *)((longlong)plVar10 + 0x24));
            if (iVar5 != 0) {
              cVar4 = FUN_18057a5b0(4);
              if (cVar4 != '\0') {
                uVar8 = FUN_18057a310();
                uStack_198 = 0x1d73;
                FUN_18057a4b0(uVar8,4,&UNK_1807d7290,&UNK_1807da888);
              }
              break;
            }
            plVar10 = (longlong *)*plVar10;
          } while (plVar10 != (longlong *)*param_5);
        }
      }
      plVar9 = plStack_170;
      if (plStack_170 != (longlong *)0x0) {
        LOCK();
        plVar10 = plStack_170 + 1;
        *(int *)plVar10 = (int)*plVar10 + -1;
        UNLOCK();
        if ((int)*plVar10 == 0) {
          (**(code **)*plStack_170)(plStack_170);
          LOCK();
          piVar1 = (int *)((longlong)plVar9 + 0xc);
          *piVar1 = *piVar1 + -1;
          UNLOCK();
          if (*piVar1 == 0) {
            (**(code **)(*plStack_170 + 8))();
          }
        }
      }
    }
code_r0x0001805eda04:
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
  FUN_180745b60(uStack_48 ^ (ulonglong)auStack_1b8);
  return;
}

