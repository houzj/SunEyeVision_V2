
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1805c7ea0(undefined8 param_1,longlong param_2,longlong *param_3,longlong *param_4,
                  longlong *param_5,longlong *param_6)

{
  int *piVar1;
  int iVar2;
  int iVar3;
  longlong lVar4;
  char cVar5;
  undefined8 uVar6;
  longlong *plVar7;
  longlong *plVar8;
  undefined8 ****ppppuVar9;
  longlong lVar10;
  longlong *plVar11;
  longlong *plVar12;
  longlong *plVar13;
  longlong lVar14;
  undefined *puVar15;
  longlong *plVar16;
  undefined1 auStack_238 [32];
  undefined4 uStack_218;
  longlong *plStack_208;
  longlong *plStack_200;
  longlong *plStack_1f8;
  longlong *plStack_1f0;
  undefined8 uStack_1e8;
  undefined8 ***apppuStack_1e0 [2];
  undefined8 **ppuStack_1d0;
  undefined8 **ppuStack_1c8;
  undefined8 auStack_1c0 [3];
  ulonglong uStack_1a8;
  undefined8 auStack_1a0 [3];
  ulonglong uStack_188;
  char acStack_178 [64];
  char acStack_138 [64];
  char acStack_f8 [64];
  char acStack_b8 [64];
  char acStack_78 [64];
  ulonglong uStack_38;
  
  uStack_1e8 = 0xfffffffffffffffe;
  uStack_38 = _DAT_1808559e0 ^ (ulonglong)auStack_238;
  plStack_1f8 = param_4;
  if (param_2 == 0) {
    cVar5 = FUN_18057a5b0(4);
    if (cVar5 != '\0') {
      uVar6 = FUN_18057a310();
      uStack_218 = 0x742;
      FUN_18057a4b0(uVar6,4,&UNK_1807d2ba8,&UNK_1807d2bd8);
    }
    goto code_r0x0001805c8f99;
  }
  plStack_208 = (longlong *)FUN_180746068(0x90,0x180878bb9);
  plVar16 = (longlong *)0x0;
  plVar7 = plVar16;
  if (plStack_208 != (longlong *)0x0) {
    plVar7 = (longlong *)FUN_1806ac7e0(plStack_208,&UNK_1807d1fd8);
  }
  plStack_1f0 = plVar7;
  if (plVar7 == (longlong *)0x0) {
    cVar5 = FUN_18057a5b0(4);
    if (cVar5 != '\0') {
      uVar6 = FUN_18057a310();
      uStack_218 = 0x749;
      FUN_18057a4b0(uVar6,4,&UNK_1807d2b78,&UNK_1807d2bd8);
    }
    goto code_r0x0001805c8f99;
  }
  FUN_1806ac560(param_2,plVar7);
  plStack_208 = (longlong *)FUN_180746068(0x90,0x180878bb9);
  plVar8 = plVar16;
  if (plStack_208 != (longlong *)0x0) {
    plVar8 = (longlong *)FUN_1806ac7e0(plStack_208,&UNK_1807d2b68);
  }
  if (plVar8 == (longlong *)0x0) {
    cVar5 = FUN_18057a5b0(4);
    if (cVar5 != '\0') {
      uVar6 = FUN_18057a310();
      uStack_218 = 0x753;
      FUN_18057a4b0(uVar6,4,&UNK_1807d2c70,&UNK_1807d2bd8);
    }
    goto code_r0x0001805c8f99;
  }
  FUN_1806ac560(plVar7,plVar8);
  ppuStack_1c8 = (undefined8 ***)0xf;
  ppuStack_1d0 = (undefined8 ***)0x0;
  apppuStack_1e0[0] = (undefined8 ***)((ulonglong)apppuStack_1e0[0] & 0xffffffffffffff00);
  FUN_180577de0(apppuStack_1e0,&UNK_1807c90ad,0);
  plVar13 = *(longlong **)*param_3;
  if (plVar13 != (longlong *)*param_3) {
    do {
      plStack_208 = (longlong *)FUN_180746068(0x90,0x180878bb9);
      plVar7 = plVar16;
      if (plStack_208 != (longlong *)0x0) {
        plVar7 = (longlong *)FUN_1806ac7e0(plStack_208,&UNK_1807d2c60);
      }
      if (plVar7 == (longlong *)0x0) {
        cVar5 = FUN_18057a5b0(4);
        if (cVar5 == '\0') goto code_r0x0001805c8f83;
        uVar6 = FUN_18057a310();
        uStack_218 = 0x761;
        puVar15 = &UNK_1807d2c10;
        goto code_r0x0001805c8f6c;
      }
      FUN_1806ac560(plVar8,plVar7);
      FUN_1806aca10(plVar7,&UNK_1807d1d64);
      plVar11 = plVar13 + 5;
      if (0xf < (ulonglong)plVar13[8]) {
        plVar11 = (longlong *)*plVar11;
      }
      ppppuVar9 = (undefined8 ****)FUN_1806ab400(auStack_1c0,plVar11);
      if (apppuStack_1e0 != ppppuVar9) {
        if ((undefined8 ***)0xf < ppuStack_1c8) {
          __3_YAXPEAX_Z(apppuStack_1e0[0]);
        }
        ppuStack_1c8 = (undefined8 ***)0xf;
        ppuStack_1d0 = (undefined8 ***)0x0;
        apppuStack_1e0[0] = (undefined8 ***)((ulonglong)apppuStack_1e0[0] & 0xffffffffffffff00);
        FUN_180581c90(apppuStack_1e0,ppppuVar9);
      }
      if (0xf < uStack_1a8) {
        __3_YAXPEAX_Z(auStack_1c0[0]);
      }
      ppppuVar9 = apppuStack_1e0;
      if ((undefined8 ***)0xf < ppuStack_1c8) {
        ppppuVar9 = (undefined8 ****)apppuStack_1e0[0];
      }
      lVar10 = FUN_1806adcb0(plVar7 + 10,&UNK_1807d1d70);
      if (lVar10 != 0) {
        lVar14 = -1;
        do {
          lVar14 = lVar14 + 1;
        } while (*(char *)((longlong)ppppuVar9 + lVar14) != '\0');
        FUN_1806aba90(lVar10 + 0x28,ppppuVar9);
      }
      FUN_1806aca10(plVar7,&UNK_1807d2030,*(undefined4 *)((longlong)plVar13 + 0x14));
      FUN_1806aca10(plVar7,&UNK_1807d2170);
      plVar11 = plVar13 + 9;
      if (0xf < (ulonglong)plVar13[0xc]) {
        plVar11 = (longlong *)*plVar11;
      }
      lVar10 = FUN_1806adcb0(plVar7 + 10,&UNK_1807d1de8);
      if (lVar10 != 0) {
        lVar14 = -1;
        do {
          lVar14 = lVar14 + 1;
        } while (*(char *)((longlong)plVar11 + lVar14) != '\0');
        FUN_1806aba90(lVar10 + 0x28,plVar11);
      }
      FUN_1806aca10(plVar7,&UNK_1807d2160,*(undefined4 *)((longlong)plVar13 + 0x1c));
      FUN_1806aca10(plVar7,&UNK_1807d2150,(int)plVar13[4]);
      plVar13 = (longlong *)*plVar13;
      plVar7 = plStack_1f0;
      param_4 = plStack_1f8;
    } while (plVar13 != (longlong *)*param_3);
  }
  plStack_208 = (longlong *)FUN_180746068(0x90,0x180878bb9);
  plVar8 = plVar16;
  if (plStack_208 != (longlong *)0x0) {
    plVar8 = (longlong *)FUN_1806ac7e0(plStack_208,&UNK_1807d2bf8);
  }
  plStack_208 = plVar8;
  if (plVar8 == (longlong *)0x0) {
    cVar5 = FUN_18057a5b0(4);
    if (cVar5 != '\0') {
      uVar6 = FUN_18057a310();
      uStack_218 = 0x776;
      puVar15 = &UNK_1807d2d50;
code_r0x0001805c8f6c:
      FUN_18057a4b0(uVar6,4,puVar15,&UNK_1807d2bd8);
    }
  }
  else {
    FUN_1806ac560(plVar7,plVar8);
    plVar13 = *(longlong **)*param_4;
    if (plVar13 != (longlong *)*param_4) {
      do {
        plStack_200 = (longlong *)FUN_180746068(0x90,0x180878bb9);
        plVar7 = plVar16;
        if (plStack_200 != (longlong *)0x0) {
          plVar7 = (longlong *)FUN_1806ac7e0(plStack_200,&UNK_1807d2c60);
        }
        if (plVar7 == (longlong *)0x0) {
          cVar5 = FUN_18057a5b0(4);
          if (cVar5 == '\0') goto code_r0x0001805c8f83;
          uVar6 = FUN_18057a310();
          uStack_218 = 0x784;
          puVar15 = &UNK_1807d2cf0;
          goto code_r0x0001805c8f6c;
        }
        FUN_1806ac560(plVar8,plVar7);
        lVar10 = plVar13[4];
        lVar14 = FUN_1806adcb0(plVar7 + 10,&UNK_1807d1d64);
        if (lVar14 != 0) {
          FUN_1806ae680(acStack_b8,0x40,&UNK_1807c90b0,(int)lVar10);
          lVar10 = -1;
          do {
            lVar4 = lVar10 + 1;
            lVar10 = lVar10 + 1;
          } while (acStack_b8[lVar4] != '\0');
          FUN_1806aba90(lVar14 + 0x28,acStack_b8);
        }
        plVar8 = *(longlong **)plVar13[5];
        if (plVar8 != (longlong *)plVar13[5]) {
          do {
            plStack_200 = (longlong *)FUN_180746068(0x90,0x180878bb9);
            plVar11 = plVar16;
            if (plStack_200 != (longlong *)0x0) {
              plVar11 = (longlong *)FUN_1806ac7e0(plStack_200,&UNK_1807d2a3c);
            }
            if (plVar11 == (longlong *)0x0) {
              cVar5 = FUN_18057a5b0(4);
              if (cVar5 == '\0') goto code_r0x0001805c8f83;
              uVar6 = FUN_18057a310();
              uStack_218 = 0x791;
              puVar15 = &UNK_1807d2cb0;
              goto code_r0x0001805c8f6c;
            }
            lVar10 = plVar8[2];
            lVar14 = FUN_1806adcb0(plVar11 + 10,&UNK_1807d1d64);
            if (lVar14 != 0) {
              FUN_1806ae680(acStack_178,0x40,&UNK_1807c90b0,(int)lVar10);
              lVar10 = -1;
              do {
                lVar4 = lVar10 + 1;
                lVar10 = lVar10 + 1;
              } while (acStack_178[lVar4] != '\0');
              FUN_1806aba90(lVar14 + 0x28,acStack_178);
            }
            FUN_1806ac560(plVar7,plVar11);
            plVar8 = (longlong *)*plVar8;
            param_4 = plStack_1f8;
          } while (plVar8 != (longlong *)plVar13[5]);
        }
        if (*(char *)((longlong)plVar13 + 0x19) == '\0') {
          plVar7 = (longlong *)plVar13[2];
          if (*(char *)((longlong)plVar7 + 0x19) == '\0') {
            cVar5 = *(char *)(*plVar7 + 0x19);
            plVar13 = plVar7;
            plVar7 = (longlong *)*plVar7;
            while (cVar5 == '\0') {
              cVar5 = *(char *)(*plVar7 + 0x19);
              plVar13 = plVar7;
              plVar7 = (longlong *)*plVar7;
            }
          }
          else {
            cVar5 = *(char *)(plVar13[1] + 0x19);
            plVar8 = (longlong *)plVar13[1];
            plVar7 = plVar13;
            while ((plVar13 = plVar8, cVar5 == '\0' && (plVar7 == (longlong *)plVar13[2]))) {
              cVar5 = *(char *)(plVar13[1] + 0x19);
              plVar8 = (longlong *)plVar13[1];
              plVar7 = plVar13;
            }
          }
        }
        plVar7 = plStack_1f0;
        plVar8 = plStack_208;
      } while (plVar13 != (longlong *)*param_4);
    }
    plStack_200 = (longlong *)FUN_180746068(0x90,0x180878bb9);
    plVar8 = plVar16;
    if (plStack_200 != (longlong *)0x0) {
      plVar8 = (longlong *)FUN_1806ac7e0(plStack_200,&UNK_1807d2ca0);
    }
    plStack_1f8 = plVar8;
    if (plVar8 == (longlong *)0x0) {
      cVar5 = FUN_18057a5b0(4);
      if (cVar5 != '\0') {
        uVar6 = FUN_18057a310();
        uStack_218 = 0x79d;
        puVar15 = &UNK_1807d27e8;
        goto code_r0x0001805c8f6c;
      }
    }
    else {
      FUN_1806ac560(plVar7,plVar8);
      plVar13 = *(longlong **)*param_5;
      if (plVar13 != (longlong *)*param_5) {
        do {
          plStack_200 = (longlong *)FUN_180746068(0x90,0x180878bb9);
          plVar7 = plVar16;
          if (plStack_200 != (longlong *)0x0) {
            plVar7 = (longlong *)FUN_1806ac7e0(plStack_200,&UNK_1807d2874);
          }
          plStack_208 = plVar7;
          if (plVar7 == (longlong *)0x0) {
            cVar5 = FUN_18057a5b0(4);
            if (cVar5 == '\0') goto code_r0x0001805c8f83;
            uVar6 = FUN_18057a310();
            uStack_218 = 0x7aa;
            puVar15 = &UNK_1807d28f0;
            goto code_r0x0001805c8f6c;
          }
          FUN_1806ac560(plVar8,plVar7);
          lVar10 = plVar13[4];
          lVar14 = FUN_1806adcb0(plVar7 + 10,&UNK_1807d1d64);
          if (lVar14 != 0) {
            FUN_1806ae680(acStack_138,0x40,&UNK_1807c90b0,(int)lVar10);
            lVar10 = -1;
            do {
              lVar10 = lVar10 + 1;
            } while (acStack_138[lVar10] != '\0');
            FUN_1806aba90(lVar14 + 0x28,acStack_138);
          }
          plStack_200 = (longlong *)FUN_180746068(0x90,0x180878bb9);
          plVar8 = plVar16;
          if (plStack_200 != (longlong *)0x0) {
            plVar8 = (longlong *)FUN_1806ac7e0(plStack_200,&UNK_1807d1e90);
          }
          if (plVar8 == (longlong *)0x0) {
            cVar5 = FUN_18057a5b0(4);
            if (cVar5 == '\0') goto code_r0x0001805c8f83;
            uVar6 = FUN_18057a310();
            uStack_218 = 0x7b3;
            puVar15 = &UNK_1807d28c0;
            goto code_r0x0001805c8f6c;
          }
          FUN_1806ac560(plVar7,plVar8);
          plVar11 = *(longlong **)plVar13[5];
          if (plVar11 != (longlong *)plVar13[5]) {
            do {
              plStack_200 = (longlong *)FUN_180746068(0x90,0x180878bb9);
              plVar7 = plVar16;
              if (plStack_200 != (longlong *)0x0) {
                plVar7 = (longlong *)FUN_1806ac7e0(plStack_200,&UNK_1807d28b4);
              }
              if (plVar7 == (longlong *)0x0) {
                cVar5 = FUN_18057a5b0(4);
                if (cVar5 == '\0') goto code_r0x0001805c8f83;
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
                uStack_218 = 0x7be;
                puVar15 = &UNK_1807d2880;
                goto code_r0x0001805c8f65;
              }
              lVar10 = plVar11[2];
              lVar14 = FUN_1806adcb0(plVar7 + 10,&UNK_1807d1d64);
              if (lVar14 != 0) {
                FUN_1806ae680(acStack_f8,0x40,&UNK_1807c90b0,(int)lVar10);
                lVar10 = -1;
                do {
                  lVar4 = lVar10 + 1;
                  lVar10 = lVar10 + 1;
                } while (acStack_f8[lVar4] != '\0');
                FUN_1806aba90(lVar14 + 0x28,acStack_f8);
              }
              FUN_1806ac560(plVar8,plVar7);
              plVar11 = (longlong *)*plVar11;
              plVar7 = plStack_208;
            } while (plVar11 != (longlong *)plVar13[5]);
          }
          plStack_200 = (longlong *)FUN_180746068(0x90,0x180878bb9);
          plVar8 = plVar16;
          if (plStack_200 != (longlong *)0x0) {
            plVar8 = (longlong *)FUN_1806ac7e0(plStack_200,&UNK_1807d1e10);
          }
          if (plVar8 == (longlong *)0x0) {
            cVar5 = FUN_18057a5b0(4);
            if (cVar5 == '\0') goto code_r0x0001805c8f83;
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
            uStack_218 = 0x7c8;
            puVar15 = &UNK_1807d2998;
            goto code_r0x0001805c8f65;
          }
          FUN_1806ac560(plVar7,plVar8);
          plVar7 = *(longlong **)plVar13[7];
          if (plVar7 != (longlong *)plVar13[7]) {
            do {
              plVar12 = (longlong *)FUN_180746068(0x90,0x180878bb9);
              plVar11 = plVar16;
              plStack_200 = plVar12;
              if (plVar12 != (longlong *)0x0) {
                *(undefined4 *)((longlong)plVar12 + 0xc) = 0xffffffff;
                *(undefined4 *)(plVar12 + 1) = 0xffffffff;
                plVar12[2] = 0;
                plVar12[7] = 0x180879250;
                plVar12[3] = 0;
                *(undefined4 *)(plVar12 + 4) = 1;
                plVar12[8] = 0;
                plVar12[9] = 0;
                *plVar12 = (longlong)&UNK_1807ec948;
                plVar11 = plVar12 + 10;
                *(undefined4 *)((longlong)plVar12 + 0x5c) = 0xffffffff;
                *(undefined4 *)(plVar12 + 0xb) = 0xffffffff;
                plVar12[0xc] = 0;
                *plVar11 = (longlong)&UNK_1807ec7e0;
                plVar12[0xe] = 0x180879250;
                plVar12[0xf] = 0x180879250;
                plVar12[0xd] = 0;
                plVar12[0x11] = (longlong)plVar11;
                plVar12[0x10] = (longlong)plVar11;
                plVar12[6] = 0;
                plVar12[5] = 0;
                FUN_1806aba90(plVar12 + 7,&UNK_1807d2988,9);
                plVar11 = plVar12;
              }
              if (plVar11 == (longlong *)0x0) {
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
                plVar7 = plRam0000000180879370;
                lVar10 = lRam0000000180879368;
                if (plRam0000000180879370 != (longlong *)0x0) {
                  LOCK();
                  *(int *)(plRam0000000180879370 + 1) = (int)plRam0000000180879370[1] + 1;
                  UNLOCK();
                }
                if (lVar10 == 0) {
                  if (plVar7 != (longlong *)0x0) {
                    LOCK();
                    plVar16 = plVar7 + 1;
                    lVar10 = *plVar16;
                    *(int *)plVar16 = (int)*plVar16 + -1;
                    UNLOCK();
                    if ((int)lVar10 == 1) {
                      (**(code **)*plVar7)(plVar7);
                      LOCK();
                      piVar1 = (int *)((longlong)plVar7 + 0xc);
                      iVar2 = *piVar1;
                      *piVar1 = *piVar1 + -1;
                      UNLOCK();
                      if (iVar2 == 1) {
                        (**(code **)(*plVar7 + 8))(plVar7);
                      }
                    }
                  }
                  goto code_r0x0001805c8f83;
                }
                iVar2 = *(int *)(lVar10 + 0x40);
                if (plVar7 != (longlong *)0x0) {
                  LOCK();
                  plVar16 = plVar7 + 1;
                  lVar10 = *plVar16;
                  *(int *)plVar16 = (int)*plVar16 + -1;
                  UNLOCK();
                  if ((int)lVar10 == 1) {
                    (**(code **)*plVar7)(plVar7);
                    LOCK();
                    piVar1 = (int *)((longlong)plVar7 + 0xc);
                    iVar3 = *piVar1;
                    *piVar1 = *piVar1 + -1;
                    UNLOCK();
                    if (iVar3 == 1) {
                      (**(code **)(*plVar7 + 8))(plVar7);
                    }
                  }
                }
                if (4 < iVar2) goto code_r0x0001805c8f83;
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
                uStack_218 = 0x7d3;
                puVar15 = &UNK_1807d2950;
                goto code_r0x0001805c8f65;
              }
              lVar10 = plVar7[2];
              lVar14 = FUN_1806adcb0(plVar11 + 10,&UNK_1807d1d64);
              if (lVar14 != 0) {
                FUN_1806ae680(acStack_78,0x40,&UNK_1807c90b0,(int)lVar10);
                lVar10 = -1;
                do {
                  lVar4 = lVar10 + 1;
                  lVar10 = lVar10 + 1;
                } while (acStack_78[lVar4] != '\0');
                FUN_1806aba90(lVar14 + 0x28,acStack_78);
              }
              FUN_1806ac560(plVar8,plVar11);
              plVar7 = (longlong *)*plVar7;
            } while (plVar7 != (longlong *)plVar13[7]);
          }
          if (*(char *)((longlong)plVar13 + 0x19) == '\0') {
            plVar7 = (longlong *)plVar13[2];
            if (*(char *)((longlong)plVar7 + 0x19) == '\0') {
              cVar5 = *(char *)(*plVar7 + 0x19);
              plVar13 = plVar7;
              plVar7 = (longlong *)*plVar7;
              while (cVar5 == '\0') {
                cVar5 = *(char *)(*plVar7 + 0x19);
                plVar13 = plVar7;
                plVar7 = (longlong *)*plVar7;
              }
            }
            else {
              cVar5 = *(char *)(plVar13[1] + 0x19);
              plVar8 = (longlong *)plVar13[1];
              plVar7 = plVar13;
              while ((plVar13 = plVar8, cVar5 == '\0' && (plVar7 == (longlong *)plVar13[2]))) {
                cVar5 = *(char *)(plVar13[1] + 0x19);
                plVar8 = (longlong *)plVar13[1];
                plVar7 = plVar13;
              }
            }
          }
          plVar7 = plStack_1f0;
          plVar8 = plStack_1f8;
        } while (plVar13 != (longlong *)*param_5);
      }
      plStack_200 = (longlong *)FUN_180746068(0x90,0x180878bb9);
      plVar8 = plVar16;
      if (plStack_200 != (longlong *)0x0) {
        plVar8 = (longlong *)FUN_1806ac7e0(plStack_200,&UNK_1807d2e00);
      }
      if (plVar8 == (longlong *)0x0) {
        cVar5 = FUN_18057a5b0(4);
        if (cVar5 != '\0') {
          uVar6 = FUN_18057a310();
          uStack_218 = 0x7df;
          puVar15 = &UNK_1807d2a10;
          goto code_r0x0001805c8f6c;
        }
      }
      else {
        FUN_1806ac560(plVar7,plVar8);
        plVar7 = *(longlong **)*param_6;
        if (plVar7 != (longlong *)*param_6) {
code_r0x0001805c8c64:
          plVar11 = (longlong *)FUN_180746068(0x90,0x180878bb9);
          plVar13 = plVar16;
          plStack_200 = plVar11;
          if (plVar11 != (longlong *)0x0) {
            *(undefined4 *)((longlong)plVar11 + 0xc) = 0xffffffff;
            *(undefined4 *)(plVar11 + 1) = 0xffffffff;
            plVar11[2] = 0;
            plVar11[7] = 0x180879250;
            plVar11[3] = 0;
            *(undefined4 *)(plVar11 + 4) = 1;
            plVar11[8] = 0;
            plVar11[9] = 0;
            *plVar11 = (longlong)&UNK_1807ec948;
            plVar13 = plVar11 + 10;
            *(undefined4 *)((longlong)plVar11 + 0x5c) = 0xffffffff;
            *(undefined4 *)(plVar11 + 0xb) = 0xffffffff;
            plVar11[0xc] = 0;
            *plVar13 = (longlong)&UNK_1807ec7e0;
            plVar11[0xe] = 0x180879250;
            plVar11[0xf] = 0x180879250;
            plVar11[0xd] = 0;
            plVar11[0x11] = (longlong)plVar13;
            plVar11[0x10] = (longlong)plVar13;
            plVar11[6] = 0;
            plVar11[5] = 0;
            FUN_1806aba90(plVar11 + 7,&UNK_1807d2a00,9);
            plVar13 = plVar11;
          }
          if (plVar13 != (longlong *)0x0) goto code_r0x0001805c8d16;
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
          plVar7 = plRam0000000180879370;
          lVar10 = lRam0000000180879368;
          if (plRam0000000180879370 != (longlong *)0x0) {
            LOCK();
            *(int *)(plRam0000000180879370 + 1) = (int)plRam0000000180879370[1] + 1;
            UNLOCK();
          }
          if (lVar10 == 0) {
            if (plVar7 != (longlong *)0x0) {
              LOCK();
              plVar16 = plVar7 + 1;
              lVar10 = *plVar16;
              *(int *)plVar16 = (int)*plVar16 + -1;
              UNLOCK();
              if ((int)lVar10 == 1) {
                (**(code **)*plVar7)(plVar7);
                LOCK();
                piVar1 = (int *)((longlong)plVar7 + 0xc);
                iVar2 = *piVar1;
                *piVar1 = *piVar1 + -1;
                UNLOCK();
                if (iVar2 == 1) {
                  (**(code **)(*plVar7 + 8))(plVar7);
                }
              }
            }
          }
          else {
            iVar2 = *(int *)(lVar10 + 0x40);
            if (plVar7 != (longlong *)0x0) {
              LOCK();
              plVar16 = plVar7 + 1;
              lVar10 = *plVar16;
              *(int *)plVar16 = (int)*plVar16 + -1;
              UNLOCK();
              if ((int)lVar10 == 1) {
                (**(code **)*plVar7)(plVar7);
                LOCK();
                piVar1 = (int *)((longlong)plVar7 + 0xc);
                iVar3 = *piVar1;
                *piVar1 = *piVar1 + -1;
                UNLOCK();
                if (iVar3 == 1) {
                  (**(code **)(*plVar7 + 8))(plVar7);
                }
              }
            }
            if (iVar2 < 5) {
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
              uStack_218 = 0x7eb;
              puVar15 = &UNK_1807d29d8;
code_r0x0001805c8f65:
              uVar6 = 0x180879360;
              goto code_r0x0001805c8f6c;
            }
          }
        }
      }
    }
  }
code_r0x0001805c8f83:
  if ((undefined8 ***)0xf < ppuStack_1c8) {
    __3_YAXPEAX_Z(apppuStack_1e0[0]);
  }
code_r0x0001805c8f99:
  FUN_180745b60(uStack_38 ^ (ulonglong)auStack_238);
  return;
code_r0x0001805c8d16:
  plVar11 = plVar7 + 2;
  if (0xf < (ulonglong)plVar7[5]) {
    plVar11 = (longlong *)*plVar11;
  }
  ppppuVar9 = (undefined8 ****)FUN_1806ab400(auStack_1a0,plVar11);
  if (apppuStack_1e0 != ppppuVar9) {
    if ((undefined8 ***)0xf < ppuStack_1c8) {
      __3_YAXPEAX_Z(apppuStack_1e0[0]);
    }
    ppuStack_1c8 = (undefined8 **)0xf;
    ppuStack_1d0 = (undefined8 **)0x0;
    apppuStack_1e0[0] = (undefined8 ***)((ulonglong)apppuStack_1e0[0] & 0xffffffffffffff00);
    if (ppppuVar9[3] < (undefined8 ***)0x10) {
      if (ppppuVar9[2] != (undefined8 ***)0xffffffffffffffff) {
        memmove(apppuStack_1e0,ppppuVar9);
      }
    }
    else {
      apppuStack_1e0[0] = *ppppuVar9;
      *ppppuVar9 = (undefined8 ***)0x0;
    }
    ppuStack_1d0 = ppppuVar9[2];
    ppuStack_1c8 = ppppuVar9[3];
    ppppuVar9[3] = (undefined8 ***)0xf;
    ppppuVar9[2] = (undefined8 ***)0x0;
    *(undefined1 *)ppppuVar9 = 0;
  }
  if (0xf < uStack_188) {
    __3_YAXPEAX_Z(auStack_1a0[0]);
  }
  ppppuVar9 = apppuStack_1e0;
  if ((undefined8 ***)0xf < ppuStack_1c8) {
    ppppuVar9 = (undefined8 ****)apppuStack_1e0[0];
  }
  lVar10 = FUN_1806adcb0(plVar13 + 10,&UNK_1807d1ef0);
  if (lVar10 != 0) {
    lVar14 = -1;
    do {
      lVar14 = lVar14 + 1;
    } while (*(char *)((longlong)ppppuVar9 + lVar14) != '\0');
    FUN_1806aba90(lVar10 + 0x28,ppppuVar9);
  }
  FUN_1806ac560(plVar8,plVar13);
  plVar7 = (longlong *)*plVar7;
  if (plVar7 == (longlong *)*param_6) goto code_r0x0001805c8f83;
  goto code_r0x0001805c8c64;
}

