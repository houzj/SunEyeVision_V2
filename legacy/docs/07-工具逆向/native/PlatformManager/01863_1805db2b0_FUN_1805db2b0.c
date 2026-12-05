
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1805db2b0(longlong param_1,undefined8 param_2,uint *param_3,undefined8 *param_4)

{
  longlong *plVar1;
  int *piVar2;
  longlong lVar3;
  int iVar4;
  longlong *plVar5;
  char cVar6;
  undefined4 uVar7;
  int iVar8;
  undefined8 uVar9;
  longlong lVar10;
  undefined8 *puVar11;
  undefined8 *puVar12;
  undefined1 *puVar13;
  undefined8 *puVar14;
  undefined8 *puVar15;
  longlong *plVar16;
  undefined4 extraout_XMM0_Da;
  undefined1 auStack_1a8 [32];
  undefined8 ***pppuStack_188;
  undefined1 *puStack_180;
  undefined4 uStack_178;
  uint auStack_168 [2];
  undefined8 uStack_160;
  longlong *plStack_158;
  undefined8 *puStack_150;
  undefined *puStack_148;
  uint *puStack_140;
  undefined8 uStack_138;
  uint *puStack_130;
  undefined8 uStack_128;
  undefined *puStack_120;
  undefined1 *puStack_118;
  undefined8 ***pppuStack_110;
  undefined8 uStack_108;
  longlong *plStack_100;
  longlong *plStack_f0;
  longlong lStack_e8;
  undefined8 uStack_e0;
  undefined1 uStack_d8;
  undefined7 uStack_d7;
  undefined8 uStack_c8;
  ulonglong uStack_c0;
  undefined8 **appuStack_b8 [2];
  undefined8 uStack_a8;
  ulonglong uStack_a0;
  undefined8 ***apppuStack_98 [3];
  ulonglong uStack_80;
  undefined8 auStack_78 [3];
  ulonglong uStack_60;
  undefined1 uStack_58;
  undefined4 uStack_57;
  undefined2 uStack_53;
  undefined1 uStack_51;
  ulonglong uStack_50;
  
  uStack_e0 = 0xfffffffffffffffe;
  uStack_50 = _DAT_1808559e0 ^ (ulonglong)auStack_1a8;
  uStack_138 = param_2;
  puStack_130 = param_3;
  cVar6 = FUN_18057a5b0(2);
  if (cVar6 != '\0') {
    uVar9 = FUN_18057a310();
    pppuStack_188 = (undefined8 ***)CONCAT44(pppuStack_188._4_4_,0xb90);
    FUN_18057a4b0(uVar9,2,&UNK_1807d6de0,&UNK_1807d6c88);
  }
  auStack_168[0] = 0;
  lVar3 = param_1 + 0x7d3c0;
  lStack_e8 = lVar3;
  if (lVar3 != 0) {
    EnterCriticalSection(lVar3);
    EnterCriticalSection(lVar3);
  }
  uVar9 = *(undefined8 *)(param_1 + 0x7d3f0);
  if (lVar3 != 0) {
    LeaveCriticalSection(lVar3);
  }
  if (*(int *)(param_1 + 0x7d3b4) <= (int)uVar9) {
    cVar6 = FUN_18057a5b0(4);
    if (cVar6 != '\0') {
      uVar7 = FUN_1805dd9e0(param_1);
      uVar9 = FUN_18057a310();
      uStack_178 = *(undefined4 *)(param_1 + 0x7d3b4);
      puStack_180 = (undefined1 *)CONCAT44(puStack_180._4_4_,uVar7);
      pppuStack_188 = (undefined8 ***)CONCAT44(pppuStack_188._4_4_,0xb9d);
      FUN_18057a4b0(uVar9,4,&UNK_1807d6da0,&UNK_1807d6c88);
    }
    if (lVar3 != 0) {
      LeaveCriticalSection(lVar3);
    }
    goto code_r0x0001805dbaea;
  }
  iVar8 = FUN_1805ee970(param_1,auStack_168);
  if (iVar8 == 0) {
    puStack_150 = (undefined8 *)FUN_180746068(0x2f8,0x180878bb9);
    if (puStack_150 == (undefined8 *)0x0) {
      lVar10 = 0;
    }
    else {
      lVar10 = FUN_1806a3030(puStack_150);
    }
    if (lVar10 != 0) {
      uStack_108 = 0;
      plStack_100 = (longlong *)0x0;
      uStack_160 = 0;
      plStack_158 = (longlong *)0x0;
      FUN_1805fbef0(&uStack_160,lVar10);
      plVar16 = plStack_158;
      uVar9 = uStack_160;
      plStack_100 = plStack_158;
      uStack_108 = uStack_160;
      puVar11 = *(undefined8 **)(param_1 + 0x7d3e8);
      cVar6 = *(char *)((longlong)puVar11[1] + 0x19);
      puVar15 = puVar11;
      puVar14 = (undefined8 *)puVar11[1];
      while (cVar6 == '\0') {
        if (*(int *)(puVar14 + 4) < (int)auStack_168[0]) {
          puVar12 = (undefined8 *)puVar14[2];
          puVar14 = puVar15;
        }
        else {
          puVar12 = (undefined8 *)*puVar14;
        }
        puVar15 = puVar14;
        puVar14 = puVar12;
        cVar6 = *(char *)((longlong)puVar12 + 0x19);
      }
      if ((puVar15 == puVar11) || ((int)auStack_168[0] < *(int *)(puVar15 + 4))) {
        puStack_140 = auStack_168;
        pppuStack_188 = (undefined8 ***)FUN_1805a2dc0(param_1 + 0x7d3e8,auStack_168[0],&puStack_140)
        ;
        FUN_1805a2e00(param_1 + 0x7d3e8,&puStack_150,puVar15,pppuStack_188 + 4);
        puVar15 = puStack_150;
      }
      if (plVar16 != (longlong *)0x0) {
        LOCK();
        *(int *)(plVar16 + 1) = (int)plVar16[1] + 1;
        UNLOCK();
        uVar9 = uStack_160;
        plVar16 = plStack_158;
      }
      plVar5 = (longlong *)puVar15[6];
      puVar15[6] = plVar16;
      puVar15[5] = uVar9;
      plStack_f0 = plVar5;
      if (plVar5 != (longlong *)0x0) {
        LOCK();
        plVar1 = plVar5 + 1;
        *(int *)plVar1 = (int)*plVar1 + -1;
        UNLOCK();
        plVar16 = plStack_158;
        if ((int)*plVar1 == 0) {
          (**(code **)*plVar5)(plVar5);
          LOCK();
          piVar2 = (int *)((longlong)plVar5 + 0xc);
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          plVar16 = plStack_158;
          if (*piVar2 == 0) {
            (**(code **)(*plStack_f0 + 8))();
            plVar16 = plStack_158;
          }
        }
      }
      plVar5 = plStack_158;
      if (plVar16 != (longlong *)0x0) {
        LOCK();
        plVar16 = plVar16 + 1;
        *(int *)plVar16 = (int)*plVar16 + -1;
        UNLOCK();
        if ((int)*plVar16 == 0) {
          (**(code **)*plStack_158)(plStack_158);
          LOCK();
          piVar2 = (int *)((longlong)plVar5 + 0xc);
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          if (*piVar2 == 0) {
            (**(code **)(*plStack_158 + 8))();
          }
        }
      }
      if (lVar3 != 0) {
        LeaveCriticalSection(lVar3);
      }
      puStack_148 = &UNK_1807ea4f0;
      puVar11 = (undefined8 *)FUN_18069e8d0(&puStack_148,auStack_78,auStack_168[0],uStack_138);
      if (param_4 != puVar11) {
        if (0xf < (ulonglong)param_4[3]) {
          __3_YAXPEAX_Z(*param_4);
        }
        param_4[3] = 0xf;
        param_4[2] = 0;
        *(undefined1 *)param_4 = 0;
        if ((ulonglong)puVar11[3] < 0x10) {
          if (puVar11[2] != -1) {
            memmove(param_4,puVar11);
          }
        }
        else {
          *param_4 = *puVar11;
          *puVar11 = 0;
        }
        param_4[2] = puVar11[2];
        param_4[3] = puVar11[3];
        puVar11[3] = 0xf;
        puVar11[2] = 0;
        *(undefined1 *)puVar11 = 0;
      }
      if (0xf < uStack_60) {
        __3_YAXPEAX_Z(auStack_78[0]);
      }
      FUN_18058c670(apppuStack_98);
      LOCK();
      *(int *)(param_1 + 0x7d420) = *(int *)(param_1 + 0x7d420) + 1;
      UNLOCK();
      uVar7 = *(undefined4 *)(param_1 + 0x7d420);
      uStack_c0 = 0xf;
      uStack_c8 = 0;
      uStack_d8 = 0;
      FUN_180577de0(&uStack_d8,&UNK_1807c90ad,0);
      uVar9 = func_0x000180577f10(param_4);
      puStack_180 = &uStack_d8;
      pppuStack_188 = apppuStack_98;
      iVar8 = FUN_1806649b0(extraout_XMM0_Da,uVar7,auStack_168[0],uVar9);
      if (iVar8 == 0) {
        uStack_a0 = 0xf;
        uStack_a8 = 0;
        appuStack_b8[0]._0_1_ = 0;
        FUN_180577de0(appuStack_b8,&UNK_1807c90ad,0);
        puVar13 = &uStack_d8;
        if (0xf < uStack_c0) {
          puVar13 = (undefined1 *)CONCAT71(uStack_d7,uStack_d8);
        }
        puStack_180 = (undefined1 *)((ulonglong)puStack_180 & 0xffffffffffffff00);
        pppuStack_188 = appuStack_b8;
        iVar8 = FUN_1805de710(param_1,puVar13,uStack_c8,uVar7);
        if (iVar8 == 0) {
          uVar7 = FUN_1805d4da0(param_1);
          uStack_178 = 0;
          puStack_180 = (undefined1 *)((ulonglong)puStack_180 & 0xffffffff00000000);
          pppuStack_188 = (undefined8 ***)CONCAT44(pppuStack_188._4_4_,uVar7);
          iVar8 = FUN_1806a32e0(lVar10,auStack_168[0],param_4,0);
          if (iVar8 == 0) {
            puStack_118 = (undefined1 *)0x0;
            pppuStack_110 = (undefined8 ***)0x0;
            puStack_120 = &UNK_1807d6e00;
            uStack_128 = func_0x000180577f10(param_4);
            uStack_58 = 0;
            uStack_57 = 0;
            uStack_53 = 0;
            uStack_51 = 0;
            _snprintf(&uStack_58,7,&UNK_1807c90b0,1);
            puStack_118 = &uStack_58;
            pppuStack_110 = apppuStack_98;
            if (0xf < uStack_80) {
              pppuStack_110 = apppuStack_98[0];
            }
            FUN_180652e70(lVar10,&uStack_128,auStack_168[0]);
            iVar8 = (**(code **)(*(longlong *)(lVar10 + 0x218) + 0x30))
                              ((longlong *)(lVar10 + 0x218),100);
            if (iVar8 != 0) {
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
              lVar3 = lRam0000000180879368;
              if (plRam0000000180879370 != (longlong *)0x0) {
                LOCK();
                *(int *)(plRam0000000180879370 + 1) = (int)plRam0000000180879370[1] + 1;
                UNLOCK();
              }
              if (lVar3 == 0) {
                if (plVar16 != (longlong *)0x0) {
                  LOCK();
                  plVar5 = plVar16 + 1;
                  *(int *)plVar5 = (int)*plVar5 + -1;
                  UNLOCK();
                  if ((int)*plVar5 == 0) {
                    (**(code **)*plVar16)(plVar16);
                    LOCK();
                    piVar2 = (int *)((longlong)plVar16 + 0xc);
                    *piVar2 = *piVar2 + -1;
                    UNLOCK();
                    if (*piVar2 == 0) {
                      (**(code **)(*plVar16 + 8))(plVar16);
                    }
                  }
                }
              }
              else {
                iVar4 = *(int *)(lVar3 + 0x40);
                if (plVar16 != (longlong *)0x0) {
                  LOCK();
                  plVar5 = plVar16 + 1;
                  *(int *)plVar5 = (int)*plVar5 + -1;
                  UNLOCK();
                  if ((int)*plVar5 == 0) {
                    (**(code **)*plVar16)(plVar16);
                    LOCK();
                    piVar2 = (int *)((longlong)plVar16 + 0xc);
                    *piVar2 = *piVar2 + -1;
                    UNLOCK();
                    if (*piVar2 == 0) {
                      (**(code **)(*plVar16 + 8))(plVar16);
                    }
                  }
                }
                if (iVar4 < 5) {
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
                  pppuStack_188 = (undefined8 ***)CONCAT44(pppuStack_188._4_4_,0xbf6);
                  FUN_18057a4b0(0x180879360,4,&UNK_1807d6f18,&UNK_1807d6c88);
                }
              }
            }
            *puStack_130 = auStack_168[0];
          }
          else {
            cVar6 = FUN_18057a5b0(4);
            if (cVar6 != '\0') {
              uVar9 = FUN_18057a310();
              puStack_180 = (undefined1 *)CONCAT44(puStack_180._4_4_,auStack_168[0]);
              pppuStack_188 = (undefined8 ***)CONCAT44(pppuStack_188._4_4_,0xbd9);
              FUN_18057a4b0(uVar9,4,&UNK_1807d6e18,&UNK_1807d6c88);
            }
          }
        }
        else {
          cVar6 = FUN_18057a5b0(4);
          if (cVar6 != '\0') {
            uVar9 = FUN_18057a310();
            puStack_180 = (undefined1 *)CONCAT44(puStack_180._4_4_,iVar8);
            pppuStack_188 = (undefined8 ***)CONCAT44(pppuStack_188._4_4_,0xbd2);
            FUN_18057a4b0(uVar9,4,&UNK_1807d6e40,&UNK_1807d6c88);
          }
        }
        if (0xf < uStack_a0) {
          __3_YAXPEAX_Z(CONCAT71(appuStack_b8[0]._1_7_,appuStack_b8[0]._0_1_));
        }
        uStack_a0 = 0xf;
        uStack_a8 = 0;
        appuStack_b8[0]._0_1_ = 0;
      }
      else {
        cVar6 = FUN_18057a5b0(4);
        if (cVar6 != '\0') {
          uVar9 = FUN_18057a310();
          puStack_180 = (undefined1 *)CONCAT44(puStack_180._4_4_,iVar8);
          pppuStack_188 = (undefined8 ***)CONCAT44(pppuStack_188._4_4_,0xbca);
          FUN_18057a4b0(uVar9,4,&UNK_1807d6e68,&UNK_1807d6c88);
        }
      }
      if (0xf < uStack_c0) {
        __3_YAXPEAX_Z(CONCAT71(uStack_d7,uStack_d8));
      }
      uStack_d8 = 0;
      uStack_c8 = 0;
      uStack_c0 = 0xf;
      if (0xf < uStack_80) {
        __3_YAXPEAX_Z(apppuStack_98[0]);
      }
      goto code_r0x0001805dba9d;
    }
    cVar6 = FUN_18057a5b0(4);
    if (cVar6 != '\0') {
      uVar9 = FUN_18057a310();
      pppuStack_188 = (undefined8 ***)CONCAT44(pppuStack_188._4_4_,0xba9);
      FUN_18057a4b0(uVar9,4,&UNK_1807d6d60,&UNK_1807d6c88);
    }
    if (lVar3 != 0) {
      LeaveCriticalSection(lVar3);
    }
code_r0x0001805dbaa2:
    FUN_1805dc690(param_1,auStack_168[0],1);
  }
  else {
    cVar6 = FUN_18057a5b0(4);
    if (cVar6 != '\0') {
      uVar9 = FUN_18057a310();
      pppuStack_188 = (undefined8 ***)CONCAT44(pppuStack_188._4_4_,0xba3);
      FUN_18057a4b0(uVar9,4,&UNK_1807d6d80,&UNK_1807d6c88);
    }
    if (lVar3 != 0) {
      LeaveCriticalSection(lVar3);
    }
code_r0x0001805dba9d:
    if (iVar8 != 0) goto code_r0x0001805dbaa2;
  }
  cVar6 = FUN_18057a5b0(2);
  if (cVar6 != '\0') {
    uVar9 = FUN_18057a310();
    pppuStack_188 = (undefined8 ***)CONCAT44(pppuStack_188._4_4_,0xc02);
    FUN_18057a4b0(uVar9,2,&UNK_1807d6ef8,&UNK_1807d6c88);
  }
code_r0x0001805dbaea:
  FUN_180745b60(uStack_50 ^ (ulonglong)auStack_1a8);
  return;
}

