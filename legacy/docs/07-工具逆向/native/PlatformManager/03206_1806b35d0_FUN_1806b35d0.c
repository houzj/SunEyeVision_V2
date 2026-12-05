
/* WARNING: Removing unreachable block (ram,0x0001806b4174) */
/* WARNING: Removing unreachable block (ram,0x0001806b4180) */
/* WARNING: Removing unreachable block (ram,0x0001806b4189) */
/* WARNING: Removing unreachable block (ram,0x0001806b41ae) */
/* WARNING: Removing unreachable block (ram,0x0001806b41b8) */
/* WARNING: Removing unreachable block (ram,0x0001806b41be) */
/* WARNING: Removing unreachable block (ram,0x0001806b41cb) */
/* WARNING: Removing unreachable block (ram,0x0001806b4193) */
/* WARNING: Removing unreachable block (ram,0x0001806b41a0) */
/* WARNING: Removing unreachable block (ram,0x0001806b41ac) */
/* WARNING: Removing unreachable block (ram,0x0001806b41ce) */
/* WARNING: Removing unreachable block (ram,0x0001806b3734) */
/* WARNING: Removing unreachable block (ram,0x0001806b373a) */
/* WARNING: Removing unreachable block (ram,0x0001806b3748) */
/* WARNING: Removing unreachable block (ram,0x0001806b3b40) */
/* WARNING: Removing unreachable block (ram,0x0001806b3b4b) */
/* WARNING: Removing unreachable block (ram,0x0001806b3b5e) */
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1806b35d0(undefined8 param_1,longlong *param_2,longlong *param_3,undefined8 param_4)

