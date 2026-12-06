
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */
/* WARNING: Removing unreachable block (ram,0x0001801867b4) */
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

undefined1 FUN_180186730(longlong param_1,undefined8 param_2)

{
  char cVar1;
  char cVar2;
  ldiv_t lVar3;
  undefined8 *puVar4;
  undefined1 uVar5;
  char *pcVar6;
  char *****pppppcVar7;
  char *****pppppcVar8;
  longlong lVar9;
  ulonglong uVar10;
  undefined8 *puVar11;
  undefined8 **ppuVar12;
  undefined8 *puVar13;
  ulonglong uVar14;
  undefined8 *puVar15;
  int iVar16;
  ulonglong uVar17;
  char *pcVar18;
  char ****ppppcVar19;
  longlong lVar20;
  undefined1 auStack_a8 [32];
  longlong local_88;
  undefined8 *local_80;
  undefined8 local_78;
  undefined8 *local_70;
  undefined8 local_68;
  char ****local_60 [2];
  char ***local_50;
  char ***local_48;
  ldiv_t local_40;
  undefined4 uStack_38;
  undefined4 uStack_34;
  ulonglong local_28;
  ulonglong local_20;
  
  local_68 = 0xfffffffffffffffe;
  local_20 = DAT_1802a6230 ^ (ulonglong)auStack_a8;
  local_48 = (char ***)0xf;
  local_50 = (char ***)0x0;
  local_60[0] = (char ****)((ulonglong)local_60[0] & 0xffffffffffffff00);
  local_88 = param_1;
  local_78 = param_2;
  FUN_180006470(local_60,param_2,0,0xffffffffffffffff);
LAB_180186790:
  ppppcVar19 = (char ****)local_48;
  pppppcVar8 = (char *****)local_60[0];
  if ((char ****)local_50 != (char ****)0x0) {
    pppppcVar7 = local_60;
    if ((char ****)0xf < local_48) {
      pppppcVar7 = (char *****)local_60[0];
    }
    for (pcVar18 = (char *)((longlong)pppppcVar7 + (longlong)local_50 + -1); *pcVar18 != '.';
        pcVar18 = pcVar18 + -1) {
      pcVar6 = (char *)FUN_180006450(local_60);
      if (pcVar18 == pcVar6) goto LAB_180186a30;
    }
    pppppcVar7 = local_60;
    if ((char ****)0xf < ppppcVar19) {
      pppppcVar7 = pppppcVar8;
    }
    if ((longlong)pcVar18 - (longlong)pppppcVar7 != -1) {
      pppppcVar8 = (char *****)
                   FUN_18008d0b0(local_60,&local_40,0,(longlong)pcVar18 - (longlong)pppppcVar7);
      if (local_60 != pppppcVar8) {
        if ((char ****)0xf < local_48) {
          operator_delete(local_60[0]);
        }
        local_48 = (char ***)0xf;
        local_50 = (char ***)0x0;
        local_60[0] = (char ****)((ulonglong)local_60[0] & 0xffffffffffffff00);
        if (pppppcVar8[3] < (char ****)0x10) {
          if ((longlong)pppppcVar8[2] + 1U != 0) {
            memmove(local_60,pppppcVar8,(longlong)pppppcVar8[2] + 1U);
          }
        }
        else {
          local_60[0] = *pppppcVar8;
          *pppppcVar8 = (char ****)0x0;
        }
        local_50 = (char ***)pppppcVar8[2];
        local_48 = (char ***)pppppcVar8[3];
        pppppcVar8[3] = (char ****)0xf;
        pppppcVar8[2] = (char ****)0x0;
        *(undefined1 *)pppppcVar8 = 0;
      }
      uVar17 = 0;
      if (0xf < local_28) {
        operator_delete((void *)local_40);
      }
      lVar3 = *(ldiv_t *)(local_88 + 0x20);
      local_40 = lVar3;
      pppppcVar8 = local_60;
      if ((char ****)0xf < local_48) {
        pppppcVar8 = (char *****)local_60[0];
      }
      uVar14 = 0xcbf29ce484222325;
      lVar9 = -1;
      do {
        lVar9 = lVar9 + 1;
      } while (*(char *)((longlong)pppppcVar8 + lVar9) != '\0');
      if (lVar9 != 0) {
        do {
          uVar14 = (uVar14 ^ *(byte *)((longlong)pppppcVar8 + uVar17)) * 0x100000001b3;
          uVar17 = uVar17 + 1;
          uVar10 = 0xffffffffffffffff;
          do {
            uVar10 = uVar10 + 1;
          } while (*(char *)((longlong)pppppcVar8 + uVar10) != '\0');
        } while (uVar17 < uVar10);
      }
      local_40 = ldiv(((uint)uVar14 ^ (uint)(uVar14 >> 0x20)) & 0x7fffffff,0x1f31d);
      iVar16 = local_40.rem * 0x41a7 + local_40.quot * -0xb14;
      if (iVar16 < 0) {
        iVar16 = iVar16 + 0x7fffffff;
      }
      uVar17 = (longlong)iVar16 & *(ulonglong *)((longlong)lVar3 + 0x160);
      if (*(ulonglong *)((longlong)lVar3 + 0x168) <= uVar17) {
        uVar17 = uVar17 + (-1 - (*(ulonglong *)((longlong)lVar3 + 0x160) >> 1));
      }
      lVar9 = *(longlong *)((longlong)lVar3 + 0x148);
      puVar15 = *(undefined8 **)(lVar9 + uVar17 * 0x10);
      puVar4 = *(undefined8 **)((longlong)lVar3 + 0x138);
      do {
        puVar11 = puVar4;
        if (*(undefined8 **)(lVar9 + uVar17 * 0x10) != puVar4) {
          puVar11 = (undefined8 *)**(undefined8 **)(lVar9 + uVar17 * 0x10 + 8);
        }
        puVar13 = puVar4;
        if (puVar15 == puVar11) goto LAB_180186a04;
        pcVar18 = (char *)puVar15[2];
        lVar20 = (longlong)pppppcVar8 - (longlong)pcVar18;
        do {
          cVar1 = *pcVar18;
          cVar2 = pcVar18[lVar20];
          if (cVar1 != cVar2) break;
          pcVar18 = pcVar18 + 1;
        } while (cVar2 != '\0');
        if (cVar1 == cVar2) goto LAB_1801869c1;
        puVar15 = (undefined8 *)*puVar15;
      } while( true );
    }
  }
LAB_180186a30:
  if (*(longlong *)(local_88 + 0x18) == 0) {
    uVar5 = 0;
  }
  else {
    uVar5 = FUN_180186730(*(longlong *)(local_88 + 0x18),local_78);
    pppppcVar8 = (char *****)local_60[0];
    ppppcVar19 = (char ****)local_48;
  }
  goto LAB_180186a55;
LAB_1801869c1:
  lVar9 = puVar15[2] - (longlong)pppppcVar8;
  do {
    cVar1 = *(char *)pppppcVar8;
    cVar2 = *(char *)((longlong)pppppcVar8 + lVar9);
    if (cVar1 != cVar2) break;
    pppppcVar8 = (char *****)((longlong)pppppcVar8 + 1);
  } while (cVar2 != '\0');
  if (cVar1 == cVar2) {
    local_80 = puVar15;
    ppuVar12 = &local_80;
  }
  else {
    local_70 = puVar4;
    ppuVar12 = &local_70;
  }
  puVar13 = *ppuVar12;
LAB_180186a04:
  local_40.quot = _DAT_1802b1588;
  local_40.rem = lRam00000001802b158c;
  uStack_38 = uRam00000001802b1590;
  uStack_34 = uRam00000001802b1594;
  if ((puVar13 != puVar4) && ((uint *)(puVar13 + 3) != (uint *)0x0)) {
    local_40.quot = *(uint *)(puVar13 + 3);
    local_40.rem = *(long *)((longlong)puVar13 + 0x1c);
    uStack_38 = *(undefined4 *)(puVar13 + 4);
    uStack_34 = *(undefined4 *)((longlong)puVar13 + 0x24);
  }
  if ((local_40.quot & 0xfffffff7U) != 0) {
    uVar5 = 1;
    pppppcVar8 = (char *****)local_60[0];
    ppppcVar19 = (char ****)local_48;
LAB_180186a55:
    if ((char ****)0xf < ppppcVar19) {
      operator_delete(pppppcVar8);
    }
    return uVar5;
  }
  goto LAB_180186790;
}

