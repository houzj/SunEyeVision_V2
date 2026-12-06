
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1805e8db0(longlong param_1,longlong *param_2)

{
  int *piVar1;
  longlong *plVar2;
  ulonglong uVar3;
  longlong lVar4;
  char cVar5;
  int iVar6;
  uint uVar7;
  undefined8 uVar8;
  int *piVar9;
  code *pcVar10;
  longlong *plVar11;
  undefined8 *puVar12;
  undefined8 *puVar13;
  undefined8 *puVar14;
  undefined8 *puVar15;
  longlong *plVar16;
  undefined1 *puVar17;
  ulonglong uVar18;
  undefined8 *puVar19;
  undefined8 *puVar20;
  bool bVar21;
  undefined1 auStack_338 [32];
  int *piStack_318;
  longlong *plStack_310;
  int iStack_308;
  undefined8 *puStack_300;
  undefined8 *puStack_2f8;
  undefined8 uStack_2f0;
  int iStack_2e8;
  int iStack_2e4;
  int iStack_2e0;
  int *piStack_2d8;
  int iStack_2d0;
  int iStack_2cc;
  longlong lStack_2c8;
  undefined8 uStack_2c0;
  longlong *plStack_2b8;
  undefined8 uStack_2b0;
  undefined1 uStack_2a8;
  undefined7 uStack_2a7;
  undefined8 uStack_298;
  ulonglong uStack_290;
  undefined8 auStack_288 [3];
  ulonglong uStack_270;
  undefined8 auStack_268 [3];
  ulonglong uStack_250;
  undefined1 uStack_248;
  undefined1 auStack_247 [511];
  ulonglong uStack_48;
  
  uStack_2b0 = 0xfffffffffffffffe;
  uStack_48 = _DAT_1808559e0 ^ (ulonglong)auStack_338;
  LOCK();
  *(int *)(param_1 + 0x7d420) = *(int *)(param_1 + 0x7d420) + 1;
  UNLOCK();
  uStack_290 = 0xf;
  uStack_298 = 0;
  uStack_2a8 = 0;
  lStack_2c8 = param_1;
  plStack_2b8 = param_2;
  FUN_180577de0(&uStack_2a8,&UNK_1807c90ad,0);
  iVar6 = FUN_18067ce60();
  if (iVar6 != 0) {
    cVar5 = FUN_18057a5b0(4);
    if (cVar5 != '\0') {
      uVar8 = FUN_18057a310();
      plStack_310 = (longlong *)&UNK_1807d9a88;
      piStack_318 = (int *)CONCAT44(piStack_318._4_4_,0x19c6);
      FUN_18057a4b0(uVar8,4,&UNK_1807cc748,&UNK_1807d9b78);
    }
    goto code_r0x0001805e98ad;
  }
  piVar9 = (int *)FUN_180746068(0x16a84,0x180878bb9);
  piStack_2d8 = piVar9;
  if (piVar9 == (int *)0x0) {
    cVar5 = FUN_18057a5b0(4);
    if (cVar5 != '\0') {
      uVar8 = FUN_18057a310();
      plStack_310 = (longlong *)&UNK_1807d9b60;
      piStack_318 = (int *)CONCAT44(piStack_318._4_4_,0x19ca);
      FUN_18057a4b0(uVar8,4,&UNK_1807cc748,&UNK_1807d9b78);
    }
    goto code_r0x0001805e98ad;
  }
  uStack_248 = 0;
  func_0x000180746610(auStack_247,0,0x1ff);
  uStack_2c0 = 0x200;
  puStack_300 = (undefined8 *)0x0;
  puStack_2f8 = (undefined8 *)0x0;
  uStack_2f0 = 0;
  plVar11 = *(longlong **)*param_2;
  *piVar9 = 0;
  puVar19 = (undefined8 *)0x0;
  puVar20 = (undefined8 *)0x0;
  puVar15 = puVar20;
  if (plVar11 == (longlong *)*param_2) {
code_r0x0001805e9501:
    uVar8 = uStack_298;
    if (*piVar9 == 0) {
code_r0x0001805e970e:
      puVar15 = puVar20;
      if (puVar20 != (undefined8 *)0x0) {
        for (; puVar15 != puVar19; puVar15 = puVar15 + 4) {
          if (0xf < (ulonglong)puVar15[3]) {
            __3_YAXPEAX_Z(*puVar15);
          }
          puVar15[3] = 0xf;
          puVar15[2] = 0;
          *(undefined1 *)puVar15 = 0;
        }
        goto code_r0x0001805e974c;
      }
    }
    else {
      puVar17 = &uStack_2a8;
      if (0xf < uStack_290) {
        puVar17 = (undefined1 *)CONCAT71(uStack_2a7,uStack_2a8);
      }
      pcVar10 = *(code **)(param_1 + 0x7d518);
      if (pcVar10 == (code *)0x0) {
        if (*(longlong *)(param_1 + 0x7d510) != 0) {
          pcVar10 = (code *)GetProcAddress(*(longlong *)(param_1 + 0x7d510),&UNK_1807e3ba8);
        }
        *(code **)(param_1 + 0x7d518) = pcVar10;
        if (pcVar10 != (code *)0x0) goto code_r0x0001805e961a;
        cVar5 = FUN_18057a5b0(4);
        if (cVar5 != '\0') {
          plVar11 = (longlong *)FUN_18063bb80(auStack_288);
          if (0xf < (ulonglong)plVar11[3]) {
            plVar11 = (longlong *)*plVar11;
          }
          if ((uRam00000001808793b0 & 1) == 0) {
            uRam00000001808793b0 = uRam00000001808793b0 | 1;
            uRam0000000180879360 = 1;
            lRam0000000180879368 = 0;
            plRam0000000180879370 = (longlong *)0x0;
            uRam0000000180879378 = 0;
            uRam0000000180879380 = 0;
            uRam0000000180879388 = 0;
            uRam0000000180879390 = 0;
            uRam0000000180879398 = 0;
            uRam00000001808793a0 = 0;
            FUN_180745c88(&UNK_18075e4e0);
          }
          piStack_318 = (int *)CONCAT44(piStack_318._4_4_,99);
          plStack_310 = plVar11;
          FUN_18057a4b0(0x180879360,4,&UNK_1807e3b88,&UNK_1807e3bc8);
          if (0xf < uStack_270) {
            __3_YAXPEAX_Z(auStack_288[0]);
          }
        }
        iVar6 = -0x1ffffff6;
      }
      else {
code_r0x0001805e961a:
        piStack_318 = piVar9;
        iVar6 = (*pcVar10)(puVar17,uVar8,&uStack_248,&uStack_2c0);
        if (iVar6 == 0) goto code_r0x0001805e970e;
      }
      cVar5 = FUN_18057a5b0(4);
      if (cVar5 != '\0') {
        if ((uRam00000001808793b0 & 1) == 0) {
          uRam00000001808793b0 = uRam00000001808793b0 | 1;
          uRam0000000180879360 = 1;
          lRam0000000180879368 = 0;
          plRam0000000180879370 = (longlong *)0x0;
          uRam0000000180879378 = 0;
          uRam0000000180879380 = 0;
          uRam0000000180879388 = 0;
          uRam0000000180879390 = 0;
          uRam0000000180879398 = 0;
          uRam00000001808793a0 = 0;
          FUN_180745c88(&UNK_18075e4e0);
        }
        plStack_310 = (longlong *)CONCAT44(plStack_310._4_4_,iVar6);
        piStack_318 = (int *)CONCAT44(piStack_318._4_4_,0x1a3a);
        FUN_18057a4b0(0x180879360,4,&UNK_1807d9bd8,&UNK_1807d9b78);
      }
      puVar15 = puVar20;
      if (puVar20 != (undefined8 *)0x0) {
        for (; puVar15 != puVar19; puVar15 = puVar15 + 4) {
          if (0xf < (ulonglong)puVar15[3]) {
            __3_YAXPEAX_Z(*puVar15);
          }
          puVar15[3] = 0xf;
          puVar15[2] = 0;
          *(undefined1 *)puVar15 = 0;
        }
code_r0x0001805e974c:
        __3_YAXPEAX_Z(puVar20);
      }
    }
  }
  else {
    do {
      for (; puVar20 != puVar19; puVar20 = puVar20 + 4) {
        if (0xf < (ulonglong)puVar20[3]) {
          __3_YAXPEAX_Z(*puVar20);
        }
        puVar20[3] = 0xf;
        puVar20[2] = 0;
        *(undefined1 *)puVar20 = 0;
      }
      puStack_2f8 = puVar15;
      iStack_2e4 = FUN_18058cf50(plVar11 + 2,&UNK_1807cd240,&puStack_300);
      puVar19 = puStack_2f8;
      puVar20 = puStack_300;
      if ((iStack_2e4 != 0) || ((ulonglong)((longlong)puStack_2f8 - (longlong)puStack_300 >> 5) < 8)
         ) {
        if ((uRam00000001808793b0 & 1) == 0) {
          uRam00000001808793b0 = uRam00000001808793b0 | 1;
          uRam0000000180879360 = 1;
          lRam0000000180879368 = 0;
          plRam0000000180879370 = (longlong *)0x0;
          uRam0000000180879378 = 0;
          uRam0000000180879380 = 0;
          uRam0000000180879388 = 0;
          uRam0000000180879390 = 0;
          uRam0000000180879398 = 0;
          uRam00000001808793a0 = 0;
          FUN_180745c88(&UNK_18075e4e0);
        }
        plVar16 = plRam0000000180879370;
        lVar4 = lRam0000000180879368;
        if (plRam0000000180879370 != (longlong *)0x0) {
          LOCK();
          *(int *)(plRam0000000180879370 + 1) = (int)plRam0000000180879370[1] + 1;
          UNLOCK();
          puVar19 = puStack_2f8;
          puVar20 = puStack_300;
        }
        if (lVar4 == 0) {
          if (plVar16 != (longlong *)0x0) {
            LOCK();
            plVar11 = plVar16 + 1;
            *(int *)plVar11 = (int)*plVar11 + -1;
            UNLOCK();
            puVar19 = puStack_2f8;
            puVar20 = puStack_300;
            if ((int)*plVar11 == 0) {
              (**(code **)*plVar16)(plVar16);
              LOCK();
              piVar1 = (int *)((longlong)plVar16 + 0xc);
              *piVar1 = *piVar1 + -1;
              UNLOCK();
              puVar19 = puStack_2f8;
              puVar20 = puStack_300;
              if (*piVar1 == 0) {
                (**(code **)(*plVar16 + 8))(plVar16);
                puVar19 = puStack_2f8;
                puVar20 = puStack_300;
              }
            }
          }
        }
        else {
          iVar6 = *(int *)(lVar4 + 0x40);
          if (plVar16 != (longlong *)0x0) {
            LOCK();
            plVar2 = plVar16 + 1;
            *(int *)plVar2 = (int)*plVar2 + -1;
            UNLOCK();
            if ((int)*plVar2 == 0) {
              (**(code **)*plVar16)(plVar16);
              LOCK();
              piVar1 = (int *)((longlong)plVar16 + 0xc);
              *piVar1 = *piVar1 + -1;
              UNLOCK();
              if (*piVar1 == 0) {
                (**(code **)(*plVar16 + 8))(plVar16);
              }
            }
          }
          puVar19 = puStack_2f8;
          puVar20 = puStack_300;
          if (iVar6 < 5) {
            plVar16 = plVar11 + 2;
            if (0xf < (ulonglong)plVar11[5]) {
              plVar16 = (longlong *)*plVar16;
            }
            if ((uRam00000001808793b0 & 1) == 0) {
              uRam00000001808793b0 = uRam00000001808793b0 | 1;
              uRam0000000180879360 = 1;
              lRam0000000180879368 = 0;
              plRam0000000180879370 = (longlong *)0x0;
              uRam0000000180879378 = 0;
              uRam0000000180879380 = 0;
              uRam0000000180879388 = 0;
              uRam0000000180879390 = 0;
              uRam0000000180879398 = 0;
              uRam00000001808793a0 = 0;
              FUN_180745c88(&UNK_18075e4e0);
            }
            piStack_318 = (int *)CONCAT44(piStack_318._4_4_,0x19dc);
            plStack_310 = plVar16;
            FUN_18057a4b0(0x180879360,4,&UNK_1807d9b28,&UNK_1807d9b78);
            puVar19 = puStack_2f8;
            puVar20 = puStack_300;
          }
        }
        goto code_r0x0001805e94b5;
      }
      puVar15 = puStack_300;
      if (0xf < (ulonglong)puStack_300[3]) {
        puVar15 = (undefined8 *)*puStack_300;
      }
      iStack_2e0 = atoi(puVar15);
      puVar15 = puVar20 + 4;
      puVar12 = puVar20 + 8;
      if (0xf < (ulonglong)puVar20[0xb]) {
        puVar12 = (undefined8 *)*puVar12;
      }
      iStack_308 = atoi(puVar12);
      puVar12 = puVar20 + 0xc;
      puVar13 = puVar20 + 0x10;
      if (0xf < (ulonglong)puVar20[0x13]) {
        puVar13 = (undefined8 *)*puVar13;
      }
      iStack_2cc = atoi(puVar13);
      puVar13 = puVar20 + 0x14;
      if (0xf < (ulonglong)puVar20[0x17]) {
        puVar13 = (undefined8 *)*puVar13;
      }
      iStack_2d0 = atoi(puVar13);
      puVar13 = puVar20 + 0x18;
      puVar14 = puVar20 + 0x1c;
      if (0xf < (ulonglong)puVar20[0x1f]) {
        puVar14 = (undefined8 *)*puVar14;
      }
      iStack_2e8 = atoi(puVar14);
      bVar21 = iStack_308 == 990000;
      piStack_2d8[(longlong)*piStack_2d8 * 0xb5 + 1] = iStack_2e0;
      if (0xf < (ulonglong)puVar20[7]) {
        puVar15 = (undefined8 *)*puVar15;
      }
      _snprintf(piStack_2d8 + (longlong)*piStack_2d8 * 0xb5 + 2,0x7f,&UNK_1807cb88c,puVar15);
      piVar9 = piStack_2d8 + (longlong)*piStack_2d8 * 0xb5 + 0x32;
      if (bVar21) {
        *piVar9 = 2;
      }
      else {
        if (iStack_2cc == 1) {
          *piVar9 = 1;
          puVar13 = puVar12;
          if (0xf < (ulonglong)puVar20[0xf]) {
            puVar13 = (undefined8 *)*puVar12;
          }
          piVar9 = piVar9 + 1;
          uVar8 = 0xff;
        }
        else {
          *piVar9 = 3;
          piVar9[0x33] = iStack_308;
          if (0xf < (ulonglong)puVar20[0xf]) {
            puVar12 = (undefined8 *)*puVar12;
          }
          _snprintf(piVar9 + 0x34,0x7f,&UNK_1807cb88c,puVar12);
          if (iStack_2e8 == 1) {
            uVar3 = puVar20[0x1a];
            puVar15 = puVar13;
            if (0xf < (ulonglong)puVar20[0x1b]) {
              puVar15 = (undefined8 *)*puVar13;
            }
            uVar18 = 3;
            if (uVar3 < 3) {
              uVar18 = uVar3;
            }
            if (uVar18 == 0) {
              uVar7 = 0;
            }
            else {
              uVar7 = func_0x00018074660a(puVar15,&UNK_1807d9b24);
            }
            if (uVar7 == 0) {
              if (2 < uVar3) {
                uVar7 = (uint)(uVar3 != 3);
                goto code_r0x0001805e9184;
              }
            }
            else {
code_r0x0001805e9184:
              if (uVar7 == 0) {
                piVar9[1] = 1;
                goto code_r0x0001805e91e2;
              }
            }
            piVar9[1] = 2;
            if (0xf < (ulonglong)puVar20[0x1b]) {
              puVar13 = (undefined8 *)*puVar13;
            }
            iVar6 = atoi(puVar13);
            piVar9[2] = iVar6;
            goto code_r0x0001805e91e2;
          }
          piVar9[1] = 3;
          piVar9[2] = iStack_2d0;
          if (0xf < (ulonglong)puVar20[0x1b]) {
            puVar13 = (undefined8 *)*puVar13;
          }
          piVar9 = piVar9 + 3;
          uVar8 = 0x7f;
        }
        _snprintf(piVar9,uVar8,&UNK_1807cb88c,puVar13);
      }
code_r0x0001805e91e2:
      uVar8 = uStack_298;
      param_1 = lStack_2c8;
      piVar9 = piStack_2d8;
      *piStack_2d8 = *piStack_2d8 + 1;
      iVar6 = iStack_2e4;
      if (*piStack_2d8 == 0x80) {
        puVar17 = &uStack_2a8;
        if (0xf < uStack_290) {
          puVar17 = (undefined1 *)CONCAT71(uStack_2a7,uStack_2a8);
        }
        pcVar10 = *(code **)(lStack_2c8 + 0x7d518);
        if (pcVar10 == (code *)0x0) {
          if (*(longlong *)(lStack_2c8 + 0x7d510) != 0) {
            pcVar10 = (code *)GetProcAddress(*(longlong *)(lStack_2c8 + 0x7d510),&UNK_1807e3ba8);
          }
          *(code **)(param_1 + 0x7d518) = pcVar10;
          if (pcVar10 != (code *)0x0) goto code_r0x0001805e923e;
          cVar5 = FUN_18057a5b0(4);
          if (cVar5 != '\0') {
            plStack_310 = (longlong *)FUN_18063bb80(auStack_268);
            if (0xf < (ulonglong)plStack_310[3]) {
              plStack_310 = (longlong *)*plStack_310;
            }
            uVar8 = FUN_18057a310();
            piStack_318 = (int *)CONCAT44(piStack_318._4_4_,99);
            FUN_18057a4b0(uVar8,4,&UNK_1807e3b88,&UNK_1807e3bc8);
            if (0xf < uStack_250) {
              __3_YAXPEAX_Z(auStack_268[0]);
            }
          }
          iVar6 = -0x1ffffff6;
          *piVar9 = 0;
        }
        else {
code_r0x0001805e923e:
          piStack_318 = piVar9;
          iVar6 = (*pcVar10)(puVar17,uVar8,&uStack_248,&uStack_2c0);
          *piVar9 = 0;
          if (iVar6 == 0) goto code_r0x0001805e926b;
        }
        cVar5 = FUN_18057a5b0(4);
        if (cVar5 != '\0') {
          uVar8 = FUN_18057a310();
          plStack_310 = (longlong *)CONCAT44(plStack_310._4_4_,iVar6);
          piStack_318 = (int *)CONCAT44(piStack_318._4_4_,0x1a29);
          FUN_18057a4b0(uVar8,4,&UNK_1807d9bd8,&UNK_1807d9b78);
        }
        break;
      }
code_r0x0001805e926b:
      plVar11 = (longlong *)*plVar11;
      puVar15 = puVar20;
    } while (plVar11 != (longlong *)*plStack_2b8);
    if (iVar6 == 0) goto code_r0x0001805e9501;
code_r0x0001805e94b5:
    puVar15 = puVar20;
    if (puVar20 != (undefined8 *)0x0) {
      for (; puVar15 != puVar19; puVar15 = puVar15 + 4) {
        if (0xf < (ulonglong)puVar15[3]) {
          __3_YAXPEAX_Z(*puVar15);
        }
        puVar15[3] = 0xf;
        puVar15[2] = 0;
        *(undefined1 *)puVar15 = 0;
      }
      goto code_r0x0001805e974c;
    }
  }
  __3_YAXPEAX_Z(piVar9);
  if ((uRam00000001808793b0 & 1) == 0) {
    uRam00000001808793b0 = uRam00000001808793b0 | 1;
    uRam0000000180879360 = 1;
    lRam0000000180879368 = 0;
    plRam0000000180879370 = (longlong *)0x0;
    uRam0000000180879378 = 0;
    uRam0000000180879380 = 0;
    uRam0000000180879388 = 0;
    uRam0000000180879390 = 0;
    uRam0000000180879398 = 0;
    uRam00000001808793a0 = 0;
    FUN_180745c88(&UNK_18075e4e0);
  }
  plVar11 = plRam0000000180879370;
  lVar4 = lRam0000000180879368;
  if (plRam0000000180879370 != (longlong *)0x0) {
    LOCK();
    *(int *)(plRam0000000180879370 + 1) = (int)plRam0000000180879370[1] + 1;
    UNLOCK();
  }
  if (lVar4 == 0) {
    if (plVar11 != (longlong *)0x0) {
      LOCK();
      plVar16 = plVar11 + 1;
      *(int *)plVar16 = (int)*plVar16 + -1;
      UNLOCK();
      if ((int)*plVar16 == 0) {
        (**(code **)*plVar11)(plVar11);
        LOCK();
        piVar9 = (int *)((longlong)plVar11 + 0xc);
        *piVar9 = *piVar9 + -1;
        UNLOCK();
        if (*piVar9 == 0) {
          (**(code **)(*plVar11 + 8))(plVar11);
        }
      }
    }
  }
  else {
    iVar6 = *(int *)(lVar4 + 0x40);
    if (plVar11 != (longlong *)0x0) {
      LOCK();
      plVar16 = plVar11 + 1;
      *(int *)plVar16 = (int)*plVar16 + -1;
      UNLOCK();
      if ((int)*plVar16 == 0) {
        (**(code **)*plVar11)(plVar11);
        LOCK();
        piVar9 = (int *)((longlong)plVar11 + 0xc);
        *piVar9 = *piVar9 + -1;
        UNLOCK();
        if (*piVar9 == 0) {
          (**(code **)(*plVar11 + 8))(plVar11);
        }
      }
    }
    if (iVar6 < 1) {
      if ((uRam00000001808793b0 & 1) == 0) {
        uRam00000001808793b0 = uRam00000001808793b0 | 1;
        uRam0000000180879360 = 1;
        lRam0000000180879368 = 0;
        plRam0000000180879370 = (longlong *)0x0;
        uRam0000000180879378 = 0;
        uRam0000000180879380 = 0;
        uRam0000000180879388 = 0;
        uRam0000000180879390 = 0;
        uRam0000000180879398 = 0;
        uRam00000001808793a0 = 0;
        FUN_180745c88(&UNK_18075e4e0);
      }
      piStack_318 = (int *)CONCAT44(piStack_318._4_4_,0x1a44);
      FUN_18057a4b0(0x180879360,0,&UNK_1807d9bb0,&UNK_1807d9b78);
    }
  }
code_r0x0001805e98ad:
  if (0xf < uStack_290) {
    __3_YAXPEAX_Z(CONCAT71(uStack_2a7,uStack_2a8));
  }
  FUN_180745b60(uStack_48 ^ (ulonglong)auStack_338);
  return;
}