{
  int *piVar1;
  uint *puVar2;
  int iVar3;
  undefined8 *puVar4;
  longlong *plVar5;
  char cVar6;
  undefined4 uVar7;
  uint uVar8;
  int iVar9;
  longlong lVar10;
  longlong *plVar11;
  longlong *plVar12;
  longlong *plVar13;
  longlong *plVar14;
  undefined4 extraout_XMM0_Da;
  undefined4 extraout_XMM0_Da_00;
  undefined4 extraout_XMM0_Da_01;
  undefined1 auStack_f8 [32];
  undefined4 uStack_d8;
  undefined4 uStack_d0;
  longlong *plStack_c8;
  undefined8 uStack_c0;
  longlong lStack_b8;
  longlong lStack_b0;
  longlong lStack_a8;
  longlong lStack_a0;
  longlong lStack_98;
  undefined8 uStack_90;
  longlong *plStack_88;
  longlong lStack_80;
  undefined8 uStack_78;
  undefined *puStack_68;
  ulonglong uStack_60;
  undefined8 uStack_58;
  longlong lStack_50;
  undefined8 uStack_48;
  int *piStack_40;
  ulonglong uStack_38;
  
  uStack_78 = 0xfffffffffffffffe;
  uStack_38 = _DAT_1808559e0 ^ (ulonglong)auStack_f8;
  plVar13 = (longlong *)0x0;
  puStack_68 = &UNK_1807c5d10;
  uStack_60 = 0;
  lStack_50 = 0;
  uStack_48 = 0;
  piStack_40 = (int *)0x0;
  uStack_58 = 0;
  plStack_c8 = (longlong *)0x0;
  uStack_c0 = 0;
  uStack_90 = param_4;
  plStack_88 = param_3;
  plStack_c8 = (longlong *)FUN_1805bf030();
  plVar14 = *(longlong **)*param_2;
  plVar11 = plVar13;
  uVar7 = extraout_XMM0_Da;
  if (plVar14 != (longlong *)*param_2) {
    do {
      if (plVar14[2] != 0) {
        if (piStack_40 == (int *)0x0) {
code_r0x0001806b36a1:
          uVar7 = func_0x0001806f5760(&lStack_50,uStack_48._4_4_ + 1);
code_r0x0001806b36b0:
          *piStack_40 = *piStack_40 + 1;
          lVar10 = func_0x000180579190(uVar7,lStack_50);
          *(longlong *)(piStack_40 + (longlong)(int)uStack_48 * 2 + 2) = lVar10;
        }
        else {
          if (*piStack_40 <= (int)uStack_48) {
            if (*piStack_40 == uStack_48._4_4_) goto code_r0x0001806b36a1;
            goto code_r0x0001806b36b0;
          }
          lVar10 = *(longlong *)(piStack_40 + (longlong)(int)uStack_48 * 2 + 2);
        }
        uStack_48 = CONCAT44(uStack_48._4_4_,(int)uStack_48 + 1);
        lStack_b8 = lVar10;
        if (lVar10 == 0) {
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
          plVar14 = plRam0000000180879370;
          lVar10 = lRam0000000180879368;
          if (plRam0000000180879370 != (longlong *)0x0) {
            LOCK();
            *(int *)(plRam0000000180879370 + 1) = (int)plRam0000000180879370[1] + 1;
            UNLOCK();
          }
          if (lVar10 == 0) {
            if (plVar14 != (longlong *)0x0) {
              LOCK();
              plVar11 = plVar14 + 1;
              *(int *)plVar11 = (int)*plVar11 + -1;
              UNLOCK();
              if ((int)*plVar11 == 0) {
                (**(code **)*plVar14)(plVar14);
                LOCK();
                piVar1 = (int *)((longlong)plVar14 + 0xc);
                *piVar1 = *piVar1 + -1;
                UNLOCK();
                if (*piVar1 == 0) {
                  (**(code **)(*plVar14 + 8))(plVar14);
                }
              }
            }
            goto code_r0x0001806b3ff9;
          }
          iVar9 = *(int *)(lVar10 + 0x40);
          if (plVar14 != (longlong *)0x0) {
            LOCK();
            plVar11 = plVar14 + 1;
            *(int *)plVar11 = (int)*plVar11 + -1;
            UNLOCK();
            if ((int)*plVar11 == 0) {
              (**(code **)*plVar14)(plVar14);
              LOCK();
              piVar1 = (int *)((longlong)plVar14 + 0xc);
              *piVar1 = *piVar1 + -1;
              UNLOCK();
              if (*piVar1 == 0) {
                (**(code **)(*plVar14 + 8))(plVar14);
              }
            }
          }
          if (4 < iVar9) goto code_r0x0001806b3ff9;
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
          uStack_d8 = 0x33d;
          goto code_r0x0001806b3a24;
        }
        uVar7 = (**(code **)(*(longlong *)plVar14[2] + 0xf0))();
        *(undefined4 *)(lVar10 + 0x18) = uVar7;
        *(uint *)(lVar10 + 0x10) = *(uint *)(lVar10 + 0x10) | 3;
        *(undefined4 *)(lVar10 + 0x1c) = 1;
        lStack_98 = plVar14[3];
        lStack_a0 = plVar14[2];
        if (lStack_98 != 0) {
          LOCK();
          *(int *)(lStack_98 + 8) = *(int *)(lStack_98 + 8) + 1;
          UNLOCK();
        }
        uVar8 = FUN_1806b30e0(0,&lStack_b8,&lStack_a0,&plStack_c8);
        plVar11 = (longlong *)(ulonglong)uVar8;
        uVar7 = extraout_XMM0_Da_00;
        if (uVar8 != 0) {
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
            uVar7 = FUN_180745c88(&UNK_18075e4e0);
          }
          plVar11 = plRam0000000180879370;
          lVar10 = lRam0000000180879368;
          if (plRam0000000180879370 != (longlong *)0x0) {
            LOCK();
            *(int *)(plRam0000000180879370 + 1) = (int)plRam0000000180879370[1] + 1;
            UNLOCK();
          }
          if (lVar10 == 0) {
            if (plVar11 != (longlong *)0x0) {
              LOCK();
              plVar14 = plVar11 + 1;
              *(int *)plVar14 = (int)*plVar14 + -1;
              UNLOCK();
              if ((int)*plVar14 == 0) {
                uVar7 = (**(code **)*plVar11)(plVar11);
                LOCK();
                piVar1 = (int *)((longlong)plVar11 + 0xc);
                *piVar1 = *piVar1 + -1;
                UNLOCK();
                if (*piVar1 == 0) {
                  uVar7 = (**(code **)(*plVar11 + 8))(plVar11);
                }
              }
            }
          }
          else {
            iVar9 = *(int *)(lVar10 + 0x40);
            if (plVar11 != (longlong *)0x0) {
              LOCK();
              plVar12 = plVar11 + 1;
              *(int *)plVar12 = (int)*plVar12 + -1;
              UNLOCK();
              if ((int)*plVar12 == 0) {
                uVar7 = (**(code **)*plVar11)(plVar11);
                LOCK();
                piVar1 = (int *)((longlong)plVar11 + 0xc);
                *piVar1 = *piVar1 + -1;
                UNLOCK();
                if (*piVar1 == 0) {
                  uVar7 = (**(code **)(*plVar11 + 8))(plVar11);
                }
              }
            }
            if (iVar9 < 5) {
              plVar14 = (longlong *)plVar14[2];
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
              uStack_d0 = (**(code **)(*plVar14 + 0xf0))(plVar14);
              uStack_d8 = 0x346;
              uVar7 = FUN_18057a4b0(0x180879360,4,&UNK_1807ed290,&UNK_1807ed360);
            }
          }
          break;
        }
      }
      uVar8 = (uint)plVar11;
      plVar14 = (longlong *)*plVar14;
    } while (plVar14 != (longlong *)*param_2);
    if (uVar8 != 0) goto code_r0x0001806b3ff9;
  }
  plVar11 = plStack_88;
  plVar14 = *(longlong **)*plStack_88;
  if (plVar14 != (longlong *)*plStack_88) {
    do {
      if (piStack_40 == (int *)0x0) {
code_r0x0001806b3aa6:
        uVar7 = func_0x0001806f5760(&lStack_50,uStack_48._4_4_ + 1);
code_r0x0001806b3ab5:
        *piStack_40 = *piStack_40 + 1;
        lVar10 = func_0x000180579190(uVar7,lStack_50);
        *(longlong *)(piStack_40 + (longlong)(int)uStack_48 * 2 + 2) = lVar10;
      }
      else {
        if (*piStack_40 <= (int)uStack_48) {
          if (*piStack_40 == uStack_48._4_4_) goto code_r0x0001806b3aa6;
          goto code_r0x0001806b3ab5;
        }
        lVar10 = *(longlong *)(piStack_40 + (longlong)(int)uStack_48 * 2 + 2);
      }
      uStack_48 = CONCAT44(uStack_48._4_4_,(int)uStack_48 + 1);
      lStack_80 = lVar10;
      if (lVar10 == 0) {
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
        plVar14 = plRam0000000180879370;
        lVar10 = lRam0000000180879368;
        if (plRam0000000180879370 != (longlong *)0x0) {
          LOCK();
          *(int *)(plRam0000000180879370 + 1) = (int)plRam0000000180879370[1] + 1;
          UNLOCK();
        }
        if (lVar10 == 0) {
          if (plVar14 != (longlong *)0x0) {
            LOCK();
            plVar11 = plVar14 + 1;
            lVar10 = *plVar11;
            *(int *)plVar11 = (int)*plVar11 + -1;
            UNLOCK();
            if ((int)lVar10 == 1) {
              (**(code **)*plVar14)(plVar14);
              LOCK();
              piVar1 = (int *)((longlong)plVar14 + 0xc);
              iVar9 = *piVar1;
              *piVar1 = *piVar1 + -1;
              UNLOCK();
              if (iVar9 == 1) {
                (**(code **)(*plVar14 + 8))(plVar14);
              }
            }
          }
        }
        else {
          iVar9 = *(int *)(lVar10 + 0x40);
          if (plVar14 != (longlong *)0x0) {
            LOCK();
            plVar11 = plVar14 + 1;
            lVar10 = *plVar11;
            *(int *)plVar11 = (int)*plVar11 + -1;
            UNLOCK();
            if ((int)lVar10 == 1) {
              (**(code **)*plVar14)(plVar14);
              LOCK();
              piVar1 = (int *)((longlong)plVar14 + 0xc);
              iVar3 = *piVar1;
              *piVar1 = *piVar1 + -1;
              UNLOCK();
              if (iVar3 == 1) {
                (**(code **)(*plVar14 + 8))(plVar14);
              }
            }
          }
          if (iVar9 < 5) {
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
            uStack_d8 = 0x357;
code_r0x0001806b3a24:
            FUN_18057a4b0(0x180879360,4,&UNK_1807ed270,&UNK_1807ed360);
          }
        }
        goto code_r0x0001806b3ff9;
      }
      uVar7 = (**(code **)(*(longlong *)plVar14[2] + 0x58))();
      *(uint *)(lVar10 + 0x10) = *(uint *)(lVar10 + 0x10) | 1;
      *(undefined4 *)(lVar10 + 0x18) = uVar7;
      uVar7 = (**(code **)(*(longlong *)plVar14[2] + 0x68))();
      *(uint *)(lVar10 + 0x10) = *(uint *)(lVar10 + 0x10) | 2;
      *(undefined4 *)(lVar10 + 0x1c) = uVar7;
      lStack_a8 = plVar14[3];
      lStack_b0 = plVar14[2];
      if (lStack_a8 != 0) {
        LOCK();
        *(int *)(lStack_a8 + 8) = *(int *)(lStack_a8 + 8) + 1;
        UNLOCK();
      }
      iVar9 = FUN_1806b30e0(0,&lStack_80,&lStack_b0,&plStack_c8);
      if (iVar9 != 0) {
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
        lVar10 = lRam0000000180879368;
        if (plRam0000000180879370 != (longlong *)0x0) {
          LOCK();
          *(int *)(plRam0000000180879370 + 1) = (int)plRam0000000180879370[1] + 1;
          UNLOCK();
        }
        if (lVar10 == 0) {
          if (plVar11 != (longlong *)0x0) {
            LOCK();
            plVar14 = plVar11 + 1;
            lVar10 = *plVar14;
            *(int *)plVar14 = (int)*plVar14 + -1;
            UNLOCK();
            if ((int)lVar10 == 1) {
              (**(code **)*plVar11)(plVar11);
              LOCK();
              piVar1 = (int *)((longlong)plVar11 + 0xc);
              iVar9 = *piVar1;
              *piVar1 = *piVar1 + -1;
              UNLOCK();
              if (iVar9 == 1) {
                (**(code **)(*plVar11 + 8))(plVar11);
              }
            }
          }
        }
        else {
          iVar9 = *(int *)(lVar10 + 0x40);
          if (plVar11 != (longlong *)0x0) {
            LOCK();
            plVar12 = plVar11 + 1;
            lVar10 = *plVar12;
            *(int *)plVar12 = (int)*plVar12 + -1;
            UNLOCK();
            if ((int)lVar10 == 1) {
              (**(code **)*plVar11)(plVar11);
              LOCK();
              piVar1 = (int *)((longlong)plVar11 + 0xc);
              iVar3 = *piVar1;
              *piVar1 = *piVar1 + -1;
              UNLOCK();
              if (iVar3 == 1) {
                (**(code **)(*plVar11 + 8))(plVar11);
              }
            }
          }
          if (iVar9 < 5) {
            plVar14 = (longlong *)plVar14[2];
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
            uStack_d0 = (**(code **)(*plVar14 + 0x58))(plVar14);
            uStack_d8 = 0x360;
            FUN_18057a4b0(0x180879360,4,&UNK_1807ed290,&UNK_1807ed360);
          }
        }
        goto code_r0x0001806b3ff9;
      }
      plVar14 = (longlong *)*plVar14;
      uVar7 = extraout_XMM0_Da_01;
    } while (plVar14 != (longlong *)*plVar11);
  }
  cVar6 = FUN_1806f6200(&puStack_68,uStack_90);
  if (cVar6 == '\0') {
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
    plVar14 = plRam0000000180879370;
    lVar10 = lRam0000000180879368;
    if (plRam0000000180879370 != (longlong *)0x0) {
      LOCK();
      *(int *)(plRam0000000180879370 + 1) = (int)plRam0000000180879370[1] + 1;
      UNLOCK();
    }
    if (lVar10 == 0) {
      if (plVar14 != (longlong *)0x0) {
        LOCK();
        plVar11 = plVar14 + 1;
        lVar10 = *plVar11;
        *(int *)plVar11 = (int)*plVar11 + -1;
        UNLOCK();
        if ((int)lVar10 == 1) {
          (**(code **)*plVar14)(plVar14);
          LOCK();
          piVar1 = (int *)((longlong)plVar14 + 0xc);
          iVar9 = *piVar1;
          *piVar1 = *piVar1 + -1;
          UNLOCK();
          if (iVar9 == 1) {
            (**(code **)(*plVar14 + 8))(plVar14);
          }
        }
      }
    }
    else {
      iVar9 = *(int *)(lVar10 + 0x40);
      if (plVar14 != (longlong *)0x0) {
        LOCK();
        plVar11 = plVar14 + 1;
        lVar10 = *plVar11;
        *(int *)plVar11 = (int)*plVar11 + -1;
        UNLOCK();
        if ((int)lVar10 == 1) {
          (**(code **)*plVar14)(plVar14);
          LOCK();
          piVar1 = (int *)((longlong)plVar14 + 0xc);
          iVar3 = *piVar1;
          *piVar1 = *piVar1 + -1;
          UNLOCK();
          if (iVar3 == 1) {
            (**(code **)(*plVar14 + 8))(plVar14);
          }
        }
      }
      if (iVar9 < 5) {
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
        uStack_d8 = 0x36e;
        FUN_18057a4b0(0x180879360,4,&UNK_1807e63c8,&UNK_1807ed360);
      }
    }
  }
