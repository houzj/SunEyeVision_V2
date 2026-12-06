
undefined8 FUN_1805bfb20(undefined8 param_1,longlong *param_2,longlong *param_3,longlong *param_4)

{
  longlong *plVar1;
  int *piVar2;
  int iVar3;
  code *pcVar4;
  longlong *plVar5;
  char cVar6;
  undefined8 *puVar7;
  undefined8 *puVar8;
  undefined8 *puVar9;
  undefined8 *puVar10;
  undefined8 **ppuVar11;
  longlong lVar12;
  undefined8 *puVar13;
  undefined8 *puVar14;
  longlong *plVar15;
  undefined8 uVar16;
  longlong *plVar17;
  bool bVar18;
  undefined4 extraout_XMM0_Da;
  int iStackX_8;
  undefined4 uStackX_c;
  longlong *plStackX_10;
  longlong in_stack_ffffffffffffff48;
  undefined4 uVar19;
  undefined8 *puStack_a8;
  longlong lStack_a0;
  undefined8 *puStack_98;
  longlong lStack_90;
  undefined8 *puStack_88;
  undefined8 *puStack_80;
  int *piStack_78;
  undefined8 *puStack_70;
  undefined8 *puStack_68;
  undefined8 *puStack_60;
  undefined8 *puStack_58;
  undefined8 *puStack_50;
  undefined8 uStack_48;
  
  uStack_48 = 0xfffffffffffffffe;
  uVar16 = 0;
  uStackX_c = (undefined4)((ulonglong)param_1 >> 0x20);
  iStackX_8 = -1;
  plVar17 = *(longlong **)*param_2;
  bVar18 = plVar17 == (longlong *)*param_2;
  plStackX_10 = param_2;
  do {
    if (bVar18) {
      return uVar16;
    }
    puVar8 = (undefined8 *)*param_3;
    puVar14 = puVar8;
    if (*(char *)((longlong)puVar8[1] + 0x19) == '\0') {
      puVar7 = (undefined8 *)puVar8[1];
      do {
        if (*(int *)(puVar7 + 4) < (int)plVar17[4]) {
          puVar9 = (undefined8 *)puVar7[2];
        }
        else {
          puVar9 = (undefined8 *)*puVar7;
          puVar14 = puVar7;
        }
        puVar7 = puVar9;
      } while (*(char *)((longlong)puVar9 + 0x19) == '\0');
    }
    if ((puVar14 == puVar8) || ((int)plVar17[4] < *(int *)(puVar14 + 4))) {
      puStack_58 = puVar8;
      ppuVar11 = &puStack_58;
    }
    else {
      puStack_50 = puVar14;
      ppuVar11 = &puStack_50;
    }
    if (*ppuVar11 == puVar8) {
      cVar6 = FUN_18057a5b0(4);
      uVar19 = (undefined4)((ulonglong)in_stack_ffffffffffffff48 >> 0x20);
      if (cVar6 != '\0') {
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
        in_stack_ffffffffffffff48 = CONCAT44(uVar19,0x1f);
        FUN_18057a4b0(0x180879360,4,&UNK_1807d1588,&UNK_1807d1560,in_stack_ffffffffffffff48,
                      (int)plVar17[4]);
      }
      uVar16 = 0xe0000302;
    }
    else {
      iStackX_8 = *(int *)(*ppuVar11 + 5);
      lStack_a0 = 0;
      puVar8 = (undefined8 *)FUN_1805a18b0(iStackX_8,0,0);
      puStack_98 = (undefined8 *)0x0;
      lStack_90 = 0;
      puStack_a8 = puVar8;
      puStack_98 = (undefined8 *)FUN_1805a18b0(extraout_XMM0_Da,0);
      plVar15 = *(longlong **)plVar17[5];
      if (plVar15 != (longlong *)plVar17[5]) {
        do {
          puVar14 = (undefined8 *)*param_3;
          puVar7 = puVar14;
          if (*(char *)((longlong)puVar14[1] + 0x19) == '\0') {
            puVar9 = (undefined8 *)puVar14[1];
            do {
              if (*(int *)(puVar9 + 4) < (int)plVar15[2]) {
                puVar10 = (undefined8 *)puVar9[2];
              }
              else {
                puVar10 = (undefined8 *)*puVar9;
                puVar7 = puVar9;
              }
              puVar9 = puVar10;
            } while (*(char *)((longlong)puVar10 + 0x19) == '\0');
          }
          if ((puVar7 == puVar14) || ((int)plVar15[2] < *(int *)(puVar7 + 4))) {
            puStack_70 = puVar14;
            ppuVar11 = &puStack_70;
          }
          else {
            puStack_60 = puVar7;
            ppuVar11 = &puStack_60;
          }
          if (*ppuVar11 == puVar14) {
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
            plVar5 = plRam0000000180879370;
            lVar12 = lRam0000000180879368;
            if (plRam0000000180879370 != (longlong *)0x0) {
              LOCK();
              *(int *)(plRam0000000180879370 + 1) = (int)plRam0000000180879370[1] + 1;
              UNLOCK();
              puVar8 = puStack_a8;
            }
            if (lVar12 == 0) {
              if (plVar5 != (longlong *)0x0) {
                LOCK();
                plVar1 = plVar5 + 1;
                *(int *)plVar1 = (int)*plVar1 + -1;
                UNLOCK();
                puVar8 = puStack_a8;
                if ((int)*plVar1 == 0) {
                  (**(code **)*plVar5)(plVar5);
                  LOCK();
                  piVar2 = (int *)((longlong)plVar5 + 0xc);
                  *piVar2 = *piVar2 + -1;
                  UNLOCK();
                  puVar8 = puStack_a8;
                  if (*piVar2 == 0) {
                    (**(code **)(*plVar5 + 8))(plVar5);
                    puVar8 = puStack_a8;
                  }
                }
              }
            }
            else {
              iVar3 = *(int *)(lVar12 + 0x40);
              if (plVar5 != (longlong *)0x0) {
                LOCK();
                plVar1 = plVar5 + 1;
                *(int *)plVar1 = (int)*plVar1 + -1;
                UNLOCK();
                if ((int)*plVar1 == 0) {
                  (**(code **)*plVar5)(plVar5);
                  LOCK();
                  piVar2 = (int *)((longlong)plVar5 + 0xc);
                  *piVar2 = *piVar2 + -1;
                  UNLOCK();
                  if (*piVar2 == 0) {
                    (**(code **)(*plVar5 + 8))(plVar5);
                  }
                }
              }
              uVar19 = (undefined4)((ulonglong)in_stack_ffffffffffffff48 >> 0x20);
              puVar8 = puStack_a8;
              if (iVar3 < 5) {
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
                in_stack_ffffffffffffff48 = CONCAT44(uVar19,0x30);
                FUN_18057a4b0(0x180879360,4,&UNK_1807d14f0,&UNK_1807d1560,in_stack_ffffffffffffff48,
                              (int)plVar15[2]);
                puVar8 = puStack_a8;
              }
            }
            uVar16 = 0xe0000302;
          }
          else {
            lVar12 = FUN_1805a2b50(puVar14,puVar8,puVar8[1],*ppuVar11 + 5);
            if (lStack_a0 == 0xaaaaaaaaaaaaaa9) {
              __Xlength_error_std__YAXPEBD_Z(&UNK_1807cd518);
              pcVar4 = (code *)swi(3);
              uVar16 = (*pcVar4)();
              return uVar16;
            }
            lStack_a0 = lStack_a0 + 1;
            puVar8[1] = lVar12;
            **(longlong **)(lVar12 + 8) = lVar12;
          }
          plVar15 = (longlong *)*plVar15;
        } while (plVar15 != (longlong *)plVar17[5]);
      }
      plVar15 = *(longlong **)plVar17[7];
      puVar14 = puStack_98;
      if (plVar15 != (longlong *)plVar17[7]) {
        do {
          puVar8 = (undefined8 *)*param_3;
          puVar7 = puVar8;
          if (*(char *)((longlong)puVar8[1] + 0x19) == '\0') {
            puVar9 = (undefined8 *)puVar8[1];
            do {
              if (*(int *)(puVar9 + 4) < (int)plVar15[2]) {
                puVar10 = (undefined8 *)puVar9[2];
              }
              else {
                puVar10 = (undefined8 *)*puVar9;
                puVar7 = puVar9;
              }
              puVar9 = puVar10;
            } while (*(char *)((longlong)puVar10 + 0x19) == '\0');
          }
          if ((puVar7 == puVar8) || ((int)plVar15[2] < *(int *)(puVar7 + 4))) {
            puStack_80 = puVar8;
            ppuVar11 = &puStack_80;
          }
          else {
            puStack_88 = puVar7;
            ppuVar11 = &puStack_88;
          }
          if (*ppuVar11 == puVar8) {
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
            plVar5 = plRam0000000180879370;
            lVar12 = lRam0000000180879368;
            if (plRam0000000180879370 != (longlong *)0x0) {
              LOCK();
              *(int *)(plRam0000000180879370 + 1) = (int)plRam0000000180879370[1] + 1;
              UNLOCK();
              puVar14 = puStack_98;
            }
            if (lVar12 == 0) {
              if (plVar5 != (longlong *)0x0) {
                LOCK();
                plVar1 = plVar5 + 1;
                *(int *)plVar1 = (int)*plVar1 + -1;
                UNLOCK();
                puVar14 = puStack_98;
                if ((int)*plVar1 == 0) {
                  (**(code **)*plVar5)(plVar5);
                  LOCK();
                  piVar2 = (int *)((longlong)plVar5 + 0xc);
                  *piVar2 = *piVar2 + -1;
                  UNLOCK();
                  puVar14 = puStack_98;
                  if (*piVar2 == 0) {
                    (**(code **)(*plVar5 + 8))(plVar5);
                    puVar14 = puStack_98;
                  }
                }
              }
            }
            else {
              iVar3 = *(int *)(lVar12 + 0x40);
              if (plVar5 != (longlong *)0x0) {
                LOCK();
                plVar1 = plVar5 + 1;
                *(int *)plVar1 = (int)*plVar1 + -1;
                UNLOCK();
                if ((int)*plVar1 == 0) {
                  (**(code **)*plVar5)(plVar5);
                  LOCK();
                  piVar2 = (int *)((longlong)plVar5 + 0xc);
                  *piVar2 = *piVar2 + -1;
                  UNLOCK();
                  if (*piVar2 == 0) {
                    (**(code **)(*plVar5 + 8))(plVar5);
                  }
                }
              }
              uVar19 = (undefined4)((ulonglong)in_stack_ffffffffffffff48 >> 0x20);
              puVar14 = puStack_98;
              if (iVar3 < 5) {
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
                in_stack_ffffffffffffff48 = CONCAT44(uVar19,0x3f);
                FUN_18057a4b0(0x180879360,4,&UNK_1807d1528,&UNK_1807d1560,in_stack_ffffffffffffff48,
                              (int)plVar15[2]);
                puVar14 = puStack_98;
              }
            }
            uVar16 = 0xe0000302;
          }
          else {
            lVar12 = FUN_1805a2b50(puVar8,puVar14,puVar14[1],*ppuVar11 + 5);
            if (lStack_90 == 0xaaaaaaaaaaaaaa9) {
              __Xlength_error_std__YAXPEBD_Z(&UNK_1807cd518);
              return uVar16;
            }
            lStack_90 = lStack_90 + 1;
            puVar14[1] = lVar12;
            **(longlong **)(lVar12 + 8) = lVar12;
          }
          plVar15 = (longlong *)*plVar15;
          puVar8 = puStack_a8;
        } while (plVar15 != (longlong *)plVar17[7]);
      }
      puVar7 = (undefined8 *)*param_4;
      cVar6 = *(char *)((longlong)puVar7[1] + 0x19);
      puVar9 = puVar7;
      puVar10 = (undefined8 *)puVar7[1];
      while (cVar6 == '\0') {
        if (*(int *)(puVar10 + 4) < iStackX_8) {
          puVar13 = (undefined8 *)puVar10[2];
          puVar10 = puVar9;
        }
        else {
          puVar13 = (undefined8 *)*puVar10;
        }
        puVar9 = puVar10;
        puVar10 = puVar13;
        cVar6 = *(char *)((longlong)puVar13 + 0x19);
      }
      if ((puVar9 == puVar7) || (iStackX_8 < *(int *)(puVar9 + 4))) {
        piStack_78 = &iStackX_8;
        in_stack_ffffffffffffff48 = FUN_1805a30b0(param_4,iStackX_8,&piStack_78);
        FUN_1805a3150(param_4,&puStack_68,puVar9,in_stack_ffffffffffffff48 + 0x20,
                      in_stack_ffffffffffffff48);
        puVar9 = puStack_68;
      }
      if ((undefined8 **)(puVar9 + 5) != &puStack_a8) {
        FUN_1805a2030(puVar9 + 5,*puVar8);
      }
      if ((undefined8 **)(puVar9 + 7) != &puStack_98) {
        FUN_1805a2030(puVar9 + 7,*puVar14);
      }
      puVar7 = (undefined8 *)*puVar14;
      *puVar14 = puVar14;
      puVar14[1] = puVar14;
      while (puVar7 != puVar14) {
        puVar7 = (undefined8 *)*puVar7;
        __3_YAXPEAX_Z();
      }
      __3_YAXPEAX_Z(puVar14);
      puVar14 = (undefined8 *)*puVar8;
      *puVar8 = puVar8;
      puVar8[1] = puVar8;
      while (puVar14 != puVar8) {
        puVar14 = (undefined8 *)*puVar14;
        __3_YAXPEAX_Z();
      }
      __3_YAXPEAX_Z(puVar8);
      param_2 = plStackX_10;
    }
    if (*(char *)((longlong)plVar17 + 0x19) == '\0') {
      plVar15 = (longlong *)plVar17[2];
      if (*(char *)((longlong)plVar15 + 0x19) == '\0') {
        cVar6 = *(char *)(*plVar15 + 0x19);
        plVar17 = plVar15;
        plVar15 = (longlong *)*plVar15;
        while (cVar6 == '\0') {
          cVar6 = *(char *)(*plVar15 + 0x19);
          plVar17 = plVar15;
          plVar15 = (longlong *)*plVar15;
        }
      }
      else {
        cVar6 = *(char *)(plVar17[1] + 0x19);
        plVar5 = (longlong *)plVar17[1];
        plVar15 = plVar17;
        while ((plVar17 = plVar5, cVar6 == '\0' && (plVar15 == (longlong *)plVar17[2]))) {
          cVar6 = *(char *)(plVar17[1] + 0x19);
          plVar5 = (longlong *)plVar17[1];
          plVar15 = plVar17;
        }
      }
    }
    bVar18 = plVar17 == (longlong *)*param_2;
  } while( true );
}

