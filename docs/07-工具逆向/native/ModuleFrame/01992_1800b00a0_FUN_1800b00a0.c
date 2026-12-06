
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

undefined8 FUN_1800b00a0(longlong *param_1,longlong param_2)

{
  longlong *plVar1;
  undefined8 *puVar2;
  undefined8 *puVar3;
  undefined8 *puVar4;
  undefined8 *puVar5;
  bool bVar6;
  undefined8 *puVar7;
  char cVar8;
  int iVar9;
  undefined8 uVar10;
  int *piVar11;
  undefined8 *puVar12;
  longlong lVar13;
  undefined1 auStack_c8 [32];
  undefined4 local_a8;
  undefined8 *local_a0;
  int local_98;
  undefined8 *local_90;
  longlong local_88;
  longlong *local_80;
  undefined8 local_78;
  undefined1 local_70;
  undefined7 uStack_6f;
  undefined8 local_60;
  ulonglong local_58;
  void *local_50 [3];
  ulonglong local_38;
  ulonglong local_30;
  
  local_78 = 0xfffffffffffffffe;
  local_30 = DAT_1802a6230 ^ (ulonglong)auStack_c8;
  if (param_2 == 0) {
    uVar10 = 0xe0000001;
  }
  else {
    plVar1 = param_1 + 4;
    local_88 = param_2;
    local_80 = plVar1;
    iVar9 = _Mtx_lock(plVar1);
    if (iVar9 != 0) {
      std::_Throw_C_error(iVar9);
    }
    piVar11 = (int *)FUN_1800b10f0(param_1 + 2,&local_88);
    iVar9 = *piVar11;
    bVar6 = false;
    puVar12 = (undefined8 *)*param_1;
    puVar2 = (undefined8 *)*puVar12;
    lVar13 = local_88;
    while (puVar2 != puVar12) {
      if (*(int *)(puVar2 + 4) == iVar9) {
        puVar3 = (undefined8 *)puVar2[5];
        puVar4 = (undefined8 *)*puVar3;
        while (puVar4 != puVar3) {
          for (puVar5 = *(undefined8 **)puVar4[5]; puVar5 != (undefined8 *)puVar4[5];
              puVar5 = (undefined8 *)*puVar5) {
            if (puVar5[2] == lVar13) {
              *(undefined1 *)(puVar5 + 4) = 0;
              _ftime64_s(puVar5 + 5);
              bVar6 = true;
              lVar13 = local_88;
              break;
            }
          }
          if (*(char *)((longlong)puVar4 + 0x19) == '\0') {
            puVar5 = (undefined8 *)puVar4[2];
            if (*(char *)((longlong)puVar5 + 0x19) == '\0') {
              cVar8 = *(char *)((longlong)*puVar5 + 0x19);
              puVar4 = puVar5;
              puVar5 = (undefined8 *)*puVar5;
              while (cVar8 == '\0') {
                cVar8 = *(char *)((longlong)*puVar5 + 0x19);
                puVar4 = puVar5;
                puVar5 = (undefined8 *)*puVar5;
              }
            }
            else {
              cVar8 = *(char *)((longlong)puVar4[1] + 0x19);
              puVar7 = (undefined8 *)puVar4[1];
              puVar5 = puVar4;
              while ((puVar4 = puVar7, cVar8 == '\0' && (puVar5 == (undefined8 *)puVar4[2]))) {
                cVar8 = *(char *)((longlong)puVar4[1] + 0x19);
                puVar7 = (undefined8 *)puVar4[1];
                puVar5 = puVar4;
              }
            }
          }
        }
      }
      if (*(char *)((longlong)puVar2 + 0x19) == '\0') {
        puVar3 = (undefined8 *)puVar2[2];
        if (*(char *)((longlong)puVar3 + 0x19) == '\0') {
          cVar8 = *(char *)((longlong)*puVar3 + 0x19);
          puVar2 = puVar3;
          puVar3 = (undefined8 *)*puVar3;
          while (cVar8 == '\0') {
            cVar8 = *(char *)((longlong)*puVar3 + 0x19);
            puVar2 = puVar3;
            puVar3 = (undefined8 *)*puVar3;
          }
        }
        else {
          cVar8 = *(char *)((longlong)puVar2[1] + 0x19);
          puVar4 = (undefined8 *)puVar2[1];
          puVar3 = puVar2;
          while ((puVar2 = puVar4, cVar8 == '\0' && (puVar3 == (undefined8 *)puVar2[2]))) {
            cVar8 = *(char *)((longlong)puVar2[1] + 0x19);
            puVar4 = (undefined8 *)puVar2[1];
            puVar3 = puVar2;
          }
        }
      }
    }
    uVar10 = 0;
    if (!bVar6) {
      cVar8 = FUN_18001dbc0(4);
      if (cVar8 != '\0') {
        uVar10 = FUN_18001db50();
        local_a8 = 0xac;
        FUN_180015b40(uVar10,4,"[%s@%d] Memory pointer is not corrected, may be corrupted!",
                      "CMemoryPoolForProcess::ReleaseMemory");
      }
      uVar10 = 0xe0000004;
    }
    cVar8 = FUN_18001dbc0(0);
    if (cVar8 != '\0') {
      puVar12 = (undefined8 *)FUN_18008f870(local_50,uVar10);
      local_a0 = (undefined8 *)FUN_18008f870(&local_70,local_88);
      if (0xf < (ulonglong)puVar12[3]) {
        puVar12 = (undefined8 *)*puVar12;
      }
      if (0xf < (ulonglong)local_a0[3]) {
        local_a0 = (undefined8 *)*local_a0;
      }
      if ((DAT_1802b2218 & 1) == 0) {
        DAT_1802b2218 = DAT_1802b2218 | 1;
        _DAT_1802b2230 = 1;
        DAT_1802b2238 = 0;
        DAT_1802b2240 = 0;
        uRam00000001802b2248 = 0;
        DAT_1802b2250 = 0;
        uRam00000001802b2258 = 0;
        DAT_1802b2260 = 0;
        uRam00000001802b2268 = 0;
        _DAT_1802b2270 = 0;
        atexit(thunk_FUN_18001da80);
      }
      local_a8 = 0xb0;
      local_98 = iVar9;
      local_90 = puVar12;
      FUN_180015b40(&DAT_1802b2230,0,"[%s@%d] Release pool memory addr=%s, align=%d, code=%s",
                    "CMemoryPoolForProcess::ReleaseMemory");
      if (0xf < local_58) {
        operator_delete((void *)CONCAT71(uStack_6f,local_70));
      }
      local_58 = 0xf;
      local_60 = 0;
      local_70 = 0;
      if (0xf < local_38) {
        operator_delete(local_50[0]);
      }
    }
    iVar9 = _Mtx_unlock(plVar1);
    if (iVar9 != 0) {
      std::_Throw_C_error(iVar9);
    }
  }
  return uVar10;
}

