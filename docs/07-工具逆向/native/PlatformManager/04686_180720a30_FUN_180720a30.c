
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180720a30(longlong param_1,double *param_2)

{
  int iVar1;
  ulonglong uVar2;
  char cVar3;
  uint uVar4;
  uint uVar5;
  char *pcVar6;
  undefined8 uVar7;
  longlong lVar8;
  char *pcVar9;
  int *piVar10;
  char *pcVar11;
  ulonglong uVar12;
  ulonglong uVar13;
  ulonglong uVar14;
  double dVar15;
  undefined1 auStack_b8 [32];
  uint uStack_98;
  int *piStack_90;
  undefined8 uStack_88;
  char cStack_80;
  undefined7 uStack_7f;
  ulonglong uStack_70;
  ulonglong uStack_68;
  undefined8 auStack_60 [3];
  ulonglong uStack_48;
  ulonglong uStack_40;
  
  uStack_88 = 0xfffffffffffffffe;
  uStack_40 = _DAT_1808559e0 ^ (ulonglong)auStack_b8;
  uStack_68 = 0xf;
  uStack_70 = 0;
  cStack_80 = '\0';
  FUN_180577de0(&cStack_80,&UNK_1807ddeb4,1);
  uVar14 = uStack_68;
  uVar2 = uStack_70;
  pcVar11 = &cStack_80;
  if (0xf < uStack_68) {
    pcVar11 = (char *)CONCAT71(uStack_7f,cStack_80);
  }
  uVar13 = *(ulonglong *)(param_1 + 0x40);
  if (*(ulonglong *)(param_1 + 0x48) < 0x10) {
    lVar8 = param_1 + 0x30;
  }
  else {
    lVar8 = *(longlong *)(param_1 + 0x30);
  }
  uVar12 = uStack_70;
  if (uVar13 < uStack_70) {
    uVar12 = uVar13;
  }
  uVar5 = 0;
  uVar4 = uVar5;
  if (uVar12 != 0) {
    uVar4 = func_0x00018074660a(lVar8,pcVar11);
  }
  if (uVar4 == 0) {
    if (uVar13 < uVar2) {
      uVar4 = 0xffffffff;
    }
    else {
      uVar4 = (uint)(uVar13 != uVar2);
    }
  }
  if (uVar4 == 0) {
    FUN_180729cb0(param_1 + 0x28);
    uVar14 = uStack_68;
  }
  if (0xf < uVar14) {
    func_0x000180745cac(CONCAT71(uStack_7f,cStack_80));
  }
  uStack_98 = (uint)(uVar4 == 0);
  piVar10 = (int *)(param_1 + 0x28);
  iVar1 = *piVar10;
  piStack_90 = piVar10;
  if (iVar1 == 3) {
    cVar3 = FUN_180723530(param_1,&piStack_90,0xffffffffffffffff);
    if (cVar3 == '\0') goto code_r0x000180720ddb;
    dVar15 = (double)(longlong)piStack_90;
    if ((longlong)piStack_90 < 0) {
      dVar15 = dVar15 + _UNK_1807ee858;
    }
    *param_2 = dVar15;
  }
  else if (iVar1 == 4) {
    dVar15 = (double)FUN_18072a250(param_1 + 0x30);
    *param_2 = dVar15;
    FUN_180729cb0(piVar10);
  }
  else {
    if (iVar1 != 2) {
      uVar7 = FUN_1805fb7b0(auStack_60,&UNK_1807707e0,param_1 + 0x30);
      FUN_180726130(param_1,*(undefined4 *)(param_1 + 0x50),*(undefined4 *)(param_1 + 0x54),uVar7);
      if (uStack_48 < 0x10) goto code_r0x000180720ddb;
code_r0x000180720dd4:
      func_0x000180745cac(auStack_60[0]);
      goto code_r0x000180720ddb;
    }
    uStack_68 = 0xf;
    uStack_70 = 0;
    cStack_80 = '\0';
    FUN_180577f30(&cStack_80,param_1 + 0x30,0,0xffffffffffffffff);
    pcVar11 = (char *)CONCAT71(uStack_7f,cStack_80);
    pcVar9 = &cStack_80;
    if (0xf < uStack_68) {
      pcVar9 = pcVar11;
    }
    pcVar9 = pcVar9 + uStack_70;
    pcVar6 = &cStack_80;
    if (0xf < uStack_68) {
      pcVar6 = pcVar11;
    }
    if (pcVar6 != pcVar9) {
      do {
        if ((byte)(*pcVar6 + 0xbfU) < 0x1a) {
          *pcVar6 = *pcVar6 + ' ';
        }
        pcVar6 = pcVar6 + 1;
      } while (pcVar6 != pcVar9);
      pcVar11 = (char *)CONCAT71(uStack_7f,cStack_80);
    }
    uVar14 = uStack_68;
    uVar2 = uStack_70;
    pcVar9 = &cStack_80;
    if (0xf < uStack_68) {
      pcVar9 = pcVar11;
    }
    uVar13 = 3;
    if (uStack_70 < 3) {
      uVar13 = uStack_70;
    }
    uVar4 = uVar5;
    if (uVar13 != 0) {
      uVar4 = func_0x00018074660a(pcVar9,&UNK_1807ca238);
    }
    if (uVar4 == 0) {
      if (uVar2 < 3) {
        uVar4 = 0xffffffff;
      }
      else {
        uVar4 = (uint)(uVar2 != 3);
      }
    }
    if (uVar4 == 0) {
code_r0x000180720d5f:
      *param_2 = *(double *)_Inf_exref;
      piVar10 = (int *)(param_1 + 0x28);
    }
    else {
      pcVar9 = &cStack_80;
      if (0xf < uVar14) {
        pcVar9 = pcVar11;
      }
      uVar13 = 8;
      if (uVar2 < 8) {
        uVar13 = uVar2;
      }
      uVar4 = uVar5;
      if (uVar13 != 0) {
        uVar4 = func_0x00018074660a(pcVar9,&UNK_180770730);
      }
      if (uVar4 == 0) {
        if (uVar2 < 8) {
          uVar4 = 0xffffffff;
        }
        else {
          uVar4 = (uint)(uVar2 != 8);
        }
      }
      if (uVar4 == 0) goto code_r0x000180720d5f;
      pcVar9 = &cStack_80;
      if (0xf < uVar14) {
        pcVar9 = pcVar11;
      }
      uVar14 = 3;
      if (uVar2 < 3) {
        uVar14 = uVar2;
      }
      if (uVar14 != 0) {
        uVar5 = func_0x00018074660a(pcVar9,&UNK_1807ca230,uVar14);
      }
      if (uVar5 == 0) {
        if (uVar2 < 3) {
          uVar5 = 0xffffffff;
        }
        else {
          uVar5 = (uint)(uVar2 != 3);
        }
      }
      if (uVar5 != 0) {
        uVar7 = FUN_1805fb7b0(auStack_60,&UNK_1807707e0,&cStack_80);
        FUN_180726130(param_1,*(undefined4 *)(param_1 + 0x50),*(undefined4 *)(param_1 + 0x54),uVar7)
        ;
        if (0xf < uStack_48) {
          func_0x000180745cac(auStack_60[0]);
        }
        if (uStack_68 < 0x10) goto code_r0x000180720ddb;
        auStack_60[0] = CONCAT71(uStack_7f,cStack_80);
        goto code_r0x000180720dd4;
      }
      *param_2 = *(double *)_Nan_exref;
      piVar10 = piStack_90;
    }
    FUN_180729cb0(piVar10);
    if (0xf < uStack_68) {
      func_0x000180745cac(CONCAT71(uStack_7f,cStack_80));
    }
  }
  if ((char)uStack_98 != '\0') {
    *param_2 = (double)CONCAT44((uint)((ulonglong)*param_2 >> 0x20) ^ _UNK_1807ee894,
                                SUB84(*param_2,0) ^ _UNK_1807ee890);
  }
code_r0x000180720ddb:
  FUN_180745b60(uStack_40 ^ (ulonglong)auStack_b8);
  return;
}

