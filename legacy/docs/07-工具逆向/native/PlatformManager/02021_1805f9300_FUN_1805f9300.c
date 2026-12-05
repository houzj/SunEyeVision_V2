
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1805f9300(longlong param_1,longlong *param_2,undefined8 param_3,undefined8 param_4)

{
  int *piVar1;
  code *pcVar2;
  longlong *plVar3;
  undefined8 uVar4;
  char cVar5;
  int iVar6;
  undefined4 uVar7;
  undefined8 uVar8;
  longlong *plVar9;
  longlong *plVar10;
  ulonglong *puVar11;
  longlong lVar12;
  longlong lVar13;
  undefined8 **ppuVar14;
  longlong *plVar15;
  longlong lVar16;
  longlong *plVar17;
  longlong *plVar18;
  longlong *plVar19;
  bool bVar20;
  undefined8 extraout_XMM0_Qa;
  undefined8 extraout_XMM0_Qa_00;
  undefined8 extraout_XMM0_Qa_01;
  undefined8 extraout_XMM0_Qa_02;
  undefined8 extraout_XMM0_Qa_03;
  undefined8 extraout_XMM0_Qa_04;
  undefined1 auStack_268 [32];
  undefined4 uStack_248;
  longlong *plStack_238;
  undefined8 uStack_230;
  undefined1 auStack_228 [8];
  longlong *plStack_220;
  longlong lStack_218;
  longlong *plStack_210;
  longlong *plStack_208;
  longlong lStack_200;
  undefined4 uStack_1f8;
  undefined4 uStack_1f4;
  longlong lStack_1f0;
  undefined4 auStack_1e8 [2];
  undefined8 *puStack_1e0;
  longlong lStack_1d8;
  undefined8 *puStack_1d0;
  longlong lStack_1c8;
  longlong *plStack_1c0;
  undefined8 uStack_1b8;
  longlong lStack_1b0;
  undefined8 uStack_1a8;
  undefined8 uStack_1a0;
  undefined8 uStack_198;
  undefined8 uStack_188;
  undefined8 uStack_180;
  ulonglong auStack_178 [2];
  ulonglong uStack_168;
  ulonglong uStack_160;
  ulonglong auStack_158 [2];
  ulonglong uStack_148;
  ulonglong uStack_140;
  ulonglong auStack_138 [2];
  ulonglong uStack_128;
  ulonglong uStack_120;
  undefined8 auStack_118 [3];
  ulonglong uStack_100;
  undefined8 auStack_f8 [3];
  ulonglong uStack_e0;
  undefined8 auStack_d8 [3];
  ulonglong uStack_c0;
  undefined8 auStack_b8 [3];
  ulonglong uStack_a0;
  undefined8 auStack_98 [3];
  ulonglong uStack_80;
  undefined8 auStack_78 [3];
  ulonglong uStack_60;
  ulonglong uStack_58;
  
  uStack_198 = 0xfffffffffffffffe;
  uStack_58 = _DAT_1808559e0 ^ (ulonglong)auStack_268;
  plStack_210 = param_2;
  lStack_1f0 = param_1;
  uStack_1a8 = param_4;
  uStack_1a0 = param_3;
  FUN_18059ffc0(param_2);
  cVar5 = FUN_18057a5b0(0);
  uVar8 = extraout_XMM0_Qa;
  if (cVar5 != '\0') {
    uVar8 = FUN_18057a310();
    uStack_248 = 0x273c;
    uVar8 = FUN_18057a4b0(uVar8,0,&UNK_1807dc418,&UNK_1807dc448);
  }
  lVar16 = 0;
  uStack_1b8 = 0;
  plStack_1c0 = (longlong *)FUN_18058c5d0(uVar8,0,0);
  uVar8 = FUN_180699da0(param_1 + 0x7d490,&plStack_1c0);
  lStack_200 = 0;
  plVar9 = (longlong *)FUN_18058c5d0(uVar8,0,0);
  plStack_238 = (longlong *)0x0;
  uStack_230 = 0;
  plStack_208 = plVar9;
  plVar10 = (longlong *)FUN_18058c5d0(extraout_XMM0_Qa_00,0,0);
  uStack_160 = 0xf;
  uStack_168 = 0;
  auStack_178[0] = auStack_178[0] & 0xffffffffffffff00;
  uStack_140 = 0xf;
  uStack_148 = 0;
  auStack_158[0] = auStack_158[0] & 0xffffffffffffff00;
  uStack_120 = 0xf;
  uStack_128 = 0;
  auStack_138[0] = auStack_138[0] & 0xffffffffffffff00;
  uStack_188 = _UNK_1807ee880;
  uStack_180 = _UNK_1807ee888;
  plVar15 = (longlong *)*plStack_1c0;
  plVar18 = plStack_1c0;
  plStack_238 = plVar10;
  if (plVar15 != plStack_1c0) {
    do {
      if (plVar15[2] != 0) {
        plVar17 = (longlong *)*plVar10;
        *plVar10 = (longlong)plVar10;
        plStack_238[1] = (longlong)plStack_238;
        uStack_230 = 0;
        plVar19 = plVar18;
        if (plVar17 != plStack_238) {
          do {
            plVar10 = (longlong *)*plVar17;
            plVar9 = (longlong *)plVar17[3];
            if (plVar9 != (longlong *)0x0) {
              LOCK();
              plVar18 = plVar9 + 1;
              *(int *)plVar18 = (int)*plVar18 + -1;
              UNLOCK();
              if ((int)*plVar18 == 0) {
                (**(code **)*plVar9)(plVar9);
                LOCK();
                piVar1 = (int *)((longlong)plVar9 + 0xc);
                *piVar1 = *piVar1 + -1;
                UNLOCK();
                if (*piVar1 == 0) {
                  (**(code **)(*plVar9 + 8))(plVar9);
                }
              }
            }
            __3_YAXPEAX_Z(plVar17);
            lVar16 = lStack_200;
            plVar9 = plStack_208;
            plVar17 = plVar10;
            plVar19 = plStack_1c0;
          } while (plVar10 != plStack_238);
        }
        uStack_188 = _UNK_1807ee880;
        uStack_180 = _UNK_1807ee888;
        iVar6 = (**(code **)(*(longlong *)plVar15[2] + 0x68))();
        plVar10 = plStack_238;
        plVar18 = plStack_1c0;
        if (iVar6 == 0x14) {
          (**(code **)(*(longlong *)plVar15[2] + 0x150))((longlong *)plVar15[2],&plStack_238);
          plVar3 = plStack_238;
          for (plVar17 = (longlong *)*plStack_238; plVar10 = plStack_238, plVar18 = plVar19,
              plVar17 != plVar3; plVar17 = (longlong *)*plVar17) {
            uVar7 = (**(code **)(*(longlong *)plVar15[2] + 0x58))();
            uStack_180 = CONCAT44(0x14,uVar7);
            uVar7 = (**(code **)(*(longlong *)plVar17[2] + 0x58))();
            uStack_188 = CONCAT44(uStack_188._4_4_,uVar7);
            uVar7 = (**(code **)(*(longlong *)plVar17[2] + 0x68))();
            uStack_188 = CONCAT44(uVar7,(undefined4)uStack_188);
            uStack_1f8 = 2;
            puVar11 = (ulonglong *)
                      (**(code **)(*(longlong *)plVar17[2] + 0x78))
                                ((longlong *)plVar17[2],auStack_78,&uStack_1f8);
            if (auStack_178 != puVar11) {
              if (0xf < uStack_160) {
                __3_YAXPEAX_Z();
              }
              uStack_160 = 0xf;
              uStack_168 = 0;
              auStack_178[0] = auStack_178[0] & 0xffffffffffffff00;
              if (puVar11[3] < 0x10) {
                if (puVar11[2] != 0xffffffffffffffff) {
                  memmove(auStack_178,puVar11);
                }
              }
              else {
                auStack_178[0] = *puVar11;
                *puVar11 = 0;
              }
              uStack_168 = puVar11[2];
              uStack_160 = puVar11[3];
              puVar11[3] = 0xf;
              puVar11[2] = 0;
              *(undefined1 *)puVar11 = 0;
            }
            if (0xf < uStack_60) {
              __3_YAXPEAX_Z(auStack_78[0]);
            }
            puVar11 = (ulonglong *)
                      (**(code **)(*(longlong *)plVar17[2] + 0x100))
                                ((longlong *)plVar17[2],auStack_118);
            if (auStack_158 != puVar11) {
              if (0xf < uStack_140) {
                __3_YAXPEAX_Z();
              }
              uStack_140 = 0xf;
              uStack_148 = 0;
              auStack_158[0] = auStack_158[0] & 0xffffffffffffff00;
              if (puVar11[3] < 0x10) {
                if (puVar11[2] != 0xffffffffffffffff) {
                  memmove(auStack_158,puVar11);
                }
              }
              else {
                auStack_158[0] = *puVar11;
                *puVar11 = 0;
              }
              uStack_148 = puVar11[2];
              uStack_140 = puVar11[3];
              puVar11[3] = 0xf;
              puVar11[2] = 0;
              *(undefined1 *)puVar11 = 0;
            }
            if (0xf < uStack_100) {
              __3_YAXPEAX_Z(auStack_118[0]);
            }
            puVar11 = (ulonglong *)FUN_1806560b0(plVar17[2],auStack_d8);
            uVar8 = extraout_XMM0_Qa_01;
            if (auStack_138 != puVar11) {
              if (0xf < uStack_120) {
                uVar8 = __3_YAXPEAX_Z();
              }
              uStack_120 = 0xf;
              uStack_128 = 0;
              auStack_138[0] = auStack_138[0] & 0xffffffffffffff00;
              if (puVar11[3] < 0x10) {
                if (puVar11[2] != 0xffffffffffffffff) {
                  uVar8 = memmove(auStack_138,puVar11);
                }
              }
              else {
                auStack_138[0] = *puVar11;
                *puVar11 = 0;
              }
              uStack_128 = puVar11[2];
              uStack_120 = puVar11[3];
              puVar11[3] = 0xf;
              puVar11[2] = 0;
              *(undefined1 *)puVar11 = 0;
            }
            if (0xf < uStack_c0) {
              uVar8 = __3_YAXPEAX_Z(auStack_d8[0]);
            }
            lVar13 = *plStack_210;
            lVar12 = FUN_1805a3940(uVar8,lVar13,*(undefined8 *)(lVar13 + 8),&uStack_188);
            if (plStack_210[1] == 0x1fffffffffffffe) {
              __Xlength_error_std__YAXPEBD_Z(&UNK_1807cd518);
              pcVar2 = (code *)swi(3);
              (*pcVar2)();
              return;
            }
            plStack_210[1] = plStack_210[1] + 1;
            *(longlong *)(lVar13 + 8) = lVar12;
            plVar10 = *(longlong **)(lVar12 + 8);
            *plVar10 = lVar12;
            lVar13 = FUN_1805a39d0(plVar10,plVar9,plVar9[1],plVar17 + 2);
            if (lVar16 == 0x7fffffffffffffe) {
              __Xlength_error_std__YAXPEBD_Z(&UNK_1807cd518);
              pcVar2 = (code *)swi(3);
              (*pcVar2)();
              return;
            }
            lVar16 = lVar16 + 1;
            plVar9[1] = lVar13;
            **(longlong **)(lVar13 + 8) = lVar13;
            plVar19 = plStack_1c0;
            lStack_200 = lVar16;
          }
        }
      }
      plVar15 = (longlong *)*plVar15;
      param_1 = lStack_1f0;
    } while (plVar15 != plVar18);
  }
  lStack_1b0 = param_1 + 0x7d3c0;
  if (lStack_1b0 != 0) {
    EnterCriticalSection();
    plVar10 = plStack_238;
  }
  plVar15 = (longlong *)**(longlong **)(param_1 + 0x7d3e8);
  bVar20 = plVar15 == *(longlong **)(param_1 + 0x7d3e8);
  do {
    if (bVar20) {
      plStack_220 = (longlong *)0x0;
      lStack_218 = 0;
      plStack_220 = (longlong *)FUN_1805a1950(&plStack_220,0,0);
      uVar4 = uStack_1a0;
      uVar8 = extraout_XMM0_Qa_03;
      for (plVar15 = (longlong *)*plVar9; plVar15 != plVar9; plVar15 = (longlong *)*plVar15) {
        if (plVar15[2] != 0) {
          puStack_1e0 = (undefined8 *)0x0;
          lStack_1d8 = 0;
          puStack_1e0 = (undefined8 *)FUN_1805a18b0(uVar8,0,0);
          puStack_1d0 = (undefined8 *)0x0;
          lStack_1c8 = 0;
          puStack_1d0 = (undefined8 *)FUN_1805a18b0(extraout_XMM0_Qa_04,0);
          (**(code **)(*(longlong *)plVar15[2] + 0xd8))((longlong *)plVar15[2],&puStack_1e0);
          (**(code **)(*(longlong *)plVar15[2] + 0xe0))((longlong *)plVar15[2],&puStack_1d0);
          if ((lStack_1d8 != 0) || (lStack_1c8 != 0)) {
            auStack_1e8[0] = (**(code **)(*(longlong *)plVar15[2] + 0x58))();
            ppuVar14 = (undefined8 **)FUN_18059f490(uVar4,auStack_1e8);
            if (ppuVar14 != &puStack_1e0) {
              FUN_1805a2030(ppuVar14,*puStack_1e0);
            }
            if (ppuVar14 + 2 != &puStack_1d0) {
              FUN_1805a2030(ppuVar14 + 2,*puStack_1d0);
            }
          }
          plVar10 = (longlong *)*plStack_220;
          *plStack_220 = (longlong)plStack_220;
          plStack_220[1] = (longlong)plStack_220;
          lStack_218 = 0;
          if (plVar10 != plStack_220) {
            do {
              plVar18 = (longlong *)*plVar10;
              if (0xf < (ulonglong)plVar10[5]) {
                __3_YAXPEAX_Z(plVar10[2]);
              }
              plVar10[5] = 0xf;
              plVar10[4] = 0;
              *(undefined1 *)(plVar10 + 2) = 0;
              __3_YAXPEAX_Z(plVar10);
              plVar10 = plVar18;
            } while (plVar18 != plStack_220);
          }
          (**(code **)(*(longlong *)plVar15[2] + 0xa8))();
          if (lStack_218 != 0) {
            FUN_1805a2a90(uStack_1a8);
          }
          uVar8 = FUN_18059dc80(&puStack_1e0);
        }
      }
      FUN_18059fa80(&plStack_220);
      uVar8 = func_0x000180578150(&plStack_220,auStack_228);
      func_0x000180578350(uVar8,plStack_220,1);
      FUN_1805a6e30(&lStack_1b0);
      FUN_18059dd70(&uStack_188);
      FUN_18058c520(&plStack_238);
      FUN_18058c520(&plStack_208);
      FUN_18058c520(&plStack_1c0);
      FUN_180745b60(uStack_58 ^ (ulonglong)auStack_268);
      return;
    }
    if (plVar15[5] != 0) {
      plVar18 = (longlong *)*plVar10;
      *plVar10 = (longlong)plVar10;
      plStack_238[1] = (longlong)plStack_238;
      uStack_230 = 0;
      if (plVar18 != plStack_238) {
        do {
          plVar10 = (longlong *)*plVar18;
          plVar9 = (longlong *)plVar18[3];
          if (plVar9 != (longlong *)0x0) {
            LOCK();
            plVar17 = plVar9 + 1;
            *(int *)plVar17 = (int)*plVar17 + -1;
            UNLOCK();
            if ((int)*plVar17 == 0) {
              (**(code **)*plVar9)(plVar9);
              LOCK();
              piVar1 = (int *)((longlong)plVar9 + 0xc);
              *piVar1 = *piVar1 + -1;
              UNLOCK();
              if (*piVar1 == 0) {
                (**(code **)(*plVar9 + 8))(plVar9);
              }
            }
          }
          __3_YAXPEAX_Z(plVar18);
          lVar16 = lStack_200;
          plVar9 = plStack_208;
          plVar18 = plVar10;
        } while (plVar10 != plStack_238);
      }
      (**(code **)(*(longlong *)plVar15[5] + 0x150))();
      plVar17 = plStack_238;
      plVar10 = plStack_238;
      param_1 = lStack_1f0;
      for (plVar18 = (longlong *)*plStack_238; plStack_238 = plVar10, lStack_1f0 = param_1,
          plVar18 != plVar17; plVar18 = (longlong *)*plVar18) {
        uStack_180 = CONCAT44(1,(int)plVar15[4]);
        uVar7 = (**(code **)(*(longlong *)plVar18[2] + 0x58))();
        uStack_188 = CONCAT44(uStack_188._4_4_,uVar7);
        uVar7 = (**(code **)(*(longlong *)plVar18[2] + 0x68))();
        uStack_188 = CONCAT44(uVar7,(undefined4)uStack_188);
        uStack_1f4 = 2;
        puVar11 = (ulonglong *)
                  (**(code **)(*(longlong *)plVar18[2] + 0x78))
                            ((longlong *)plVar18[2],auStack_98,&uStack_1f4);
        if (auStack_178 != puVar11) {
          if (0xf < uStack_160) {
            __3_YAXPEAX_Z();
          }
          uStack_160 = 0xf;
          uStack_168 = 0;
          auStack_178[0] = auStack_178[0] & 0xffffffffffffff00;
          if (puVar11[3] < 0x10) {
            if (puVar11[2] != 0xffffffffffffffff) {
              memmove(auStack_178,puVar11);
            }
          }
          else {
            auStack_178[0] = *puVar11;
            *puVar11 = 0;
          }
          uStack_168 = puVar11[2];
          uStack_160 = puVar11[3];
          puVar11[3] = 0xf;
          puVar11[2] = 0;
          *(undefined1 *)puVar11 = 0;
        }
        if (0xf < uStack_80) {
          __3_YAXPEAX_Z(auStack_98[0]);
        }
        puVar11 = (ulonglong *)
                  (**(code **)(*(longlong *)plVar18[2] + 0x100))((longlong *)plVar18[2],auStack_f8);
        if (auStack_158 != puVar11) {
          if (0xf < uStack_140) {
            __3_YAXPEAX_Z(auStack_158[0]);
          }
          uStack_140 = 0xf;
          uStack_148 = 0;
          auStack_158[0] = auStack_158[0] & 0xffffffffffffff00;
          FUN_180581c90(auStack_158,puVar11);
        }
        if (0xf < uStack_e0) {
          __3_YAXPEAX_Z(auStack_f8[0]);
        }
        puVar11 = (ulonglong *)FUN_1806560b0(plVar18[2],auStack_b8);
        uVar8 = extraout_XMM0_Qa_02;
        if (auStack_138 != puVar11) {
          if (0xf < uStack_120) {
            __3_YAXPEAX_Z(auStack_138[0]);
          }
          uStack_120 = 0xf;
          uStack_128 = 0;
          auStack_138[0] = auStack_138[0] & 0xffffffffffffff00;
          uVar8 = FUN_180581c90(auStack_138,puVar11);
        }
        if (0xf < uStack_a0) {
          uVar8 = __3_YAXPEAX_Z(auStack_b8[0]);
        }
        lVar13 = *plStack_210;
        lVar12 = FUN_1805a3940(uVar8,lVar13,*(undefined8 *)(lVar13 + 8),&uStack_188);
        if (plStack_210[1] == 0x1fffffffffffffe) {
          __Xlength_error_std__YAXPEBD_Z(&UNK_1807cd518);
          pcVar2 = (code *)swi(3);
          (*pcVar2)();
          return;
        }
        plStack_210[1] = plStack_210[1] + 1;
        *(longlong *)(lVar13 + 8) = lVar12;
        plVar10 = *(longlong **)(lVar12 + 8);
        *plVar10 = lVar12;
        lVar13 = FUN_1805a39d0(plVar10,plVar9,plVar9[1],plVar18 + 2);
        if (lVar16 == 0x7fffffffffffffe) {
          __Xlength_error_std__YAXPEBD_Z(&UNK_1807cd518);
          pcVar2 = (code *)swi(3);
          (*pcVar2)();
          return;
        }
        lVar16 = lVar16 + 1;
        plVar9[1] = lVar13;
        **(longlong **)(lVar13 + 8) = lVar13;
        plVar10 = plStack_238;
        lStack_200 = lVar16;
        param_1 = lStack_1f0;
      }
    }
    if (*(char *)((longlong)plVar15 + 0x19) == '\0') {
      plVar18 = (longlong *)plVar15[2];
      if (*(char *)((longlong)plVar18 + 0x19) == '\0') {
        cVar5 = *(char *)(*plVar18 + 0x19);
        plVar15 = plVar18;
        plVar18 = (longlong *)*plVar18;
        while (cVar5 == '\0') {
          cVar5 = *(char *)(*plVar18 + 0x19);
          plVar15 = plVar18;
          plVar18 = (longlong *)*plVar18;
        }
      }
      else {
        cVar5 = *(char *)(plVar15[1] + 0x19);
        plVar17 = (longlong *)plVar15[1];
        plVar18 = plVar15;
        while ((plVar15 = plVar17, cVar5 == '\0' && (plVar18 == (longlong *)plVar15[2]))) {
          cVar5 = *(char *)(plVar15[1] + 0x19);
          plVar17 = (longlong *)plVar15[1];
          plVar18 = plVar15;
        }
      }
    }
    bVar20 = plVar15 == *(longlong **)(param_1 + 0x7d3e8);
  } while( true );
}

