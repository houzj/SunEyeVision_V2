
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

void FUN_1800a2380(undefined8 ****param_1,undefined8 ****param_2,undefined8 ****param_3)

{
  char cVar1;
  undefined8 **ppuVar2;
  undefined8 **ppuVar3;
  ulonglong uVar4;
  uint uVar5;
  uint uVar6;
  undefined8 ****ppppuVar7;
  undefined8 ****ppppuVar8;
  undefined8 ***pppuVar9;
  undefined8 ***pppuVar10;
  undefined8 ***pppuVar11;
  undefined8 ****ppppuVar12;
  undefined8 ****ppppuVar13;
  undefined8 ***_Buf2;
  undefined8 ****ppppuVar14;
  undefined8 **_Size;
  undefined8 **ppuVar15;
  undefined8 ***pppuVar16;
  undefined8 ***pppuVar17;
  undefined8 ***pppuVar18;
  undefined1 auStack_b8 [32];
  longlong local_98;
  undefined8 ***local_88;
  undefined8 ***local_80;
  undefined8 **local_78;
  undefined8 local_70;
  undefined8 ***local_68;
  undefined8 **local_60;
  undefined8 local_58;
  undefined8 ***local_50 [2];
  undefined8 **local_40;
  ulonglong local_38;
  ulonglong local_30;
  
  local_58 = 0xfffffffffffffffe;
  local_30 = DAT_1802a6230 ^ (ulonglong)auStack_b8;
  local_88 = param_1;
  if (param_1 + 0x2e != param_2) {
    FUN_1800a8dc0(param_1 + 0x2e,**param_2,*param_2);
  }
  local_78 = (undefined8 **)0x0;
  local_70 = 0;
  local_78 = (undefined8 **)FUN_180020380(&local_78);
  param_1 = param_1 + 0x30;
  pppuVar17 = *param_1;
  local_68 = param_1;
  for (pppuVar16 = (undefined8 ***)*pppuVar17; pppuVar16 != pppuVar17;
      pppuVar16 = (undefined8 ***)*pppuVar16) {
    if (*(int *)((longlong)pppuVar16 + 0x14) == 0) {
      uVar4 = (ulonglong)local_98 >> 8;
      local_98 = CONCAT71((int7)uVar4,DAT_1802b2204);
      FUN_1800203d0(&local_78,local_50,0,pppuVar16 + 3);
    }
  }
  if (param_1 != param_3) {
    FUN_1800a8dc0(param_1,**param_3,*param_3);
  }
  pppuVar17 = *param_1;
  uVar6 = 0;
  ppppuVar7 = (undefined8 ****)local_88;
  pppuVar11 = (undefined8 ***)local_78;
  for (pppuVar16 = (undefined8 ***)*pppuVar17; local_88 = ppppuVar7, pppuVar16 != pppuVar17;
      pppuVar16 = (undefined8 ***)*pppuVar16) {
    pppuVar18 = pppuVar16 + 3;
    pppuVar10 = pppuVar11;
    if (*(char *)((longlong)pppuVar11[1] + 0x19) == '\0') {
      ppuVar15 = pppuVar16[6];
      ppuVar2 = pppuVar16[5];
      pppuVar10 = (undefined8 ***)pppuVar11[1];
      local_80 = pppuVar11;
      do {
        pppuVar9 = pppuVar10 + 4;
        _Buf2 = pppuVar18;
        if ((undefined8 **)0xf < ppuVar15) {
          _Buf2 = (undefined8 ***)*pppuVar18;
        }
        ppuVar3 = pppuVar10[6];
        if ((undefined8 **)0xf < pppuVar10[7]) {
          pppuVar9 = (undefined8 ***)*pppuVar9;
        }
        _Size = ppuVar2;
        if (ppuVar3 < ppuVar2) {
          _Size = ppuVar3;
        }
        uVar5 = 0;
        if (_Size != (undefined8 **)0x0) {
          uVar5 = memcmp(pppuVar9,_Buf2,(size_t)_Size);
          ppuVar15 = pppuVar16[6];
          pppuVar11 = local_80;
        }
        if (uVar5 == 0) {
          if (ppuVar3 < ppuVar2) {
            uVar5 = 0xffffffff;
          }
          else {
            uVar5 = (uint)(ppuVar3 != ppuVar2);
          }
        }
        if ((int)uVar5 < 0) {
          pppuVar9 = (undefined8 ***)pppuVar10[2];
        }
        else {
          pppuVar9 = (undefined8 ***)*pppuVar10;
          pppuVar11 = pppuVar10;
          local_80 = pppuVar10;
        }
        pppuVar10 = pppuVar9;
      } while (*(char *)((longlong)pppuVar9 + 0x19) == '\0');
      pppuVar10 = (undefined8 ***)local_78;
      if (pppuVar11 == (undefined8 ***)local_78) goto LAB_1800a257b;
      pppuVar10 = pppuVar11 + 4;
      ppuVar3 = pppuVar11[6];
      if ((undefined8 **)0xf < pppuVar11[7]) {
        pppuVar10 = (undefined8 ***)*pppuVar10;
      }
      if ((undefined8 **)0xf < ppuVar15) {
        pppuVar18 = (undefined8 ***)*pppuVar18;
      }
      ppuVar15 = ppuVar3;
      if (ppuVar2 < ppuVar3) {
        ppuVar15 = ppuVar2;
      }
      uVar5 = uVar6;
      if (ppuVar15 != (undefined8 **)0x0) {
        uVar5 = memcmp(pppuVar18,pppuVar10,(size_t)ppuVar15);
        pppuVar11 = local_80;
      }
      if (uVar5 == 0) {
        if (ppuVar2 < ppuVar3) {
          uVar5 = 0xffffffff;
        }
        else {
          uVar5 = (uint)(ppuVar2 != ppuVar3);
        }
      }
      pppuVar10 = (undefined8 ***)local_78;
      if ((int)uVar5 < 0) goto LAB_1800a257b;
      local_60 = pppuVar11;
      ppppuVar7 = (undefined8 ****)&local_60;
    }
    else {
LAB_1800a257b:
      local_50[0] = pppuVar10;
      ppppuVar7 = local_50;
    }
    pppuVar11 = pppuVar10;
    if (*ppppuVar7 != pppuVar10) {
      *(undefined4 *)((longlong)pppuVar16 + 0x14) = 0;
      pppuVar11 = (undefined8 ***)local_78;
    }
    param_1 = (undefined8 ****)local_68;
    ppppuVar7 = (undefined8 ****)local_88;
  }
  ppppuVar12 = ppppuVar7 + 0x47;
  local_80 = ppppuVar12;
  FUN_1800a87a0(ppppuVar12,(*ppppuVar12)[1]);
  (*ppppuVar12)[1] = *ppppuVar12;
  **ppppuVar12 = *ppppuVar12;
  (*ppppuVar12)[2] = *ppppuVar12;
  ppppuVar7[0x48] = (undefined8 ***)0x0;
  pppuVar17 = *param_1;
  for (pppuVar16 = (undefined8 ***)*pppuVar17; pppuVar16 != pppuVar17;
      pppuVar16 = (undefined8 ***)*pppuVar16) {
    ppppuVar7 = (undefined8 ****)(pppuVar16 + 3);
    ppppuVar8 = (undefined8 ****)FUN_1800202d0(ppppuVar12,ppppuVar7);
    if (ppppuVar8 == (undefined8 ****)*ppppuVar12) {
LAB_1800a2667:
      local_88 = ppppuVar7;
      local_98 = FUN_1800a9310(ppppuVar12);
      FUN_1800a9060(ppppuVar12,&local_68,ppppuVar8,local_98 + 0x20);
      ppppuVar8 = (undefined8 ****)local_68;
    }
    else {
      ppppuVar12 = ppppuVar8 + 4;
      pppuVar11 = ppppuVar8[6];
      if ((undefined8 ***)0xf < ppppuVar8[7]) {
        ppppuVar12 = (undefined8 ****)*ppppuVar12;
      }
      pppuVar18 = (undefined8 ***)pppuVar16[5];
      ppppuVar13 = ppppuVar7;
      if ((undefined8 **)0xf < pppuVar16[6]) {
        ppppuVar13 = (undefined8 ****)*ppppuVar7;
      }
      pppuVar10 = pppuVar11;
      if (pppuVar18 < pppuVar11) {
        pppuVar10 = pppuVar18;
      }
      uVar5 = uVar6;
      if (pppuVar10 != (undefined8 ***)0x0) {
        uVar5 = memcmp(ppppuVar13,ppppuVar12,(size_t)pppuVar10);
      }
      if (uVar5 == 0) {
        if (pppuVar18 < pppuVar11) {
          uVar5 = 0xffffffff;
        }
        else {
          uVar5 = (uint)(pppuVar18 != pppuVar11);
        }
      }
      ppppuVar12 = (undefined8 ****)local_80;
      if ((int)uVar5 < 0) goto LAB_1800a2667;
    }
    if (ppppuVar8 + 8 != ppppuVar7) {
      FUN_180006470(ppppuVar8 + 8,ppppuVar7,0,0xffffffffffffffff);
    }
  }
  local_38 = 0xf;
  local_40 = (undefined8 ***)0x0;
  local_50[0] = (undefined8 ***)((ulonglong)local_50[0] & 0xffffffffffffff00);
  FUN_180006300(local_50,"StartIndex",10);
  uVar4 = local_38;
  ppuVar2 = local_40;
  ppppuVar12 = (undefined8 ****)*ppppuVar12;
  cVar1 = *(char *)((longlong)ppppuVar12[1] + 0x19);
  ppppuVar7 = ppppuVar12;
  ppppuVar8 = (undefined8 ****)ppppuVar12[1];
  while (cVar1 == '\0') {
    ppppuVar13 = ppppuVar8 + 4;
    ppppuVar14 = local_50;
    if (0xf < uVar4) {
      ppppuVar14 = (undefined8 ****)local_50[0];
    }
    pppuVar17 = ppppuVar8[6];
    if ((undefined8 ***)0xf < ppppuVar8[7]) {
      ppppuVar13 = (undefined8 ****)*ppppuVar13;
    }
    pppuVar16 = (undefined8 ***)ppuVar2;
    if (pppuVar17 < ppuVar2) {
      pppuVar16 = pppuVar17;
    }
    uVar5 = uVar6;
    if (pppuVar16 != (undefined8 ***)0x0) {
      uVar5 = memcmp(ppppuVar13,ppppuVar14,(size_t)pppuVar16);
    }
    if (uVar5 == 0) {
      if (pppuVar17 < ppuVar2) {
        uVar5 = 0xffffffff;
      }
      else {
        uVar5 = (uint)(pppuVar17 != (undefined8 ***)ppuVar2);
      }
    }
    if ((int)uVar5 < 0) {
      ppppuVar13 = (undefined8 ****)ppppuVar8[2];
      ppppuVar8 = ppppuVar7;
    }
    else {
      ppppuVar13 = (undefined8 ****)*ppppuVar8;
    }
    ppppuVar7 = ppppuVar8;
    ppppuVar8 = ppppuVar13;
    cVar1 = *(char *)((longlong)ppppuVar13 + 0x19);
  }
  if (ppppuVar7 == ppppuVar12) {
LAB_1800a27c5:
    ppppuVar12 = (undefined8 ****)local_80;
    local_88 = local_50;
    local_98 = FUN_1800a8ff0(local_80);
    FUN_1800a9060(ppppuVar12,&local_88,ppppuVar7,local_98 + 0x20);
    ppppuVar7 = (undefined8 ****)local_88;
  }
  else {
    ppppuVar12 = ppppuVar7 + 4;
    pppuVar17 = ppppuVar7[6];
    if ((undefined8 ***)0xf < ppppuVar7[7]) {
      ppppuVar12 = (undefined8 ****)*ppppuVar12;
    }
    ppppuVar8 = local_50;
    if (0xf < uVar4) {
      ppppuVar8 = (undefined8 ****)local_50[0];
    }
    pppuVar16 = pppuVar17;
    if (ppuVar2 < pppuVar17) {
      pppuVar16 = (undefined8 ***)ppuVar2;
    }
    if (pppuVar16 != (undefined8 ***)0x0) {
      uVar6 = memcmp(ppppuVar8,ppppuVar12,(size_t)pppuVar16);
    }
    if (uVar6 == 0) {
      if (ppuVar2 < pppuVar17) {
        uVar6 = 0xffffffff;
      }
      else {
        uVar6 = (uint)((undefined8 ***)ppuVar2 != pppuVar17);
      }
    }
    ppppuVar12 = (undefined8 ****)local_80;
    if ((int)uVar6 < 0) goto LAB_1800a27c5;
  }
  FUN_180006300(ppppuVar7 + 8,"StartIndex",10);
  if (0xf < local_38) {
    operator_delete(local_50[0]);
  }
  local_38 = 0xf;
  local_40 = (undefined8 ***)0x0;
  local_50[0] = (undefined8 ***)((ulonglong)local_50[0] & 0xffffffffffffff00);
  FUN_180006300(local_50,"EndIndex",8);
  uVar4 = local_38;
  ppuVar2 = local_40;
  ppppuVar7 = (undefined8 ****)*ppppuVar12;
  uVar6 = 0;
  cVar1 = *(char *)((longlong)ppppuVar7[1] + 0x19);
  ppppuVar8 = ppppuVar7;
  ppppuVar13 = (undefined8 ****)ppppuVar7[1];
  while (cVar1 == '\0') {
    ppppuVar12 = ppppuVar13 + 4;
    ppppuVar14 = local_50;
    if (0xf < uVar4) {
      ppppuVar14 = (undefined8 ****)local_50[0];
    }
    pppuVar17 = ppppuVar13[6];
    if ((undefined8 ***)0xf < ppppuVar13[7]) {
      ppppuVar12 = (undefined8 ****)*ppppuVar12;
    }
    pppuVar16 = (undefined8 ***)ppuVar2;
    if (pppuVar17 < ppuVar2) {
      pppuVar16 = pppuVar17;
    }
    uVar5 = uVar6;
    if (pppuVar16 != (undefined8 ***)0x0) {
      uVar5 = memcmp(ppppuVar12,ppppuVar14,(size_t)pppuVar16);
    }
    if (uVar5 == 0) {
      if (pppuVar17 < ppuVar2) {
        uVar5 = 0xffffffff;
      }
      else {
        uVar5 = (uint)(pppuVar17 != (undefined8 ***)ppuVar2);
      }
    }
    if ((int)uVar5 < 0) {
      ppppuVar12 = (undefined8 ****)ppppuVar13[2];
      ppppuVar13 = ppppuVar8;
    }
    else {
      ppppuVar12 = (undefined8 ****)*ppppuVar13;
    }
    cVar1 = *(char *)((longlong)ppppuVar12 + 0x19);
    ppppuVar8 = ppppuVar13;
    ppppuVar13 = ppppuVar12;
    ppppuVar12 = (undefined8 ****)local_80;
  }
  if (ppppuVar8 == ppppuVar7) {
LAB_1800a2939:
    local_88 = local_50;
    local_98 = FUN_1800a8ff0(ppppuVar12);
    FUN_1800a9060(ppppuVar12,&local_88,ppppuVar8,local_98 + 0x20);
    ppppuVar8 = (undefined8 ****)local_88;
  }
  else {
    ppppuVar7 = ppppuVar8 + 4;
    pppuVar17 = ppppuVar8[6];
    if ((undefined8 ***)0xf < ppppuVar8[7]) {
      ppppuVar7 = (undefined8 ****)*ppppuVar7;
    }
    ppppuVar13 = local_50;
    if (0xf < uVar4) {
      ppppuVar13 = (undefined8 ****)local_50[0];
    }
    pppuVar16 = pppuVar17;
    if (ppuVar2 < pppuVar17) {
      pppuVar16 = (undefined8 ***)ppuVar2;
    }
    uVar5 = uVar6;
    if (pppuVar16 != (undefined8 ***)0x0) {
      uVar5 = memcmp(ppppuVar13,ppppuVar7,(size_t)pppuVar16);
    }
    if (uVar5 == 0) {
      if (ppuVar2 < pppuVar17) {
        uVar5 = 0xffffffff;
      }
      else {
        uVar5 = (uint)((undefined8 ***)ppuVar2 != pppuVar17);
      }
    }
    if ((int)uVar5 < 0) goto LAB_1800a2939;
  }
  FUN_180006300(ppppuVar8 + 8,"EndIndex",8);
  if (0xf < local_38) {
    operator_delete(local_50[0]);
  }
  local_38 = 0xf;
  local_40 = (undefined8 ***)0x0;
  local_50[0] = (undefined8 ***)((ulonglong)local_50[0] & 0xffffffffffffff00);
  FUN_180006300(local_50,"LoopIndex",9);
  uVar4 = local_38;
  ppuVar2 = local_40;
  ppppuVar7 = (undefined8 ****)*ppppuVar12;
  cVar1 = *(char *)((longlong)ppppuVar7[1] + 0x19);
  ppppuVar8 = ppppuVar7;
  ppppuVar13 = (undefined8 ****)ppppuVar7[1];
  while (cVar1 == '\0') {
    ppppuVar12 = ppppuVar13 + 4;
    ppppuVar14 = local_50;
    if (0xf < uVar4) {
      ppppuVar14 = (undefined8 ****)local_50[0];
    }
    pppuVar17 = ppppuVar13[6];
    if ((undefined8 ***)0xf < ppppuVar13[7]) {
      ppppuVar12 = (undefined8 ****)*ppppuVar12;
    }
    pppuVar16 = (undefined8 ***)ppuVar2;
    if (pppuVar17 < ppuVar2) {
      pppuVar16 = pppuVar17;
    }
    uVar5 = uVar6;
    if (pppuVar16 != (undefined8 ***)0x0) {
      uVar5 = memcmp(ppppuVar12,ppppuVar14,(size_t)pppuVar16);
    }
    if (uVar5 == 0) {
      if (pppuVar17 < ppuVar2) {
        uVar5 = 0xffffffff;
      }
      else {
        uVar5 = (uint)(pppuVar17 != (undefined8 ***)ppuVar2);
      }
    }
    if ((int)uVar5 < 0) {
      ppppuVar12 = (undefined8 ****)ppppuVar13[2];
      ppppuVar13 = ppppuVar8;
    }
    else {
      ppppuVar12 = (undefined8 ****)*ppppuVar13;
    }
    cVar1 = *(char *)((longlong)ppppuVar12 + 0x19);
    ppppuVar8 = ppppuVar13;
    ppppuVar13 = ppppuVar12;
    ppppuVar12 = (undefined8 ****)local_80;
  }
  if (ppppuVar8 == ppppuVar7) {
LAB_1800a2aa9:
    local_88 = local_50;
    local_98 = FUN_1800a8ff0(ppppuVar12);
    FUN_1800a9060(ppppuVar12,&local_88,ppppuVar8,local_98 + 0x20);
    ppppuVar8 = (undefined8 ****)local_88;
  }
  else {
    ppppuVar7 = ppppuVar8 + 4;
    pppuVar17 = ppppuVar8[6];
    if ((undefined8 ***)0xf < ppppuVar8[7]) {
      ppppuVar7 = (undefined8 ****)*ppppuVar7;
    }
    ppppuVar13 = local_50;
    if (0xf < uVar4) {
      ppppuVar13 = (undefined8 ****)local_50[0];
    }
    pppuVar16 = pppuVar17;
    if (ppuVar2 < pppuVar17) {
      pppuVar16 = (undefined8 ***)ppuVar2;
    }
    if (pppuVar16 != (undefined8 ***)0x0) {
      uVar6 = memcmp(ppppuVar13,ppppuVar7,(size_t)pppuVar16);
    }
    if (uVar6 == 0) {
      if (ppuVar2 < pppuVar17) {
        uVar6 = 0xffffffff;
      }
      else {
        uVar6 = (uint)((undefined8 ***)ppuVar2 != pppuVar17);
      }
    }
    if ((int)uVar6 < 0) goto LAB_1800a2aa9;
  }
  FUN_180006300(ppppuVar8 + 8,"LoopIndex",9);
  if (0xf < local_38) {
    operator_delete(local_50[0]);
  }
  local_38 = 0xf;
  local_40 = (undefined8 ***)0x0;
  local_50[0] = (undefined8 ***)((ulonglong)local_50[0] & 0xffffffffffffff00);
  FUN_180006300(local_50,"ModuStatus",10);
  uVar4 = local_38;
  ppuVar2 = local_40;
  pppuVar17 = local_50[0];
  local_88 = *ppppuVar12;
  cVar1 = *(char *)((longlong)local_88[1] + 0x19);
  ppppuVar7 = (undefined8 ****)local_88;
  ppppuVar8 = (undefined8 ****)local_88[1];
  while (cVar1 == '\0') {
    ppppuVar12 = ppppuVar8 + 4;
    ppppuVar13 = local_50;
    if (0xf < uVar4) {
      ppppuVar13 = (undefined8 ****)pppuVar17;
    }
    pppuVar16 = ppppuVar8[6];
    if ((undefined8 ***)0xf < ppppuVar8[7]) {
      ppppuVar12 = (undefined8 ****)*ppppuVar12;
    }
    pppuVar11 = (undefined8 ***)ppuVar2;
    if (pppuVar16 < ppuVar2) {
      pppuVar11 = pppuVar16;
    }
    if (pppuVar11 == (undefined8 ***)0x0) {
      uVar6 = 0;
    }
    else {
      uVar6 = memcmp(ppppuVar12,ppppuVar13,(size_t)pppuVar11);
    }
    if (uVar6 == 0) {
      if (pppuVar16 < ppuVar2) {
        uVar6 = 0xffffffff;
      }
      else {
        uVar6 = (uint)(pppuVar16 != (undefined8 ***)ppuVar2);
      }
    }
    if ((int)uVar6 < 0) {
      ppppuVar12 = (undefined8 ****)ppppuVar8[2];
      ppppuVar8 = ppppuVar7;
    }
    else {
      ppppuVar12 = (undefined8 ****)*ppppuVar8;
    }
    cVar1 = *(char *)((longlong)ppppuVar12 + 0x19);
    ppppuVar7 = ppppuVar8;
    ppppuVar8 = ppppuVar12;
    ppppuVar12 = (undefined8 ****)local_80;
  }
  if (ppppuVar7 != (undefined8 ****)local_88) {
    ppppuVar8 = ppppuVar7 + 4;
    pppuVar16 = ppppuVar7[6];
    if ((undefined8 ***)0xf < ppppuVar7[7]) {
      ppppuVar8 = (undefined8 ****)*ppppuVar8;
    }
    ppppuVar13 = local_50;
    if (0xf < uVar4) {
      ppppuVar13 = (undefined8 ****)pppuVar17;
    }
    pppuVar17 = pppuVar16;
    if (ppuVar2 < pppuVar16) {
      pppuVar17 = (undefined8 ***)ppuVar2;
    }
    if (pppuVar17 == (undefined8 ***)0x0) {
      uVar6 = 0;
    }
    else {
      uVar6 = memcmp(ppppuVar13,ppppuVar8,(size_t)pppuVar17);
    }
    if (uVar6 == 0) {
      if (ppuVar2 < pppuVar16) {
        uVar6 = 0xffffffff;
      }
      else {
        uVar6 = (uint)((undefined8 ***)ppuVar2 != pppuVar16);
      }
    }
    if (-1 < (int)uVar6) goto LAB_1800a2c45;
  }
  local_88 = local_50;
  local_98 = FUN_1800a8ff0(ppppuVar12);
  FUN_1800a9060(ppppuVar12,&local_88,ppppuVar7,local_98 + 0x20);
  ppppuVar7 = (undefined8 ****)local_88;
LAB_1800a2c45:
  FUN_180006300(ppppuVar7 + 8,"ModuStatus",10);
  if (0xf < local_38) {
    operator_delete(local_50[0]);
  }
  FUN_1800201d0(&local_78,&local_88,*local_78,local_78);
  operator_delete(local_78);
  return;
}

