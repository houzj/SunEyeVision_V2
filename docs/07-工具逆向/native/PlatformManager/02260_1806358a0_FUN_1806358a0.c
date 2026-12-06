
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1806358a0(undefined8 param_1,char *param_2,undefined8 param_3,undefined8 param_4)

{
  int *piVar1;
  longlong *plVar2;
  longlong lVar3;
  undefined8 *puVar4;
  char cVar5;
  undefined4 uVar6;
  int iVar7;
  undefined8 uVar8;
  undefined8 *puVar9;
  longlong *plVar10;
  char *pcVar11;
  longlong *plVar12;
  longlong lVar13;
  undefined4 extraout_XMM0_Da;
  undefined1 auStack_248 [32];
  undefined1 *puStack_228;
  char *pcStack_220;
  undefined1 *puStack_218;
  int iStack_210;
  longlong *plStack_208;
  longlong lStack_200;
  undefined8 *puStack_1f8;
  undefined8 *puStack_1f0;
  undefined8 uStack_1e8;
  undefined8 uStack_1e0;
  longlong alStack_1d8 [2];
  undefined8 uStack_1c8;
  ulonglong uStack_1c0;
  char cStack_1b8;
  undefined7 uStack_1b7;
  undefined8 uStack_1a8;
  ulonglong uStack_1a0;
  undefined1 uStack_198;
  undefined7 uStack_197;
  undefined8 uStack_188;
  ulonglong uStack_180;
  undefined1 uStack_178;
  undefined8 uStack_168;
  undefined8 uStack_160;
  char acStack_158 [256];
  ulonglong uStack_58;
  longlong lVar14;
  
  uStack_1e0 = 0xfffffffffffffffe;
  uStack_58 = _DAT_1808559e0 ^ (ulonglong)auStack_248;
  if (param_2 == (char *)0x0) {
    cVar5 = FUN_18057a5b0(4);
    if (cVar5 != '\0') {
      uVar8 = FUN_18057a310();
      pcStack_220 = "NULL == pszInParam";
      puStack_228 = (undefined1 *)CONCAT44(puStack_228._4_4_,0x1d92);
      FUN_18057a4b0(uVar8,4,&UNK_1807cc748,&UNK_1807e3190);
    }
  }
  else {
    cVar5 = FUN_18057a5b0(2);
    if (cVar5 != '\0') {
      uVar8 = FUN_18057a310();
      puStack_228 = (undefined1 *)CONCAT44(puStack_228._4_4_,0x1d94);
      pcStack_220 = param_2;
      FUN_18057a4b0(uVar8,2,&UNK_1807e32b8,&UNK_1807e3190);
    }
    lVar13 = 0;
    puStack_1f8 = (undefined8 *)0x0;
    puStack_1f0 = (undefined8 *)0x0;
    uStack_1e8 = 0;
    uStack_180 = 0xf;
    uStack_188 = 0;
    uStack_198 = 0;
    if (*param_2 != '\0') {
      lVar13 = -1;
      do {
        lVar13 = lVar13 + 1;
      } while (param_2[lVar13] != '\0');
    }
    FUN_180577de0(&uStack_198,param_2,lVar13);
    FUN_18058cf50(&uStack_198,&UNK_1807cc60c,&puStack_1f8);
    if (0xf < uStack_180) {
      __3_YAXPEAX_Z(CONCAT71(uStack_197,uStack_198));
    }
    if ((ulonglong)((longlong)puStack_1f0 - (longlong)puStack_1f8 >> 5) < 2) {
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
        pcStack_220 = "vctStr.size() < 2";
        puStack_228 = (undefined1 *)CONCAT44(puStack_228._4_4_,0x1d9c);
        FUN_18057a4b0(0x180879360,4,&UNK_1807cc748,&UNK_1807e3190);
      }
      puVar4 = puStack_1f0;
      puVar9 = puStack_1f8;
      if (puStack_1f8 == (undefined8 *)0x0) goto code_r0x0001806360dc;
      for (; puVar9 != puVar4; puVar9 = puVar9 + 4) {
        if (0xf < (ulonglong)puVar9[3]) {
          __3_YAXPEAX_Z(*puVar9);
        }
        puVar9[3] = 0xf;
        puVar9[2] = 0;
        *(undefined1 *)puVar9 = 0;
      }
    }
    else {
      puVar9 = puStack_1f8;
      if (0xf < (ulonglong)puStack_1f8[3]) {
        puVar9 = (undefined8 *)*puStack_1f8;
      }
      uVar6 = atoi(puVar9);
      plStack_208 = (longlong *)0x0;
      lStack_200 = 0;
      plStack_208 = (longlong *)FUN_180596c10(extraout_XMM0_Da,0,0);
      FUN_180636e60(param_1,uVar6,puStack_1f8 + 4,&plStack_208);
      if (lStack_200 == 0) {
        cVar5 = FUN_18057a5b0(4);
        if (cVar5 != '\0') {
          uVar8 = FUN_18057a310();
          pcStack_220 = "Relation module list is empty.";
          puStack_228 = (undefined1 *)CONCAT44(puStack_228._4_4_,0x1da3);
          FUN_18057a4b0(uVar8,4,&UNK_1807cc748,&UNK_1807e3190);
        }
        plVar12 = (longlong *)*plStack_208;
        *plStack_208 = (longlong)plStack_208;
        plStack_208[1] = (longlong)plStack_208;
        lStack_200 = 0;
        if (plVar12 != plStack_208) {
          do {
            plVar2 = (longlong *)*plVar12;
            if (0xf < (ulonglong)plVar12[6]) {
              __3_YAXPEAX_Z(plVar12[3]);
            }
            plVar12[6] = 0xf;
            plVar12[5] = 0;
            *(undefined1 *)(plVar12 + 3) = 0;
            __3_YAXPEAX_Z(plVar12);
            plVar12 = plVar2;
          } while (plVar2 != plStack_208);
        }
        __3_YAXPEAX_Z();
        puVar4 = puStack_1f0;
        puVar9 = puStack_1f8;
        if (puStack_1f8 == (undefined8 *)0x0) goto code_r0x0001806360dc;
        for (; puVar9 != puVar4; puVar9 = puVar9 + 4) {
          if (0xf < (ulonglong)puVar9[3]) {
            __3_YAXPEAX_Z(*puVar9);
          }
          puVar9[3] = 0xf;
          puVar9[2] = 0;
          *(undefined1 *)puVar9 = 0;
        }
      }
      else {
        uStack_160 = 0xf;
        uStack_168 = 0;
        uStack_178 = 0;
        uStack_1a0 = 0xf;
        uStack_1a8 = 0;
        cStack_1b8 = '\0';
        FUN_180577de0(&cStack_1b8,&UNK_1807e3028,0x16);
        acStack_158[0] = '\0';
        func_0x000180746610(acStack_158 + 1,0,0xff);
        plVar2 = plStack_208;
        uStack_1c0 = 0xf;
        uStack_1c8 = 0;
        alStack_1d8[0]._0_1_ = 0;
        for (plVar12 = (longlong *)*plStack_208; plVar12 != plVar2; plVar12 = (longlong *)*plVar12)
        {
          lVar13 = 0;
          plVar10 = plVar12 + 3;
          if (2 < (ulonglong)((longlong)puStack_1f0 - (longlong)puStack_1f8 >> 5)) {
            plVar10 = puStack_1f8 + 8;
          }
          if (alStack_1d8 != plVar10) {
            FUN_180577f30(alStack_1d8,plVar10,0,0xffffffffffffffff);
          }
          puStack_228 = (undefined1 *)alStack_1d8;
          if (0xf < uStack_1c0) {
            puStack_228 = (undefined1 *)CONCAT71(alStack_1d8[0]._1_7_,(undefined1)alStack_1d8[0]);
          }
          _snprintf(acStack_158,0xff,&UNK_1807e3128,(int)plVar12[2]);
          if (acStack_158[0] != '\0') {
            lVar14 = -1;
            do {
              lVar13 = lVar14 + 1;
              lVar3 = lVar14 + 1;
              lVar14 = lVar13;
            } while (acStack_158[lVar3] != '\0');
          }
          FUN_180581e20(&cStack_1b8,acStack_158,lVar13);
          FUN_180581e20(&cStack_1b8,&UNK_1807e3124);
          if ((uRam0000000180976944 & 1) == 0) {
            uRam0000000180976944 = uRam0000000180976944 | 1;
            puRam0000000180976948 = &UNK_1807ecd40;
            uRam0000000180976950 = 0;
            uRam0000000180976958 = 0;
            FUN_180745c88(FUN_18075fac0);
          }
          if (&stack0x00000000 == (undefined1 *)0x158) {
            iVar7 = -0x1fffffff;
code_r0x000180635db1:
            cVar5 = FUN_18057a5b0(4);
            if (cVar5 != '\0') {
              plVar10 = alStack_1d8;
              if (0xf < uStack_1c0) {
                plVar10 = (longlong *)CONCAT71(alStack_1d8[0]._1_7_,(undefined1)alStack_1d8[0]);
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
              pcStack_220 = (char *)CONCAT44(pcStack_220._4_4_,(int)plVar12[2]);
              puStack_228 = (undefined1 *)CONCAT44(puStack_228._4_4_,0x1dba);
              puStack_218 = (undefined1 *)plVar10;
              iStack_210 = iVar7;
              FUN_18057a4b0(0x180879360,4,&UNK_1807e30f8,&UNK_1807e3190);
            }
          }
          else {
            iVar7 = FUN_1806b11a0(0x180976948,acStack_158,param_3,param_4);
            if (iVar7 != 0) goto code_r0x000180635db1;
          }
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
        plVar12 = plRam0000000180879370;
        lVar13 = lRam0000000180879368;
        if (plRam0000000180879370 != (longlong *)0x0) {
          LOCK();
          *(int *)(plRam0000000180879370 + 1) = (int)plRam0000000180879370[1] + 1;
          UNLOCK();
        }
        if (lVar13 == 0) {
          if (plVar12 != (longlong *)0x0) {
            LOCK();
            plVar2 = plVar12 + 1;
            *(int *)plVar2 = (int)*plVar2 + -1;
            UNLOCK();
            if ((int)*plVar2 == 0) {
              (**(code **)*plVar12)(plVar12);
              LOCK();
              piVar1 = (int *)((longlong)plVar12 + 0xc);
              *piVar1 = *piVar1 + -1;
              UNLOCK();
              if (*piVar1 == 0) {
                (**(code **)(*plVar12 + 8))(plVar12);
              }
            }
          }
        }
        else {
          iVar7 = *(int *)(lVar13 + 0x40);
          if (plVar12 != (longlong *)0x0) {
            LOCK();
            plVar2 = plVar12 + 1;
            *(int *)plVar2 = (int)*plVar2 + -1;
            UNLOCK();
            if ((int)*plVar2 == 0) {
              (**(code **)*plVar12)(plVar12);
              LOCK();
              piVar1 = (int *)((longlong)plVar12 + 0xc);
              *piVar1 = *piVar1 + -1;
              UNLOCK();
              if (*piVar1 == 0) {
                (**(code **)(*plVar12 + 8))(plVar12);
              }
            }
          }
          if (iVar7 < 3) {
            pcVar11 = &cStack_1b8;
            if (0xf < uStack_1a0) {
              pcVar11 = (char *)CONCAT71(uStack_1b7,cStack_1b8);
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
            puStack_228 = (undefined1 *)CONCAT44(puStack_228._4_4_,0x1dbd);
            pcStack_220 = pcVar11;
            FUN_18057a4b0(0x180879360,2,&UNK_1807cc748,&UNK_1807e3190);
          }
        }
        if (0xf < uStack_1c0) {
          __3_YAXPEAX_Z(CONCAT71(alStack_1d8[0]._1_7_,(undefined1)alStack_1d8[0]));
        }
        uStack_1c0 = 0xf;
        uStack_1c8 = 0;
        alStack_1d8[0]._0_1_ = 0;
        if (0xf < uStack_1a0) {
          __3_YAXPEAX_Z(CONCAT71(uStack_1b7,cStack_1b8));
        }
        uStack_1a0 = 0xf;
        uStack_1a8 = 0;
        cStack_1b8 = '\0';
        plVar12 = (longlong *)*plStack_208;
        *plStack_208 = (longlong)plStack_208;
        plStack_208[1] = (longlong)plStack_208;
        lStack_200 = 0;
        if (plVar12 != plStack_208) {
          do {
            plVar2 = (longlong *)*plVar12;
            if (0xf < (ulonglong)plVar12[6]) {
              __3_YAXPEAX_Z(plVar12[3]);
            }
            plVar12[6] = 0xf;
            plVar12[5] = 0;
            *(undefined1 *)(plVar12 + 3) = 0;
            __3_YAXPEAX_Z(plVar12);
            plVar12 = plVar2;
          } while (plVar2 != plStack_208);
        }
        __3_YAXPEAX_Z();
        if (puStack_1f8 == (undefined8 *)0x0) goto code_r0x0001806360dc;
        __Orphan_all__Container_base0_std__QEAAXXZ(&puStack_1f8);
        puVar4 = puStack_1f0;
        for (puVar9 = puStack_1f8; puVar9 != puVar4; puVar9 = puVar9 + 4) {
          if (0xf < (ulonglong)puVar9[3]) {
            __3_YAXPEAX_Z(*puVar9);
          }
          puVar9[3] = 0xf;
          puVar9[2] = 0;
          *(undefined1 *)puVar9 = 0;
        }
      }
    }
    __3_YAXPEAX_Z(puStack_1f8);
  }
code_r0x0001806360dc:
  FUN_180745b60(uStack_58 ^ (ulonglong)auStack_248);
  return;
}

