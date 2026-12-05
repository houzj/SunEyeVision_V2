
int FUN_1806995b0(undefined8 param_1,longlong *param_2)

{
  longlong *plVar1;
  int *piVar2;
  int iVar3;
  undefined4 uVar4;
  longlong **pplVar5;
  longlong *plVar6;
  undefined8 *puVar7;
  longlong *plVar8;
  longlong lVar9;
  undefined8 *puVar10;
  longlong *plVar11;
  undefined8 in_stack_ffffffffffffff70;
  undefined4 uVar12;
  longlong *plStack_80;
  longlong *plStack_78;
  longlong *plStack_70;
  longlong *plStack_68;
  undefined1 auStack_60 [8];
  longlong *plStack_58;
  undefined8 *puStack_50;
  undefined8 *puStack_48;
  undefined8 uStack_40;
  
  plVar8 = *(longlong **)*param_2;
  if (plVar8 != (longlong *)*param_2) {
    do {
      puStack_50 = (undefined8 *)0x0;
      puStack_48 = (undefined8 *)0x0;
      uStack_40 = 0;
      plVar11 = plVar8 + 2;
      plVar6 = plVar11;
      if (0xf < (ulonglong)plVar8[5]) {
        plVar6 = (longlong *)*plVar11;
      }
      iVar3 = FUN_18058ce70(plVar6,(int)plVar8[4],&UNK_1807cd240,&puStack_50);
      puVar10 = puStack_50;
      if ((iVar3 != 0) || ((longlong)puStack_48 - (longlong)puStack_50 >> 5 == 0)) {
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
        plVar8 = plRam0000000180879370;
        lVar9 = lRam0000000180879368;
        if (plRam0000000180879370 != (longlong *)0x0) {
          LOCK();
          *(int *)(plRam0000000180879370 + 1) = (int)plRam0000000180879370[1] + 1;
          UNLOCK();
          puVar10 = puStack_50;
        }
        if (lVar9 == 0) {
          if (plVar8 != (longlong *)0x0) {
            LOCK();
            plVar11 = plVar8 + 1;
            *(int *)plVar11 = (int)*plVar11 + -1;
            UNLOCK();
            puVar10 = puStack_50;
            if ((int)*plVar11 == 0) {
              (**(code **)*plVar8)(plVar8);
              LOCK();
              piVar2 = (int *)((longlong)plVar8 + 0xc);
              *piVar2 = *piVar2 + -1;
              UNLOCK();
              puVar10 = puStack_50;
              if (*piVar2 == 0) {
                (**(code **)(*plVar8 + 8))(plVar8);
                puVar10 = puStack_50;
              }
            }
          }
        }
        else {
          iVar3 = *(int *)(lVar9 + 0x40);
          if (plVar8 != (longlong *)0x0) {
            LOCK();
            plVar11 = plVar8 + 1;
            *(int *)plVar11 = (int)*plVar11 + -1;
            UNLOCK();
            if ((int)*plVar11 == 0) {
              (**(code **)*plVar8)(plVar8);
              LOCK();
              piVar2 = (int *)((longlong)plVar8 + 0xc);
              *piVar2 = *piVar2 + -1;
              UNLOCK();
              if (*piVar2 == 0) {
                (**(code **)(*plVar8 + 8))(plVar8);
              }
            }
          }
          puVar10 = puStack_50;
          if (iVar3 < 5) {
            lVar9 = (longlong)puStack_48 - (longlong)puStack_50;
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
            FUN_18057a4b0(0x180879360,4,&UNK_1807dbc08,&UNK_1807e9d78,0x1b4,lVar9 >> 5);
          }
        }
        if (puVar10 != (undefined8 *)0x0) {
          puVar7 = puVar10;
          if (puVar10 != puStack_48) {
            do {
              if (0xf < (ulonglong)puVar7[3]) {
                __3_YAXPEAX_Z(*puVar7);
              }
              puVar7[3] = 0xf;
              puVar7[2] = 0;
              *(undefined1 *)puVar7 = 0;
              puVar7 = puVar7 + 4;
            } while (puVar7 != puStack_48);
          }
          __3_YAXPEAX_Z(puVar10);
        }
        return -0x1ffffef7;
      }
      puVar7 = puStack_50;
      if (0xf < (ulonglong)puStack_50[3]) {
        puVar7 = (undefined8 *)*puStack_50;
      }
      uVar4 = atoi(puVar7);
      plStack_70 = (longlong *)0x0;
      plStack_68 = (longlong *)0x0;
      pplVar5 = (longlong **)FUN_1806985d0(param_1,auStack_60,uVar4);
      plVar6 = plStack_58;
      plStack_80 = (longlong *)0x0;
      plStack_78 = (longlong *)0x0;
      if (&plStack_80 != pplVar5) {
        plStack_78 = pplVar5[1];
        pplVar5[1] = (longlong *)0x0;
        plStack_80 = *pplVar5;
        *pplVar5 = (longlong *)0x0;
      }
      plStack_70 = plStack_80;
      plStack_68 = plStack_78;
      if (plStack_58 != (longlong *)0x0) {
        LOCK();
        plVar1 = plStack_58 + 1;
        *(int *)plVar1 = (int)*plVar1 + -1;
        UNLOCK();
        puVar10 = puStack_50;
        if ((int)*plVar1 == 0) {
          (**(code **)*plStack_58)(plStack_58);
          LOCK();
          piVar2 = (int *)((longlong)plVar6 + 0xc);
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          puVar10 = puStack_50;
          if (*piVar2 == 0) {
            (**(code **)(*plVar6 + 8))(plVar6);
            puVar10 = puStack_50;
          }
        }
      }
      plVar6 = plStack_78;
      uVar12 = (undefined4)((ulonglong)in_stack_ffffffffffffff70 >> 0x20);
      if (plStack_80 == (longlong *)0x0) {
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
        plVar8 = plRam0000000180879370;
        lVar9 = lRam0000000180879368;
        if (plRam0000000180879370 != (longlong *)0x0) {
          LOCK();
          *(int *)(plRam0000000180879370 + 1) = (int)plRam0000000180879370[1] + 1;
          UNLOCK();
          puVar10 = puStack_50;
          plVar6 = plStack_78;
        }
        if (lVar9 == 0) {
          if (plVar8 != (longlong *)0x0) {
            LOCK();
            plVar11 = plVar8 + 1;
            *(int *)plVar11 = (int)*plVar11 + -1;
            UNLOCK();
            puVar10 = puStack_50;
            plVar6 = plStack_78;
            if ((int)*plVar11 == 0) {
              (**(code **)*plVar8)(plVar8);
              LOCK();
              piVar2 = (int *)((longlong)plVar8 + 0xc);
              *piVar2 = *piVar2 + -1;
              UNLOCK();
              puVar10 = puStack_50;
              plVar6 = plStack_78;
              if (*piVar2 == 0) {
                (**(code **)(*plVar8 + 8))(plVar8);
                puVar10 = puStack_50;
                plVar6 = plStack_78;
              }
            }
          }
        }
        else {
          iVar3 = *(int *)(lVar9 + 0x40);
          if (plVar8 != (longlong *)0x0) {
            LOCK();
            plVar11 = plVar8 + 1;
            *(int *)plVar11 = (int)*plVar11 + -1;
            UNLOCK();
            if ((int)*plVar11 == 0) {
              (**(code **)*plVar8)(plVar8);
              LOCK();
              piVar2 = (int *)((longlong)plVar8 + 0xc);
              *piVar2 = *piVar2 + -1;
              UNLOCK();
              if (*piVar2 == 0) {
                (**(code **)(*plVar8 + 8))(plVar8);
              }
            }
          }
          puVar10 = puStack_50;
          plVar6 = plStack_78;
          if (iVar3 < 4) {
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
            FUN_18057a4b0(0x180879360,3,&UNK_1807e9d30,&UNK_1807e9d78,0x1bd,CONCAT44(uVar12,uVar4));
            puVar10 = puStack_50;
            plVar6 = plStack_78;
          }
        }
        plVar8 = plStack_78;
        if (plVar6 != (longlong *)0x0) {
          LOCK();
          plVar6 = plVar6 + 1;
          *(int *)plVar6 = (int)*plVar6 + -1;
          UNLOCK();
          puVar10 = puStack_50;
          if ((int)*plVar6 == 0) {
            (**(code **)*plStack_78)(plStack_78);
            LOCK();
            piVar2 = (int *)((longlong)plVar8 + 0xc);
            *piVar2 = *piVar2 + -1;
            UNLOCK();
            puVar10 = puStack_50;
            if (*piVar2 == 0) {
              (**(code **)(*plStack_78 + 8))();
              puVar10 = puStack_50;
            }
          }
        }
        puVar7 = puVar10;
        if (puVar10 != puStack_48) {
          do {
            if (0xf < (ulonglong)puVar7[3]) {
              __3_YAXPEAX_Z(*puVar7);
            }
            puVar7[3] = 0xf;
            puVar7[2] = 0;
            *(undefined1 *)puVar7 = 0;
            puVar7 = puVar7 + 4;
          } while (puVar7 != puStack_48);
        }
        __3_YAXPEAX_Z(puVar10);
        return -0x1ffffcfe;
      }
      if (0xf < (ulonglong)plVar8[5]) {
        plVar11 = (longlong *)*plVar11;
      }
      iVar3 = (**(code **)(*plStack_80 + 0x90))(plStack_80,plVar11,plVar8[4]);
      plVar11 = plStack_78;
      if (iVar3 != 0) {
        if (plVar6 != (longlong *)0x0) {
          LOCK();
          plVar6 = plVar6 + 1;
          *(int *)plVar6 = (int)*plVar6 + -1;
          UNLOCK();
          puVar10 = puStack_50;
          if ((int)*plVar6 == 0) {
            (**(code **)*plStack_78)(plStack_78);
            LOCK();
            piVar2 = (int *)((longlong)plVar11 + 0xc);
            *piVar2 = *piVar2 + -1;
            UNLOCK();
            puVar10 = puStack_50;
            if (*piVar2 == 0) {
              (**(code **)(*plStack_78 + 8))();
              puVar10 = puStack_50;
            }
          }
        }
        puVar7 = puVar10;
        if (puVar10 != puStack_48) {
          do {
            if (0xf < (ulonglong)puVar7[3]) {
              __3_YAXPEAX_Z(*puVar7);
            }
            puVar7[3] = 0xf;
            puVar7[2] = 0;
            *(undefined1 *)puVar7 = 0;
            puVar7 = puVar7 + 4;
          } while (puVar7 != puStack_48);
        }
        __3_YAXPEAX_Z(puVar10);
        return iVar3;
      }
      if (plVar6 != (longlong *)0x0) {
        LOCK();
        plVar6 = plVar6 + 1;
        *(int *)plVar6 = (int)*plVar6 + -1;
        UNLOCK();
        puVar10 = puStack_50;
        if ((int)*plVar6 == 0) {
          (**(code **)*plStack_78)(plStack_78);
          LOCK();
          piVar2 = (int *)((longlong)plVar11 + 0xc);
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          puVar10 = puStack_50;
          if (*piVar2 == 0) {
            (**(code **)(*plStack_78 + 8))();
            puVar10 = puStack_50;
          }
        }
      }
      puVar7 = puVar10;
      if (puVar10 != puStack_48) {
        do {
          if (0xf < (ulonglong)puVar7[3]) {
            __3_YAXPEAX_Z(*puVar7);
          }
          puVar7[3] = 0xf;
          puVar7[2] = 0;
          *(undefined1 *)puVar7 = 0;
          puVar7 = puVar7 + 4;
        } while (puVar7 != puStack_48);
      }
      __3_YAXPEAX_Z(puVar10);
      plVar8 = (longlong *)*plVar8;
    } while (plVar8 != (longlong *)*param_2);
  }
  return 0;
}

