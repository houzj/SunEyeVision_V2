
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1805c6ba0(undefined8 param_1,longlong param_2,longlong *param_3,longlong *param_4,
                  longlong *param_5,longlong *param_6)

{
  longlong lVar1;
  longlong *plVar2;
  char cVar3;
  undefined8 uVar4;
  longlong lVar5;
  longlong lVar6;
  longlong lVar7;
  longlong lVar8;
  undefined1 *puVar9;
  longlong lVar10;
  longlong *plVar11;
  longlong *plVar12;
  longlong lVar13;
  undefined *puVar14;
  bool bVar15;
  undefined1 auStack_118 [32];
  undefined4 uStack_f8;
  longlong lStack_e8;
  longlong lStack_e0;
  longlong lStack_d8;
  longlong *plStack_d0;
  undefined8 uStack_c8;
  undefined1 uStack_c0;
  undefined7 uStack_bf;
  undefined8 uStack_b0;
  ulonglong uStack_a8;
  char acStack_a0 [40];
  undefined8 uStack_78;
  ulonglong uStack_60;
  ulonglong uStack_38;
  
  uStack_c8 = 0xfffffffffffffffe;
  uStack_38 = _DAT_1808559e0 ^ (ulonglong)auStack_118;
  plStack_d0 = param_4;
  if (param_2 == 0) {
    cVar3 = FUN_18057a5b0(4);
    if (cVar3 != '\0') {
      uVar4 = FUN_18057a310();
      uStack_f8 = 0x5eb;
      FUN_18057a4b0(uVar4,4,&UNK_1807d27c0,&UNK_1807d2698);
    }
    goto code_r0x0001805c7e6a;
  }
  acStack_a0[0] = '\0';
  acStack_a0[1] = '\0';
  acStack_a0[2] = '\0';
  acStack_a0[3] = '\0';
  acStack_a0[4] = '\0';
  acStack_a0[5] = '\0';
  acStack_a0[6] = '\0';
  acStack_a0[7] = '\0';
  acStack_a0[8] = '\0';
  acStack_a0[9] = '\0';
  acStack_a0[10] = '\0';
  acStack_a0[0xb] = '\0';
  acStack_a0[0xc] = '\0';
  acStack_a0[0xd] = '\0';
  acStack_a0[0xe] = '\0';
  acStack_a0[0xf] = '\0';
  acStack_a0[0x10] = '\0';
  acStack_a0[0x11] = '\0';
  acStack_a0[0x12] = '\0';
  acStack_a0[0x13] = '\0';
  acStack_a0[0x14] = '\0';
  acStack_a0[0x15] = '\0';
  acStack_a0[0x16] = '\0';
  acStack_a0[0x17] = '\0';
  acStack_a0[0x18] = '\0';
  acStack_a0[0x19] = '\0';
  acStack_a0[0x1a] = '\0';
  acStack_a0[0x1b] = '\0';
  acStack_a0[0x1c] = '\0';
  acStack_a0[0x1d] = '\0';
  acStack_a0[0x1e] = '\0';
  acStack_a0[0x1f] = 0;
  lStack_e0 = FUN_180746068(0x90,0x180878bb9);
  lVar10 = 0;
  lVar5 = lVar10;
  if (lStack_e0 != 0) {
    lVar5 = FUN_1806ac7e0(lStack_e0,&UNK_1807d1ce0);
  }
  lStack_d8 = lVar5;
  if (lVar5 == 0) {
    cVar3 = FUN_18057a5b0(4);
    if (cVar3 != '\0') {
      uVar4 = FUN_18057a310();
      uStack_f8 = 0x5f2;
      FUN_18057a4b0(uVar4,4,&UNK_1807d2790,&UNK_1807d2698);
    }
    goto code_r0x0001805c7e6a;
  }
  FUN_1806ac560(param_2,lVar5);
  lStack_e0 = FUN_180746068(0x90,0x180878bb9);
  lVar6 = lVar10;
  if (lStack_e0 != 0) {
    lVar6 = FUN_1806ac7e0(lStack_e0,&UNK_1807d2780);
  }
  if (lVar6 == 0) {
    cVar3 = FUN_18057a5b0(4);
    if (cVar3 != '\0') {
      uVar4 = FUN_18057a310();
      uStack_f8 = 0x5fc;
      FUN_18057a4b0(uVar4,4,&UNK_1807d2750,&UNK_1807d2698);
    }
    goto code_r0x0001805c7e6a;
  }
  FUN_1806ac560(lVar5,lVar6);
  uStack_a8 = 0xf;
  uStack_b0 = 0;
  uStack_c0 = 0;
  FUN_180577de0(&uStack_c0,&UNK_1807c90ad);
  plVar12 = *(longlong **)*param_3;
  if (plVar12 != (longlong *)*param_3) {
    do {
      lStack_e0 = FUN_180746068(0x90,0x180878bb9);
      lVar7 = lVar10;
      if (lStack_e0 != 0) {
        lVar7 = FUN_1806ac7e0(lStack_e0,&UNK_1807d2874);
      }
      if (lVar7 == 0) {
        cVar3 = FUN_18057a5b0(4);
        if (cVar3 == '\0') goto code_r0x0001805c7e57;
        uVar4 = FUN_18057a310();
        uStack_f8 = 0x60a;
        puVar14 = &UNK_1807d2830;
        goto code_r0x0001805c7e3d;
      }
      FUN_1806ac560(lVar6,lVar7);
      _snprintf(acStack_a0,0x1f,&UNK_1807c90b0,*(undefined4 *)((longlong)plVar12 + 0x24));
      lVar7 = lVar7 + 0x50;
      lVar8 = FUN_1806adcb0(lVar7,&UNK_1807d1d64);
      if (lVar8 != 0) {
        lVar13 = -1;
        do {
          lVar1 = lVar13 + 1;
          lVar13 = lVar13 + 1;
        } while (acStack_a0[lVar1] != '\0');
        FUN_1806aba90(lVar8 + 0x28,acStack_a0);
      }
      plVar11 = plVar12 + 5;
      if (0xf < (ulonglong)plVar12[8]) {
        plVar11 = (longlong *)*plVar11;
      }
      puVar9 = (undefined1 *)FUN_1806ab400(&uStack_78,plVar11);
      if (&uStack_c0 != puVar9) {
        if (0xf < uStack_a8) {
          __3_YAXPEAX_Z(CONCAT71(uStack_bf,uStack_c0));
        }
        uStack_a8 = 0xf;
        uStack_b0 = 0;
        uStack_c0 = 0;
        FUN_180581c90(&uStack_c0,puVar9);
      }
      if (0xf < uStack_60) {
        __3_YAXPEAX_Z(uStack_78);
      }
      puVar9 = &uStack_c0;
      if (0xf < uStack_a8) {
        puVar9 = (undefined1 *)CONCAT71(uStack_bf,uStack_c0);
      }
      lVar8 = FUN_1806adcb0(lVar7,&UNK_1807d1d1c);
      if (lVar8 != 0) {
        lVar13 = -1;
        do {
          lVar13 = lVar13 + 1;
        } while (puVar9[lVar13] != '\0');
        FUN_1806aba90(lVar8 + 0x28,puVar9);
      }
      _snprintf(acStack_a0,0x1f,&UNK_1807c90b0,(int)plVar12[2]);
      lVar8 = FUN_1806adcb0(lVar7,&UNK_1807d1d14);
      if (lVar8 != 0) {
        lVar13 = -1;
        do {
          lVar1 = lVar13 + 1;
          lVar13 = lVar13 + 1;
        } while (acStack_a0[lVar1] != '\0');
        FUN_1806aba90(lVar8 + 0x28,acStack_a0);
      }
      _snprintf(acStack_a0,0x1f,&UNK_1807c90b0,*(undefined4 *)((longlong)plVar12 + 0x14));
      lVar8 = FUN_1806adcb0(lVar7,&UNK_1807d1da0);
      if (lVar8 != 0) {
        lVar13 = -1;
        do {
          lVar1 = lVar13 + 1;
          lVar13 = lVar13 + 1;
        } while (acStack_a0[lVar1] != '\0');
        FUN_1806aba90(lVar8 + 0x28,acStack_a0);
      }
      plVar11 = plVar12 + 0xd;
      if (0xf < (ulonglong)plVar12[0x10]) {
        plVar11 = (longlong *)*plVar11;
      }
      lVar8 = FUN_1806adcb0(lVar7,&UNK_1807d1d90);
      if (lVar8 != 0) {
        lVar13 = -1;
        do {
          lVar13 = lVar13 + 1;
        } while (*(char *)((longlong)plVar11 + lVar13) != '\0');
        FUN_1806aba90(lVar8 + 0x28,plVar11);
      }
      plVar11 = plVar12 + 0x11;
      if (0xf < (ulonglong)plVar12[0x14]) {
        plVar11 = (longlong *)*plVar11;
      }
      puVar9 = (undefined1 *)FUN_1806ab400(&uStack_78,plVar11);
      if (&uStack_c0 != puVar9) {
        if (0xf < uStack_a8) {
          __3_YAXPEAX_Z(CONCAT71(uStack_bf,uStack_c0));
        }
        uStack_a8 = 0xf;
        uStack_b0 = 0;
        uStack_c0 = 0;
        FUN_180581c90(&uStack_c0,puVar9);
      }
      if (0xf < uStack_60) {
        __3_YAXPEAX_Z(uStack_78);
      }
      puVar9 = &uStack_c0;
      if (0xf < uStack_a8) {
        puVar9 = (undefined1 *)CONCAT71(uStack_bf,uStack_c0);
      }
      lVar8 = FUN_1806adcb0(lVar7,&UNK_1807d1d80);
      if (lVar8 != 0) {
        lVar13 = -1;
        do {
          lVar13 = lVar13 + 1;
        } while (puVar9[lVar13] != '\0');
        FUN_1806aba90(lVar8 + 0x28,puVar9);
      }
      plVar11 = plVar12 + 9;
      if (0xf < (ulonglong)plVar12[0xc]) {
        plVar11 = (longlong *)*plVar11;
      }
      puVar9 = (undefined1 *)FUN_1806ab400(&uStack_78,plVar11);
      if (&uStack_c0 != puVar9) {
        if (0xf < uStack_a8) {
          __3_YAXPEAX_Z(CONCAT71(uStack_bf,uStack_c0));
        }
        uStack_a8 = 0xf;
        uStack_b0 = 0;
        uStack_c0 = 0;
        FUN_180581c90(&uStack_c0,puVar9);
      }
      if (0xf < uStack_60) {
        __3_YAXPEAX_Z(uStack_78);
      }
      puVar9 = &uStack_c0;
      if (0xf < uStack_a8) {
        puVar9 = (undefined1 *)CONCAT71(uStack_bf,uStack_c0);
      }
      lVar8 = FUN_1806adcb0(lVar7,&UNK_1807d1d70);
      if (lVar8 != 0) {
        lVar13 = -1;
        do {
          lVar13 = lVar13 + 1;
        } while (puVar9[lVar13] != '\0');
        FUN_1806aba90(lVar8 + 0x28,puVar9);
      }
      _snprintf(acStack_a0,0x1f,&UNK_1807c90b0,*(undefined4 *)((longlong)plVar12 + 0x1c));
      lVar8 = FUN_1806adcb0(lVar7,&UNK_1807d1e00);
      if (lVar8 != 0) {
        lVar13 = -1;
        do {
          lVar1 = lVar13 + 1;
          lVar13 = lVar13 + 1;
        } while (acStack_a0[lVar1] != '\0');
        FUN_1806aba90(lVar8 + 0x28,acStack_a0);
      }
      _snprintf(acStack_a0,0x1f,&UNK_1807c90b0,(int)plVar12[4]);
      lVar8 = FUN_1806adcb0(lVar7,&UNK_1807d1df0);
      if (lVar8 != 0) {
        lVar13 = -1;
        do {
          lVar1 = lVar13 + 1;
          lVar13 = lVar13 + 1;
        } while (acStack_a0[lVar1] != '\0');
        FUN_1806aba90(lVar8 + 0x28,acStack_a0);
      }
      plVar11 = plVar12 + 0x15;
      if (0xf < (ulonglong)plVar12[0x18]) {
        plVar11 = (longlong *)*plVar11;
      }
      lVar7 = FUN_1806adcb0(lVar7,&UNK_1807d1de8);
      if (lVar7 != 0) {
        lVar8 = -1;
        do {
          lVar8 = lVar8 + 1;
        } while (*(char *)((longlong)plVar11 + lVar8) != '\0');
        FUN_1806aba90(lVar7 + 0x28,plVar11);
      }
      plVar12 = (longlong *)*plVar12;
      param_4 = plStack_d0;
    } while (plVar12 != (longlong *)*param_3);
  }
  lStack_e0 = FUN_180746068(0x90,0x180878bb9);
  if (lStack_e0 != 0) {
    lVar10 = FUN_1806ac7e0(lStack_e0,&UNK_1807d2818);
  }
  lStack_e0 = lVar10;
  if (lVar10 == 0) {
    cVar3 = FUN_18057a5b0(4);
    if (cVar3 != '\0') {
      uVar4 = FUN_18057a310();
      uStack_f8 = 0x62f;
      puVar14 = &UNK_1807d27e8;
code_r0x0001805c7e3d:
      FUN_18057a4b0(uVar4,4,puVar14,&UNK_1807d2698);
    }
  }
  else {
    FUN_1806ac560(lVar5,lVar10);
    plVar12 = *(longlong **)*param_4;
    if (plVar12 != (longlong *)*param_4) {
      do {
        lVar6 = 0;
        lStack_e8 = FUN_180746068(0x90,0x180878bb9);
        lVar5 = lVar6;
        if (lStack_e8 != 0) {
          lVar5 = FUN_1806ac7e0(lStack_e8,&UNK_1807d2874);
        }
        if (lVar5 == 0) {
          cVar3 = FUN_18057a5b0(4);
          if (cVar3 == '\0') goto code_r0x0001805c7e57;
          uVar4 = FUN_18057a310();
          uStack_f8 = 0x63d;
          puVar14 = &UNK_1807d28f0;
          goto code_r0x0001805c7e3d;
        }
        FUN_1806ac560(lVar10,lVar5);
        lVar10 = plVar12[4];
        lVar7 = FUN_1806adcb0(lVar5 + 0x50,&UNK_1807d1d64);
        if (lVar7 != 0) {
          FUN_1806ae680(&uStack_78,0x40,&UNK_1807c90b0,(int)lVar10);
          lVar10 = -1;
          do {
            lVar8 = lVar10 + 1;
            lVar10 = lVar10 + 1;
          } while (*(char *)((longlong)&uStack_78 + lVar8) != '\0');
          FUN_1806aba90(lVar7 + 0x28,&uStack_78);
        }
        lStack_e8 = FUN_180746068(0x90,0x180878bb9);
        if (lStack_e8 != 0) {
          lVar6 = FUN_1806ac7e0(lStack_e8,&UNK_1807d1e90);
        }
        if (lVar6 == 0) {
          cVar3 = FUN_18057a5b0(4);
          if (cVar3 == '\0') goto code_r0x0001805c7e57;
          uVar4 = FUN_18057a310();
          uStack_f8 = 0x646;
          puVar14 = &UNK_1807d28c0;
          goto code_r0x0001805c7e3d;
        }
        FUN_1806ac560(lVar5,lVar6);
        plVar11 = *(longlong **)plVar12[5];
        if (plVar11 != (longlong *)plVar12[5]) {
          do {
            lStack_e8 = FUN_180746068(0x90,0x180878bb9);
            if (lStack_e8 == 0) {
              lVar10 = 0;
            }
            else {
              lVar10 = FUN_1806ac7e0(lStack_e8,&UNK_1807d28b4);
            }
            if (lVar10 == 0) {
              cVar3 = FUN_18057a5b0(4);
              if (cVar3 == '\0') goto code_r0x0001805c7e57;
              uVar4 = FUN_18057a310();
              uStack_f8 = 0x651;
              puVar14 = &UNK_1807d2880;
              goto code_r0x0001805c7e3d;
            }
            lVar7 = plVar11[2];
            lVar8 = FUN_1806adcb0(lVar10 + 0x50,&UNK_1807d1d64);
            if (lVar8 != 0) {
              FUN_1806ae680(&uStack_78,0x40,&UNK_1807c90b0,(int)lVar7);
              lVar7 = -1;
              do {
                lVar13 = lVar7 + 1;
                lVar7 = lVar7 + 1;
              } while (*(char *)((longlong)&uStack_78 + lVar13) != '\0');
              FUN_1806aba90(lVar8 + 0x28,&uStack_78);
            }
            FUN_1806ac560(lVar6,lVar10);
            plVar11 = (longlong *)*plVar11;
          } while (plVar11 != (longlong *)plVar12[5]);
        }
        lStack_e8 = FUN_180746068(0x90,0x180878bb9);
        if (lStack_e8 == 0) {
          lVar10 = 0;
        }
        else {
          lVar10 = FUN_1806ac7e0(lStack_e8,&UNK_1807d1e10);
        }
        if (lVar10 == 0) {
          cVar3 = FUN_18057a5b0(4);
          if (cVar3 == '\0') goto code_r0x0001805c7e57;
          uVar4 = FUN_18057a310();
          uStack_f8 = 0x65b;
          puVar14 = &UNK_1807d2998;
          goto code_r0x0001805c7e3d;
        }
        FUN_1806ac560(lVar5,lVar10);
        plVar11 = *(longlong **)plVar12[7];
        if (plVar11 != (longlong *)plVar12[7]) {
          do {
            lStack_e8 = FUN_180746068(0x90,0x180878bb9);
            if (lStack_e8 == 0) {
              lVar5 = 0;
            }
            else {
              lVar5 = FUN_1806ac7e0(lStack_e8,&UNK_1807d2988);
            }
            if (lVar5 == 0) {
              cVar3 = FUN_18057a5b0(4);
              if (cVar3 == '\0') goto code_r0x0001805c7e57;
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
              uStack_f8 = 0x666;
              puVar14 = &UNK_1807d2950;
              goto code_r0x0001805c7e36;
            }
            lVar6 = plVar11[2];
            lVar7 = FUN_1806adcb0(lVar5 + 0x50,&UNK_1807d1d64);
            if (lVar7 != 0) {
              FUN_1806ae680(&uStack_78,0x40,&UNK_1807c90b0,(int)lVar6);
              lVar6 = -1;
              do {
                lVar8 = lVar6 + 1;
                lVar6 = lVar6 + 1;
              } while (*(char *)((longlong)&uStack_78 + lVar8) != '\0');
              FUN_1806aba90(lVar7 + 0x28,&uStack_78);
            }
            FUN_1806ac560(lVar10,lVar5);
            plVar11 = (longlong *)*plVar11;
          } while (plVar11 != (longlong *)plVar12[7]);
        }
        if (*(char *)((longlong)plVar12 + 0x19) == '\0') {
          plVar11 = (longlong *)plVar12[2];
          if (*(char *)((longlong)plVar11 + 0x19) == '\0') {
            cVar3 = *(char *)(*plVar11 + 0x19);
            plVar12 = plVar11;
            plVar11 = (longlong *)*plVar11;
            while (cVar3 == '\0') {
              cVar3 = *(char *)(*plVar11 + 0x19);
              plVar12 = plVar11;
              plVar11 = (longlong *)*plVar11;
            }
          }
          else {
            cVar3 = *(char *)(plVar12[1] + 0x19);
            plVar2 = (longlong *)plVar12[1];
            plVar11 = plVar12;
            while ((plVar12 = plVar2, cVar3 == '\0' && (plVar11 == (longlong *)plVar12[2]))) {
              cVar3 = *(char *)(plVar12[1] + 0x19);
              plVar2 = (longlong *)plVar12[1];
              plVar11 = plVar12;
            }
          }
        }
        lVar10 = lStack_e0;
        lVar5 = lStack_d8;
      } while (plVar12 != (longlong *)*plStack_d0);
    }
    lVar6 = 0;
    lStack_e8 = FUN_180746068(0x90,0x180878bb9);
    lVar10 = lVar6;
    if (lStack_e8 != 0) {
      lVar10 = FUN_1806ac7e0(lStack_e8,&UNK_1807d2940);
    }
    if (lVar10 == 0) {
      cVar3 = FUN_18057a5b0(4);
      if (cVar3 != '\0') {
        uVar4 = FUN_18057a310();
        uStack_f8 = 0x672;
        puVar14 = &UNK_1807d2a10;
        goto code_r0x0001805c7e3d;
      }
    }
    else {
      FUN_1806ac560(lVar5,lVar10);
      plVar12 = *(longlong **)*param_5;
      if (plVar12 != (longlong *)*param_5) {
        do {
          lStack_e8 = FUN_180746068(0x90,0x180878bb9);
          lVar5 = lVar6;
          if (lStack_e8 != 0) {
            lVar5 = FUN_1806ac7e0(lStack_e8,&UNK_1807d2a00);
          }
          if (lVar5 == 0) {
            cVar3 = FUN_18057a5b0(4);
            if (cVar3 == '\0') goto code_r0x0001805c7e57;
            uVar4 = FUN_18057a310();
            uStack_f8 = 0x67e;
            puVar14 = &UNK_1807d29d8;
            goto code_r0x0001805c7e3d;
          }
          plVar11 = plVar12 + 2;
          if (0xf < (ulonglong)plVar12[5]) {
            plVar11 = (longlong *)*plVar11;
          }
          puVar9 = (undefined1 *)FUN_1806ab400(&uStack_78,plVar11);
          if (&uStack_c0 != puVar9) {
            if (0xf < uStack_a8) {
              __3_YAXPEAX_Z(CONCAT71(uStack_bf,uStack_c0));
            }
            uStack_a8 = 0xf;
            uStack_b0 = 0;
            uStack_c0 = 0;
            FUN_180581c90(&uStack_c0,puVar9);
          }
          if (0xf < uStack_60) {
            __3_YAXPEAX_Z(uStack_78);
          }
          puVar9 = &uStack_c0;
          if (0xf < uStack_a8) {
            puVar9 = (undefined1 *)CONCAT71(uStack_bf,uStack_c0);
          }
          lVar7 = FUN_1806adcb0(lVar5 + 0x50,&UNK_1807d1ef0);
          if (lVar7 != 0) {
            lVar8 = -1;
            do {
              lVar8 = lVar8 + 1;
            } while (puVar9[lVar8] != '\0');
            FUN_1806aba90(lVar7 + 0x28,puVar9);
          }
          FUN_1806ac560(lVar10,lVar5);
          plVar12 = (longlong *)*plVar12;
        } while (plVar12 != (longlong *)*param_5);
      }
      if (param_6[1] != 0) {
        lStack_e8 = FUN_180746068(0x90,0x180878bb9);
        if (lStack_e8 != 0) {
          lVar6 = FUN_1806ac7e0(lStack_e8,&UNK_1807d29c8);
        }
        if (lVar6 != 0) {
          FUN_1806ac560(lStack_d8,lVar6);
          plVar12 = *(longlong **)*param_6;
          bVar15 = plVar12 == (longlong *)*param_6;
code_r0x0001805c78f6:
          if (!bVar15) {
            lStack_e8 = FUN_180746068(0x90,0x180878bb9);
            if (lStack_e8 == 0) {
              lVar10 = 0;
            }
            else {
              lVar10 = FUN_1806ac7e0(lStack_e8,&UNK_1807d2874);
            }
            if (lVar10 == 0) {
              cVar3 = FUN_18057a5b0(4);
              if (cVar3 != '\0') {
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
                uStack_f8 = 0x69c;
                puVar14 = &UNK_1807d2ab0;
code_r0x0001805c7e36:
                uVar4 = 0x180879360;
                goto code_r0x0001805c7e3d;
              }
            }
            else {
              FUN_1806ac560(lVar6,lVar10);
              lVar5 = plVar12[4];
              lVar7 = FUN_1806adcb0(lVar10 + 0x50,&UNK_1807d1d64);
              if (lVar7 != 0) {
                FUN_1806ae680(&uStack_78,0x40,&UNK_1807c90b0,(int)lVar5);
                lVar5 = -1;
                do {
                  lVar8 = lVar5 + 1;
                  lVar5 = lVar5 + 1;
                } while (*(char *)((longlong)&uStack_78 + lVar8) != '\0');
                FUN_1806aba90(lVar7 + 0x28,&uStack_78);
              }
              lStack_e8 = FUN_180746068(0x90,0x180878bb9);
              if (lStack_e8 == 0) {
                lVar5 = 0;
              }
              else {
                lVar5 = FUN_1806ac7e0(lStack_e8,&UNK_1807d1ea0);
              }
              if (lVar5 == 0) {
                cVar3 = FUN_18057a5b0(4);
                if (cVar3 != '\0') {
                  uVar4 = FUN_18057a310();
                  uStack_f8 = 0x6a5;
                  puVar14 = &UNK_1807d2a78;
                  goto code_r0x0001805c7e3d;
                }
              }
              else {
                FUN_1806ac560(lVar10,lVar5);
                plVar11 = *(longlong **)plVar12[5];
                if (plVar11 != (longlong *)plVar12[5]) {
                  do {
                    lStack_e8 = FUN_180746068(0x90,0x180878bb9);
                    if (lStack_e8 == 0) {
                      lVar7 = 0;
                    }
                    else {
                      lVar7 = FUN_1806ac7e0(lStack_e8,&UNK_1807d28b4);
                    }
                    if (lVar7 == 0) {
                      cVar3 = FUN_18057a5b0(4);
                      if (cVar3 == '\0') goto code_r0x0001805c7e57;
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
                      uStack_f8 = 0x6b0;
                      puVar14 = &UNK_1807d2880;
                      goto code_r0x0001805c7e36;
                    }
                    FUN_1806aca10(lVar7,&UNK_1807d1d64,(int)plVar11[2]);
                    FUN_1806aca10(lVar7,&UNK_1807d1f98,*(undefined4 *)((longlong)plVar11 + 0x14));
                    FUN_1806ac560(lVar5,lVar7);
                    plVar11 = (longlong *)*plVar11;
                  } while (plVar11 != (longlong *)plVar12[5]);
                }
                lStack_e8 = FUN_180746068(0x90,0x180878bb9);
                if (lStack_e8 == 0) {
                  lVar5 = 0;
                }
                else {
                  lVar5 = FUN_1806ac7e0(lStack_e8,&UNK_1807d1f88);
                }
                if (lVar5 == 0) {
                  cVar3 = FUN_18057a5b0(4);
                  if (cVar3 != '\0') {
                    uVar4 = FUN_18057a310();
                    uStack_f8 = 0x6bb;
                    puVar14 = &UNK_1807d2a48;
                    goto code_r0x0001805c7e3d;
                  }
                }
                else {
                  FUN_1806ac560(lVar10,lVar5);
                  plVar11 = *(longlong **)plVar12[7];
                  if (plVar11 != (longlong *)plVar12[7]) {
                    do {
                      lStack_e8 = FUN_180746068(0x90,0x180878bb9);
                      if (lStack_e8 == 0) {
                        lVar7 = 0;
                      }
                      else {
                        lVar7 = FUN_1806ac7e0(lStack_e8,&UNK_1807d2a3c);
                      }
                      if (lVar7 == 0) {
                        cVar3 = FUN_18057a5b0(4);
                        if (cVar3 == '\0') goto code_r0x0001805c7e57;
                        uVar4 = FUN_18057a310();
                        uStack_f8 = 0x6c6;
                        puVar14 = &UNK_1807d2b30;
                        goto code_r0x0001805c7e3d;
                      }
                      FUN_1806aca10(lVar7,&UNK_1807d1d64,(int)plVar11[2]);
                      FUN_1806aca10(lVar7,&UNK_1807d1f98,*(undefined4 *)((longlong)plVar11 + 0x14));
                      FUN_1806ac560(lVar5,lVar7);
                      plVar11 = (longlong *)*plVar11;
                    } while (plVar11 != (longlong *)plVar12[7]);
                  }
                  lStack_e8 = FUN_180746068(0x90,0x180878bb9);
                  if (lStack_e8 == 0) {
                    lVar5 = 0;
                  }
                  else {
                    lVar5 = FUN_1806ac7e0(lStack_e8,&UNK_1807d1f40);
                  }
                  if (lVar5 != 0) goto code_r0x0001805c7b6f;
                  cVar3 = FUN_18057a5b0(4);
                  if (cVar3 != '\0') {
                    uVar4 = FUN_18057a310();
                    uStack_f8 = 0x6d1;
                    puVar14 = &UNK_1807d2b00;
                    goto code_r0x0001805c7e3d;
                  }
                }
              }
            }
          }
          goto code_r0x0001805c7e57;
        }
        cVar3 = FUN_18057a5b0(4);
        if (cVar3 != '\0') {
          uVar4 = FUN_18057a310();
          uStack_f8 = 0x68e;
          puVar14 = &UNK_1807d2a10;
          goto code_r0x0001805c7e3d;
        }
      }
    }
  }
code_r0x0001805c7e57:
  if (0xf < uStack_a8) {
    __3_YAXPEAX_Z(CONCAT71(uStack_bf,uStack_c0));
  }
code_r0x0001805c7e6a:
  FUN_180745b60(uStack_38 ^ (ulonglong)auStack_118);
  return;
code_r0x0001805c7b6f:
  FUN_1806ac560(lVar10,lVar5);
  plVar11 = *(longlong **)plVar12[9];
  if (plVar11 != (longlong *)plVar12[9]) {
    do {
      lStack_e8 = FUN_180746068(0x90,0x180878bb9);
      if (lStack_e8 == 0) {
        lVar10 = 0;
      }
      else {
        lVar10 = FUN_1806ac7e0(lStack_e8,&UNK_1807d2988);
      }
      if (lVar10 == 0) {
        cVar3 = FUN_18057a5b0(4);
        if (cVar3 == '\0') goto code_r0x0001805c7e57;
        uVar4 = FUN_18057a310();
        uStack_f8 = 0x6dc;
        puVar14 = &UNK_1807d2950;
        goto code_r0x0001805c7e3d;
      }
      FUN_1806aca10(lVar10,&UNK_1807d1d64,(int)plVar11[2]);
      FUN_1806aca10(lVar10,&UNK_1807d1f98,*(undefined4 *)((longlong)plVar11 + 0x14));
      FUN_1806ac560(lVar5,lVar10);
      plVar11 = (longlong *)*plVar11;
    } while (plVar11 != (longlong *)plVar12[9]);
  }
  if (*(char *)((longlong)plVar12 + 0x19) == '\0') {
    plVar11 = (longlong *)plVar12[2];
    if (*(char *)((longlong)plVar11 + 0x19) == '\0') {
      cVar3 = *(char *)(*plVar11 + 0x19);
      plVar12 = plVar11;
      plVar11 = (longlong *)*plVar11;
      while (cVar3 == '\0') {
        cVar3 = *(char *)(*plVar11 + 0x19);
        plVar12 = plVar11;
        plVar11 = (longlong *)*plVar11;
      }
    }
    else {
      cVar3 = *(char *)(plVar12[1] + 0x19);
      plVar2 = (longlong *)plVar12[1];
      plVar11 = plVar12;
      while ((plVar12 = plVar2, cVar3 == '\0' && (plVar11 == (longlong *)plVar12[2]))) {
        cVar3 = *(char *)(plVar12[1] + 0x19);
        plVar2 = (longlong *)plVar12[1];
        plVar11 = plVar12;
      }
    }
  }
  bVar15 = plVar12 == (longlong *)*param_6;
  goto code_r0x0001805c78f6;
}

