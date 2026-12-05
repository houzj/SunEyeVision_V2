
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_18069c060(undefined8 param_1,byte ****param_2,longlong *param_3,undefined8 param_4,
                  int param_5)

{
  byte bVar1;
  longlong *plVar2;
  byte ***pppbVar3;
  byte **ppbVar4;
  char cVar5;
  undefined4 uVar6;
  uint uVar7;
  byte ****ppppbVar8;
  longlong *plVar9;
  int iVar10;
  longlong *plVar11;
  byte ****ppppbVar12;
  byte ***pppbVar13;
  int iVar14;
  int iVar15;
  undefined1 auStack_158 [32];
  int iStack_138;
  undefined4 uStack_134;
  undefined4 uStack_130;
  longlong *plStack_128;
  byte ***pppbStack_120;
  undefined8 uStack_118;
  byte ***apppbStack_110 [2];
  byte **ppbStack_100;
  byte **ppbStack_f8;
  byte ***apppbStack_f0 [2];
  byte **ppbStack_e0;
  byte **ppbStack_d8;
  undefined1 uStack_d0;
  undefined7 uStack_cf;
  undefined8 uStack_c0;
  ulonglong uStack_b8;
  undefined8 auStack_b0 [3];
  ulonglong uStack_98;
  undefined1 uStack_88;
  undefined8 uStack_87;
  undefined8 uStack_7f;
  undefined8 uStack_77;
  undefined8 uStack_6f;
  undefined8 uStack_67;
  undefined8 uStack_5f;
  undefined8 uStack_57;
  undefined4 uStack_4f;
  undefined2 uStack_4b;
  undefined1 uStack_49;
  ulonglong uStack_48;
  
  uStack_118 = 0xfffffffffffffffe;
  uStack_48 = _DAT_1808559e0 ^ (ulonglong)auStack_158;
  iStack_138 = param_5;
  iVar15 = 0;
  uStack_134 = 0;
  param_2[3] = (byte ***)0xf;
  param_2[2] = (byte ***)0x0;
  *(undefined1 *)param_2 = 0;
  plStack_128 = param_3;
  pppbStack_120 = (byte ***)param_2;
  FUN_180577de0(param_2,&UNK_1807c90ad,0);
  uStack_134 = 1;
  ppbStack_f8 = (byte **)0xf;
  ppbStack_100 = (byte **)0x0;
  apppbStack_110[0] = (byte ***)((ulonglong)apppbStack_110[0] & 0xffffffffffffff00);
  FUN_180577f30(apppbStack_110,param_4,0,0xffffffffffffffff);
  iVar14 = param_5 + -1;
  uStack_88 = 0;
  uStack_87 = 0;
  uStack_7f = 0;
  uStack_77 = 0;
  uStack_6f = 0;
  uStack_67 = 0;
  uStack_5f = 0;
  uStack_57 = 0;
  uStack_4f = 0;
  uStack_4b = 0;
  uStack_49 = 0;
  ppbStack_d8 = (byte **)0xf;
  ppbStack_e0 = (byte **)0x0;
  apppbStack_f0[0] = (byte ***)((ulonglong)apppbStack_f0[0] & 0xffffffffffffff00);
  FUN_180577de0(apppbStack_f0,&UNK_1807c90ad,0);
  do {
    ppppbVar8 = apppbStack_110;
    if ((byte ***)0xf < ppbStack_f8) {
      ppppbVar8 = (byte ****)apppbStack_110[0];
    }
    iVar10 = 0;
    if (ppppbVar8 != (byte ****)0x0) {
      bVar1 = *(byte *)ppppbVar8;
      while (bVar1 != 0) {
        if ((bVar1 & 0xc0) != 0x80) {
          iVar10 = iVar10 + 1;
        }
        ppppbVar8 = (byte ****)((longlong)ppppbVar8 + 1);
        bVar1 = *(byte *)ppppbVar8;
      }
    }
    if (iVar14 < iVar10) {
      ppppbVar12 = apppbStack_110;
      if ((byte ***)0xf < ppbStack_f8) {
        ppppbVar12 = (byte ****)apppbStack_110[0];
      }
      ppppbVar8 = (byte ****)FUN_18069b900(ppppbVar8,auStack_b0,ppppbVar12,iVar14);
      if (apppbStack_110 != ppppbVar8) {
        if ((byte ***)0xf < ppbStack_f8) {
          __3_YAXPEAX_Z(apppbStack_110[0]);
        }
        ppbStack_f8 = (byte **)0xf;
        ppbStack_100 = (byte **)0x0;
        apppbStack_110[0] = (byte ***)((ulonglong)apppbStack_110[0] & 0xffffffffffffff00);
        if (ppppbVar8[3] < (byte ***)0x10) {
          if (ppppbVar8[2] != (byte ***)0xffffffffffffffff) {
            memmove(apppbStack_110,ppppbVar8);
          }
        }
        else {
          apppbStack_110[0] = *ppppbVar8;
          *ppppbVar8 = (byte ***)0x0;
        }
        ppbStack_100 = (byte **)ppppbVar8[2];
        ppbStack_f8 = (byte **)ppppbVar8[3];
        ppppbVar8[3] = (byte ***)0xf;
        ppppbVar8[2] = (byte ***)0x0;
        *(undefined1 *)ppppbVar8 = 0;
      }
      if (0xf < uStack_98) {
        __3_YAXPEAX_Z(auStack_b0[0]);
      }
      iVar14 = iVar14 + -1;
    }
    uStack_130 = 0;
    uStack_b8 = 0xf;
    uStack_c0 = 0;
    uStack_d0 = 0;
    FUN_180577de0(&uStack_d0,&UNK_1807c90ad,0);
    cVar5 = FUN_18069bb60();
    ppbVar4 = ppbStack_100;
    if (cVar5 != '\0') {
      plVar2 = (longlong *)*param_3;
      plVar11 = (longlong *)*plVar2;
      if (plVar11 != plVar2) {
        do {
          plVar9 = plVar11 + 2;
          ppppbVar8 = apppbStack_110;
          if ((byte ***)0xf < ppbStack_f8) {
            ppppbVar8 = (byte ****)apppbStack_110[0];
          }
          pppbVar3 = (byte ***)plVar11[4];
          if (0xf < (ulonglong)plVar11[5]) {
            plVar9 = (longlong *)*plVar9;
          }
          pppbVar13 = (byte ***)ppbVar4;
          if (pppbVar3 < ppbVar4) {
            pppbVar13 = pppbVar3;
          }
          if (pppbVar13 == (byte ***)0x0) {
            uVar7 = 0;
          }
          else {
            uVar7 = func_0x00018074660a(plVar9,ppppbVar8);
          }
          if (uVar7 == 0) {
            if (pppbVar3 < ppbVar4) {
              uVar7 = 0xffffffff;
            }
            else {
              uVar7 = (uint)(pppbVar3 != (byte ***)ppbVar4);
            }
          }
        } while ((uVar7 != 0) && (plVar11 = (longlong *)*plVar11, plVar11 != plVar2));
        param_3 = plStack_128;
        param_5 = iStack_138;
        if (plVar11 != plVar2) goto code_r0x00018069c34c;
      }
      if (param_2 != apppbStack_110) {
        ppppbVar8 = apppbStack_110;
code_r0x00018069c50f:
        FUN_180577f30(param_2,ppppbVar8,0,0xffffffffffffffff);
      }
code_r0x00018069c51f:
      if (0xf < uStack_b8) {
        __3_YAXPEAX_Z(CONCAT71(uStack_cf,uStack_d0));
      }
      if (iVar15 < 4) goto code_r0x00018069c5b5;
      break;
    }
    FUN_180577f30(&uStack_d0,apppbStack_110,0,0xffffffffffffffff);
code_r0x00018069c34c:
    uVar6 = FUN_18069bda0();
    _snprintf(&uStack_88,0x3f,&UNK_1807c90b0,uVar6);
    ppppbVar8 = (byte ****)FUN_180583670(auStack_b0,&uStack_d0);
    if (apppbStack_f0 != ppppbVar8) {
      if ((byte ***)0xf < ppbStack_d8) {
        __3_YAXPEAX_Z(apppbStack_f0[0]);
      }
      ppbStack_d8 = (byte **)0xf;
      ppbStack_e0 = (byte **)0x0;
      apppbStack_f0[0] = (byte ***)((ulonglong)apppbStack_f0[0] & 0xffffffffffffff00);
      if (ppppbVar8[3] < (byte ***)0x10) {
        if (ppppbVar8[2] != (byte ***)0xffffffffffffffff) {
          memmove(apppbStack_f0,ppppbVar8);
        }
      }
      else {
        apppbStack_f0[0] = *ppppbVar8;
        *ppppbVar8 = (byte ***)0x0;
      }
      ppbStack_e0 = (byte **)ppppbVar8[2];
      ppbStack_d8 = (byte **)ppppbVar8[3];
      ppppbVar8[3] = (byte ***)0xf;
      ppppbVar8[2] = (byte ***)0x0;
      *(undefined1 *)ppppbVar8 = 0;
    }
    if (0xf < uStack_98) {
      __3_YAXPEAX_Z(auStack_b0[0]);
    }
    ppbVar4 = ppbStack_e0;
    ppppbVar8 = apppbStack_f0;
    if ((byte ***)0xf < ppbStack_d8) {
      ppppbVar8 = (byte ****)apppbStack_f0[0];
    }
    iVar10 = 0;
    if (ppppbVar8 != (byte ****)0x0) {
      bVar1 = *(byte *)ppppbVar8;
      while (bVar1 != 0) {
        if ((bVar1 & 0xc0) != 0x80) {
          iVar10 = iVar10 + 1;
        }
        ppppbVar8 = (byte ****)((longlong)ppppbVar8 + 1);
        bVar1 = *(byte *)ppppbVar8;
      }
    }
    if (iVar10 <= param_5) {
      plVar2 = (longlong *)*param_3;
      plVar11 = (longlong *)*plVar2;
      if (plVar11 != plVar2) {
        do {
          plVar9 = plVar11 + 2;
          ppppbVar8 = apppbStack_f0;
          if ((byte ***)0xf < ppbStack_d8) {
            ppppbVar8 = (byte ****)apppbStack_f0[0];
          }
          pppbVar3 = (byte ***)plVar11[4];
          if (0xf < (ulonglong)plVar11[5]) {
            plVar9 = (longlong *)*plVar9;
          }
          pppbVar13 = (byte ***)ppbVar4;
          if (pppbVar3 < ppbVar4) {
            pppbVar13 = pppbVar3;
          }
          if (pppbVar13 == (byte ***)0x0) {
            uVar7 = 0;
          }
          else {
            uVar7 = func_0x00018074660a(plVar9,ppppbVar8);
          }
          if (uVar7 == 0) {
            if (pppbVar3 < ppbVar4) {
              uVar7 = 0xffffffff;
            }
            else {
              uVar7 = (uint)(pppbVar3 != (byte ***)ppbVar4);
            }
          }
        } while ((uVar7 != 0) && (plVar11 = (longlong *)*plVar11, plVar11 != plVar2));
        param_3 = plStack_128;
        param_5 = iStack_138;
        if (plVar11 != plVar2) goto code_r0x00018069c4d0;
      }
      if (param_2 != apppbStack_f0) {
        ppppbVar8 = apppbStack_f0;
        goto code_r0x00018069c50f;
      }
      goto code_r0x00018069c51f;
    }
code_r0x00018069c4d0:
    iVar15 = iVar15 + 1;
    if (0xf < uStack_b8) {
      __3_YAXPEAX_Z(CONCAT71(uStack_cf,uStack_d0));
    }
  } while (iVar15 < 4);
  FUN_18058c670(&uStack_d0);
  ppppbVar8 = (byte ****)FUN_18069b900();
  if (param_2 != ppppbVar8) {
    if ((byte ***)0xf < param_2[3]) {
      __3_YAXPEAX_Z(*param_2);
    }
    param_2[3] = (byte ***)0xf;
    param_2[2] = (byte ***)0x0;
    *(undefined1 *)param_2 = 0;
    FUN_180581c90(param_2,ppppbVar8);
  }
  if (0xf < uStack_98) {
    __3_YAXPEAX_Z(auStack_b0[0]);
  }
  if (0xf < uStack_b8) {
    __3_YAXPEAX_Z(CONCAT71(uStack_cf,uStack_d0));
  }
code_r0x00018069c5b5:
  if ((byte ***)0xf < ppbStack_d8) {
    __3_YAXPEAX_Z(apppbStack_f0[0]);
  }
  ppbStack_d8 = (byte **)0xf;
  ppbStack_e0 = (byte **)0x0;
  apppbStack_f0[0] = (byte ***)((ulonglong)apppbStack_f0[0] & 0xffffffffffffff00);
  if ((byte ***)0xf < ppbStack_f8) {
    __3_YAXPEAX_Z(apppbStack_110[0]);
  }
  FUN_180745b60(uStack_48 ^ (ulonglong)auStack_158);
  return;
}

