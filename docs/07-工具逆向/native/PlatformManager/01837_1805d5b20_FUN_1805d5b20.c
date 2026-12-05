
undefined8 FUN_1805d5b20(undefined8 param_1,undefined4 param_2,longlong param_3)

{
  longlong *plVar1;
  int *piVar2;
  undefined4 uVar3;
  longlong *plVar4;
  char cVar5;
  undefined8 uVar6;
  longlong **pplVar7;
  undefined8 uVar8;
  longlong *plVar9;
  longlong lVar10;
  longlong *plVar11;
  longlong *plVar12;
  undefined4 uVar13;
  undefined4 extraout_XMM0_Da;
  undefined4 extraout_XMM0_Da_00;
  undefined4 extraout_XMM0_Da_01;
  undefined4 extraout_XMM0_Da_02;
  longlong *plStack_150;
  longlong *plStack_148;
  undefined8 uStack_140;
  longlong *plStack_138;
  undefined8 uStack_130;
  longlong *plStack_128;
  undefined8 uStack_120;
  longlong *plStack_118;
  undefined8 uStack_110;
  longlong *plStack_108;
  longlong *plStack_100;
  longlong *plStack_f8;
  longlong *plStack_f0;
  undefined4 auStack_e8 [2];
  longlong *plStack_e0;
  undefined8 uStack_d8;
  longlong *plStack_d0;
  longlong *plStack_c8;
  longlong *plStack_c0;
  undefined8 uStack_b8;
  longlong *plStack_b0;
  longlong *plStack_a8;
  longlong *plStack_a0;
  longlong *plStack_98;
  longlong *plStack_88;
  longlong *plStack_78;
  undefined8 uStack_70;
  undefined1 auStack_68 [8];
  longlong *plStack_60;
  longlong *plStack_58;
  undefined1 auStack_50 [8];
  longlong *plStack_48;
  
  uStack_70 = 0xfffffffffffffffe;
  if (param_3 == 0) {
    cVar5 = FUN_18057a5b0(4);
    if (cVar5 != '\0') {
      uVar6 = FUN_18057a310();
      FUN_18057a4b0(uVar6,4,&UNK_1807d5ac8,&UNK_1807d5ae8,0x427);
    }
    uVar6 = 0xe0000001;
  }
  else {
    FUN_1806985d0(param_3,&plStack_d0,param_2);
    plVar9 = plStack_d0;
    if (plStack_d0 == (longlong *)0x0) {
      cVar5 = FUN_18057a5b0(3);
      if (cVar5 != '\0') {
        uVar6 = FUN_18057a310();
        FUN_18057a4b0(uVar6,3,&UNK_1807d5a88,&UNK_1807d5ae8,0x42d,param_2);
      }
      uVar6 = 0xe0000302;
    }
    else {
      plStack_150 = (longlong *)0x0;
      uVar6 = 0;
      plStack_148 = (longlong *)0x0;
      uStack_140 = 0;
      auStack_e8[0] = param_2;
      plStack_148 = (longlong *)FUN_1805a18b0(0,0,0);
      (**(code **)(*plVar9 + 0xe0))(plVar9,&plStack_148);
      plVar11 = (longlong *)*plStack_148;
      if (plVar11 != plStack_148) {
        do {
          FUN_1805dfb50(param_1,param_2,(int)plVar11[2]);
          plStack_88 = plStack_150;
          if (plStack_150 != (longlong *)0x0) {
            LOCK();
            plVar9 = plStack_150 + 1;
            *(int *)plVar9 = (int)*plVar9 + -1;
            UNLOCK();
            if ((int)*plVar9 == 0) {
              (**(code **)*plStack_150)(plStack_150);
              LOCK();
              piVar2 = (int *)((longlong)plStack_150 + 0xc);
              *piVar2 = *piVar2 + -1;
              UNLOCK();
              if (*piVar2 == 0) {
                (**(code **)(*plStack_88 + 8))();
              }
            }
          }
          pplVar7 = (longlong **)FUN_1805d6520(param_1,auStack_68,(int)plVar11[2]);
          plVar9 = plStack_60;
          plStack_f8 = (longlong *)0x0;
          plStack_f0 = (longlong *)0x0;
          if (&plStack_f8 != pplVar7) {
            plStack_f0 = pplVar7[1];
            pplVar7[1] = (longlong *)0x0;
            plStack_f8 = *pplVar7;
            *pplVar7 = (longlong *)0x0;
          }
          plStack_150 = plStack_f0;
          plVar12 = plStack_f8;
          if (plStack_60 != (longlong *)0x0) {
            LOCK();
            plVar4 = plStack_60 + 1;
            *(int *)plVar4 = (int)*plVar4 + -1;
            UNLOCK();
            if ((int)*plVar4 == 0) {
              (**(code **)*plStack_60)(plStack_60);
              LOCK();
              piVar2 = (int *)((longlong)plVar9 + 0xc);
              *piVar2 = *piVar2 + -1;
              UNLOCK();
              if (*piVar2 == 0) {
                (**(code **)(*plVar9 + 8))(plVar9);
              }
            }
          }
          if (plStack_f8 == (longlong *)0x0) {
            cVar5 = FUN_18057a5b0(3);
            if (cVar5 != '\0') {
              uVar8 = FUN_18057a310();
              FUN_18057a4b0(uVar8,3,&UNK_1807d5bd0,&UNK_1807d5ae8,0x446,(int)plVar11[2],plVar12);
            }
          }
          else {
            (**(code **)(*plStack_f8 + 200))(plStack_f8,param_2);
          }
          plVar11 = (longlong *)*plVar11;
          plVar9 = plStack_d0;
        } while (plVar11 != plStack_148);
      }
      uVar13 = (**(code **)(*plVar9 + 0xd8))(plVar9,&plStack_148);
      plVar11 = (longlong *)*plStack_148;
      if (plVar11 != plStack_148) {
        do {
          FUN_1805dfb50(param_1,(int)plVar11[2],param_2);
          plStack_78 = plStack_150;
          if (plStack_150 != (longlong *)0x0) {
            LOCK();
            plVar9 = plStack_150 + 1;
            *(int *)plVar9 = (int)*plVar9 + -1;
            UNLOCK();
            if ((int)*plVar9 == 0) {
              (**(code **)*plStack_150)(plStack_150);
              LOCK();
              piVar2 = (int *)((longlong)plStack_150 + 0xc);
              *piVar2 = *piVar2 + -1;
              UNLOCK();
              if (*piVar2 == 0) {
                (**(code **)(*plStack_78 + 8))();
              }
            }
          }
          pplVar7 = (longlong **)FUN_1805d6520(param_1,auStack_50,(int)plVar11[2]);
          plVar9 = plStack_48;
          plStack_108 = (longlong *)0x0;
          plStack_100 = (longlong *)0x0;
          if (&plStack_108 != pplVar7) {
            plStack_100 = pplVar7[1];
            pplVar7[1] = (longlong *)0x0;
            plStack_108 = *pplVar7;
            *pplVar7 = (longlong *)0x0;
          }
          plStack_150 = plStack_100;
          plVar12 = plStack_108;
          if (plStack_48 != (longlong *)0x0) {
            LOCK();
            plVar4 = plStack_48 + 1;
            *(int *)plVar4 = (int)*plVar4 + -1;
            UNLOCK();
            if ((int)*plVar4 == 0) {
              (**(code **)*plStack_48)(plStack_48);
              LOCK();
              piVar2 = (int *)((longlong)plVar9 + 0xc);
              *piVar2 = *piVar2 + -1;
              UNLOCK();
              if (*piVar2 == 0) {
                (**(code **)(*plVar9 + 8))(plVar9);
              }
            }
          }
          if (plStack_108 == (longlong *)0x0) {
            cVar5 = FUN_18057a5b0(3);
            uVar13 = extraout_XMM0_Da;
            if (cVar5 != '\0') {
              if ((uRam00000001808793b0 & 1) == 0) {
                uRam00000001808793b0 = uRam00000001808793b0 | 1;
                uRam0000000180879360 = 1;
                uRam0000000180879368 = 0;
                uRam0000000180879370 = 0;
                uRam0000000180879378 = 0;
                uRam0000000180879380 = 0;
                uRam0000000180879388 = 0;
                uRam0000000180879390 = 0;
                uRam0000000180879398 = 0;
                uRam00000001808793a0 = 0;
                FUN_180745c88(&UNK_18075e4e0);
              }
              uVar13 = FUN_18057a4b0(0x180879360,3,&UNK_1807d5bd0,&UNK_1807d5ae8,0x45a,
                                     (int)plVar11[2],plVar12);
            }
          }
          else {
            uVar13 = (**(code **)(*plStack_108 + 0xd0))(plStack_108,param_2);
          }
          plVar11 = (longlong *)*plVar11;
          plVar9 = plStack_d0;
        } while (plVar11 != plStack_148);
      }
      uVar3 = *(undefined4 *)((longlong)plVar9 + 0x1ac);
      uStack_130 = 0;
      plStack_138 = (longlong *)FUN_18058c5d0(uVar13,0,0);
      plStack_118 = (longlong *)0x0;
      uStack_110 = 0;
      plStack_118 = (longlong *)FUN_18058c5d0(extraout_XMM0_Da_00,0,0);
      uVar13 = (**(code **)(*plVar9 + 0xf0))(plVar9);
      FUN_1805dd580(param_1,&plStack_b0,uVar13);
      if (plStack_b0 == (longlong *)0x0) {
        cVar5 = FUN_18057a5b0(3);
        if (cVar5 != '\0') {
          if ((uRam00000001808793b0 & 1) == 0) {
            uRam00000001808793b0 = uRam00000001808793b0 | 1;
            uRam0000000180879360 = 1;
            uRam0000000180879368 = 0;
            uRam0000000180879370 = 0;
            uRam0000000180879378 = 0;
            uRam0000000180879380 = 0;
            uRam0000000180879388 = 0;
            uRam0000000180879390 = 0;
            uRam0000000180879398 = 0;
            uRam00000001808793a0 = 0;
            FUN_180745c88(&UNK_18075e4e0);
          }
          FUN_18057a4b0(0x180879360,3,&UNK_1807d5b98,&UNK_1807d5ae8,0x46b,uVar13);
        }
        FUN_18069a790(param_3,uVar3,&plStack_138);
      }
      else {
        FUN_1806a38f0(plStack_b0,param_2);
        plVar9 = plStack_b0 + 0x47;
        plStack_58 = plVar9;
        if (plVar9 != (longlong *)0x0) {
          EnterCriticalSection(plVar9);
        }
        if ((uRam000000018087957c & 1) == 0) {
          uRam000000018087957c = uRam000000018087957c | 1;
          FUN_1805d2e40();
          FUN_180745c88(&UNK_18075ec30);
        }
        FUN_18069a5e0(0x1808f6a10,plStack_b0 + 0x45,&plStack_138);
        if (plVar9 != (longlong *)0x0) {
          LeaveCriticalSection(plVar9);
        }
        FUN_180657260(plStack_b0,param_2);
        (**(code **)(*plStack_b0 + 0x150))(plStack_b0,&plStack_118);
      }
      plStack_128 = (longlong *)0x0;
      uStack_120 = 0;
      plStack_128 = (longlong *)FUN_1805a1950(&plStack_128,0,0);
      plVar11 = plStack_138;
      uVar13 = extraout_XMM0_Da_01;
      for (plVar9 = (longlong *)*plStack_138; plVar9 != plVar11; plVar9 = (longlong *)*plVar9) {
        uVar13 = (**(code **)(*(longlong *)plVar9[2] + 0x88))
                           ((longlong *)plVar9[2],param_2,&plStack_128);
      }
      uStack_d8 = 0;
      plStack_e0 = (longlong *)FUN_18058c5d0(uVar13,0,0);
      FUN_1805dd720(param_1,&plStack_e0);
      plVar12 = plStack_e0;
      for (plVar9 = (longlong *)*plStack_e0; plVar9 != plVar12; plVar9 = (longlong *)*plVar9) {
        (**(code **)(*(longlong *)plVar9[2] + 0x88))((longlong *)plVar9[2],param_2,&plStack_128);
      }
      FUN_1806985d0(param_3,&plStack_a0,uVar3);
      if (plStack_a0 != (longlong *)0x0) {
        uVar13 = (**(code **)(*plStack_a0 + 0x120))(plStack_a0,param_2);
        uStack_b8 = 0;
        plVar9 = (longlong *)FUN_1805a18b0(uVar13,0,0);
        plStack_c0 = plVar9;
        lVar10 = FUN_1805a2b50(extraout_XMM0_Da_02,plVar9,plVar9[1],auStack_e8);
        uStack_b8 = 1;
        plVar9[1] = lVar10;
        **(longlong **)(lVar10 + 8) = lVar10;
        FUN_1805ec3c0(param_1,uVar3,&plStack_c0);
        FUN_180657260(plStack_a0,param_2);
        (**(code **)(*plStack_a0 + 0x150))(plStack_a0,&plStack_118);
        plVar4 = plStack_c0;
        plVar9 = (longlong *)*plStack_c0;
        *plStack_c0 = (longlong)plStack_c0;
        plStack_c0[1] = (longlong)plStack_c0;
        while (plVar9 != plVar4) {
          plVar9 = (longlong *)*plVar9;
          __3_YAXPEAX_Z();
        }
        __3_YAXPEAX_Z(plVar4);
      }
      plVar4 = plStack_118;
      for (plVar9 = (longlong *)*plStack_118; plVar9 != plVar4; plVar9 = (longlong *)*plVar9) {
        (**(code **)(*(longlong *)plVar9[2] + 0x88))((longlong *)plVar9[2],param_2,&plStack_128);
      }
      FUN_1805e2dd0(param_1,&plStack_128);
      plVar9 = plStack_98;
      if (plStack_98 != (longlong *)0x0) {
        LOCK();
        plVar4 = plStack_98 + 1;
        *(int *)plVar4 = (int)*plVar4 + -1;
        UNLOCK();
        plVar12 = plStack_e0;
        plVar11 = plStack_138;
        if ((int)*plVar4 == 0) {
          (**(code **)*plStack_98)(plStack_98);
          LOCK();
          piVar2 = (int *)((longlong)plVar9 + 0xc);
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          plVar12 = plStack_e0;
          plVar11 = plStack_138;
          if (*piVar2 == 0) {
            (**(code **)(*plStack_98 + 8))();
            plVar12 = plStack_e0;
            plVar11 = plStack_138;
          }
        }
      }
      plVar9 = (longlong *)*plVar12;
      *plVar12 = (longlong)plVar12;
      plVar12[1] = (longlong)plVar12;
      if (plVar9 != plVar12) {
        do {
          plVar4 = (longlong *)*plVar9;
          plVar11 = (longlong *)plVar9[3];
          if (plVar11 != (longlong *)0x0) {
            LOCK();
            plVar1 = plVar11 + 1;
            *(int *)plVar1 = (int)*plVar1 + -1;
            UNLOCK();
            plVar12 = plStack_e0;
            if ((int)*plVar1 == 0) {
              (**(code **)*plVar11)(plVar11);
              LOCK();
              piVar2 = (int *)((longlong)plVar11 + 0xc);
              *piVar2 = *piVar2 + -1;
              UNLOCK();
              plVar12 = plStack_e0;
              if (*piVar2 == 0) {
                (**(code **)(*plVar11 + 8))(plVar11);
                plVar12 = plStack_e0;
              }
            }
          }
          __3_YAXPEAX_Z(plVar9);
          plVar9 = plVar4;
          plVar11 = plStack_138;
        } while (plVar4 != plVar12);
      }
      __3_YAXPEAX_Z(plVar12);
      plVar9 = (longlong *)*plStack_128;
      *plStack_128 = (longlong)plStack_128;
      plStack_128[1] = (longlong)plStack_128;
      uStack_120 = 0;
      if (plVar9 != plStack_128) {
        do {
          plVar12 = (longlong *)*plVar9;
          if (0xf < (ulonglong)plVar9[5]) {
            __3_YAXPEAX_Z(plVar9[2]);
          }
          plVar9[5] = 0xf;
          plVar9[4] = 0;
          *(undefined1 *)(plVar9 + 2) = 0;
          __3_YAXPEAX_Z(plVar9);
          plVar9 = plVar12;
        } while (plVar12 != plStack_128);
      }
      __3_YAXPEAX_Z();
      plVar9 = plStack_a8;
      if (plStack_a8 != (longlong *)0x0) {
        LOCK();
        plVar12 = plStack_a8 + 1;
        *(int *)plVar12 = (int)*plVar12 + -1;
        UNLOCK();
        plVar11 = plStack_138;
        if ((int)*plVar12 == 0) {
          (**(code **)*plStack_a8)(plStack_a8);
          LOCK();
          piVar2 = (int *)((longlong)plVar9 + 0xc);
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          plVar11 = plStack_138;
          if (*piVar2 == 0) {
            (**(code **)(*plStack_a8 + 8))();
            plVar11 = plStack_138;
          }
        }
      }
      plVar9 = (longlong *)*plStack_118;
      *plStack_118 = (longlong)plStack_118;
      plStack_118[1] = (longlong)plStack_118;
      uStack_110 = 0;
      if (plVar9 != plStack_118) {
        do {
          plVar12 = (longlong *)*plVar9;
          plVar11 = (longlong *)plVar9[3];
          if (plVar11 != (longlong *)0x0) {
            LOCK();
            plVar4 = plVar11 + 1;
            *(int *)plVar4 = (int)*plVar4 + -1;
            UNLOCK();
            if ((int)*plVar4 == 0) {
              (**(code **)*plVar11)(plVar11);
              LOCK();
              piVar2 = (int *)((longlong)plVar11 + 0xc);
              *piVar2 = *piVar2 + -1;
              UNLOCK();
              if (*piVar2 == 0) {
                (**(code **)(*plVar11 + 8))(plVar11);
              }
            }
          }
          __3_YAXPEAX_Z(plVar9);
          plVar9 = plVar12;
          plVar11 = plStack_138;
        } while (plVar12 != plStack_118);
      }
      __3_YAXPEAX_Z();
      plVar9 = (longlong *)*plVar11;
      *plVar11 = (longlong)plVar11;
      plVar11[1] = (longlong)plVar11;
      if (plVar9 != plVar11) {
        do {
          plVar12 = (longlong *)*plVar9;
          plVar4 = (longlong *)plVar9[3];
          if (plVar4 != (longlong *)0x0) {
            LOCK();
            plVar1 = plVar4 + 1;
            *(int *)plVar1 = (int)*plVar1 + -1;
            UNLOCK();
            plVar11 = plStack_138;
            if ((int)*plVar1 == 0) {
              (**(code **)*plVar4)(plVar4);
              LOCK();
              piVar2 = (int *)((longlong)plVar4 + 0xc);
              *piVar2 = *piVar2 + -1;
              UNLOCK();
              plVar11 = plStack_138;
              if (*piVar2 == 0) {
                (**(code **)(*plVar4 + 8))(plVar4);
                plVar11 = plStack_138;
              }
            }
          }
          __3_YAXPEAX_Z(plVar9);
          plVar9 = plVar12;
        } while (plVar12 != plVar11);
      }
      __3_YAXPEAX_Z(plVar11);
      plVar9 = (longlong *)*plStack_148;
      *plStack_148 = (longlong)plStack_148;
      plStack_148[1] = (longlong)plStack_148;
      uStack_140 = 0;
      if (plVar9 != plStack_148) {
        do {
          plVar9 = (longlong *)*plVar9;
          __3_YAXPEAX_Z();
        } while (plVar9 != plStack_148);
      }
      __3_YAXPEAX_Z(plStack_148);
      if (plStack_150 != (longlong *)0x0) {
        LOCK();
        plVar9 = plStack_150 + 1;
        *(int *)plVar9 = (int)*plVar9 + -1;
        UNLOCK();
        if ((int)*plVar9 == 0) {
          (**(code **)*plStack_150)(plStack_150);
          LOCK();
          piVar2 = (int *)((longlong)plStack_150 + 0xc);
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          if (*piVar2 == 0) {
            (**(code **)(*plStack_150 + 8))();
            uVar6 = 0;
          }
        }
      }
    }
    plVar9 = plStack_c8;
    if (plStack_c8 != (longlong *)0x0) {
      LOCK();
      plVar11 = plStack_c8 + 1;
      *(int *)plVar11 = (int)*plVar11 + -1;
      UNLOCK();
      if ((int)*plVar11 == 0) {
        (**(code **)*plStack_c8)(plStack_c8);
        LOCK();
        piVar2 = (int *)((longlong)plVar9 + 0xc);
        *piVar2 = *piVar2 + -1;
        UNLOCK();
        if (*piVar2 == 0) {
          (**(code **)(*plStack_c8 + 8))();
        }
      }
    }
  }
  return uVar6;
}

