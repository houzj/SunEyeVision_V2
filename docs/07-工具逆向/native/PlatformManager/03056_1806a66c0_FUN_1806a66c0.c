
/* WARNING: Removing unreachable block (ram,0x0001806a6895) */
/* WARNING: Removing unreachable block (ram,0x0001806a6a3e) */
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1806a66c0(longlong param_1,longlong *param_2)

{
  ulonglong uVar1;
  short ***pppsVar2;
  longlong lVar3;
  short *psVar4;
  short *psVar5;
  short ****ppppsVar6;
  short *psVar7;
  short *psVar8;
  undefined8 *puVar9;
  undefined8 uVar10;
  undefined8 *puVar11;
  longlong lVar12;
  short ****ppppsVar13;
  ulonglong uVar14;
  ulonglong uVar15;
  undefined1 auStack_108 [32];
  undefined8 uStack_e8;
  short sStack_e0;
  undefined6 uStack_de;
  ulonglong uStack_d0;
  ulonglong uStack_c8;
  short ***apppsStack_c0 [2];
  ulonglong uStack_b0;
  ulonglong uStack_a8;
  undefined2 uStack_a0;
  undefined6 uStack_9e;
  undefined8 uStack_90;
  ulonglong uStack_88;
  undefined1 uStack_80;
  undefined7 uStack_7f;
  undefined8 uStack_70;
  ulonglong uStack_68;
  undefined8 auStack_60 [3];
  ulonglong uStack_48;
  ulonglong uStack_40;
  
  uStack_e8 = 0xfffffffffffffffe;
  uStack_40 = _DAT_1808559e0 ^ (ulonglong)auStack_108;
  uStack_88 = 7;
  uStack_90 = 0;
  uStack_a0 = 0;
  FUN_180582c10(&uStack_a0,&UNK_1807c92c0,0);
  do {
    do {
      if ((*(byte *)((longlong)*(int *)(*param_2 + 4) + 0x10 + (longlong)param_2) & 6) != 0) {
code_r0x0001806a6bd6:
        if (7 < uStack_88) {
          __3_YAXPEAX_Z(CONCAT62(uStack_9e,uStack_a0));
        }
        FUN_180745b60(uStack_40 ^ (ulonglong)auStack_108);
        return;
      }
      FUN_180582c10(&uStack_a0,&UNK_1807c92c0,0);
      _widen___basic_ios__WU__char_traits__W_std___std__QEBA_WD_Z
                ((longlong)*(int *)(*param_2 + 4) + (longlong)param_2,10);
      FUN_1806a83c0(param_2,&uStack_a0);
      lVar3 = FUN_1806a6d20(&uStack_a0,0x23);
    } while ((lVar3 == 0) || (lVar3 = FUN_1806a6d20(&uStack_a0,0x3d), lVar3 == -1));
    FUN_1805818d0(&uStack_a0,apppsStack_c0,0,lVar3);
    if (uStack_b0 != 0) {
      ppppsVar6 = apppsStack_c0;
      if (7 < uStack_a8) {
        ppppsVar6 = (short ****)apppsStack_c0[0];
      }
      ppppsVar13 = apppsStack_c0;
      if (7 < uStack_a8) {
        ppppsVar13 = (short ****)apppsStack_c0[0];
      }
      for (; ppppsVar13 < (short ****)((longlong)ppppsVar6 + uStack_b0 * 2);
          ppppsVar13 = (short ****)((longlong)ppppsVar13 + 2)) {
        lVar12 = 4;
        psVar4 = (short *)&UNK_1807ebe50;
        while (*psVar4 != *(short *)ppppsVar13) {
          psVar4 = psVar4 + 1;
          lVar12 = lVar12 + -1;
          if (lVar12 == 0) {
            ppppsVar6 = apppsStack_c0;
            if (7 < uStack_a8) {
              ppppsVar6 = (short ****)apppsStack_c0[0];
            }
            uVar14 = (longlong)ppppsVar13 - (longlong)ppppsVar6 >> 1;
            goto code_r0x0001806a6816;
          }
        }
      }
    }
    uVar14 = 0xffffffffffffffff;
code_r0x0001806a6816:
    if (uVar14 < uStack_b0) {
      if (uVar14 != 0) {
        ppppsVar6 = apppsStack_c0;
        if (7 < uStack_a8) {
          ppppsVar6 = (short ****)apppsStack_c0[0];
        }
        uVar15 = uStack_b0 - uVar14;
        if (uVar15 != 0) {
          memmove(ppppsVar6,(short *)((longlong)ppppsVar6 + uVar14 * 2),uVar15 * 2);
        }
        uStack_b0 = uVar15;
        ppppsVar6 = apppsStack_c0;
        if (7 < uStack_a8) {
          ppppsVar6 = (short ****)apppsStack_c0[0];
        }
        *(short *)((longlong)ppppsVar6 + uVar15 * 2) = 0;
      }
    }
    else {
      uStack_b0 = 0;
      ppppsVar6 = apppsStack_c0;
      if (7 < uStack_a8) {
        ppppsVar6 = (short ****)apppsStack_c0[0];
      }
      *(short *)ppppsVar6 = 0;
    }
    uVar1 = uStack_a8;
    uVar15 = uStack_b0;
    pppsVar2 = apppsStack_c0[0];
    if (uVar14 != 0xffffffffffffffff) {
      if (uStack_b0 != 0) {
        ppppsVar6 = apppsStack_c0;
        if (7 < uStack_a8) {
          ppppsVar6 = (short ****)apppsStack_c0[0];
        }
        psVar4 = (short *)((longlong)ppppsVar6 + (uStack_b0 - 1) * 2);
        while( true ) {
          lVar12 = 4;
          psVar5 = (short *)&UNK_1807ebe50;
          while (*psVar5 != *psVar4) {
            psVar5 = psVar5 + 1;
            lVar12 = lVar12 + -1;
            if (lVar12 == 0) {
              ppppsVar6 = apppsStack_c0;
              if (7 < uVar1) {
                ppppsVar6 = (short ****)pppsVar2;
              }
              lVar12 = (longlong)psVar4 - (longlong)ppppsVar6 >> 1;
              goto code_r0x0001806a68fc;
            }
          }
          psVar5 = (short *)func_0x0001805818c0();
          if (psVar4 == psVar5) break;
          psVar4 = psVar4 + -1;
        }
      }
      lVar12 = -1;
code_r0x0001806a68fc:
      uVar14 = lVar12 + 1;
      if (uVar14 <= uVar15) {
        ppppsVar6 = apppsStack_c0;
        if (7 < uVar1) {
          ppppsVar6 = (short ****)pppsVar2;
        }
        uStack_b0 = uVar14;
        *(short *)((longlong)ppppsVar6 + uVar14 * 2) = 0;
        goto code_r0x0001806a691e;
      }
      __Xout_of_range_std__YAXPEBD_Z(&UNK_1807c5858);
code_r0x0001806a6bc8:
      __Xout_of_range_std__YAXPEBD_Z(&UNK_1807c5858);
      goto code_r0x0001806a6bd6;
    }
code_r0x0001806a691e:
    FUN_1805818d0(&uStack_a0,&sStack_e0,lVar3 + 1,0xffffffffffffffff);
    psVar4 = (short *)CONCAT62(uStack_de,sStack_e0);
    if (uStack_d0 != 0) {
      psVar5 = &sStack_e0;
      if (7 < uStack_c8) {
        psVar5 = psVar4;
      }
      psVar8 = &sStack_e0;
      if (7 < uStack_c8) {
        psVar8 = psVar4;
      }
      for (; psVar8 < psVar5 + uStack_d0; psVar8 = psVar8 + 1) {
        lVar3 = 4;
        psVar7 = (short *)&UNK_1807ebe50;
        while (*psVar7 != *psVar8) {
          psVar7 = psVar7 + 1;
          lVar3 = lVar3 + -1;
          if (lVar3 == 0) {
            psVar5 = &sStack_e0;
            if (7 < uStack_c8) {
              psVar5 = psVar4;
            }
            uVar14 = (longlong)psVar8 - (longlong)psVar5 >> 1;
            goto code_r0x0001806a69a4;
          }
        }
      }
    }
    uVar14 = 0xffffffffffffffff;
code_r0x0001806a69a4:
    if (uVar14 < uStack_d0) {
      if (uVar14 != 0) {
        psVar5 = &sStack_e0;
        if (7 < uStack_c8) {
          psVar5 = psVar4;
        }
        uVar15 = uStack_d0 - uVar14;
        if (uVar15 != 0) {
          memmove(psVar5,psVar5 + uVar14);
          psVar4 = (short *)CONCAT62(uStack_de,sStack_e0);
        }
        uStack_d0 = uVar15;
        psVar5 = &sStack_e0;
        if (7 < uStack_c8) {
          psVar5 = psVar4;
        }
        psVar5[uVar15] = 0;
        psVar4 = (short *)CONCAT62(uStack_de,sStack_e0);
      }
    }
    else {
      uStack_d0 = 0;
      psVar5 = &sStack_e0;
      if (7 < uStack_c8) {
        psVar5 = psVar4;
      }
      *psVar5 = 0;
      psVar4 = (short *)CONCAT62(uStack_de,sStack_e0);
    }
    uVar1 = uStack_c8;
    uVar15 = uStack_d0;
    if (uVar14 != 0xffffffffffffffff) {
      if (uStack_d0 != 0) {
        psVar5 = &sStack_e0;
        if (7 < uStack_c8) {
          psVar5 = psVar4;
        }
        psVar5 = psVar5 + (uStack_d0 - 1);
        while( true ) {
          lVar3 = 4;
          psVar8 = (short *)&UNK_1807ebe50;
          while (*psVar8 != *psVar5) {
            psVar8 = psVar8 + 1;
            lVar3 = lVar3 + -1;
            if (lVar3 == 0) {
              psVar8 = &sStack_e0;
              if (7 < uVar1) {
                psVar8 = psVar4;
              }
              lVar3 = (longlong)psVar5 - (longlong)psVar8 >> 1;
              goto code_r0x0001806a6aae;
            }
          }
          psVar8 = (short *)func_0x0001805818c0(&sStack_e0);
          if (psVar5 == psVar8) break;
          psVar5 = psVar5 + -1;
        }
      }
      lVar3 = -1;
code_r0x0001806a6aae:
      uVar14 = lVar3 + 1;
      if (uVar15 < uVar14) goto code_r0x0001806a6bc8;
      psVar5 = &sStack_e0;
      if (7 < uVar1) {
        psVar5 = psVar4;
      }
      uStack_d0 = uVar14;
      psVar5[uVar14] = 0;
      psVar4 = (short *)CONCAT62(uStack_de,sStack_e0);
    }
    psVar5 = &sStack_e0;
    if (7 < uStack_c8) {
      psVar5 = psVar4;
    }
    puVar9 = (undefined8 *)FUN_1806ab720(auStack_60,psVar5);
    ppppsVar6 = apppsStack_c0;
    if (7 < uStack_a8) {
      ppppsVar6 = (short ****)apppsStack_c0[0];
    }
    uVar10 = FUN_1806ab720(&uStack_80,ppppsVar6);
    puVar11 = (undefined8 *)FUN_1806a6e10(param_1 + 8,uVar10);
    if (puVar11 != puVar9) {
      if (0xf < (ulonglong)puVar11[3]) {
        __3_YAXPEAX_Z(*puVar11);
      }
      puVar11[3] = 0xf;
      puVar11[2] = 0;
      *(undefined1 *)puVar11 = 0;
      FUN_180581c90(puVar11,puVar9);
    }
    if (0xf < uStack_68) {
      __3_YAXPEAX_Z(CONCAT71(uStack_7f,uStack_80));
    }
    uStack_68 = 0xf;
    uStack_70 = 0;
    uStack_80 = 0;
    if (0xf < uStack_48) {
      __3_YAXPEAX_Z(auStack_60[0]);
    }
    if (7 < uStack_c8) {
      __3_YAXPEAX_Z(CONCAT62(uStack_de,sStack_e0));
    }
    uStack_c8 = 7;
    uStack_d0 = 0;
    sStack_e0 = 0;
    if (7 < uStack_a8) {
      __3_YAXPEAX_Z(apppsStack_c0[0]);
    }
  } while( true );
}

