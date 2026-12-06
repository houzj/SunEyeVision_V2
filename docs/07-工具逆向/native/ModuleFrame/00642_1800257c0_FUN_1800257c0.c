
int FUN_1800257c0(longlong param_1,short *param_2,ushort *param_3)

{
  short sVar1;
  ushort uVar2;
  void *pvVar3;
  short *psVar4;
  int iVar5;
  longlong lVar6;
  ulonglong uVar7;
  ushort *puVar8;
  uint uVar9;
  short *psVar10;
  ulonglong uVar11;
  ulonglong uVar12;
  longlong *plVar13;
  ulonglong uVar14;
  bool bVar15;
  ushort *local_res18;
  void *local_res20;
  ushort **ppuVar16;
  short *local_28 [2];
  
  local_res20 = (void *)0x0;
  local_28[0] = (short *)0x0;
  lVar6 = -1;
  do {
    lVar6 = lVar6 + 1;
  } while (param_2[lVar6] != 0);
  if ((lVar6 != 0) && (*param_2 == 0x5c)) {
    *(undefined8 *)(param_1 + 0x3b0) = *(undefined8 *)(param_1 + 0x3a8);
  }
  local_res18 = param_3;
  FUN_180023530(param_1,param_2,&local_res20,local_28);
  psVar4 = local_28[0];
  pvVar3 = local_res20;
  if (local_28[0] == (short *)0x0) {
    if (local_res20 != (void *)0x0) {
      operator_delete__(local_res20);
    }
    return -1;
  }
  if (local_res20 != (void *)0x0) {
    iVar5 = FUN_180022860(param_1,local_res20);
    if (iVar5 != 1) {
      iVar5 = FUN_180022a70(param_1,pvVar3);
      if (iVar5 != 1) {
        operator_delete__(pvVar3);
        operator_delete__(psVar4);
        return iVar5;
      }
      FUN_180022860(param_1,pvVar3);
    }
    operator_delete__(pvVar3);
  }
  uVar12 = 0xffffffffffffffff;
  do {
    uVar12 = uVar12 + 1;
  } while (psVar4[uVar12] != 0);
  if (uVar12 < 0x20) {
    psVar10 = psVar4;
    do {
      sVar1 = *psVar10;
      psVar10 = psVar10 + 1;
      *(short *)((longlong)param_3 + (-2 - (longlong)psVar4) + (longlong)psVar10) = sVar1;
    } while (sVar1 != 0);
    operator_delete__(psVar4);
    param_3[0x20] = ((short)uVar12 + 1) * 2;
    lVar6 = FUN_180025b50();
    if (lVar6 == 0) {
      uVar12 = 1;
      uVar14 = *(longlong *)(param_1 + 0x3c0) - *(longlong *)(param_1 + 0x3b8) >> 3;
      bVar15 = uVar14 == 1;
      if (1 < uVar14) {
        plVar13 = *(longlong **)(param_1 + 0x3b8);
        do {
          plVar13 = plVar13 + 1;
          uVar7 = 0xffffffffffffffff;
          do {
            uVar7 = uVar7 + 1;
          } while (param_3[uVar7] != 0);
          uVar11 = 0xffffffffffffffff;
          do {
            uVar11 = uVar11 + 1;
          } while (*(short *)(*plVar13 + uVar11 * 2) != 0);
          if (uVar7 < uVar11) break;
          if (uVar7 <= uVar11) {
            puVar8 = param_3;
            do {
              uVar2 = *puVar8;
              uVar9 = (uint)*(ushort *)((longlong)puVar8 + (*plVar13 - (longlong)param_3));
              if (uVar2 != uVar9) break;
              puVar8 = puVar8 + 1;
            } while (uVar9 != 0);
            if ((int)(uVar2 - uVar9) < 1) break;
          }
          uVar12 = uVar12 + 1;
        } while (uVar12 < uVar14);
        bVar15 = uVar12 == uVar14;
      }
      if (!bVar15) {
        FUN_180025e70(param_1,*(undefined8 *)(param_1 + 0x3a8),uVar12);
      }
      ppuVar16 = &local_res18;
      FUN_1800351a0(param_1 + 0x3b8,&local_res20,*(longlong *)(param_1 + 0x3b8) + uVar12 * 8);
      FUN_180025be0(param_1,*(undefined8 *)(param_1 + 0x3b0),param_3,uVar12,ppuVar16);
      iVar5 = 1;
    }
    else {
      iVar5 = -6;
    }
  }
  else {
    operator_delete__(psVar4);
    iVar5 = -5;
  }
  return iVar5;
}

