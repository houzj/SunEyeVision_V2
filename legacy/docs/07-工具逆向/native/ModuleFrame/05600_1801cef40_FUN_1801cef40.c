
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

undefined8 FUN_1801cef40(longlong param_1,double *param_2)

{
  int iVar1;
  ulonglong uVar2;
  ulonglong uVar3;
  char cVar4;
  uint uVar5;
  uint uVar6;
  char *pcVar7;
  undefined8 uVar8;
  void *_Buf1;
  char *pcVar9;
  int *piVar10;
  char *pcVar11;
  ulonglong _Size;
  size_t sVar12;
  ulonglong uVar13;
  double dVar14;
  undefined1 auStack_b8 [32];
  uint local_98;
  int *local_90;
  undefined8 local_88;
  char local_80;
  undefined7 uStack_7f;
  ulonglong local_70;
  ulonglong local_68;
  void *local_60 [3];
  ulonglong local_48;
  ulonglong local_40;
  
  local_88 = 0xfffffffffffffffe;
  local_40 = DAT_1802a6230 ^ (ulonglong)auStack_b8;
  local_68 = 0xf;
  local_70 = 0;
  local_80 = '\0';
  FUN_180006300(&local_80,&DAT_180204bc0,1);
  uVar13 = local_68;
  uVar3 = local_70;
  pcVar11 = &local_80;
  if (0xf < local_68) {
    pcVar11 = (char *)CONCAT71(uStack_7f,local_80);
  }
  uVar2 = *(ulonglong *)(param_1 + 0x40);
  if (*(ulonglong *)(param_1 + 0x48) < 0x10) {
    _Buf1 = (void *)(param_1 + 0x30);
  }
  else {
    _Buf1 = *(void **)(param_1 + 0x30);
  }
  _Size = local_70;
  if (uVar2 < local_70) {
    _Size = uVar2;
  }
  uVar6 = 0;
  uVar5 = uVar6;
  if (_Size != 0) {
    uVar5 = memcmp(_Buf1,pcVar11,_Size);
  }
  if (uVar5 == 0) {
    if (uVar2 < uVar3) {
      uVar5 = 0xffffffff;
    }
    else {
      uVar5 = (uint)(uVar2 != uVar3);
    }
  }
  if (uVar5 == 0) {
    FUN_1801d8080(param_1 + 0x28);
    uVar13 = local_68;
  }
  if (0xf < uVar13) {
    operator_delete((void *)CONCAT71(uStack_7f,local_80));
  }
  local_98 = (uint)(uVar5 == 0);
  piVar10 = (int *)(param_1 + 0x28);
  iVar1 = *piVar10;
  local_90 = piVar10;
  if (iVar1 == 3) {
    cVar4 = FUN_1801d1a40(param_1,&local_90,0xffffffffffffffff);
    if (cVar4 == '\0') {
      return 0;
    }
    dVar14 = (double)(longlong)local_90;
    if ((longlong)local_90 < 0) {
      dVar14 = dVar14 + DAT_18023a758;
    }
    *param_2 = dVar14;
    goto LAB_1801cf296;
  }
  if (iVar1 == 4) {
    dVar14 = (double)FUN_1801d8620(param_1 + 0x30);
    *param_2 = dVar14;
    FUN_1801d8080(piVar10);
    goto LAB_1801cf296;
  }
  if (iVar1 != 2) {
    uVar8 = FUN_18016e4c0(local_60,"Expected double, got: ",param_1 + 0x30);
    FUN_1801d4640(param_1,*(undefined4 *)(param_1 + 0x50),*(undefined4 *)(param_1 + 0x54),uVar8);
    if (local_48 < 0x10) {
      return 0;
    }
LAB_1801cf2e4:
    operator_delete(local_60[0]);
    return 0;
  }
  local_68 = 0xf;
  local_70 = 0;
  local_80 = '\0';
  FUN_180006470(&local_80,param_1 + 0x30,0,0xffffffffffffffff);
  pcVar11 = (char *)CONCAT71(uStack_7f,local_80);
  pcVar9 = &local_80;
  if (0xf < local_68) {
    pcVar9 = pcVar11;
  }
  pcVar9 = pcVar9 + local_70;
  pcVar7 = &local_80;
  if (0xf < local_68) {
    pcVar7 = pcVar11;
  }
  if (pcVar7 != pcVar9) {
    do {
      if ((byte)(*pcVar7 + 0xbfU) < 0x1a) {
        *pcVar7 = *pcVar7 + ' ';
      }
      pcVar7 = pcVar7 + 1;
    } while (pcVar7 != pcVar9);
    pcVar11 = (char *)CONCAT71(uStack_7f,local_80);
  }
  uVar13 = local_68;
  uVar3 = local_70;
  pcVar9 = &local_80;
  if (0xf < local_68) {
    pcVar9 = pcVar11;
  }
  sVar12 = 3;
  if (local_70 < 3) {
    sVar12 = local_70;
  }
  uVar5 = uVar6;
  if (sVar12 != 0) {
    uVar5 = memcmp(pcVar9,&DAT_18021cdbc,sVar12);
  }
  if (uVar5 == 0) {
    if (uVar3 < 3) {
      uVar5 = 0xffffffff;
    }
    else {
      uVar5 = (uint)(uVar3 != 3);
    }
  }
  if (uVar5 == 0) {
LAB_1801cf26f:
    *param_2 = *(double *)_Inf_exref;
    piVar10 = (int *)(param_1 + 0x28);
  }
  else {
    pcVar9 = &local_80;
    if (0xf < uVar13) {
      pcVar9 = pcVar11;
    }
    sVar12 = 8;
    if (uVar3 < 8) {
      sVar12 = uVar3;
    }
    uVar5 = uVar6;
    if (sVar12 != 0) {
      uVar5 = memcmp(pcVar9,"infinity",sVar12);
    }
    if (uVar5 == 0) {
      if (uVar3 < 8) {
        uVar5 = 0xffffffff;
      }
      else {
        uVar5 = (uint)(uVar3 != 8);
      }
    }
    if (uVar5 == 0) goto LAB_1801cf26f;
    pcVar9 = &local_80;
    if (0xf < uVar13) {
      pcVar9 = pcVar11;
    }
    sVar12 = 3;
    if (uVar3 < 3) {
      sVar12 = uVar3;
    }
    if (sVar12 != 0) {
      uVar6 = memcmp(pcVar9,&DAT_18021cdb4,sVar12);
    }
    if (uVar6 == 0) {
      if (uVar3 < 3) {
        uVar6 = 0xffffffff;
      }
      else {
        uVar6 = (uint)(uVar3 != 3);
      }
    }
    if (uVar6 != 0) {
      uVar8 = FUN_18016e4c0(local_60,"Expected double, got: ",&local_80);
      FUN_1801d4640(param_1,*(undefined4 *)(param_1 + 0x50),*(undefined4 *)(param_1 + 0x54),uVar8);
      if (0xf < local_48) {
        operator_delete(local_60[0]);
      }
      if (local_68 < 0x10) {
        return 0;
      }
      local_60[0] = (void *)CONCAT71(uStack_7f,local_80);
      goto LAB_1801cf2e4;
    }
    *param_2 = *(double *)_Nan_exref;
    piVar10 = local_90;
  }
  FUN_1801d8080(piVar10);
  if (0xf < local_68) {
    operator_delete((void *)CONCAT71(uStack_7f,local_80));
  }
LAB_1801cf296:
  if ((char)local_98 != '\0') {
    *param_2 = (double)CONCAT44((uint)((ulonglong)*param_2 >> 0x20) ^ _UNK_18023a7c4,
                                SUB84(*param_2,0) ^ _DAT_18023a7c0);
  }
  return 1;
}

