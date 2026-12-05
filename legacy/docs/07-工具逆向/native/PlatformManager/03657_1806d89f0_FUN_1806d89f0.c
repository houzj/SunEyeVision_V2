
/* WARNING: Removing unreachable block (ram,0x0001806d8a74) */
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1806d89f0(longlong param_1,undefined8 param_2)

{
  char cVar1;
  char cVar2;
  undefined8 *puVar3;
  char *pcVar4;
  char *****pppppcVar5;
  char *****pppppcVar6;
  longlong lVar7;
  ulonglong uVar8;
  undefined8 *puVar9;
  undefined8 **ppuVar10;
  undefined8 *puVar11;
  ulonglong uVar12;
  undefined8 *puVar13;
  int iVar14;
  ulonglong uVar15;
  char *pcVar16;
  char ****ppppcVar17;
  longlong lVar18;
  uint uVar19;
  undefined4 uVar20;
  undefined1 auStack_a8 [32];
  longlong lStack_88;
  undefined8 *puStack_80;
  undefined8 uStack_78;
  undefined8 *puStack_70;
  undefined8 uStack_68;
  char ****appppcStack_60 [2];
  char ***pppcStack_50;
  char ***pppcStack_48;
  undefined8 uStack_40;
  undefined4 uStack_38;
  undefined4 uStack_34;
  ulonglong uStack_28;
  ulonglong uStack_20;
  
  uStack_68 = 0xfffffffffffffffe;
  uStack_20 = _DAT_1808559e0 ^ (ulonglong)auStack_a8;
  pppcStack_48 = (char ***)0xf;
  pppcStack_50 = (char ***)0x0;
  appppcStack_60[0] = (char ****)((ulonglong)appppcStack_60[0] & 0xffffffffffffff00);
  lStack_88 = param_1;
  uStack_78 = param_2;
  FUN_180577f30(appppcStack_60,param_2,0,0xffffffffffffffff);
code_r0x0001806d8a50:
  ppppcVar17 = (char ****)pppcStack_48;
  pppppcVar6 = (char *****)appppcStack_60[0];
  if ((char ****)pppcStack_50 != (char ****)0x0) {
    pppppcVar5 = appppcStack_60;
    if ((char ****)0xf < pppcStack_48) {
      pppppcVar5 = (char *****)appppcStack_60[0];
    }
    for (pcVar16 = (char *)((longlong)pppppcVar5 + (longlong)pppcStack_50 + -1); *pcVar16 != '.';
        pcVar16 = pcVar16 + -1) {
      pcVar4 = (char *)func_0x000180577f10(appppcStack_60);
      if (pcVar16 == pcVar4) goto code_r0x0001806d8cf0;
    }
    pppppcVar5 = appppcStack_60;
    if ((char ****)0xf < ppppcVar17) {
      pppppcVar5 = pppppcVar6;
    }
    if ((longlong)pcVar16 - (longlong)pppppcVar5 != -1) {
      pppppcVar6 = (char *****)
                   FUN_1805815f0(appppcStack_60,&uStack_40,0,
                                 (longlong)pcVar16 - (longlong)pppppcVar5);
      if (appppcStack_60 != pppppcVar6) {
        if ((char ****)0xf < pppcStack_48) {
          func_0x000180745cac(appppcStack_60[0]);
        }
        pppcStack_48 = (char ***)0xf;
        pppcStack_50 = (char ***)0x0;
        appppcStack_60[0] = (char ****)((ulonglong)appppcStack_60[0] & 0xffffffffffffff00);
        if (pppppcVar6[3] < (char ****)0x10) {
          if (pppppcVar6[2] != (char ****)0xffffffffffffffff) {
            memmove(appppcStack_60,pppppcVar6);
          }
        }
        else {
          appppcStack_60[0] = *pppppcVar6;
          *pppppcVar6 = (char ****)0x0;
        }
        pppcStack_50 = (char ***)pppppcVar6[2];
        pppcStack_48 = (char ***)pppppcVar6[3];
        pppppcVar6[3] = (char ****)0xf;
        pppppcVar6[2] = (char ****)0x0;
        *(undefined1 *)pppppcVar6 = 0;
      }
      uVar15 = 0;
      if (0xf < uStack_28) {
        func_0x000180745cac(uStack_40);
      }
      lVar18 = *(longlong *)(lStack_88 + 0x20);
      uStack_40 = lVar18;
      pppppcVar6 = appppcStack_60;
      if ((char ****)0xf < pppcStack_48) {
        pppppcVar6 = (char *****)appppcStack_60[0];
      }
      uVar12 = 0xcbf29ce484222325;
      lVar7 = -1;
      do {
        lVar7 = lVar7 + 1;
      } while (*(char *)((longlong)pppppcVar6 + lVar7) != '\0');
      if (lVar7 != 0) {
        do {
          uVar12 = (uVar12 ^ *(byte *)((longlong)pppppcVar6 + uVar15)) * 0x100000001b3;
          uVar15 = uVar15 + 1;
          uVar8 = 0xffffffffffffffff;
          do {
            uVar8 = uVar8 + 1;
          } while (*(char *)((longlong)pppppcVar6 + uVar8) != '\0');
        } while (uVar15 < uVar8);
      }
      uStack_40 = ldiv(((uint)uVar12 ^ (uint)(uVar12 >> 0x20)) & 0x7fffffff,0x1f31d);
      iVar14 = (int)((ulonglong)uStack_40 >> 0x20) * 0x41a7 + (int)uStack_40 * -0xb14;
      if (iVar14 < 0) {
        iVar14 = iVar14 + 0x7fffffff;
      }
      uVar15 = (longlong)iVar14 & *(ulonglong *)(lVar18 + 0x160);
      if (*(ulonglong *)(lVar18 + 0x168) <= uVar15) {
        uVar15 = uVar15 + (-1 - (*(ulonglong *)(lVar18 + 0x160) >> 1));
      }
      lVar7 = *(longlong *)(lVar18 + 0x148);
      puVar13 = *(undefined8 **)(lVar7 + uVar15 * 0x10);
      puVar3 = *(undefined8 **)(lVar18 + 0x138);
      do {
        puVar9 = puVar3;
        if (*(undefined8 **)(lVar7 + uVar15 * 0x10) != puVar3) {
          puVar9 = (undefined8 *)**(undefined8 **)(lVar7 + uVar15 * 0x10 + 8);
        }
        puVar11 = puVar3;
        if (puVar13 == puVar9) goto code_r0x0001806d8cc4;
        pcVar16 = (char *)puVar13[2];
        lVar18 = (longlong)pppppcVar6 - (longlong)pcVar16;
        do {
          cVar1 = *pcVar16;
          cVar2 = pcVar16[lVar18];
          if (cVar1 != cVar2) break;
          pcVar16 = pcVar16 + 1;
        } while (cVar2 != '\0');
        if (cVar1 == cVar2) goto code_r0x0001806d8c81;
        puVar13 = (undefined8 *)*puVar13;
      } while( true );
    }
  }
code_r0x0001806d8cf0:
  if (*(longlong *)(lStack_88 + 0x18) != 0) {
    FUN_1806d89f0(*(longlong *)(lStack_88 + 0x18),uStack_78);
    pppppcVar6 = (char *****)appppcStack_60[0];
    ppppcVar17 = (char ****)pppcStack_48;
  }
  goto code_r0x0001806d8d15;
code_r0x0001806d8c81:
  lVar18 = puVar13[2] - (longlong)pppppcVar6;
  do {
    cVar1 = *(char *)pppppcVar6;
    cVar2 = *(char *)((longlong)pppppcVar6 + lVar18);
    if (cVar1 != cVar2) break;
    pppppcVar6 = (char *****)((longlong)pppppcVar6 + 1);
  } while (cVar2 != '\0');
  if (cVar1 == cVar2) {
    puStack_80 = puVar13;
    ppuVar10 = &puStack_80;
  }
  else {
    puStack_70 = puVar3;
    ppuVar10 = &puStack_70;
  }
  puVar11 = *ppuVar10;
code_r0x0001806d8cc4:
  uVar19 = uRam000000018085cdd0;
  uVar20 = uRam000000018085cdd4;
  uStack_38 = uRam000000018085cdd8;
  uStack_34 = uRam000000018085cddc;
  if ((puVar11 != puVar3) && ((uint *)(puVar11 + 3) != (uint *)0x0)) {
    uVar19 = *(uint *)(puVar11 + 3);
    uVar20 = *(undefined4 *)((longlong)puVar11 + 0x1c);
    uStack_38 = *(undefined4 *)(puVar11 + 4);
    uStack_34 = *(undefined4 *)((longlong)puVar11 + 0x24);
  }
  uStack_40 = CONCAT44(uVar20,uVar19);
  pppppcVar6 = (char *****)appppcStack_60[0];
  ppppcVar17 = (char ****)pppcStack_48;
  if ((uVar19 & 0xfffffff7) != 0) {
code_r0x0001806d8d15:
    if ((char ****)0xf < ppppcVar17) {
      func_0x000180745cac(pppppcVar6);
    }
    FUN_180745b60(uStack_20 ^ (ulonglong)auStack_a8);
    return;
  }
  goto code_r0x0001806d8a50;
}

