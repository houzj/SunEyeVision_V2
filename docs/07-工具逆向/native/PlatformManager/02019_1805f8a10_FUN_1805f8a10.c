
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1805f8a10(undefined8 param_1,undefined4 param_2,uint param_3,uint param_4,
                  undefined8 *param_5,uint *param_6,undefined8 *param_7)

{
  int *piVar1;
  char cVar2;
  undefined4 uVar3;
  uint uVar4;
  int iVar5;
  undefined8 uVar6;
  longlong *plVar7;
  undefined *puVar8;
  undefined1 *puVar9;
  undefined1 auStack_198 [32];
  undefined4 *puStack_178;
  undefined1 *puStack_170;
  uint uStack_168;
  uint uStack_160;
  undefined1 *puStack_158;
  undefined8 *puStack_150;
  undefined1 *puStack_148;
  undefined4 auStack_138 [2];
  undefined8 uStack_130;
  longlong *plStack_128;
  longlong *plStack_120;
  undefined8 uStack_118;
  undefined1 *puStack_110;
  undefined8 **ppuStack_108;
  undefined1 *puStack_100;
  longlong *plStack_f8;
  longlong *plStack_f0;
  longlong *plStack_e8;
  undefined8 uStack_e0;
  undefined1 uStack_d8;
  undefined7 uStack_d7;
  undefined8 uStack_c8;
  ulonglong uStack_c0;
  undefined1 uStack_b8;
  undefined7 uStack_b7;
  undefined8 uStack_a8;
  ulonglong uStack_a0;
  undefined1 uStack_98;
  undefined7 uStack_97;
  undefined8 uStack_88;
  ulonglong uStack_80;
  undefined8 auStack_78 [3];
  ulonglong uStack_60;
  undefined8 *puStack_58;
  ulonglong uStack_50;
  
  uStack_e0 = 0xfffffffffffffffe;
  uStack_50 = _DAT_1808559e0 ^ (ulonglong)auStack_198;
  puStack_58 = (undefined8 *)CONCAT44(puStack_58._4_4_,param_2);
  auStack_138[0] = 10999;
  puStack_178 = auStack_138;
  uStack_130 = param_1;
  FUN_1805f8300(param_1,&plStack_128,param_2,param_3);
  if (plStack_128 == (longlong *)0x0) {
    cVar2 = FUN_18057a5b0(4);
    if (cVar2 != '\0') {
      uVar6 = FUN_18057a310();
      puStack_170 = (undefined1 *)CONCAT44(puStack_170._4_4_,param_3);
      puStack_178 = (undefined4 *)CONCAT44(puStack_178._4_4_,0x26aa);
      FUN_18057a4b0(uVar6,4,&UNK_1807db7c0,&UNK_1807dc1f0);
    }
    goto code_r0x0001805f90b0;
  }
  (**(code **)(*plStack_128 + 0x148))(plStack_128,&plStack_f8,param_4);
  if (plStack_f8 == (longlong *)0x0) {
    uVar4 = FUN_18058fb60(param_4,param_2,param_3);
    *param_6 = uVar4;
    if (uVar4 < 0x80000000) {
      FUN_18058c670(&uStack_98);
      uStack_a0 = 0xf;
      uStack_a8 = 0;
      uStack_b8 = 0;
      FUN_180577de0(&uStack_b8,&UNK_1807c90ad,0);
      if (param_4 == 0x19) {
        uVar3 = 0x13;
        puVar8 = &UNK_1807dc318;
code_r0x0001805f8c54:
        FUN_180577de0(&uStack_b8,puVar8,uVar3);
      }
      else if (param_4 == 0x1a) {
        uVar3 = 0xd;
        puVar8 = &UNK_1807dc308;
        goto code_r0x0001805f8c54;
      }
      if (param_7 != param_5) {
        FUN_180577f30(param_7,param_5,0,0xffffffffffffffff);
      }
      cVar2 = FUN_18057a5b0(2);
      if (cVar2 != '\0') {
        if ((ulonglong)param_7[3] < 0x10) {
          puStack_58 = param_7;
        }
        else {
          puStack_58 = (undefined8 *)*param_7;
        }
        puVar9 = &uStack_b8;
        if (0xf < uStack_a0) {
          puVar9 = (undefined1 *)CONCAT71(uStack_b7,uStack_b8);
        }
        uVar6 = FUN_18057a310();
        puStack_150 = puStack_58;
        uStack_160 = *param_6;
        puStack_170 = (undefined1 *)CONCAT44(puStack_170._4_4_,param_2);
        puStack_178 = (undefined4 *)CONCAT44(puStack_178._4_4_,0x26d0);
        uStack_168 = param_3;
        puStack_158 = puVar9;
        FUN_18057a4b0(uVar6,2,&UNK_1807dc2a0,&UNK_1807dc1f0);
      }
      plVar7 = (longlong *)0x0;
      uStack_c0 = 0xf;
      uStack_c8 = 0;
      uStack_d8 = 0;
      FUN_180577de0(&uStack_d8,&UNK_1807c90ad,0);
      puVar9 = &uStack_b8;
      if (0xf < uStack_a0) {
        puVar9 = (undefined1 *)CONCAT71(uStack_b7,uStack_b8);
      }
      puStack_178 = (undefined4 *)func_0x000180577f10(param_7);
      puStack_148 = &uStack_d8;
      puStack_158 = (undefined1 *)((ulonglong)puStack_158 & 0xffffffff00000000);
      uStack_160 = 0;
      uStack_168 = uStack_168 & 0xffffff00;
      puStack_170 = &uStack_98;
      iVar5 = FUN_1805f1da0(uStack_130,auStack_138[0],*param_6,puVar9);
      if (iVar5 == 0) {
        plVar7 = (longlong *)FUN_180746068(0x218,0x180878bb9);
        plStack_e8 = plVar7;
        if (plVar7 == (longlong *)0x0) {
          plVar7 = (longlong *)0x0;
        }
        else {
          FUN_180652860(plVar7);
          *plVar7 = (longlong)&UNK_1807e60b8;
        }
        if (plVar7 == (longlong *)0x0) {
          cVar2 = FUN_18057a5b0(4);
          if (cVar2 != '\0') {
            uVar6 = FUN_18057a310();
            puStack_178 = (undefined4 *)CONCAT44(puStack_178._4_4_,0x26e8);
            FUN_18057a4b0(uVar6,4,&UNK_1807dc3f0,&UNK_1807dc1f0);
          }
          goto code_r0x0001805f8fc4;
        }
        iVar5 = (**(code **)(*plVar7 + 0x40))(plVar7,*param_6,0);
        if (iVar5 != 0) {
          cVar2 = FUN_18057a5b0(4);
          if (cVar2 != '\0') {
            uVar6 = FUN_18057a310();
            puStack_178 = (undefined4 *)CONCAT44(puStack_178._4_4_,0x26f0);
            FUN_18057a4b0(uVar6,4,&UNK_1807dc3d0,&UNK_1807dc1f0);
          }
          goto code_r0x0001805f8fc4;
        }
        uStack_118 = 0;
        ppuStack_108 = (undefined8 **)0x0;
        puStack_100 = (undefined1 *)0x0;
        puStack_110 = &uStack_b8;
        if (0xf < uStack_a0) {
          puStack_110 = (undefined1 *)CONCAT71(uStack_b7,uStack_b8);
        }
        uStack_118 = func_0x000180577f10(param_7);
        puStack_58 = (undefined8 *)0x0;
        _snprintf(&puStack_58,7,&UNK_1807c90b0,param_4);
        ppuStack_108 = &puStack_58;
        puStack_100 = &uStack_98;
        if (0xf < uStack_80) {
          puStack_100 = (undefined1 *)CONCAT71(uStack_97,uStack_98);
        }
        FUN_180652e70(plVar7,&uStack_118,*param_6);
        (**(code **)(*plVar7 + 0xe8))(plVar7,auStack_138[0]);
        iVar5 = (**(code **)(*plStack_128 + 0x138))(plStack_128,param_4,plVar7);
        if (iVar5 != 0) {
          cVar2 = FUN_18057a5b0(4);
          if (cVar2 != '\0') {
            uVar6 = FUN_18057a310();
            puStack_178 = (undefined4 *)CONCAT44(puStack_178._4_4_,0x2702);
            FUN_18057a4b0(uVar6,4,&UNK_1807dc3a8,&UNK_1807dc1f0);
          }
          goto code_r0x0001805f8fc4;
        }
        puStack_178 = (undefined4 *)CONCAT71(puStack_178._1_7_,1);
        iVar5 = FUN_1805fa0a0(uStack_130,param_3,*param_6,param_4);
        if (iVar5 != 0) {
          cVar2 = FUN_18057a5b0(4);
          if (cVar2 != '\0') {
            uVar6 = FUN_18057a310();
            uStack_168 = *param_6;
            puStack_170 = (undefined1 *)CONCAT44(puStack_170._4_4_,param_3);
            puStack_178 = (undefined4 *)CONCAT44(puStack_178._4_4_,0x270a);
            uStack_160 = param_4;
            FUN_18057a4b0(uVar6,4,&UNK_1807dc350,&UNK_1807dc1f0);
          }
          goto code_r0x0001805f8fc4;
        }
        if (0xf < uStack_c0) {
          __3_YAXPEAX_Z(CONCAT71(uStack_d7,uStack_d8));
        }
      }
      else {
        cVar2 = FUN_18057a5b0(4);
        if (cVar2 != '\0') {
          uVar6 = FUN_18057a310();
          uStack_168 = *param_6;
          puStack_170 = (undefined1 *)CONCAT44(puStack_170._4_4_,iVar5);
          puStack_178 = (undefined4 *)CONCAT44(puStack_178._4_4_,0x26e0);
          FUN_18057a4b0(uVar6,4,&UNK_1807d68f8,&UNK_1807dc1f0);
        }
code_r0x0001805f8fc4:
        if (0xf < uStack_c0) {
          __3_YAXPEAX_Z(CONCAT71(uStack_d7,uStack_d8));
        }
        uStack_c0 = 0xf;
        uStack_c8 = 0;
        uStack_d8 = 0;
        FUN_1805df790(uStack_130,*param_6);
        puStack_178 = (undefined4 *)((ulonglong)puStack_178 & 0xffffffffffffff00);
        FUN_1805fa0a0(uStack_130,param_3,*param_6,param_4);
        if (plVar7 != (longlong *)0x0) {
          (**(code **)*plVar7)(plVar7,1);
        }
        (**(code **)(*plStack_128 + 0x140))(plStack_128,param_4);
      }
      if (0xf < uStack_a0) {
        __3_YAXPEAX_Z(CONCAT71(uStack_b7,uStack_b8));
      }
      uStack_a0 = 0xf;
      uStack_a8 = 0;
      uStack_b8 = 0;
      if (0xf < uStack_80) {
        __3_YAXPEAX_Z(CONCAT71(uStack_97,uStack_98));
      }
      uStack_80 = 0xf;
      uStack_88 = 0;
      uStack_98 = 0;
    }
    else {
      cVar2 = FUN_18057a5b0(4);
      if (cVar2 != '\0') {
        uVar6 = FUN_18057a310();
        puStack_178 = (undefined4 *)CONCAT44(puStack_178._4_4_,0x26bc);
        FUN_18057a4b0(uVar6,4,&UNK_1807dc330,&UNK_1807dc1f0);
      }
    }
  }
  else {
    cVar2 = FUN_18057a5b0(3);
    if (cVar2 != '\0') {
      uStack_130 = CONCAT44(uStack_130._4_4_,2);
      puStack_150 = (undefined8 *)
                    (**(code **)(*plStack_f8 + 0x78))(plStack_f8,auStack_78,&uStack_130);
      if (0xf < (ulonglong)puStack_150[3]) {
        puStack_150 = (undefined8 *)*puStack_150;
      }
      uVar3 = (**(code **)(*plStack_f8 + 0x58))(plStack_f8);
      uVar4 = (**(code **)(*plStack_f8 + 0x68))(plStack_f8);
      uVar6 = FUN_18057a310();
      puStack_158 = (undefined1 *)CONCAT44(puStack_158._4_4_,uVar3);
      puStack_170 = (undefined1 *)CONCAT44(puStack_170._4_4_,puStack_58._0_4_);
      puStack_178 = (undefined4 *)CONCAT44(puStack_178._4_4_,0x26b3);
      uStack_168 = param_3;
      uStack_160 = uVar4;
      FUN_18057a4b0(uVar6,3,&UNK_1807dc1a0,&UNK_1807dc1f0);
      if (0xf < uStack_60) {
        __3_YAXPEAX_Z(auStack_78[0]);
      }
    }
  }
  if (plStack_f0 != (longlong *)0x0) {
    LOCK();
    plVar7 = plStack_f0 + 1;
    *(int *)plVar7 = (int)*plVar7 + -1;
    UNLOCK();
    if ((int)*plVar7 == 0) {
      (**(code **)*plStack_f0)(plStack_f0);
      LOCK();
      piVar1 = (int *)((longlong)plStack_f0 + 0xc);
      *piVar1 = *piVar1 + -1;
      UNLOCK();
      if (*piVar1 == 0) {
        (**(code **)(*plStack_f0 + 8))(plStack_f0);
      }
    }
  }
code_r0x0001805f90b0:
  if (plStack_120 != (longlong *)0x0) {
    LOCK();
    plVar7 = plStack_120 + 1;
    *(int *)plVar7 = (int)*plVar7 + -1;
    UNLOCK();
    if ((int)*plVar7 == 0) {
      (**(code **)*plStack_120)(plStack_120);
      LOCK();
      piVar1 = (int *)((longlong)plStack_120 + 0xc);
      *piVar1 = *piVar1 + -1;
      UNLOCK();
      if (*piVar1 == 0) {
        (**(code **)(*plStack_120 + 8))(plStack_120);
      }
    }
  }
  FUN_180745b60(uStack_50 ^ (ulonglong)auStack_198);
  return;
}

