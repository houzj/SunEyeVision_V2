
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1806cb900(longlong *param_1,longlong param_2)

{
  byte *pbVar1;
  char cVar2;
  longlong lVar3;
  longlong *plVar4;
  char cVar5;
  uint uVar6;
  longlong *plVar7;
  char *pcVar8;
  longlong *plVar9;
  undefined8 *puVar10;
  ulonglong uVar11;
  longlong *plVar12;
  int iVar13;
  ulonglong uVar14;
  longlong *plVar15;
  undefined8 *puVar16;
  char *pcVar17;
  int iVar18;
  longlong lVar19;
  ulonglong uVar20;
  ulonglong uVar21;
  longlong lVar22;
  undefined1 auStack_78 [32];
  longlong *plStack_58;
  longlong *plStack_50;
  longlong lStack_48;
  ulonglong uStack_40;
  
  uStack_40 = _DAT_1808559e0 ^ (ulonglong)auStack_78;
  plStack_50 = (longlong *)((ulonglong)plStack_50 & 0xffffffff00000000);
  plVar15 = param_1 + 7;
  plStack_58 = param_1;
  if (plVar15 != (longlong *)*(longlong *)(param_2 + 0x18)) {
    FUN_180577f30(plVar15,*(longlong *)(param_2 + 0x18),0,0xffffffffffffffff);
  }
  lVar19 = param_1[1];
  if (0xf < (ulonglong)param_1[10]) {
    plVar15 = (longlong *)*plVar15;
  }
  plStack_50 = plVar15;
  FUN_1806e3900((longlong *)(lVar19 + 0x178),&lStack_48,&plStack_50);
  if (((lStack_48 == *(longlong *)(lVar19 + 0x178)) || (*(longlong *)(lStack_48 + 0x18) == 0)) ||
     (cVar5 = FUN_1806d4f30(*(longlong *)(lStack_48 + 0x18),param_2), cVar5 == '\0')) {
    plVar15 = (longlong *)param_1[1];
    iVar18 = 0;
    if (plVar15[1] - *plVar15 >> 5 != 0) {
      plVar12 = *(longlong **)(param_2 + 0x18);
      puVar16 = (undefined8 *)*plVar15;
      uVar11 = plVar12[2];
      uVar21 = plVar12[3];
      do {
        plVar7 = plVar12;
        if (0xf < uVar21) {
          plVar7 = (longlong *)*plVar12;
        }
        uVar14 = puVar16[2];
        puVar10 = puVar16;
        if (0xf < (ulonglong)puVar16[3]) {
          puVar10 = (undefined8 *)*puVar16;
        }
        uVar20 = uVar11;
        if (uVar14 < uVar11) {
          uVar20 = uVar14;
        }
        if (uVar20 == 0) {
          uVar6 = 0;
        }
        else {
          uVar6 = func_0x00018074660a(puVar10,plVar7);
        }
        if (uVar6 == 0) {
          if (uVar11 <= uVar14) {
            uVar6 = (uint)(uVar14 != uVar11);
            goto code_r0x0001806cba2e;
          }
        }
        else {
code_r0x0001806cba2e:
          if (uVar6 == 0) {
            FUN_1806c95a0(plStack_58,param_2,iVar18);
            goto DAT_1806cbc9c;
          }
        }
        iVar18 = iVar18 + 1;
        puVar16 = puVar16 + 4;
        param_1 = plStack_58;
      } while ((ulonglong)(longlong)iVar18 < (ulonglong)(plVar15[1] - *plVar15 >> 5));
    }
    if (*(longlong *)(*param_1 + 8) != 0) {
      FUN_18058fcf0();
      iVar18 = 0;
      if (0 < *(int *)(param_2 + 0x30)) {
        lVar19 = 0;
code_r0x0001806cba90:
        lVar22 = param_1[1];
        pcVar17 = *(char **)(lVar19 + 8 + *(longlong *)(param_2 + 0x38));
        if (0xf < *(ulonglong *)(pcVar17 + 0x18)) {
          pcVar17 = *(char **)pcVar17;
        }
        uVar21 = 0xcbf29ce484222325;
        uVar11 = 0xffffffffffffffff;
        do {
          uVar11 = uVar11 + 1;
        } while (pcVar17[uVar11] != '\0');
        uVar14 = 0;
        if (uVar11 != 0) {
          do {
            pbVar1 = (byte *)(pcVar17 + uVar14);
            uVar14 = uVar14 + 1;
            uVar21 = (uVar21 ^ *pbVar1) * 0x100000001b3;
          } while (uVar14 < uVar11);
        }
        lStack_48 = ldiv(((uint)(uVar21 >> 0x20) ^ (uint)uVar21) & 0x7fffffff,0x1f31d);
        iVar13 = (int)((ulonglong)lStack_48 >> 0x20) * 0x41a7 + (int)lStack_48 * -0xb14;
        if (iVar13 < 0) {
          iVar13 = iVar13 + 0x7fffffff;
        }
        uVar11 = (longlong)iVar13 & *(ulonglong *)(lVar22 + 0x1a0);
        if (*(ulonglong *)(lVar22 + 0x1a8) <= uVar11) {
          uVar11 = uVar11 + (-1 - (*(ulonglong *)(lVar22 + 0x1a0) >> 1));
        }
        lVar3 = *(longlong *)(lVar22 + 0x188);
        plVar15 = *(longlong **)(lVar22 + 0x178);
        plVar12 = *(longlong **)(lVar3 + uVar11 * 0x10);
        do {
          plVar7 = plVar15;
          if (*(longlong **)(lVar3 + uVar11 * 0x10) != plVar15) {
            plVar7 = (longlong *)**(undefined8 **)(lVar3 + uVar11 * 0x10 + 8);
          }
          plVar9 = plVar15;
          plVar4 = plStack_50;
          if (plVar12 == plVar7) goto code_r0x0001806cbbf8;
          pcVar8 = (char *)plVar12[2];
          lVar22 = (longlong)pcVar17 - (longlong)pcVar8;
          do {
            cVar5 = *pcVar8;
            cVar2 = pcVar8[lVar22];
            if (cVar5 != cVar2) break;
            pcVar8 = pcVar8 + 1;
          } while (cVar2 != '\0');
          if (cVar5 == cVar2) goto code_r0x0001806cbbaf;
          plVar12 = (longlong *)*plVar12;
        } while( true );
      }
code_r0x0001806cbc44:
      lVar19 = param_1[1];
      lVar22 = *(longlong *)(lVar19 + 8);
      if (0xf < *(ulonglong *)(lVar22 + -8)) {
        func_0x000180745cac(*(undefined8 *)(lVar22 + -0x20));
      }
      *(undefined8 *)(lVar22 + -8) = 0xf;
      *(undefined8 *)(lVar22 + -0x10) = 0;
      *(undefined1 *)(lVar22 + -0x20) = 0;
      plVar15 = (longlong *)(lVar19 + 8);
      *plVar15 = *plVar15 + -0x20;
    }
    FUN_1806cbdb0(param_1,param_2);
  }
DAT_1806cbc9c:
  FUN_180745b60(uStack_40 ^ (ulonglong)auStack_78);
  return;
code_r0x0001806cbbaf:
  lVar22 = plVar12[2] - (longlong)pcVar17;
  do {
    cVar5 = *pcVar17;
    cVar2 = pcVar17[lVar22];
    if (cVar5 != cVar2) break;
    pcVar17 = pcVar17 + 1;
  } while (cVar2 != '\0');
  plVar9 = plVar12;
  plVar4 = plVar12;
  if (cVar5 != cVar2) {
    plVar9 = plVar15;
    plStack_58 = plVar15;
    plVar4 = plStack_50;
  }
code_r0x0001806cbbf8:
  plStack_50 = plVar4;
  if (((plVar9 == plVar15) || (plVar9[3] == 0)) &&
     ((*(longlong *)(*param_1 + 0x18) == 0 || (lVar22 = FUN_1806d5c30(), lVar22 == 0)))) {
    FUN_1806dc650();
  }
  iVar18 = iVar18 + 1;
  lVar19 = lVar19 + 8;
  if (*(int *)(param_2 + 0x30) <= iVar18) goto code_r0x0001806cbc44;
  goto code_r0x0001806cba90;
}