code_r0x0001806b3ff9:
  plVar14 = plStack_c8;
  plVar11 = (longlong *)(piStack_40 + 2);
  if (piStack_40 == (int *)0x0) {
    plVar11 = plVar13;
  }
  while( true ) {
    plVar12 = plVar13;
    if (piStack_40 != (int *)0x0) {
      plVar12 = (longlong *)(piStack_40 + 2);
    }
    if (plVar11 == plVar12 + (int)uStack_48) break;
    lVar10 = *plVar11;
    puVar2 = (uint *)(lVar10 + 0x10);
    *puVar2 = *puVar2 & 0xfffffffb;
    *(undefined8 *)(lVar10 + 0x20) = 0;
    plVar11 = plVar11 + 1;
  }
  plVar11 = (longlong *)*plStack_c8;
  while (plVar11 != plVar14) {
    puVar4 = (undefined8 *)plVar11[4];
    if (puVar4 != (undefined8 *)0x0) {
      (**(code **)*puVar4)(puVar4,1);
    }
    if (*(char *)((longlong)plVar11 + 0x19) == '\0') {
      plVar12 = (longlong *)plVar11[2];
      if (*(char *)((longlong)plVar12 + 0x19) == '\0') {
        cVar6 = *(char *)(*plVar12 + 0x19);
        plVar11 = plVar12;
        plVar12 = (longlong *)*plVar12;
        while (cVar6 == '\0') {
          cVar6 = *(char *)(*plVar12 + 0x19);
          plVar11 = plVar12;
          plVar12 = (longlong *)*plVar12;
        }
      }
      else {
        cVar6 = *(char *)(plVar11[1] + 0x19);
        plVar5 = (longlong *)plVar11[1];
        plVar12 = plVar11;
        while ((plVar11 = plVar5, cVar6 == '\0' && (plVar12 == (longlong *)plVar11[2]))) {
          cVar6 = *(char *)(plVar11[1] + 0x19);
          plVar5 = (longlong *)plVar11[1];
          plVar12 = plVar11;
        }
      }
    }
  }
  cVar6 = *(char *)(plStack_c8[1] + 0x19);
  plVar14 = (longlong *)plStack_c8[1];
  while (cVar6 == '\0') {
    FUN_180596c60(&plStack_c8,plVar14[2]);
    plVar11 = (longlong *)*plVar14;
    __3_YAXPEAX_Z(plVar14);
    plVar14 = plVar11;
    cVar6 = *(char *)((longlong)plVar11 + 0x19);
  }
  plStack_c8[1] = (longlong)plStack_c8;
  *plStack_c8 = (longlong)plStack_c8;
  plStack_c8[2] = (longlong)plStack_c8;
  uStack_c0 = 0;
  cVar6 = *(char *)(plStack_c8[1] + 0x19);
  plVar14 = (longlong *)plStack_c8[1];
  while (cVar6 == '\0') {
    FUN_180596c60(&plStack_c8,plVar14[2]);
    plVar11 = (longlong *)*plVar14;
    __3_YAXPEAX_Z(plVar14);
    plVar14 = plVar11;
    cVar6 = *(char *)((longlong)plVar11 + 0x19);
  }
  plStack_c8[1] = (longlong)plStack_c8;
  *plStack_c8 = (longlong)plStack_c8;
  plStack_c8[2] = (longlong)plStack_c8;
  uStack_c0 = 0;
  __3_YAXPEAX_Z(plStack_c8);
  piVar1 = piStack_40;
  puStack_68 = &UNK_1807c5d10;
  if ((piStack_40 != (int *)0x0) && (lStack_50 == 0)) {
    iVar9 = *piStack_40;
    if (0 < (longlong)iVar9) {
      do {
        puVar4 = *(undefined8 **)(piVar1 + (longlong)plVar13 * 2 + 2);
        if (puVar4 != (undefined8 *)0x0) {
          (**(code **)*puVar4)(puVar4,1);
        }
        plVar13 = (longlong *)((longlong)plVar13 + 1);
      } while ((longlong)plVar13 < (longlong)iVar9);
    }
    ___V_YAXPEAX_Z(piStack_40);
  }
  piStack_40 = (int *)0x0;
  if ((((uStack_60 & 1) != 0) &&
      (plVar14 = (longlong *)(uStack_60 & 0xfffffffffffffffe), plVar14[1] == 0)) &&
     (plVar14 != (longlong *)0x0)) {
    if (*plVar14 != 0) {
      FUN_1806f69a0(plVar14);
    }
    __3_YAXPEAX_Z(plVar14);
  }
  FUN_180745b60(uStack_38 ^ (ulonglong)auStack_f8);
  return;
}

