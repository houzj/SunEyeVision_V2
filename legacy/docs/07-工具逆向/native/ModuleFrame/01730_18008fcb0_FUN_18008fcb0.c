
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

bool FUN_18008fcb0(char *param_1,longlong param_2)

{
  char *_Str;
  longlong *plVar1;
  ulonglong uVar2;
  undefined1 *puVar3;
  longlong *plVar4;
  undefined8 *puVar5;
  ulonglong uVar6;
  char cVar7;
  uint uVar8;
  uint uVar9;
  longlong lVar10;
  char *_DstBuf;
  undefined8 uVar11;
  char *pcVar12;
  undefined8 *puVar13;
  undefined1 *puVar14;
  undefined8 *puVar15;
  longlong lVar16;
  size_t _SizeInBytes;
  ulonglong uVar17;
  ulonglong uVar18;
  longlong lVar19;
  undefined8 *puVar20;
  bool bVar21;
  undefined1 auStack_a8 [32];
  undefined4 local_88;
  undefined8 *local_78 [2];
  undefined8 local_68;
  undefined1 local_60;
  undefined7 uStack_5f;
  ulonglong local_50;
  ulonglong local_48;
  ulonglong local_40;
  
  local_68 = 0xfffffffffffffffe;
  local_40 = DAT_1802a6230 ^ (ulonglong)auStack_a8;
  lVar16 = 0;
  if ((DAT_1802b45a8 & 1) == 0) {
    DAT_1802b45a8 = DAT_1802b45a8 | 1;
    DAT_1802b45b0 = (undefined8 *)0x0;
    _DAT_1802b45b8 = 0;
    DAT_1802b45b0 = (undefined8 *)FUN_180020380(&DAT_1802b45b0);
    atexit(FUN_180203670);
  }
  lVar19 = -1;
  if (param_2 != 0) {
    cVar7 = *(char *)((longlong)DAT_1802b45b0[1] + 0x19);
    plVar4 = (longlong *)DAT_1802b45b0[1];
    while (cVar7 == '\0') {
      FUN_180020080(&DAT_1802b45b0,plVar4[2]);
      plVar1 = (longlong *)*plVar4;
      if (0xf < (ulonglong)plVar4[7]) {
        operator_delete((void *)plVar4[4]);
      }
      plVar4[7] = 0xf;
      plVar4[6] = 0;
      *(undefined1 *)(plVar4 + 4) = 0;
      operator_delete(plVar4);
      plVar4 = plVar1;
      cVar7 = *(char *)((longlong)plVar1 + 0x19);
    }
    DAT_1802b45b0[1] = DAT_1802b45b0;
    *DAT_1802b45b0 = DAT_1802b45b0;
    DAT_1802b45b0[2] = DAT_1802b45b0;
    _DAT_1802b45b8 = 0;
    lVar10 = -1;
    do {
      lVar10 = lVar10 + 1;
    } while (*(char *)(param_2 + lVar10) != '\0');
    _SizeInBytes = (size_t)((int)lVar10 + 1);
    _DstBuf = (char *)thunk_FUN_1801e90b0(_SizeInBytes,&DAT_1802b1a11);
    if (_DstBuf == (char *)0x0) {
      cVar7 = FUN_18001dbc0(4);
      if (cVar7 != '\0') {
        uVar11 = FUN_18001db50();
        local_88 = 0x1ff;
        FUN_180015b40(uVar11,4,"[%s@%d] Alloc memory fail","FilterNameForSilent");
      }
      return false;
    }
    sprintf_s(_DstBuf,_SizeInBytes,"%s");
    pcVar12 = strchr(_DstBuf,0x3b);
    _Str = _DstBuf;
    while (pcVar12 != (char *)0x0) {
      *pcVar12 = '\0';
      local_48 = 0xf;
      local_50 = 0;
      local_60 = 0;
      lVar10 = lVar16;
      if (*_Str != '\0') {
        lVar10 = -1;
        do {
          lVar10 = lVar10 + 1;
        } while (_Str[lVar10] != '\0');
      }
      FUN_180006300(&local_60,_Str,lVar10);
      local_88 = CONCAT31(local_88._1_3_,DAT_1802b2207);
      FUN_180091c70(&DAT_1802b45b0,local_78,0,&local_60);
      if (0xf < local_48) {
        operator_delete((void *)CONCAT71(uStack_5f,local_60));
      }
      _Str = pcVar12 + 1;
      pcVar12 = strchr(_Str,0x3b);
    }
    local_48 = 0xf;
    local_50 = 0;
    local_60 = 0;
    lVar10 = lVar16;
    if (*_Str != '\0') {
      lVar10 = -1;
      do {
        lVar10 = lVar10 + 1;
      } while (_Str[lVar10] != '\0');
    }
    FUN_180006300(&local_60,_Str,lVar10);
    local_88 = CONCAT31(local_88._1_3_,DAT_1802b2207);
    FUN_180091c70(&DAT_1802b45b0,local_78,0,&local_60);
    if (0xf < local_48) {
      operator_delete((void *)CONCAT71(uStack_5f,local_60));
    }
    operator_delete__(_DstBuf);
  }
  if (param_1 == (char *)0x0) {
    return true;
  }
  local_48 = 0xf;
  local_50 = 0;
  local_60 = 0;
  cVar7 = *param_1;
  while (cVar7 != '\0') {
    lVar19 = lVar19 + 1;
    lVar16 = lVar19;
    cVar7 = param_1[lVar19];
  }
  FUN_180006300(&local_60,param_1,lVar16);
  uVar6 = local_50;
  puVar5 = DAT_1802b45b0;
  puVar15 = (undefined8 *)DAT_1802b45b0[1];
  puVar3 = (undefined1 *)CONCAT71(uStack_5f,local_60);
  uVar18 = local_48;
  puVar20 = DAT_1802b45b0;
  if (*(char *)((longlong)puVar15 + 0x19) == '\0') {
    do {
      puVar13 = puVar15 + 4;
      puVar14 = &local_60;
      if (0xf < uVar18) {
        puVar14 = puVar3;
      }
      uVar2 = puVar15[6];
      if (0xf < (ulonglong)puVar15[7]) {
        puVar13 = (undefined8 *)*puVar13;
      }
      uVar17 = uVar6;
      if (uVar2 < uVar6) {
        uVar17 = uVar2;
      }
      uVar9 = 0;
      uVar8 = uVar9;
      if (uVar17 != 0) {
        uVar8 = memcmp(puVar13,puVar14,uVar17);
        uVar18 = local_48;
      }
      if (uVar8 == 0) {
        if (uVar6 <= uVar2) {
          uVar8 = (uint)(uVar2 != uVar6);
          goto LAB_18009000b;
        }
LAB_180090017:
        puVar13 = (undefined8 *)puVar15[2];
      }
      else {
LAB_18009000b:
        if ((int)uVar8 < 0) goto LAB_180090017;
        puVar13 = (undefined8 *)*puVar15;
        puVar20 = puVar15;
      }
      puVar15 = puVar13;
    } while (*(char *)((longlong)puVar13 + 0x19) == '\0');
    if (puVar20 != puVar5) {
      puVar15 = puVar20 + 4;
      uVar2 = puVar20[6];
      if (0xf < (ulonglong)puVar20[7]) {
        puVar15 = (undefined8 *)*puVar15;
      }
      puVar14 = &local_60;
      if (0xf < uVar18) {
        puVar14 = puVar3;
      }
      uVar17 = uVar2;
      if (uVar6 < uVar2) {
        uVar17 = uVar6;
      }
      if (uVar17 != 0) {
        uVar9 = memcmp(puVar14,puVar15,uVar17);
        uVar18 = local_48;
      }
      if (uVar9 == 0) {
        if (uVar6 < uVar2) goto LAB_18009007a;
        uVar9 = (uint)(uVar6 != uVar2);
      }
      local_78[0] = puVar20;
      if (-1 < (int)uVar9) goto LAB_18009007e;
    }
  }
LAB_18009007a:
  local_78[0] = puVar5;
LAB_18009007e:
  bVar21 = local_78[0] != puVar5;
  if (0xf < uVar18) {
    operator_delete(puVar3);
  }
  return bVar21;
}

