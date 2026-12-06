
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1805de320(longlong param_1,int param_2,longlong *param_3)

{
  longlong *plVar1;
  int *piVar2;
  longlong lVar3;
  longlong *plVar4;
  longlong *plVar5;
  ulonglong uVar6;
  char cVar7;
  uint uVar8;
  undefined8 uVar9;
  undefined1 *puVar10;
  longlong lVar11;
  longlong *plVar12;
  ulonglong uVar13;
  ulonglong uVar14;
  longlong *plVar15;
  undefined4 uVar16;
  undefined1 auStack_1a8 [32];
  undefined4 uStack_188;
  int iStack_180;
  undefined4 auStack_178 [2];
  longlong *plStack_170;
  undefined8 uStack_168;
  undefined8 uStack_160;
  undefined1 uStack_158;
  undefined7 uStack_157;
  ulonglong uStack_148;
  ulonglong uStack_140;
  undefined8 uStack_138;
  undefined4 uStack_130;
  undefined4 uStack_12c;
  undefined4 uStack_128;
  undefined4 uStack_124;
  undefined1 auStack_120 [16];
  undefined8 uStack_110;
  undefined8 uStack_108;
  undefined1 auStack_100 [16];
  undefined8 uStack_f0;
  undefined8 uStack_e8;
  undefined1 auStack_e0 [16];
  undefined8 uStack_d0;
  undefined8 uStack_c8;
  undefined1 auStack_c0 [16];
  undefined8 uStack_b0;
  undefined8 uStack_a8;
  undefined1 auStack_a0 [16];
  undefined8 uStack_90;
  undefined8 uStack_88;
  undefined8 auStack_78 [3];
  ulonglong uStack_60;
  undefined8 uStack_58;
  undefined8 uStack_50;
  ulonglong uStack_48;
  
  uStack_160 = 0xfffffffffffffffe;
  uStack_48 = _DAT_1808559e0 ^ (ulonglong)auStack_1a8;
  if (param_2 < 0) {
    cVar7 = FUN_18057a5b0(4);
    if (cVar7 != '\0') {
      uVar9 = FUN_18057a310();
      uStack_188 = 0xe20;
      iStack_180 = param_2;
      FUN_18057a4b0(uVar9,4,&UNK_1807d7538,&UNK_1807d7570);
    }
  }
  else {
    uStack_168 = 0;
    plStack_170 = (longlong *)FUN_18058c5d0(param_1,0,0);
    FUN_180699da0(param_1 + 0x7d490,&plStack_170);
    uStack_58 = 0;
    uStack_50 = 0;
    _snprintf(&uStack_58,0xf,&UNK_1807c90b0,param_2);
    uStack_140 = 0xf;
    uStack_148 = 0;
    uStack_158 = 0;
    FUN_180577de0(&uStack_158,&UNK_1807c90ad,0);
    plVar12 = plStack_170;
    for (plVar15 = (longlong *)*plStack_170; plVar15 != plVar12; plVar15 = (longlong *)*plVar15) {
      auStack_178[0] = 3;
      puVar10 = (undefined1 *)
                (**(code **)(*(longlong *)plVar15[2] + 0x78))
                          ((longlong *)plVar15[2],auStack_78,auStack_178);
      if (&uStack_158 != puVar10) {
        if (0xf < uStack_140) {
          __3_YAXPEAX_Z(CONCAT71(uStack_157,uStack_158));
        }
        uStack_140 = 0xf;
        uStack_148 = 0;
        uStack_158 = 0;
        FUN_180581c90(&uStack_158,puVar10);
      }
      if (0xf < uStack_60) {
        __3_YAXPEAX_Z(auStack_78[0]);
      }
      uVar6 = uStack_148;
      uVar14 = 0;
      if ((char)uStack_58 != '\0') {
        uVar13 = 0xffffffffffffffff;
        do {
          lVar3 = uVar13 + 1;
          uVar14 = uVar13 + 1;
          uVar13 = uVar13 + 1;
        } while (*(char *)((longlong)&uStack_58 + lVar3) != '\0');
      }
      puVar10 = &uStack_158;
      if (0xf < uStack_140) {
        puVar10 = (undefined1 *)CONCAT71(uStack_157,uStack_158);
      }
      uVar13 = uVar14;
      if (uStack_148 < uVar14) {
        uVar13 = uStack_148;
      }
      uVar8 = 0;
      if (uVar13 != 0) {
        uVar8 = func_0x00018074660a(puVar10,&uStack_58);
      }
      if (uVar8 == 0) {
        if (uVar6 < uVar14) {
          uVar8 = 0xffffffff;
        }
        else {
          uVar8 = (uint)(uVar6 != uVar14);
        }
      }
      if (uVar8 == 0) {
        uStack_108 = 0xf;
        uStack_110 = 0;
        auStack_120[0] = 0;
        uStack_e8 = 0xf;
        uStack_f0 = 0;
        auStack_100[0] = 0;
        uStack_c8 = 0xf;
        uStack_d0 = 0;
        auStack_e0[0] = 0;
        uStack_a8 = 0xf;
        uStack_b0 = 0;
        auStack_c0[0] = 0;
        uStack_88 = 0xf;
        uStack_90 = 0;
        auStack_a0[0] = 0;
        uStack_138 = 0;
        uStack_130 = 0;
        uStack_124 = 0xffffffff;
        FUN_180577de0(auStack_120,&UNK_1807c90ad,0);
        FUN_180577de0(auStack_100,&UNK_1807c90ad,0);
        FUN_180577de0(auStack_e0,&UNK_1807c90ad,0);
        FUN_180577de0(auStack_c0,&UNK_1807c90ad,0);
        uStack_12c = 1;
        uStack_128 = 1;
        FUN_180577de0(auStack_a0,&UNK_1807c90ad,0);
        uVar16 = (**(code **)(*(longlong *)plVar15[2] + 0x80))((longlong *)plVar15[2],&uStack_138);
        lVar3 = *param_3;
        lVar11 = FUN_1805a3050(uVar16,lVar3,*(undefined8 *)(lVar3 + 8),&uStack_138);
        if (param_3[1] == 0x147ae147ae147ad) {
          __Xlength_error_std__YAXPEBD_Z(&UNK_1807cd518);
          break;
        }
        param_3[1] = param_3[1] + 1;
        *(longlong *)(lVar3 + 8) = lVar11;
        **(longlong **)(lVar11 + 8) = lVar11;
        FUN_18059dba0(&uStack_138);
      }
    }
    if (0xf < uStack_140) {
      __3_YAXPEAX_Z(CONCAT71(uStack_157,uStack_158));
    }
    uStack_140 = 0xf;
    uStack_148 = 0;
    uStack_158 = 0;
    plVar15 = (longlong *)*plVar12;
    *plVar12 = (longlong)plVar12;
    plVar12[1] = (longlong)plVar12;
    if (plVar15 != plVar12) {
      do {
        plVar4 = (longlong *)*plVar15;
        plVar5 = (longlong *)plVar15[3];
        if (plVar5 != (longlong *)0x0) {
          LOCK();
          plVar1 = plVar5 + 1;
          *(int *)plVar1 = (int)*plVar1 + -1;
          UNLOCK();
          plVar12 = plStack_170;
          if ((int)*plVar1 == 0) {
            (**(code **)*plVar5)(plVar5);
            LOCK();
            piVar2 = (int *)((longlong)plVar5 + 0xc);
            *piVar2 = *piVar2 + -1;
            UNLOCK();
            plVar12 = plStack_170;
            if (*piVar2 == 0) {
              (**(code **)(*plVar5 + 8))(plVar5);
              plVar12 = plStack_170;
            }
          }
        }
        __3_YAXPEAX_Z(plVar15);
        plVar15 = plVar4;
      } while (plVar4 != plVar12);
    }
    __3_YAXPEAX_Z(plVar12);
  }
  FUN_180745b60(uStack_48 ^ (ulonglong)auStack_1a8);
  return;
}

